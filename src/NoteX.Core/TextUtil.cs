namespace NoteX.Core;

public static class TextUtil
{
    /// <summary>
    /// Convierte cualquier salto de línea a \r\n, el formato de Windows, para que el texto
    /// pegado se vea bien en cualquier programa (Bloc de notas incluido).
    /// </summary>
    public static string ToWindowsNewlines(string text) =>
        text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
}
