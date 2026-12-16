using NoteX.Core;

namespace NoteX.Core.Tests;

public class SampleDataTests
{
    [Fact]
    public void TieneLasCuatroCarpetasDeEjemplo()
    {
        var library = SampleData.Create();
        Assert.Equal(new[] { "MRW", "Correos Express", "Correos estándar", "Clientes tiendas" },
            library.Folders.Select(f => f.Name));
        Assert.All(library.Folders, f => Assert.NotEmpty(f.Templates));
    }

    [Fact]
    public void TodasLasPlantillasTienenTituloTextoYColorValido()
    {
        var templates = SampleData.Create().Folders.SelectMany(f => f.Templates).ToList();
        Assert.All(templates, t =>
        {
            Assert.False(string.IsNullOrWhiteSpace(t.Title));
            Assert.False(string.IsNullOrWhiteSpace(t.Content));
            Assert.Contains(t.Color, CardColors.All);
        });
        Assert.Equal(templates.Count, templates.Select(t => t.Id).Distinct().Count());
    }
}

public class CardColorsTests
{
    [Theory]
    [InlineData("Rosa", "Rosa")]
    [InlineData("verde", "Verde")]
    [InlineData("Fucsia", "Azul")]
    [InlineData(null, "Azul")]
    public void Normalize(string? input, string expected) => Assert.Equal(expected, CardColors.Normalize(input));
}

public class TextUtilTests
{
    [Theory]
    [InlineData("a\nb", "a\r\nb")]
    [InlineData("a\r\nb", "a\r\nb")]
    [InlineData("a\rb", "a\r\nb")]
    [InlineData("a\n\nb\r\n", "a\r\n\r\nb\r\n")]
    [InlineData("sin saltos", "sin saltos")]
    public void ToWindowsNewlines(string input, string expected) =>
        Assert.Equal(expected, TextUtil.ToWindowsNewlines(input));
}
