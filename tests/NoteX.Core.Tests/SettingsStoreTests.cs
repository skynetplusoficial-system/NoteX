using NoteX.Core;

namespace NoteX.Core.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "notex-tests-" + Guid.NewGuid());
    private string FilePath => Path.Combine(_dir, "sub", "ajustes.json");

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void Load_SinArchivo_DevuelveValoresPorDefecto()
    {
        var settings = new SettingsStore(FilePath).Load();
        Assert.True(settings.AlwaysOnTop);
        Assert.Equal(AppTheme.Claro, settings.Theme);
        Assert.False(settings.TrayHintShown);
    }

    [Fact]
    public void SaveYLoad_ConservaLosValores()
    {
        var store = new SettingsStore(FilePath);
        store.Save(new AppSettings { AlwaysOnTop = false, Theme = AppTheme.Oscuro, TrayHintShown = true });

        var loaded = store.Load();
        Assert.False(loaded.AlwaysOnTop);
        Assert.Equal(AppTheme.Oscuro, loaded.Theme);
        Assert.True(loaded.TrayHintShown);
        Assert.Contains("\"Oscuro\"", File.ReadAllText(FilePath));
        Assert.False(File.Exists(FilePath + ".tmp"));
    }

    [Fact]
    public void Load_ArchivoDañado_DevuelveValoresPorDefecto()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, "{ esto no es json");
        Assert.Equal(AppTheme.Claro, new SettingsStore(FilePath).Load().Theme);
    }
}
