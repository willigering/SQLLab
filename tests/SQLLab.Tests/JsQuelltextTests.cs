using System.Text.RegularExpressions;
using System.Xml.Linq;
using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Der kleine JavaScript-Scanner (Strings, Kommentare, Klammern, Zeilen) und die Prüf-Helfer darauf.</summary>
public class JsQuelltextTests
{
    [Theory]
    [InlineData("SELECT 'a -- b'  -- Kommentar|", true)]
    [InlineData("SELECT 'a -- b|'", true)]
    [InlineData("SELECT 'a'|", false)]
    [InlineData("-- nur Kommentar|", true)]
    [InlineData("SELECT 1|", false)]
    [InlineData("SELECT 'offen|", true)]
    public void String_oder_Kommentar(string code, bool erwartet)
    {
        int pos = code.IndexOf('|');
        Assert.Equal(erwartet, JsQuelltext.InStringOderKommentar(code.Remove(pos, 1), pos));
    }

    [Fact]
    public void Kommentare_entfernen_laesst_Strings_stehen()
    {
        string code = "SELECT '-- kein Kommentar'  -- weg\n-- ganze Zeile weg\nSELECT 1\n";
        string ohne = JsQuelltext.OhneKommentare(code);
        Assert.Contains("'-- kein Kommentar'", ohne);
        Assert.DoesNotContain("weg", ohne);
        Assert.Contains("SELECT 1", ohne);
    }

    [Fact]
    public void Logische_Zeilen_verbinden_Klammern_und_Backslash()
    {
        string code = "SELECT 1,\n      2;\nSELECT 3 +\n    4;\n\n-- Kommentar\nSELECT 5\n";
        var a = JsQuelltext.Anweisungen(code).Select(z => Regex.Replace(z, @"\s+", " ").Trim()).Where(z => z.Length > 0).ToList();
        Assert.Equal(new[] { "SELECT 1, 2", "SELECT 3 + 4", "SELECT 5" }, a);
    }

    [Fact]
    public void Klammerebenen_ignorieren_Strings_und_Kommentare()
    {
        string code = "SELECT ('(')  -- )\nSELECT f(a[1])";
        var ebenen = JsQuelltext.Klammerebenen(code);
        Assert.Equal(0, ebenen[code.IndexOf('(')]);
        Assert.False(ebenen.ContainsKey(code.IndexOf("\"(\"") + 1));     // Klammer im String zählt nicht
        Assert.Equal(1, ebenen[code.IndexOf('[')]);
    }

    [Theory]
    [InlineData("SELECT 1", true)]
    [InlineData("SELECT 'a'", true)]
    [InlineData("SELECT 1 + 2", true)]
    [InlineData("SELECT name FROM schueler", false)]
    [InlineData("INSERT INTO schueler VALUES (1)", false)]
    public void Nur_feste_Ausgabe(string anweisung, bool erwartet) =>
        Assert.Equal(erwartet, AufgabenPruefer.NurFesteAusgabe(anweisung));
}

/// <summary>Syntaxhervorhebung (Ressourcen/JavaScriptDunkel.xshd): gültiges XML, alle Regex kompilieren, Farben wie im Design.</summary>
public class SyntaxfarbenTests
{
    static string Xshd()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "SQLLab.sln"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d!.FullName, "src", "SQLLab", "Ressourcen", "SqlDunkel.xshd"));
    }

    [Fact]
    public void Alle_Regex_kompilieren()
    {
        var doc = XDocument.Parse(Xshd());
        XNamespace ns = "http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008";
        Assert.Equal("SQL", (string?)doc.Root!.Attribute("name"));
        int n = 0;
        foreach (var e in doc.Descendants())
            foreach (var attr in new[] { "begin", "end" })
                if (e.Attribute(attr) is { } a) { _ = new Regex(a.Value); n++; }
        foreach (var r in doc.Descendants(ns + "Rule")) { _ = new Regex(r.Value.Trim()); n++; }
        Assert.True(n > 5);
    }

    [Fact]
    public void Schluesselwoerter_und_Farben()
    {
        string x = Xshd();
        foreach (var w in new[] { "select", "from", "where", "join", "null" })
            Assert.Contains($"<Word>{w}</Word>", x);
        var document = XDocument.Parse(x);
        XNamespace ns = "http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008";
        var colors = document.Descendants(ns + "Color").ToDictionary(e => (string)e.Attribute("name")!, e => (string)e.Attribute("foreground")!);
        Assert.Equal("#739ECA", colors["Schluesselwort"]);
        Assert.Equal("#C1AA6C", colors["Datentyp"]);
        Assert.Equal("#669768", colors["Kommentar"]);
        foreach (var w in new[] { "database", "auto_increment", "varchar", "references" })
            Assert.Contains($"<Word>{w}</Word>", x);
        Assert.DoesNotContain("<Word>function</Word>", x);
        Assert.DoesNotContain("<Word>let</Word>", x);
        Assert.DoesNotContain("<Word>foreach</Word>", x);
    }
}

/// <summary>KI-Hilfe und Feedback tragen Sprache und App mit – der gemeinsame Server kann so JavaScript, Python und C# unterscheiden.</summary>
public class SpracheImServerTests
{
    static KiAnfrage Anfrage() => new("Gib 8760 aus.", "console.log(8760)", "8760", "8760", "Hinweis", false, "0.1.0");

    [Fact]
    public void Ki_Json_sagt_JavaScript()
    {
        var o = System.Text.Json.Nodes.JsonNode.Parse(KiHilfe.Json(Anfrage()))!.AsObject();
        Assert.Equal("sql", (string?)o["language"]);
        Assert.Equal(Produkt.Name, (string?)o["app"]);
        Assert.StartsWith("Programmiersprache: SQL", (string?)o["task"]);
    }

    [Fact]
    public void Feedback_Json_nennt_die_App()
    {
        var d = new FeedbackDaten("Idee", "Text", "", "0.1.0", "Windows 11");
        using var doc = System.Text.Json.JsonDocument.Parse(Feedback.Json(d));
        Assert.Equal(Produkt.Name, doc.RootElement.GetProperty("app").GetString());
    }

    [Fact]
    public void Produkt_Konstanten()
    {
        Assert.Equal("SQLLab", Produkt.Name);
        Assert.Equal("SQL", Produkt.Kuerzel);
        Assert.Equal("sql", Produkt.SprachKennung);
        Assert.Equal("SQLLab", Produkt.DatenOrdner);
        Assert.Contains("Willi Gering", Produkt.Entwickler);
    }
}
