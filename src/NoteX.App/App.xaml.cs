using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using NoteX.App.Services;
using NoteX.Core;

namespace NoteX.App;

public partial class App : Application
{
    private const string MutexName = @"Local\NoteX.SingleInstance";
    private const string ShowSignalName = @"Local\NoteX.Show";

    private Mutex? _mutex;
    private EventWaitHandle? _showSignal;
    private RegisteredWaitHandle? _showWait;
    private GlobalHotkey? _hotkey;
    private TrayIcon? _tray;
    private MainWindow? _window;
    private SettingsStore _store = null!;
    private AppSettings _settings = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Solo una copia de NoteX: si ya está abierta, le pedimos que se muestre y salimos.
        _mutex = new Mutex(true, MutexName, out var isFirstInstance);
        if (!isFirstInstance)
        {
            try { EventWaitHandle.OpenExisting(ShowSignalName).Set(); } catch (WaitHandleCannotBeOpenedException) { }
            _mutex.Dispose();
            _mutex = null;
            Shutdown();
            return;
        }

        DispatcherUnhandledException += OnUnhandledException;

        _store = new SettingsStore(SettingsStore.DefaultPath);
        _settings = _store.Load();
        ThemeManager.Apply(_settings.Theme);

        // Paso 1: plantillas de ejemplo. El guardado de plantillas llega en el paso 3.
        var viewModel = new MainViewModel(SampleData.Create());
        _window = new MainWindow(viewModel, _settings, SaveSettings);

        _tray = new TrayIcon(_settings.AlwaysOnTop);
        _tray.ToggleRequested += _window.TogglePanel;
        _tray.AlwaysOnTopChanged += _window.SetAlwaysOnTop;
        _tray.ExitRequested += ExitApp;
        _window.AlwaysOnTopChanged += _tray.SetAlwaysOnTop;
        _window.HiddenToTray += ShowTrayHintOnce;

        _hotkey = new GlobalHotkey();
        _hotkey.Pressed += _window.TogglePanel;
        var hotkeyOk = _hotkey.Register(_window, GlobalHotkey.ModControl | GlobalHotkey.ModAlt, GlobalHotkey.VkSpace);

        _showSignal = new EventWaitHandle(false, EventResetMode.AutoReset, ShowSignalName);
        _showWait = ThreadPool.RegisterWaitForSingleObject(_showSignal,
            (_, _) => Dispatcher.BeginInvoke(() => _window?.ShowPanel()), null, Timeout.Infinite, executeOnlyOnce: false);

        _window.ShowPanel();
        if (!hotkeyOk)
            _window.ShowToast("Otro programa usa Ctrl+Alt+Espacio. Usa el icono de la bandeja.", isError: true);
    }

    private void SaveSettings()
    {
        try { _store.Save(_settings); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _window?.ShowToast("No se pudieron guardar los ajustes.", isError: true);
        }
    }

    private void ShowTrayHintOnce()
    {
        if (_settings.TrayHintShown) return;
        _tray?.ShowHint("NoteX sigue abierto", "Pulsa Ctrl+Alt+Espacio o el icono de la bandeja para volver a mostrarlo.");
        _settings.TrayHintShown = true;
        SaveSettings();
    }

    private void ExitApp()
    {
        if (_window is not null)
        {
            _window.AllowClose = true;
            _window.Close();
        }
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _showWait?.Unregister(null);
        _showSignal?.Dispose();
        _hotkey?.Dispose();
        _tray?.Dispose();
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        base.OnExit(e);
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(AppPaths.DataDirectory);
            File.AppendAllText(Path.Combine(AppPaths.DataDirectory, "errores.log"),
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {e.Exception}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (IOException) { }

        MessageBox.Show($"Ha ocurrido un error inesperado:\n\n{e.Exception.Message}\n\nSe ha guardado el detalle en %AppData%\\NoteX\\errores.log.",
            "NoteX", MessageBoxButton.OK, MessageBoxImage.Warning);
        e.Handled = true;
    }
}
