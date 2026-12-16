namespace NoteX.Core;

public static class AppPaths
{
    /// <summary>%AppData%\NoteX</summary>
    public static string DataDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NoteX");
}
