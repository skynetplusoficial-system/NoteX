using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using NoteX.Core;

namespace NoteX.App;

public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }

    protected void Raise([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>Una tarjeta de la lista.</summary>
public sealed class TemplateItem : ObservableObject
{
    private bool _isExpanded;
    private bool _isSelected;
    private bool _justCopied;
    private string _preview;

    public TemplateItem(Template model, Folder folder)
    {
        Model = model;
        Folder = folder;
        _preview = model.Content;
    }

    public Template Model { get; }
    public Folder Folder { get; }

    public string Title => Model.Title;
    public string Content => Model.Content;
    public string Color => CardColors.Normalize(Model.Color);
    public string FolderName => Folder.Name;

    /// <summary>Texto del cuerpo de la tarjeta: completo si está desplegada; si no, la vista previa.</summary>
    public string DisplayText => IsExpanded ? Content : _preview;

    /// <summary>Si se muestra el texto completo o solo las primeras líneas.</summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (Set(ref _isExpanded, value)) Raise(nameof(DisplayText));
        }
    }

    /// <summary>Tarjeta marcada con el teclado (Enter la copia).</summary>
    public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value); }

    /// <summary>Verdadero durante un momento tras copiar (el icono pasa a ✔).</summary>
    public bool JustCopied { get => _justCopied; set => Set(ref _justCopied, value); }

    /// <summary>Ajusta la vista previa para que se vea la primera coincidencia de la búsqueda.</summary>
    public void UpdatePreview(IReadOnlyList<string> tokens)
    {
        var preview = TemplateSearch.Snippet(Content, tokens);
        if (preview == _preview) return;
        _preview = preview;
        Raise(nameof(DisplayText));
    }
}

/// <summary>Pestaña de carpeta. <see cref="Folder"/> nulo significa "Todas".</summary>
public sealed class FolderChip : ObservableObject
{
    private int _count;

    public FolderChip(string name, Folder? folder)
    {
        Name = name;
        Folder = folder;
    }

    public string Name { get; }
    public Folder? Folder { get; }

    /// <summary>Número de plantillas (o de coincidencias, si se está buscando).</summary>
    public int Count { get => _count; set => Set(ref _count, value); }
}

public sealed class MainViewModel : ObservableObject
{
    private readonly TemplateLibrary _library;
    private readonly Dictionary<Guid, TemplateItem> _itemCache = new();
    private FolderChip? _selectedChip;
    private TemplateItem? _selectedItem;
    private string _searchText = "";
    private string[] _tokens = Array.Empty<string>();

    public MainViewModel(TemplateLibrary library)
    {
        _library = library;
        Chips.Add(new FolderChip("Todas", null));
        foreach (var folder in library.Folders)
            Chips.Add(new FolderChip(folder.Name, folder));
        _selectedChip = Chips[0];
        Refresh();
    }

    public ObservableCollection<FolderChip> Chips { get; } = new();
    public ObservableCollection<TemplateItem> Items { get; } = new();

    public FolderChip? SelectedChip
    {
        get => _selectedChip;
        set
        {
            if (Set(ref _selectedChip, value)) Refresh();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (!Set(ref _searchText, value ?? "")) return;
            _tokens = TemplateSearch.Tokenize(_searchText);
            Raise(nameof(IsSearching));
            Refresh();
        }
    }

    public bool IsSearching => _tokens.Length > 0;

    public TemplateItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            var old = _selectedItem;
            if (!Set(ref _selectedItem, value)) return;
            if (old is not null) old.IsSelected = false;
            if (value is not null) value.IsSelected = true;
        }
    }

    /// <summary>Hay que mostrar la carpeta en cada tarjeta solo cuando se ven todas.</summary>
    public bool ShowFolderNames => SelectedChip?.Folder is null;

    public bool IsEmpty => Items.Count == 0;

    public string EmptyMessage
    {
        get
        {
            if (!IsSearching) return "Esta carpeta está vacía.";
            var where = SelectedChip?.Folder is { } f ? $" en {f.Name}" : "";
            return $"No hay plantillas que coincidan con «{SearchText.Trim()}»{where}.";
        }
    }

    /// <summary>Mueve la selección con las flechas. Devuelve la tarjeta seleccionada.</summary>
    public TemplateItem? MoveSelection(int delta)
    {
        if (Items.Count == 0) return null;
        var index = SelectedItem is null ? (delta > 0 ? -1 : Items.Count) : Items.IndexOf(SelectedItem);
        index = Math.Clamp(index + delta, 0, Items.Count - 1);
        SelectedItem = Items[index];
        return SelectedItem;
    }

    private void Refresh()
    {
        var selectedFolder = SelectedChip?.Folder;
        var counts = new Dictionary<Folder, int>();
        var results = new List<(TemplateItem Item, int Score, int Order)>();
        var order = 0;

        foreach (var folder in _library.Folders)
        {
            counts[folder] = 0;
            foreach (var template in folder.Templates)
            {
                order++;
                var score = TemplateSearch.Score(template.Title, template.Content, _tokens);
                if (score is null) continue;
                counts[folder]++;
                if (selectedFolder is null || selectedFolder == folder)
                    results.Add((GetItem(template, folder), score.Value, order));
            }
        }

        var sorted = results
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.Order)
            .Select(r => r.Item)
            .ToList();

        foreach (var item in sorted) item.UpdatePreview(_tokens);
        Items.SyncTo(sorted);

        foreach (var chip in Chips)
            chip.Count = chip.Folder is null ? counts.Values.Sum() : counts.GetValueOrDefault(chip.Folder);

        // Al buscar, la primera tarjeta queda marcada para copiarla con Enter.
        if (IsSearching) SelectedItem = Items.FirstOrDefault();
        else if (SelectedItem is not null && !Items.Contains(SelectedItem)) SelectedItem = null;

        Raise(nameof(ShowFolderNames));
        Raise(nameof(IsEmpty));
        Raise(nameof(EmptyMessage));
    }

    private TemplateItem GetItem(Template template, Folder folder)
    {
        if (!_itemCache.TryGetValue(template.Id, out var item))
            _itemCache[template.Id] = item = new TemplateItem(template, folder);
        return item;
    }
}
