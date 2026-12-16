namespace NoteX.Core;

/// <summary>Una plantilla de texto que se copia al portapapeles.</summary>
public sealed class Template
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";

    /// <summary>Color de la tarjeta: uno de <see cref="CardColors.All"/>.</summary>
    public string Color { get; set; } = CardColors.Azul;
}

/// <summary>Colores disponibles para las tarjetas. El aspecto exacto lo da el tema.</summary>
public static class CardColors
{
    public const string Azul = "Azul";
    public const string Rosa = "Rosa";
    public const string Amarillo = "Amarillo";
    public const string Verde = "Verde";
    public const string Morado = "Morado";
    public const string Naranja = "Naranja";

    public static readonly IReadOnlyList<string> All = new[] { Azul, Rosa, Amarillo, Verde, Morado, Naranja };

    /// <summary>Devuelve el color si es válido; si no, azul.</summary>
    public static string Normalize(string? color) =>
        All.FirstOrDefault(c => string.Equals(c, color, StringComparison.OrdinalIgnoreCase)) ?? Azul;
}

/// <summary>Carpeta que agrupa plantillas (por ejemplo, una por mensajería).</summary>
public sealed class Folder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public List<Template> Templates { get; set; } = new();
}

/// <summary>Todo el contenido de la app: lo que se guardará en el JSON.</summary>
public sealed class TemplateLibrary
{
    public int Version { get; set; } = 1;
    public List<Folder> Folders { get; set; } = new();
}
