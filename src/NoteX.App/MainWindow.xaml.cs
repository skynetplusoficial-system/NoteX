using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using NoteX.App.Services;
using NoteX.Core;

namespace NoteX.App;

public partial class MainWindow : Window
{
    private const string GlyphPin = "\uE718";
    private const string GlyphPinned = "\uE840";
    private const string GlyphSun = "\uE706";
    private const string GlyphMoon = "\uE708";
    private const string GlyphCheck = "\uE73E";
    private const string GlyphError = "\uE783";

    private readonly AppSettings _settings;
    private readonly Action _saveSettings;
    private readonly DispatcherTimer _toastTimer = new() { Interval = TimeSpan.FromSeconds(1.6) };

    /// <summary>Se dispara al ocultar el panel (para avisar de que sigue en la bandeja).</summary>
    public event Action? HiddenToTray;

    /// <summary>Se dispara cuando cambia "siempre visible" desde la ventana.</summary>
    public event Action<bool>? AlwaysOnTopChanged;

    /// <summary>Solo cuando es verdadero se cierra de verdad; si no, cerrar = ocultar.</summary>
    public bool AllowClose { get; set; }

    public MainWindow(MainViewModel viewModel, AppSettings settings, Action saveSettings)
    {
        _settings = settings;
        _saveSettings = saveSettings;
        InitializeComponent();
        DataContext = viewModel;
        Icon = AppIcon.ImageSource;

        PinButton.IsChecked = settings.AlwaysOnTop;
        Topmost = settings.AlwaysOnTop;
        UpdatePinButton();
        UpdateThemeButton();

        _toastTimer.Tick += (_, _) => HideToast();

        // Si cambia la barra de tareas o la resolución, volvemos a pegarnos al borde derecho.
        SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
    }

    // ---------- Mostrar / ocultar ----------

    public void TogglePanel()
    {
        if (IsVisible && IsActive) HidePanel();
        else ShowPanel();
    }

    public void ShowPanel()
    {
        DockRight();
        Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        SetForegroundWindow(new WindowInteropHelper(this).Handle);
    }

    public void HidePanel()
    {
        Hide();
        HiddenToTray?.Invoke();
    }

    private void DockRight()
    {
        var area = SystemParameters.WorkArea; // pantalla principal, sin la barra de tareas
        Height = area.Height;
        Top = area.Top;
        Left = area.Right - Width;
    }

    private void OnSystemParametersChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.WorkArea))
            Dispatcher.BeginInvoke(DockRight);
    }

    private void OnDisplaySettingsChanged(object? sender, EventArgs e) => Dispatcher.BeginInvoke(DockRight);

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            HidePanel();
            e.Handled = true;
            return;
        }
        base.OnPreviewKeyDown(e);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!AllowClose)
        {
            // Alt+F4 oculta el panel en lugar de cerrar NoteX.
            e.Cancel = true;
            HidePanel();
            return;
        }
        SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
        base.OnClosing(e);
    }

    // ---------- Cabecera ----------

    private void HideButton_Click(object sender, RoutedEventArgs e) => HidePanel();

    /// <summary>Cambia "siempre visible" desde fuera (menú de la bandeja).</summary>
    public void SetAlwaysOnTop(bool value) => PinButton.IsChecked = value;

    private void PinButton_Changed(object sender, RoutedEventArgs e)
    {
        var value = PinButton.IsChecked == true;
        Topmost = value;
        UpdatePinButton();
        if (_settings.AlwaysOnTop == value) return;
        _settings.AlwaysOnTop = value;
        _saveSettings();
        AlwaysOnTopChanged?.Invoke(value);
    }

    private void UpdatePinButton()
    {
        var on = PinButton.IsChecked == true;
        PinButton.Content = on ? GlyphPinned : GlyphPin;
        PinButton.ToolTip = on ? "Siempre visible: activado" : "Siempre visible: desactivado";
    }

    private void ThemeButton_Click(object sender, RoutedEventArgs e)
    {
        _settings.Theme = _settings.Theme == AppTheme.Oscuro ? AppTheme.Claro : AppTheme.Oscuro;
        ThemeManager.Apply(_settings.Theme);
        _saveSettings();
        UpdateThemeButton();
    }

    private void UpdateThemeButton()
    {
        var dark = _settings.Theme == AppTheme.Oscuro;
        ThemeButton.Content = dark ? GlyphSun : GlyphMoon;
        ThemeButton.ToolTip = dark ? "Cambiar a tema claro" : "Cambiar a tema oscuro";
    }

    // ---------- Tarjetas ----------

    private void Card_Click(object sender, MouseButtonEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is TemplateItem item) Copy(item);
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is TemplateItem item) Copy(item);
        e.Handled = true;
    }

    private void ExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is TemplateItem item) item.IsExpanded = !item.IsExpanded;
        e.Handled = true;
    }

    private void Copy(TemplateItem item)
    {
        if (!ClipboardHelper.TrySetText(item.Content))
        {
            ShowToast("No se pudo copiar. Inténtalo de nuevo.", isError: true);
            return;
        }

        item.JustCopied = true;
        var reset = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.4) };
        reset.Tick += (_, _) =>
        {
            item.JustCopied = false;
            reset.Stop();
        };
        reset.Start();

        ShowToast($"Copiado: {item.Title}");
    }

    // ---------- Aviso emergente ----------

    public void ShowToast(string message, bool isError = false)
    {
        ToastText.Text = message;
        ToastIcon.Text = isError ? GlyphError : GlyphCheck;
        if (isError) Toast.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xDC, 0x26, 0x26));
        else Toast.SetResourceReference(Border.BackgroundProperty, "ToastBg");

        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        Toast.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(160)));
        ToastShift.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty,
            new DoubleAnimation(0, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });

        _toastTimer.Stop();
        _toastTimer.Interval = TimeSpan.FromSeconds(isError ? 3 : 1.6);
        _toastTimer.Start();
    }

    private void HideToast()
    {
        _toastTimer.Stop();
        Toast.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(250)));
        ToastShift.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty,
            new DoubleAnimation(16, TimeSpan.FromMilliseconds(250)));
    }

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);
}
