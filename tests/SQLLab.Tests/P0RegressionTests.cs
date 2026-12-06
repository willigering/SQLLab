using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>
/// Regressionen für die P0-Korrekturen: Constraints, Datentypen, native Anweisungen, Abbruch und Zeitlimit.
/// </summary>
public class P0RegressionTests
{
    [Fact]
    public async Task Fehlende_Tabelle_besteht_keine_Constraint_Pruefung()
    {
        var a = FehlerAufgabe("INSERT INTO wertung (id, punkte) VALUES (1, 99)");
        var r = await AufgabenPruefer.PruefenAsync(a, "SELECT 1\n");
        Assert.False(r.Bestanden);
        Assert.Contains("Tabelle", r.Details);
        Assert.False(r.Lauf?.ProbeFehler);
    }

    [Fact]
    public async Task Fehlende_Spalte_besteht_keine_Constraint_Pruefung()
    {
        var a = FehlerAufgabe("INSERT INTO wertung (id, punkte) VALUES (1, 99)");
        var r = await AufgabenPruefer.PruefenAsync(a, "CREATE TABLE wertung (id INTEGER PRIMARY KEY)\n");
        Assert.False(r.Bestanden);
        Assert.Contains("Spalte", r.Details);
        Assert.False(r.Lauf?.ProbeFehler);
    }

    [Fact]
    public async Task Check_nimmt_gueltige_Zeile_an_und_lehnt_ungueltige_ab()
    {
        string loesung = "CREATE TABLE wertung (id INTEGER PRIMARY KEY, punkte INTEGER CHECK (punkte >= 0 AND punkte <= 15))\n";
        var a = RegelAufgabe(loesung,
            "INSERT INTO wertung (id, punkte) VALUES (1, 10); SELECT punkte FROM wertung",
            new[] { "10" },
            "INSERT INTO wertung (id, punkte) VALUES (2, 99)");
        Assert.True((await AufgabenPruefer.PruefenAsync(a, loesung)).Bestanden);
        Assert.Equal("CHECK", (await Lauf(loesung, a.Tests[1].Probe)).FehlerTyp);

        string falsch = "CREATE TABLE wertung (id INTEGER PRIMARY KEY, punkte INTEGER CHECK (punkte <= 0))\n";
        Assert.False((await AufgabenPruefer.PruefenAsync(a, falsch)).Bestanden);
        Assert.False((await AufgabenPruefer.PruefenAsync(a, "SELECT 99 AS punkte\n")).Bestanden);
    }

    [Fact]
    public async Task Unique_NotNull_PrimaryKey_und_ForeignKey_werden_getrennt_erkannt()
    {
        Assert.Equal("UNIQUE", (await Lauf(
            "CREATE TABLE t (name TEXT UNIQUE)",
            "INSERT INTO t VALUES ('a'); INSERT INTO t VALUES ('a')")).FehlerTyp);
        Assert.Equal("NOT NULL", (await Lauf(
            "CREATE TABLE t (name TEXT NOT NULL)",
            "INSERT INTO t VALUES (NULL)")).FehlerTyp);
        Assert.Equal("PRIMARY KEY", (await Lauf(
            "CREATE TABLE t (id INTEGER PRIMARY KEY)",
            "INSERT INTO t VALUES (1); INSERT INTO t VALUES (1)")).FehlerTyp);
        Assert.Equal("FOREIGN KEY", (await Lauf(
            "CREATE TABLE eltern (id INTEGER PRIMARY KEY); CREATE TABLE kind (id INTEGER PRIMARY KEY, eltern_id INTEGER REFERENCES eltern(id))",
            "INSERT INTO kind VALUES (1, 99)")).FehlerTyp);

        string fk = """
            CREATE TABLE eltern (id INTEGER PRIMARY KEY);
            CREATE TABLE kind (id INTEGER PRIMARY KEY, eltern_id INTEGER REFERENCES eltern(id));
            """;
        var a = RegelAufgabe(fk,
            "INSERT INTO eltern VALUES (1); INSERT INTO kind VALUES (1, 1); SELECT id FROM kind",
            new[] { "1" },
            "INSERT INTO kind VALUES (2, 99)");
        Assert.True((await AufgabenPruefer.PruefenAsync(a, fk)).Bestanden);
        Assert.False((await AufgabenPruefer.PruefenAsync(a, "CREATE TABLE eltern (id INTEGER); CREATE TABLE kind (id INTEGER, eltern_id INTEGER)\n")).Bestanden);
    }

    [Fact]
    public async Task Null_ist_nicht_der_Text_NULL_und_Typen_bleiben_getrennt()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT NULL AS a, 'NULL' AS b, '' AS c, 1 AS d, 1.5 AS e, X'4142' AS f\n");
        Assert.Equal(Ausgang.Erfolg, r.Ausgang);
        var z = Assert.Single(r.Tabelle!.Zeilen);
        var t = Assert.Single(r.Tabelle.Typen);
        Assert.Null(z[0]);
        Assert.Equal(SqlTyp.Null, t[0]);
        Assert.Equal("NULL", z[1]);
        Assert.Equal(SqlTyp.Text, t[1]);
        Assert.Equal("", z[2]);
        Assert.Equal(SqlTyp.Text, t[2]);
        Assert.Equal(SqlTyp.Integer, t[3]);
        Assert.Equal(SqlTyp.Real, t[4]);
        Assert.Equal(SqlTyp.Blob, t[5]);
        Assert.Equal("4142", z[5]);

        var erwartetNull = SqlMotor.AusZellen(new[] { "a" }, new[] { new string?[] { null } });
        var textNull = new SqlTabelle { Spalten = { "a" }, Zeilen = { new string?[] { "NULL" } }, Typen = { new[] { SqlTyp.Text } } };
        Assert.False(SqlMotor.Gleich(erwartetNull, textNull, true, out _));
        var echtNull = new SqlTabelle { Spalten = { "a" }, Zeilen = { new string?[] { null } }, Typen = { new[] { SqlTyp.Null } } };
        Assert.True(SqlMotor.Gleich(erwartetNull, echtNull, true, out _));
    }

    [Fact]
    public void Zahlen_sind_gleichwertig_Textcodes_mit_Null_nicht()
    {
        var erwartet = SqlMotor.AusZellen(new[] { "n" }, new[] { new string?[] { "1" } });
        var real = new SqlTabelle { Spalten = { "n" }, Zeilen = { new string?[] { "1.0" } }, Typen = { new[] { SqlTyp.Real } } };
        Assert.True(SqlMotor.Gleich(erwartet, real, true, out _));

        var code = new SqlTabelle { Spalten = { "n" }, Zeilen = { new string?[] { "01" } }, Typen = { new[] { SqlTyp.Text } } };
        Assert.False(SqlMotor.Gleich(erwartet, code, true, out _));

        erwartet.Typen.Add(new[] { SqlTyp.Integer });
        var alsText = new SqlTabelle { Spalten = { "n" }, Zeilen = { new string?[] { "1" } }, Typen = { new[] { SqlTyp.Text } } };
        Assert.False(SqlMotor.Gleich(erwartet, alsText, true, out var warum, typenStreng: true));
        Assert.Contains("TEXT", warum);
        var alsZahl = new SqlTabelle { Spalten = { "n" }, Zeilen = { new string?[] { "1" } }, Typen = { new[] { SqlTyp.Integer } } };
        Assert.True(SqlMotor.Gleich(erwartet, alsZahl, true, out _, typenStreng: true));
    }

    [Fact]
    public async Task Strenge_Typen_in_der_Aufgabe_lehnen_Text_ab()
    {
        var a = new Aufgabe
        {
            Aufgabentext = "Zeige die Zahl.",
            Loesung = "SELECT 1 AS n\n",
            Tests =
            {
                new Testfall
                {
                    TypenStreng = true,
                    Spalten = { "n" },
                    Zeilen = { new() { "1" } },
                    Typen = { new() { "integer" } },
                },
            },
        };
        Assert.True((await AufgabenPruefer.PruefenAsync(a, a.Loesung)).Bestanden);
        Assert.False((await AufgabenPruefer.PruefenAsync(a, "SELECT '1' AS n\n")).Bestanden);
    }

    [Fact]
    public void Native_Trennung_beachtet_Texte_Kommentare_und_Klammernamen()
    {
        var texte = SqlMotor.Teile("SELECT 'a;b' AS s; SELECT 2 AS n");
        Assert.Equal(2, texte.Count);
        Assert.Contains("a;b", texte[0].Sql);

        var kommentar = SqlMotor.Teile("SELECT 1 AS a /* ; */ ; SELECT 2 AS b");
        Assert.Equal(2, kommentar.Count);

        var klammer = SqlMotor.Teile("CREATE TABLE [a;b] (id INTEGER); SELECT 1 AS n");
        Assert.Equal(2, klammer.Count);

        var escape = SqlMotor.Teile("SELECT 'it''s;ok' AS s; SELECT 1 AS n");
        Assert.Equal(2, escape.Count);
    }

    [Fact]
    public async Task Semikolon_im_Text_verfaelscht_die_Fehlerzeile_nicht()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT 'a;b' AS s\nSELECT FROM\n");
        Assert.Equal(Ausgang.Kompilierfehler, r.Ausgang);
        Assert.Equal(2, r.FehlerZeile);
    }

    [Fact]
    public async Task Trigger_mit_mehreren_Anweisungen_bleibt_ein_Trigger()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("""
            CREATE TABLE a (id INTEGER);
            CREATE TABLE b (id INTEGER);
            CREATE TRIGGER t AFTER INSERT ON a BEGIN
              INSERT INTO b VALUES (1);
              INSERT INTO b VALUES (2);
            END;
            INSERT INTO a VALUES (7);
            SELECT COUNT(*) AS n FROM b;
            """);
        Assert.Equal(Ausgang.Erfolg, r.Ausgang);
        Assert.Equal("2", Assert.Single(Assert.Single(r.Tabelle!.Zeilen)));
    }

    [Fact]
    public async Task Alias_ist_erlaubt_wenn_kein_Spaltenname_verlangt_wird()
    {
        var a = new Aufgabe
        {
            Aufgabentext = "Zeige jeden Wert aus der Tabelle zahl.",
            Loesung = "SELECT wert AS betrag FROM zahl\n",
            Tests =
            {
                new Testfall
                {
                    Vorbereitung = "CREATE TABLE zahl (wert INTEGER); INSERT INTO zahl VALUES (3), (4);",
                    Spalten = { "betrag" },
                    Zeilen = { new() { "3" }, new() { "4" } },
                },
            },
        };
        Assert.True((await AufgabenPruefer.PruefenAsync(a, "SELECT wert AS summe FROM zahl\n")).Bestanden);

        a.Aufgabentext = "Die Ergebnisspalte muss betrag heißen.";
        Assert.False((await AufgabenPruefer.PruefenAsync(a, "SELECT wert AS summe FROM zahl\n")).Bestanden);
        Assert.True((await AufgabenPruefer.PruefenAsync(a, "SELECT wert AS betrag FROM zahl\n")).Bestanden);
    }

    [Fact]
    public async Task Technik_Anforderung_ist_eine_echte_Huerde()
    {
        var a = new Aufgabe
        {
            Aufgabentext = "Verbinde die Tabellen.",
            Loesung = "SELECT k.name FROM kind k JOIN eltern e ON e.id = k.eltern_id\n",
            Anforderungen = { new Anforderung { Muster = @"\bJOIN\b", Meldung = "Benutze einen JOIN." } },
            Tests =
            {
                new Testfall
                {
                    Vorbereitung = "CREATE TABLE eltern (id INTEGER, name TEXT); CREATE TABLE kind (eltern_id INTEGER, name TEXT); INSERT INTO eltern VALUES (1, 'Ada'); INSERT INTO kind VALUES (1, 'Bea');",
                    Spalten = { "name" },
                    Zeilen = { new() { "Bea" } },
                },
            },
        };
        Assert.True((await AufgabenPruefer.PruefenAsync(a, a.Loesung)).Bestanden);
        var ohne = await AufgabenPruefer.PruefenAsync(a, "SELECT name FROM kind\n");
        Assert.False(ohne.Bestanden);
        Assert.Contains("JOIN", ohne.Details);
    }

    [Fact]
    public async Task Abbruch_unterbricht_und_die_naechste_Abfrage_laeuft()
    {
        using var cts = new CancellationTokenSource();
        var lauf = CodeAusfuehrer.AusfuehrenAsync(Endlos(), new Laufoptionen
        {
            Abbruch = cts.Token,
            Zeitlimit = TimeSpan.FromSeconds(30),
        });
        await Task.Delay(80);
        cts.Cancel();
        var r = await lauf.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(Ausgang.Abgebrochen, r.Ausgang);
        Assert.NotEqual(Ausgang.Zeitueberschreitung, r.Ausgang);

        var danach = await CodeAusfuehrer.AusfuehrenAsync("SELECT 1 AS a\n", new Laufoptionen { Zeitlimit = TimeSpan.FromSeconds(3) });
        Assert.Equal(Ausgang.Erfolg, danach.Ausgang);
        Assert.Equal("1", Assert.Single(Assert.Single(danach.Tabelle!.Zeilen)));
    }

    [Fact]
    public async Task Zeitlimit_gilt_innerhalb_einer_Anweisung_und_ist_kein_Abbruch()
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        var r = await CodeAusfuehrer.AusfuehrenAsync(Endlos(), new Laufoptionen { Zeitlimit = TimeSpan.FromMilliseconds(350) });
        uhr.Stop();
        Assert.Equal(Ausgang.Zeitueberschreitung, r.Ausgang);
        Assert.NotEqual(Ausgang.Abgebrochen, r.Ausgang);
        Assert.True(uhr.Elapsed < TimeSpan.FromSeconds(4), $"Dauer {uhr.Elapsed}");
    }

    [Fact]
    public async Task Attach_und_load_extension_sind_verboten()
    {
        var attach = await CodeAusfuehrer.AusfuehrenAsync("ATTACH DATABASE ':memory:' AS extra\n");
        Assert.NotEqual(Ausgang.Erfolg, attach.Ausgang);
        Assert.Contains("nicht erlaubt", attach.FehlerText);

        var laden = await CodeAusfuehrer.AusfuehrenAsync("SELECT load_extension('sqlab')\n");
        Assert.NotEqual(Ausgang.Erfolg, laden.Ausgang);

        var lesen = await CodeAusfuehrer.AusfuehrenAsync("SELECT readfile('C:/Windows/win.ini')\n");
        Assert.NotEqual(Ausgang.Erfolg, lesen.Ausgang);
        Assert.DoesNotContain("[", lesen.Ausgabe);
    }

    [Fact]
    public async Task Zu_grosses_Ergebnis_wird_begrenzt()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync(
            "WITH RECURSIVE c(x) AS (SELECT 1 UNION ALL SELECT x + 1 FROM c LIMIT 30) SELECT hex(randomblob(200000)) AS roh FROM c\n",
            new Laufoptionen { Zeitlimit = TimeSpan.FromSeconds(8) });
        Assert.Equal(Ausgang.ZuVielAusgabe, r.Ausgang);
    }

    static string Endlos() =>
        "WITH RECURSIVE c(x) AS (SELECT 1 UNION ALL SELECT x + 1 FROM c) SELECT max(x) FROM c\n";

    static Aufgabe FehlerAufgabe(string probe) => new()
    {
        Aufgabentext = "Lege die Tabelle wertung an.",
        Tests = { new Testfall { ErwarteFehler = true, Probe = probe } },
    };

    static Aufgabe RegelAufgabe(string loesung, string gut, string[] zeile, string schlecht) => new()
    {
        Aufgabentext = "Lege die Tabellen mit den genannten Regeln an.",
        Loesung = loesung,
        Tests =
        {
            new Testfall
            {
                Probe = gut,
                Spalten = { gut.Contains("punkte", StringComparison.Ordinal) ? "punkte" : "id" },
                Zeilen = { new() { zeile[0] } },
            },
            new Testfall { ErwarteFehler = true, Probe = schlecht },
        },
    };

    static Task<Laufergebnis> Lauf(string vorbereitung, string sql) =>
        CodeAusfuehrer.AusfuehrenAsync(sql, new Laufoptionen { Vorbereitung = vorbereitung, Zeitlimit = TimeSpan.FromSeconds(5) });
}
