using System.Collections.ObjectModel;
using NoteX.Core;

namespace NoteX.Core.Tests;

public class TemplateSearchTests
{
    [Theory]
    [InlineData("Devolución", "devolucion")]
    [InlineData("NIÑO", "nino")]
    [InlineData("Ü€", "u€")]
    public void Fold_QuitaTildesYMayusculas(string input, string expected) =>
        Assert.Equal(expected, TemplateSearch.Fold(input));

    [Fact]
    public void Fold_ConservaLaLongitud()
    {
        const string text = "Reclamación a Correos Express: envío dañado";
        Assert.Equal(text.Length, TemplateSearch.Fold(text).Length);
    }

    [Fact]
    public void Tokenize_SeparaPalabrasPlegadasSinRepetir() =>
        Assert.Equal(new[] { "envio", "danado" }, TemplateSearch.Tokenize("  Envío  DAÑADO envio "));

    [Fact]
    public void Tokenize_Vacio() => Assert.Empty(TemplateSearch.Tokenize("   "));

    [Fact]
    public void Score_SinPalabras_CoincideTodo() =>
        Assert.Equal(0, TemplateSearch.Score("x", "y", Array.Empty<string>()));

    [Fact]
    public void Score_EncuentraEnTituloYTexto_SinTildes()
    {
        Assert.NotNull(TemplateSearch.Score("Solicitud de devolución", "", TemplateSearch.Tokenize("devolucion")));
        Assert.NotNull(TemplateSearch.Score("Otro", "El paquete llegó dañado", TemplateSearch.Tokenize("DANADO")));
    }

    [Fact]
    public void Score_TodasLasPalabrasDebenAparecer()
    {
        var tokens = TemplateSearch.Tokenize("mrw retraso");
        Assert.NotNull(TemplateSearch.Score("Retraso", "envío de MRW", tokens));
        Assert.Null(TemplateSearch.Score("Retraso", "envío de Correos", tokens));
    }

    [Fact]
    public void Score_TituloPesaMasQueTexto()
    {
        var tokens = TemplateSearch.Tokenize("retraso");
        var enTitulo = TemplateSearch.Score("Disculpa por retraso", "Sentimos la espera", tokens);
        var enTexto = TemplateSearch.Score("Disculpa", "Sentimos el retraso", tokens);
        Assert.True(enTitulo > enTexto);
    }

    [Fact]
    public void FindMatches_DevuelveRangosOrdenadosYFusionados()
    {
        var ranges = TemplateSearch.FindMatches("Envío dañado: envío", TemplateSearch.Tokenize("envio env dan"));
        Assert.Equal(new[] { new TextRange(0, 5), new TextRange(6, 3), new TextRange(14, 5) }, ranges);
    }

    [Fact]
    public void Snippet_CoincidenciaAlPrincipio_DevuelveTextoCompleto()
    {
        const string text = "Hola, el envío está en camino.";
        Assert.Equal(text, TemplateSearch.Snippet(text, TemplateSearch.Tokenize("envio")));
    }

    [Fact]
    public void Snippet_CoincidenciaLejana_EmpiezaCercaConPuntosSuspensivos()
    {
        var text = string.Join(" ", Enumerable.Repeat("relleno", 30)) + " aquí está la palabra clave final";
        var snippet = TemplateSearch.Snippet(text, TemplateSearch.Tokenize("clave"));
        Assert.StartsWith("…", snippet);
        Assert.Contains("clave", snippet);
        Assert.True(snippet.IndexOf("clave", StringComparison.Ordinal) < 60);
        Assert.False(snippet.StartsWith("…elleno", StringComparison.Ordinal)); // empieza en una palabra entera
    }

    [Fact]
    public void LasPlantillasDeEjemploSeEncuentran()
    {
        var all = SampleData.Create().Folders.SelectMany(f => f.Templates).ToList();
        var tokens = TemplateSearch.Tokenize("devolucion");
        var found = all.Where(t => TemplateSearch.Score(t.Title, t.Content, tokens) is not null).Select(t => t.Title).ToList();
        Assert.Contains("Solicitud de devolución", found);
        Assert.Contains("Confirmación de devolución", found);
    }
}

public class CollectionSyncTests
{
    [Fact]
    public void SyncTo_QuitaMueveEInserta_ConservandoLosObjetos()
    {
        string a = "a", b = "b", c = "c", d = "d";
        var target = new ObservableCollection<string> { a, b, c };
        var changes = 0;
        target.CollectionChanged += (_, _) => changes++;

        target.SyncTo(new[] { c, a, d });

        Assert.Equal(new[] { c, a, d }, target);
        Assert.Same(a, target[1]);
        Assert.True(changes <= 3);
    }

    [Fact]
    public void SyncTo_MismaLista_NoCambiaNada()
    {
        var target = new ObservableCollection<string> { "a", "b" };
        var changes = 0;
        target.CollectionChanged += (_, _) => changes++;
        target.SyncTo(target.ToList());
        Assert.Equal(0, changes);
    }
}
