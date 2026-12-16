using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NoteX.App.Services;

/// <summary>
/// Dibuja el icono de NoteX (cuadrado naranja redondeado con una "N") en tiempo de ejecución,
/// así no hace falta guardar un archivo .ico en el repositorio.
/// </summary>
public static class AppIcon
{
    private static Icon? _icon;

    public static Icon Icon => _icon ??= Create(32);

    public static ImageSource ImageSource =>
        Imaging.CreateBitmapSourceFromHIcon(Icon.Handle, System.Windows.Int32Rect.Empty,
            BitmapSizeOptions.FromEmptyOptions());

    private static Icon Create(int size)
    {
        using var bmp = new Bitmap(size, size);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.Clear(System.Drawing.Color.Transparent);

            var r = size / 4f;
            using var path = new GraphicsPath();
            path.AddArc(0, 0, r * 2, r * 2, 180, 90);
            path.AddArc(size - r * 2 - 1, 0, r * 2, r * 2, 270, 90);
            path.AddArc(size - r * 2 - 1, size - r * 2 - 1, r * 2, r * 2, 0, 90);
            path.AddArc(0, size - r * 2 - 1, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            using var fill = new SolidBrush(System.Drawing.Color.FromArgb(0xF9, 0x73, 0x16));
            g.FillPath(fill, path);

            using var font = new Font("Segoe UI", size * 0.55f, System.Drawing.FontStyle.Bold, GraphicsUnit.Pixel);
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("N", font, System.Drawing.Brushes.White, new RectangleF(0, 1, size, size), format);
        }

        var hIcon = bmp.GetHicon();
        // Clonamos para que el Icon sea dueño de sus datos y liberamos el HICON original.
        var icon = (Icon)Icon.FromHandle(hIcon).Clone();
        DestroyIcon(hIcon);
        return icon;
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
