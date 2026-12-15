using System.Text.RegularExpressions;
using System.Xml.Linq;
using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>DBeaver-Farben, vollständige Wortlisten und die Namensfärbung (Tabelle, Alias, Spalte) im SQL-Editor.</summary>
public class SqlSyntaxTests
{
    static readonly XNamespace Ns = "http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008";

    static string Wurzel()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "SQLLab.sln"))) d = d.Parent;
        return d!.FullName;
    }

    static Dictionary<string, string> Farben(string xshd) =>
        XDocument.Parse(xshd).Descendants(Ns + "Color").ToDictionary(e => (string)e.Attribute("name")!, e => (string)e.Attribute("foreground")!);

    // ---------------------------------------------------------------- Farben (DBeaver)

    [Fact]
    public void Dunkle_Farben_sind_die_von_DBeaver()
    {
        // e4-dark-sql-editor.css: keyword #739eca, datatype/function #c1aa6c, string #cac580, number #c0c0c0,
        // comment #669768, delimiter #eecc64, parameter/sqlVariable #7ebad3, table/alias #b788d3, column #00b8b8, schema #cc9b75
        var p = SqlSyntax.Dunkel;
        Assert.Equal("#739ECA", p.Schluesselwort);
        Assert.Equal("#C1AA6C", p.Funktion);
        Assert.Equal("#C1AA6C", p.Datentyp);
        Assert.Equal("#CAC580", p.Text);
        Assert.Equal("#C0C0C0", p.Zahl);
        Assert.Equal("#669768", p.Kommentar);
        Assert.Equal("#EECC64", p.Trenner);
        Assert.Equal("#7EBAD3", p.Parameter);
        Assert.Equal("#B788D3", p.Tabelle);
        Assert.Equal("#00B8B8", p.Spalte);
        Assert.Equal("#CC9B75", p.Schema);
        Assert.Equal("#9E9E9E", p.Bezeichner);
    }

    [Fact]
    public void Helle_Farben_sind_die_Standardfarben_aus_plugin_xml()
    {
        var p = SqlSyntax.Hell;
        Assert.Equal("#800000", p.Schluesselwort);   // COLOR_DARK_RED
        Assert.Equal("#000080", p.Funktion);         // COLOR_DARK_BLUE
        Assert.Equal("#008000", p.Text);             // COLOR_DARK_GREEN
        Assert.Equal("#0000FF", p.Zahl);             // COLOR_BLUE
        Assert.Equal("#808080", p.Kommentar);        // COLOR_DARK_GRAY
        Assert.Equal("#FF0000", p.Trenner);          // COLOR_RED
        Assert.Equal("#8E00C6", p.Tabelle);          // 142,0,198
        Assert.Equal("#006464", p.Spalte);           // 0,100,100
        Assert.Equal("#956037", p.Schema);           // 149,96,55
    }

    [Fact]
    public void Gespeicherte_Datei_entspricht_SqlSyntax()
    {
        // Mit SQLLAB_XSHD_SCHREIBEN=1 wird die Datei aus SqlSyntax neu geschrieben (nach Änderungen an Farben oder Wortlisten).
        string pfad = Path.Combine(Wurzel(), "src", "SQLLab", "Ressourcen", "SqlDunkel.xshd");
        string soll = SqlSyntax.Xshd(hell: false).Replace("\r\n", "\n");
        if (Environment.GetEnvironmentVariable("SQLLAB_XSHD_SCHREIBEN") == "1") File.WriteAllText(pfad, soll, new System.Text.UTF8Encoding(false));
        Assert.Equal(soll, File.ReadAllText(pfad).Replace("\r\n", "\n"));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    public void Xshd_ist_gueltig_und_alle_Regex_kompilieren(bool hell, bool sqlite)
    {
        var doc = XDocument.Parse(SqlSyntax.Xshd(hell, sqlite));
        Assert.Equal("SQL", (string?)doc.Root!.Attribute("name"));
        foreach (var e in doc.Descendants())
            foreach (var attr in new[] { "begin", "end" })
                if (e.Attribute(attr) is { } a) _ = new Regex(a.Value);
        foreach (var e in doc.Descendants().Where(x => x.Name == Ns + "Begin" || x.Name == Ns + "End" || x.Name == Ns + "Rule"))
            _ = new Regex(e.Value.Trim());
        var f = Farben(SqlSyntax.Xshd(hell, sqlite));
        var p = hell ? SqlSyntax.Hell : SqlSyntax.Dunkel;
        Assert.Equal(p.Schluesselwort, f["Schluesselwort"]);
        Assert.Equal(p.Kommentar, f["Kommentar"]);
        Assert.Equal(p.Text, f["Text"]);
        Assert.Equal(p.Zahl, f["Zahl"]);
        Assert.Equal(p.Trenner, f["Trenner"]);
        Assert.Equal(p.Parameter, f["Variable"]);
    }

    [Fact]
    public void Schluesselwoerter_sind_fett_wie_in_DBeaver()
    {
        var farbe = XDocument.Parse(SqlSyntax.Xshd(false)).Descendants(Ns + "Color").Single(e => (string?)e.Attribute("name") == "Schluesselwort");
        Assert.Equal("bold", (string?)farbe.Attribute("fontWeight"));
    }

    [Fact]
    public void Doppelte_Anfuehrungszeichen_sind_in_SQLite_Namen_und_in_MariaDB_Text()
    {
        string Farbe(bool sqlite) => (string)XDocument.Parse(SqlSyntax.Xshd(false, sqlite)).Descendants(Ns + "Span")
            .First(s => (string?)s.Element(Ns + "Begin") == "\"" || s.Element(Ns + "Begin")?.Value == "\"").Attribute("color")!;
        Assert.Equal("Bezeichner", Farbe(true));
        Assert.Equal("Text", Farbe(false));
    }

    // ---------------------------------------------------------------- Wortlisten

    [Fact]
    public void Alle_147_SQLite_Schluesselwoerter_sind_dabei()
    {
        // https://www.sqlite.org/lang_keywords.html
        string[] offiziell = ("ABORT ACTION ADD AFTER ALL ALTER ALWAYS ANALYZE AND AS ASC ATTACH AUTOINCREMENT BEFORE BEGIN BETWEEN BY CASCADE CASE CAST CHECK " +
            "COLLATE COLUMN COMMIT CONFLICT CONSTRAINT CREATE CROSS CURRENT CURRENT_DATE CURRENT_TIME CURRENT_TIMESTAMP DATABASE DEFAULT DEFERRABLE DEFERRED " +
            "DELETE DESC DETACH DISTINCT DO DROP EACH ELSE END ESCAPE EXCEPT EXCLUDE EXCLUSIVE EXISTS EXPLAIN FAIL FILTER FIRST FOLLOWING FOR FOREIGN FROM FULL " +
            "GENERATED GLOB GROUP GROUPS HAVING IF IGNORE IMMEDIATE IN INDEX INDEXED INITIALLY INNER INSERT INSTEAD INTERSECT INTO IS ISNULL JOIN KEY LAST LEFT " +
            "LIKE LIMIT MATCH MATERIALIZED NATURAL NO NOT NOTHING NOTNULL NULL NULLS OF OFFSET ON OR ORDER OTHERS OUTER OVER PARTITION PLAN PRAGMA PRECEDING " +
            "PRIMARY QUERY RAISE RANGE RECURSIVE REFERENCES REGEXP REINDEX RELEASE RENAME REPLACE RESTRICT RETURNING RIGHT ROLLBACK ROW ROWS SAVEPOINT SELECT " +
            "SET TABLE TEMP TEMPORARY THEN TIES TO TRANSACTION TRIGGER UNBOUNDED UNION UNIQUE UPDATE USING VACUUM VALUES VIEW VIRTUAL WHEN WHERE WINDOW WITH WITHOUT")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(147, offiziell.Length);
        string x = SqlSyntax.Xshd(false);
        foreach (var w in offiziell)
            Assert.True(SqlSyntax.IstSchluesselwort(w), w);
        foreach (var w in offiziell.Where(w => !w.StartsWith("CURRENT_")))
            Assert.Contains($"<Word>{w.ToLowerInvariant()}</Word>", x);
    }

    [Fact]
    public void Funktionen_und_Datentypen_sind_vollstaendig()
    {
        foreach (var f in new[] { "count", "sum", "avg", "min", "max", "round", "length", "substr", "upper", "lower", "trim", "coalesce", "ifnull", "nullif", "iif",
                     "printf", "group_concat", "strftime", "date", "datetime", "julianday", "row_number", "rank", "dense_rank", "lag", "lead", "abs", "random", "typeof", "json_extract" })
            Assert.True(SqlSyntax.IstFunktion(f), f);
        foreach (var t in new[] { "integer", "text", "real", "blob", "numeric", "varchar", "int", "bigint", "boolean", "datetime", "decimal", "double", "float", "char" })
            Assert.True(SqlSyntax.IstDatentyp(t), t);
        // Server-Wörter der MariaDB-Werkstatt bleiben erhalten
        foreach (var w in new[] { "database", "auto_increment", "unsigned", "show", "describe", "truncate" })
            Assert.True(SqlSyntax.IstSchluesselwort(w), w);
        Assert.DoesNotContain("<Word>function</Word>", SqlSyntax.Xshd(false));
        Assert.DoesNotContain("<Word>let</Word>", SqlSyntax.Xshd(false));
    }

    static Regex FunktionsRegel(bool hell = false) => new(
        XDocument.Parse(SqlSyntax.Xshd(hell)).Descendants(Ns + "Rule").Single(r => (string?)r.Attribute("color") == "Funktion").Value.Trim(),
        RegexOptions.IgnoreCase);

    [Theory]
    [InlineData("SELECT count(*) FROM t", "count")]
    [InlineData("SELECT REPLACE (name, 'a', 'b')", "REPLACE")]
    [InlineData("SELECT date('now')", "date")]
    public void Funktion_wird_nur_mit_Klammer_als_Funktion_gefaerbt(string text, string erwartet) =>
        Assert.Equal(erwartet, FunktionsRegel().Match(text).Value);

    [Theory]
    [InlineData("REPLACE INTO t VALUES (1)")]
    [InlineData("SELECT date FROM t")]
    [InlineData("CREATE TABLE t (d date, n integer)")]
    public void Ohne_Klammer_keine_Funktion(string text) => Assert.False(FunktionsRegel().IsMatch(text));

    // ---------------------------------------------------------------- Namensfärbung

    static string[] Gefaerbt(string code, string datenbank, SqlBezeichnerArt art)
    {
        var schema = SqlMotor.Schema(datenbank);
        return SqlFaerbung.Analysieren(code, schema).Where(t => t.Art == art).Select(t => code.Substring(t.Start, t.Laenge)).ToArray();
    }

    [Fact]
    public void Tabellen_Aliase_und_Spalten_werden_erkannt()
    {
        string sql = "SELECT s.vorname, nachname AS familie FROM schueler AS s WHERE s.klasse_id = 1 ORDER BY familie";
        Assert.Equal(new[] { "schueler" }, Gefaerbt(sql, "schule", SqlBezeichnerArt.Tabelle));
        Assert.Equal(new[] { "s", "s", "s" }, Gefaerbt(sql, "schule", SqlBezeichnerArt.Alias));
        Assert.Equal(new[] { "vorname", "nachname", "klasse_id" }, Gefaerbt(sql, "schule", SqlBezeichnerArt.Spalte));
        Assert.Equal(new[] { "familie", "familie" }, Gefaerbt(sql, "schule", SqlBezeichnerArt.Ableitung));
    }

    [Fact]
    public void Alias_ohne_AS_und_mehrere_Tabellen()
    {
        string sql = "SELECT k.name, a.preis FROM kunde k, artikel a WHERE a.id = 1";
        Assert.Equal(new[] { "kunde", "artikel" }, Gefaerbt(sql, "shop", SqlBezeichnerArt.Tabelle));
        Assert.Equal(new[] { "k", "a", "k", "a", "a" }, Gefaerbt(sql, "shop", SqlBezeichnerArt.Alias));
        Assert.Equal(new[] { "name", "preis", "id" }, Gefaerbt(sql, "shop", SqlBezeichnerArt.Spalte));
    }

    [Fact]
    public void Join_mit_zwei_Tabellen()
    {
        string sql = "SELECT * FROM kunde JOIN bestellung ON bestellung.kunde_id = kunde.id";
        var t = Gefaerbt(sql, "shop", SqlBezeichnerArt.Tabelle);
        Assert.Equal(new[] { "kunde", "bestellung", "bestellung", "kunde" }, t);
        Assert.Equal(new[] { "kunde_id", "id" }, Gefaerbt(sql, "shop", SqlBezeichnerArt.Spalte));
    }

    [Fact]
    public void Schluesselwoerter_Kommentare_und_Texte_bleiben_ungefaerbt()
    {
        string sql = "-- select name from kunde\nSELECT 'kunde', name FROM kunde /* kunde */ WHERE name = 'name';";
        var treffer = SqlFaerbung.Analysieren(sql, SqlMotor.Schema("shop"));
        foreach (var t in treffer)
        {
            string wort = sql.Substring(t.Start, t.Laenge);
            Assert.True(sql.IndexOf("--", StringComparison.Ordinal) > t.Start || t.Start > sql.IndexOf('\n'), "Kommentarzeile: " + wort);
            Assert.NotEqual("SELECT", wort);
            Assert.NotEqual("FROM", wort);
        }
        // genau: Spalte name (zweimal: Auswahl und WHERE) und Tabelle kunde (einmal)
        Assert.Equal(2, treffer.Count(t => t.Art == SqlBezeichnerArt.Spalte));
        Assert.Single(treffer, t => t.Art == SqlBezeichnerArt.Tabelle);
    }

    [Fact]
    public void Funktionsaufrufe_sind_keine_Spalten()
    {
        string sql = "SELECT count(*), length(name) FROM kunde";
        Assert.Equal(new[] { "name" }, Gefaerbt(sql, "shop", SqlBezeichnerArt.Spalte));
    }

    [Fact]
    public void Nordwind_Tabellen_Aliase_und_Spalten()
    {
        string sql = "SELECT k.Firma, d.Anzahl FROM Kunden k JOIN Bestellungen b ON b.`Kunden-Code` = k.`Kunden-Code` JOIN Bestelldetails d ON d.`Bestell-Nr` = b.`Bestell-Nr`";
        var tabellen = Gefaerbt(sql, "nordwind", SqlBezeichnerArt.Tabelle);
        Assert.Equal(new[] { "Kunden", "Bestellungen", "Bestelldetails" }, tabellen);
        var spalten = Gefaerbt(sql, "nordwind", SqlBezeichnerArt.Spalte);
        Assert.Contains("Firma", spalten);
        Assert.Contains("Anzahl", spalten);
        Assert.Contains("`Kunden-Code`", spalten);
        Assert.Contains("`Bestell-Nr`", spalten);
    }

    [Fact]
    public void Namen_in_Anfuehrungszeichen_und_Klammern_werden_erkannt()
    {
        SqlKontext.Setzen("CREATE TABLE \"Mein Ding\" (\"a b\" INTEGER);");
        try
        {
            Assert.Equal(new[] { "[Mein Ding]" }, Gefaerbt("SELECT * FROM [Mein Ding]", "CREATE TABLE \"Mein Ding\" (\"a b\" INTEGER);", SqlBezeichnerArt.Tabelle));
            Assert.Equal(new[] { "\"a b\"" }, Gefaerbt("SELECT \"a b\" FROM \"Mein Ding\"", "CREATE TABLE \"Mein Ding\" (\"a b\" INTEGER);", SqlBezeichnerArt.Spalte));
        }
        finally { SqlKontext.Setzen("schule"); }
    }

    [Fact]
    public void Ohne_Schema_oder_Text_nichts_und_kein_Absturz()
    {
        Assert.Empty(SqlFaerbung.Analysieren("SELECT 1", Array.Empty<SqlTabelleInfo>()));
        Assert.Empty(SqlFaerbung.Analysieren("", SqlMotor.Schema("shop")));
        Assert.Empty(SqlFaerbung.Analysieren(null, SqlMotor.Schema("shop")));
        foreach (var kaputt in new[] { "SELECT 'offen", "SELECT \"offen", "SELECT [offen", "/* offen", "FROM", "SELECT * FROM kunde AS", "(((", ";;;" })
            _ = SqlFaerbung.Analysieren(kaputt, SqlMotor.Schema("shop"));
    }

    [Fact]
    public void Jede_Anweisung_hat_ihre_eigenen_Tabellen()
    {
        string sql = "SELECT name FROM kunde;\nSELECT preis FROM artikel;";
        Assert.Equal(new[] { "name", "preis" }, Gefaerbt(sql, "shop", SqlBezeichnerArt.Spalte));
        // preis gehört nur zu artikel: in der ersten Anweisung bliebe es ungefärbt
        Assert.Empty(Gefaerbt("SELECT preis FROM kunde", "shop", SqlBezeichnerArt.Spalte));
    }
}
