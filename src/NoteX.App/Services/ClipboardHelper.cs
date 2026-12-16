using System.Runtime.InteropServices;
using System.Threading;
using NoteX.Core;

namespace NoteX.App.Services;

public static class ClipboardHelper
{
    /// <summary>
    /// Copia el texto al portapapeles. Reintenta unas veces porque otro programa puede tenerlo
    /// abierto un instante (pasa a menudo con gestores de portapapeles o escritorio remoto).
    /// </summary>
    public static bool TrySetText(string text)
    {
        var normalized = TextUtil.ToWindowsNewlines(text);
        for (var attempt = 0; attempt < 10; attempt++)
        {
            try
            {
                System.Windows.Clipboard.SetDataObject(normalized, copy: true);
                return true;
            }
            catch (COMException)
            {
                Thread.Sleep(30);
            }
        }
        return false;
    }
}
