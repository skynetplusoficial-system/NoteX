using System.Text.Json;
using System.Text.Json.Serialization;

namespace NoteX.Core;

public enum AppTheme { Claro, Oscuro }

/// <summary>Preferencias de la ventana.</summary>
public sealed class AppSettings
{
    public bool AlwaysOnTop { get; set; } = true;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public AppTheme Theme { get; set; } = AppTheme.Claro;

    /// <summary>Si ya se mostró el aviso de "sigue en la bandeja del sistema".</summary>
    public bool TrayHintShown { get; set; }
}

/// <summary>Lee y guarda <see cref="AppSettings"/> en un archivo JSON.</summary>
public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public string FilePath { get; }

    public SettingsStore(string filePath) => FilePath = filePath;

    /// <summary>Ruta por defecto: %AppData%\NoteX\ajustes.json</summary>
    public static string DefaultPath => Path.Combine(AppPaths.DataDirectory, "ajustes.json");

    /// <summary>Carga los ajustes. Si el archivo falta o está dañado, devuelve los valores por defecto.</summary>
    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new AppSettings();
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<AppSettings>(json, Options) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    /// <summary>Guarda los ajustes escribiendo primero un archivo temporal, para no dejarlo a medias.</summary>
    public void Save(AppSettings settings)
    {
        var dir = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        var tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(settings, Options));
        File.Move(tmp, FilePath, overwrite: true);
    }
}
