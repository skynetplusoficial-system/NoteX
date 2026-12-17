using System.Globalization;
using System.Text;

namespace NoteX.Core;

/// <summary>Un trozo de texto: posición inicial y longitud.</summary>
public readonly record struct TextRange(int Start, int Length)
{
    public int End => Start + Length;
}

/// <summary>
/// Búsqueda de plantillas sin distinguir mayúsculas ni tildes.
/// Cada palabra de la búsqueda debe aparecer en el título o en el texto.
/// </summary>
public static class TemplateSearch
{
    /// <summary>Minúscula y sin tilde: "Á" → "a", "ñ" → "n". Siempre devuelve un solo carácter.</summary>
    public static char Fold(char c)
    {
        if (c < 128) return char.ToLowerInvariant(c);
        var decomposed = c.ToString().Normalize(NormalizationForm.FormD);
        var baseChar = decomposed[0];
        // Si la descomposición no empieza por una letra base (caso raro), dejamos el carácter tal cual.
        if (CharUnicodeInfo.GetUnicodeCategory(baseChar) == UnicodeCategory.NonSpacingMark) baseChar = c;
        return char.ToLowerInvariant(baseChar);
    }

    /// <summary>Pliega un texto carácter a carácter: conserva la longitud y las posiciones.</summary>
    public static string Fold(string text)
    {
        var chars = new char[text.Length];
        for (var i = 0; i < text.Length; i++) chars[i] = Fold(text[i]);
        return new string(chars);
    }

    /// <summary>Divide la búsqueda en palabras ya plegadas y sin repetir.</summary>
    public static string[] Tokenize(string? query) =>
        string.IsNullOrWhiteSpace(query)
            ? Array.Empty<string>()
            : Fold(query).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();

    /// <summary>
    /// Puntuación de una plantilla para la búsqueda: null si no coincide.
    /// Las coincidencias en el título pesan mucho más que en el texto.
    /// </summary>
    public static int? Score(string title, string content, IReadOnlyList<string> tokens)
    {
        if (tokens.Count == 0) return 0;
        var t = Fold(title);
        var c = Fold(content);
        var score = 0;
        foreach (var token in tokens)
        {
            var inTitle = t.Contains(token, StringComparison.Ordinal);
            var inContent = c.Contains(token, StringComparison.Ordinal);
            if (!inTitle && !inContent) return null;
            if (inTitle)
            {
                score += 10;
                if (IsWordStart(t, token)) score += 5;
            }
            if (inContent) score += 1;
        }
        if (t.StartsWith(tokens[0], StringComparison.Ordinal)) score += 5;
        return score;
    }

    private static bool IsWordStart(string folded, string token)
    {
        for (var i = folded.IndexOf(token, StringComparison.Ordinal); i >= 0;
             i = folded.IndexOf(token, i + 1, StringComparison.Ordinal))
        {
            if (i == 0 || !char.IsLetterOrDigit(folded[i - 1])) return true;
        }
        return false;
    }

    /// <summary>Todas las apariciones de las palabras en el texto, ordenadas y sin solaparse (para resaltarlas).</summary>
    public static IReadOnlyList<TextRange> FindMatches(string text, IReadOnlyList<string> tokens)
    {
        if (tokens.Count == 0 || text.Length == 0) return Array.Empty<TextRange>();
        var folded = Fold(text);
        var ranges = new List<TextRange>();
        foreach (var token in tokens)
        {
            for (var i = folded.IndexOf(token, StringComparison.Ordinal); i >= 0;
                 i = folded.IndexOf(token, i + token.Length, StringComparison.Ordinal))
                ranges.Add(new TextRange(i, token.Length));
        }
        if (ranges.Count == 0) return ranges;

        ranges.Sort((a, b) => a.Start.CompareTo(b.Start));
        var merged = new List<TextRange> { ranges[0] };
        foreach (var r in ranges.Skip(1))
        {
            var last = merged[^1];
            if (r.Start <= last.End)
                merged[^1] = new TextRange(last.Start, Math.Max(last.End, r.End) - last.Start);
            else
                merged.Add(r);
        }
        return merged;
    }

    /// <summary>
    /// Texto para la vista previa de una tarjeta. Si la primera coincidencia queda lejos del principio
    /// (no se vería en las primeras líneas), empieza un poco antes de ella con "…".
    /// </summary>
    public static string Snippet(string content, IReadOnlyList<string> tokens, int visibleChars = 110, int context = 30)
    {
        var matches = FindMatches(content, tokens);
        if (matches.Count == 0 || matches[0].Start < visibleChars) return content;

        var start = Math.Max(0, matches[0].Start - context);
        // Empezamos al principio de una palabra.
        while (start > 0 && !char.IsWhiteSpace(content[start - 1])) start--;
        var rest = content[start..].TrimStart();
        return "…" + rest;
    }
}
