using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NoteX.Core;

namespace NoteX.App;

/// <summary>
/// Propiedades adjuntas para un TextBlock: muestra <c>Text</c> resaltando las palabras de <c>Query</c>
/// (sin distinguir mayúsculas ni tildes). Uso en XAML:
/// <c>local:Highlighter.Text="{Binding Title}" local:Highlighter.Query="{Binding SearchText}"</c>
/// </summary>
public static class Highlighter
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.RegisterAttached(
        "Text", typeof(string), typeof(Highlighter), new PropertyMetadata("", OnChanged));

    public static readonly DependencyProperty QueryProperty = DependencyProperty.RegisterAttached(
        "Query", typeof(string), typeof(Highlighter), new PropertyMetadata("", OnChanged));

    public static string GetText(DependencyObject d) => (string)d.GetValue(TextProperty);
    public static void SetText(DependencyObject d, string value) => d.SetValue(TextProperty, value);
    public static string GetQuery(DependencyObject d) => (string)d.GetValue(QueryProperty);
    public static void SetQuery(DependencyObject d, string value) => d.SetValue(QueryProperty, value);

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBlock block) return;

        var text = GetText(block) ?? "";
        var ranges = TemplateSearch.FindMatches(text, TemplateSearch.Tokenize(GetQuery(block)));

        block.Inlines.Clear();
        if (ranges.Count == 0)
        {
            block.Inlines.Add(new Run(text));
            return;
        }

        var pos = 0;
        foreach (var r in ranges)
        {
            if (r.Start > pos) block.Inlines.Add(new Run(text[pos..r.Start]));
            var match = new Run(text.Substring(r.Start, r.Length)) { FontWeight = FontWeights.Bold };
            match.SetResourceReference(TextElement.BackgroundProperty, "HighlightBg");
            match.SetResourceReference(TextElement.ForegroundProperty, "HighlightText");
            block.Inlines.Add(match);
            pos = r.End;
        }
        if (pos < text.Length) block.Inlines.Add(new Run(text[pos..]));
    }
}
