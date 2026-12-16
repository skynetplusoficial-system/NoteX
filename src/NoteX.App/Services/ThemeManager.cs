using System;
using System.Windows;
using NoteX.Core;

namespace NoteX.App.Services;

/// <summary>Cambia entre tema claro y oscuro sustituyendo el diccionario de colores.</summary>
public static class ThemeManager
{
    private static ResourceDictionary? _current;

    public static void Apply(AppTheme theme)
    {
        var file = theme == AppTheme.Oscuro ? "Dark.xaml" : "Light.xaml";
        var dict = new ResourceDictionary { Source = new Uri($"pack://application:,,,/Themes/{file}") };
        var merged = Application.Current.Resources.MergedDictionaries;
        if (_current is not null) merged.Remove(_current);
        merged.Insert(0, dict);
        _current = dict;
    }
}
