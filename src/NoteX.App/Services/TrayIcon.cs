using System;
using System.Windows.Forms;

namespace NoteX.App.Services;

/// <summary>Icono de NoteX en la bandeja del sistema (junto al reloj de Windows).</summary>
public sealed class TrayIcon : IDisposable
{
    private readonly NotifyIcon _icon;
    private readonly ToolStripMenuItem _alwaysOnTop;

    public event Action? ToggleRequested;
    public event Action<bool>? AlwaysOnTopChanged;
    public event Action? ExitRequested;

    public TrayIcon(bool alwaysOnTop)
    {
        var showHide = new ToolStripMenuItem("Mostrar / ocultar") { ShortcutKeyDisplayString = "Ctrl+Alt+Espacio" };
        showHide.Font = new System.Drawing.Font(showHide.Font, System.Drawing.FontStyle.Bold);
        showHide.Click += (_, _) => ToggleRequested?.Invoke();

        _alwaysOnTop = new ToolStripMenuItem("Siempre visible") { Checked = alwaysOnTop, CheckOnClick = true };
        _alwaysOnTop.CheckedChanged += (_, _) => AlwaysOnTopChanged?.Invoke(_alwaysOnTop.Checked);

        var exit = new ToolStripMenuItem("Salir de NoteX");
        exit.Click += (_, _) => ExitRequested?.Invoke();

        var menu = new ContextMenuStrip();
        menu.Items.AddRange(new ToolStripItem[] { showHide, _alwaysOnTop, new ToolStripSeparator(), exit });

        _icon = new NotifyIcon
        {
            Icon = AppIcon.Icon,
            Text = "NoteX · Ctrl+Alt+Espacio",
            ContextMenuStrip = menu,
            Visible = true,
        };
        _icon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) ToggleRequested?.Invoke();
        };
    }

    /// <summary>Mantiene la casilla del menú igual que el botón de la ventana.</summary>
    public void SetAlwaysOnTop(bool value)
    {
        if (_alwaysOnTop.Checked != value) _alwaysOnTop.Checked = value;
    }

    public void ShowHint(string title, string text) =>
        _icon.ShowBalloonTip(4000, title, text, ToolTipIcon.Info);

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
    }
}
