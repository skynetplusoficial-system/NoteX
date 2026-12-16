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
    private bool _justCopied;

    public TemplateItem(Template model, Folder folder)
    {
        Model = model;
        Folder = folder;
    }

    public Template Model { get; }
    public Folder Folder { get; }

    public string Title => Model.Title;
    public string Content => Model.Content;
    public string Color => CardColors.Normalize(Model.Color);
    public string FolderName => Folder.Name;

    /// <summary>Si se muestra el texto completo o solo las primeras líneas.</summary>
    public bool IsExpanded { get => _isExpanded; set => Set(ref _isExpanded, value); }

    /// <summary>Verdadero durante un momento tras copiar (el icono pasa a ✔).</summary>
    public bool JustCopied { get => _justCopied; set => Set(ref _justCopied, value); }
}

/// <summary>Pestaña de carpeta. <see cref="Folder"/> nulo significa "Todas".</summary>
public sealed class FolderChip
{
    public FolderChip(string name, int count, Folder? folder)
    {
        Name = name;
        Count = count;
        Folder = folder;
    }

    public string Name { get; }
    public int Count { get; }
    public Folder? Folder { get; }
}

public sealed class MainViewModel : ObservableObject
{
    private readonly TemplateLibrary _library;
    private FolderChip? _selectedChip;

    public MainViewModel(TemplateLibrary library)
    {
        _library = library;
        var total = library.Folders.Sum(f => f.Templates.Count);
        Chips.Add(new FolderChip("Todas", total, null));
        foreach (var folder in library.Folders)
            Chips.Add(new FolderChip(folder.Name, folder.Templates.Count, folder));
        SelectedChip = Chips[0];
    }

    public ObservableCollection<FolderChip> Chips { get; } = new();
    public ObservableCollection<TemplateItem> Items { get; } = new();

    public FolderChip? SelectedChip
    {
        get => _selectedChip;
        set
        {
            if (Set(ref _selectedChip, value)) RefreshItems();
        }
    }

    /// <summary>Hay que mostrar la carpeta en cada tarjeta solo cuando se ven todas.</summary>
    public bool ShowFolderNames => SelectedChip?.Folder is null;

    public bool IsEmpty => Items.Count == 0;

    private void RefreshItems()
    {
        Items.Clear();
        var folders = SelectedChip?.Folder is { } f ? new[] { f } : _library.Folders.ToArray();
        foreach (var folder in folders)
            foreach (var template in folder.Templates)
                Items.Add(new TemplateItem(template, folder));
        Raise(nameof(ShowFolderNames));
        Raise(nameof(IsEmpty));
    }
}
