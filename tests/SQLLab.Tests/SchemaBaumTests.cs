using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Navigator wie in DBeaver und die Tasten Strg+Enter / Alt+X.</summary>
public class SchemaBaumTests
{
    static BaumKnoten Nordwind()
    {
        var k = SqlMotor.Katalog("nordwind");
        return SchemaBaum.Bauen("nordwind", k.Tabellen, k.Objekte);
    }

    [Fact]
    public void Nordwind_Baum_wie_im_Bild()
    {
        var wurzel = Nordwind();
        Assert.Equal(BaumArt.Datenbank, wurzel.Art);
        Assert.Equal("nordwind", wurzel.Name);
        var tabellen = wurzel.Unter.Single(o => o.Name == "Tabellen");
        Assert.Equal(8, tabellen.Anzahl);
        Assert.Equal(new[] { "Artikel", "Bestelldetails", "Bestellungen", "Kategorien", "Kunden", "Lieferanten", "Personal", "Versandfirmen" },
            tabellen.Unter.Select(t => t.Name));
        var views = wurzel.Unter.Single(o => o.Name == "Views");
        Assert.Equal(3, views.Anzahl);
        Assert.Equal(new[] { "Tabellen", "Views" }, wurzel.Unter.Select(o => o.Name).Take(2));
    }

    [Fact]
    public void Kunden_zeigt_Spalten_mit_Typ_und_Schluessel()
    {
        var kunden = Nordwind().Unter.Single(o => o.Name == "Tabellen").Unter.Single(t => t.Name == "Kunden");
        Assert.True(kunden.Aufklappbar);
        var code = kunden.Unter[0];
        Assert.Equal(("Kunden-Code", "varchar(5)", true), (code.Name, code.Typ, code.Primaer));
        Assert.Equal(new[] { "varchar(5)", "varchar(40)", "varchar(30)", "varchar(30)", "varchar(60)", "varchar(15)", "varchar(15)", "varchar(10)", "varchar(15)", "varchar(24)", "varchar(24)" },
            kunden.Unter.Select(s => s.Typ));
        Assert.Single(kunden.Unter, s => s.Primaer);
    }

    [Fact]
    public void Views_haben_ihre_Spalten()
    {
        var sicht = Nordwind().Unter.Single(o => o.Name == "Views").Unter.Single(v => v.Name == "Bestellsummen");
        Assert.Equal(BaumArt.Sicht, sicht.Art);
        Assert.Contains(sicht.Unter, s => s.Name == "Summe");
        Assert.Contains(sicht.Unter, s => s.Name == "Bestell-Nr");
    }

    [Fact]
    public void Fremdschluessel_stehen_im_Baum()
    {
        var bestellungen = Nordwind().Unter.Single(o => o.Name == "Tabellen").Unter.Single(t => t.Name == "Bestellungen");
        Assert.Equal("Kunden.Kunden-Code", bestellungen.Unter.Single(s => s.Name == "Kunden-Code").Verweis);
    }

    [Fact]
    public void Baum_folgt_der_aktiven_Datenbank()
    {
        SqlKontext.Setzen("schule");
        var schule = SchemaBaum.Bauen("schule", SqlKontext.Schema, SqlKontext.Objekte);
        Assert.Contains(schule.Unter[0].Unter, t => t.Name == "schueler");
        Assert.DoesNotContain(schule.Unter[0].Unter, t => t.Name == "Kunden");
        Assert.Equal(SqlKontext.Schema.Count, schule.Unter[0].Anzahl);

        // Neu lesen nach einer Änderung (z. B. Werkstatt): die neue Tabelle erscheint.
        SqlKontext.Setzen("CREATE TABLE a (id INTEGER PRIMARY KEY);\nCREATE TABLE b (x TEXT);\nCREATE VIEW v AS SELECT x FROM b;\nCREATE INDEX ix ON b(x);");
        var eigen = SchemaBaum.Bauen("", SqlKontext.Schema, SqlKontext.Objekte);
        Assert.Equal("leer", eigen.Name);
        Assert.Equal(new[] { "a", "b" }, eigen.Unter[0].Unter.Select(t => t.Name));
        Assert.Equal(1, eigen.Unter.Single(o => o.Name == "Views").Anzahl);
        Assert.Equal(1, eigen.Unter.Single(o => o.Name == "Indizes").Anzahl);
        Assert.Equal("integer", eigen.Unter[0].Unter[0].Unter[0].Typ);
        SqlKontext.Setzen("schule");
    }

    [Fact]
    public void Leere_Datenbank_hat_leere_Ordner()
    {
        var leer = SchemaBaum.Bauen(null, null, null);
        Assert.Equal(0, leer.Unter.Single(o => o.Name == "Tabellen").Anzahl);
        Assert.Equal(0, leer.Unter.Single(o => o.Name == "Views").Anzahl);
        Assert.False(leer.Unter[0].Aufklappbar);
    }

    [Theory]
    [InlineData("Kunden", "Kunden")]
    [InlineData("Straße", "Straße")]
    [InlineData("Kunden-Code", "`Kunden-Code`")]
    [InlineData("Mein Ding", "`Mein Ding`")]
    [InlineData("1abc", "`1abc`")]
    public void Doppelklick_fuegt_den_Namen_richtig_ein(string name, string erwartet) =>
        Assert.Equal(erwartet, SchemaBaum.NameZumEinfuegen(name));

    [Fact]
    public async Task Eingefuegte_Namen_laufen_in_Nordwind()
    {
        string sql = "SELECT " + SchemaBaum.NameZumEinfuegen("Kunden-Code") + ", " + SchemaBaum.NameZumEinfuegen("Straße") + " FROM " + SchemaBaum.NameZumEinfuegen("Kunden") + " WHERE Land = 'Deutschland'";
        var r = await CodeAusfuehrer.AusfuehrenAsync(sql, new Laufoptionen { Vorbereitung = "nordwind" });
        Assert.True(r.Ausgang == Ausgang.Erfolg, r.FehlerText);
        Assert.Equal(11, r.Tabelle!.Zeilen.Count);
    }

    [Fact]
    public async Task Bindestrich_ohne_Backticks_gibt_einen_Tipp()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT Kunden-Code FROM Kunden", new Laufoptionen { Vorbereitung = "nordwind" });
        Assert.NotEqual(Ausgang.Erfolg, r.Ausgang);
        Assert.Contains("Backticks", r.FehlerText + " " + r.Tipp + " " + string.Join(" ", r.Meldungen.Select(f => f.Text + " " + f.Tipp)));
    }

    // ---------------- Strg+Enter und Alt+X ----------------

    const string Skript = "-- Aufgabe 1: Kommentar\nSELECT 1 AS a;\n\nCREATE TABLE t (x INTEGER);\nINSERT INTO t VALUES (5);\n\nSELECT 2 AS b;\nSELECT x FROM t;\n";

    static int OffsetVonZeile(string text, int zeile)
    {
        int pos = 0;
        for (int i = 1; i < zeile; i++) pos = text.IndexOf('\n', pos) + 1;
        return pos;
    }

    [Fact]
    public async Task StrgEnter_fuehrt_die_Anweisung_am_Cursor_aus()
    {
        string teil = SqlWerkbank.AnweisungMitVorlauf(Skript, OffsetVonZeile(Skript, 7));
        Assert.Contains("SELECT 2 AS b", teil);
        Assert.DoesNotContain("SELECT 1 AS a", teil);
        Assert.DoesNotContain("SELECT x FROM t", teil);
        var r = await CodeAusfuehrer.AusfuehrenAsync(teil, new Laufoptionen { Vorbereitung = "" });
        Assert.True(r.Ausgang == Ausgang.Erfolg, r.FehlerText);
        Assert.Equal("b", r.Tabelle!.Spalten.Single());
    }

    [Fact]
    public async Task StrgEnter_nimmt_aendernde_Anweisungen_darueber_mit()
    {
        string teil = SqlWerkbank.AnweisungMitVorlauf(Skript, OffsetVonZeile(Skript, 8) + 3);
        Assert.Contains("CREATE TABLE t", teil);
        Assert.Contains("INSERT INTO t", teil);
        var r = await CodeAusfuehrer.AusfuehrenAsync(teil, new Laufoptionen { Vorbereitung = "" });
        Assert.True(r.Ausgang == Ausgang.Erfolg, r.FehlerText);
        Assert.Equal("5", r.Tabelle!.Zeilen.Single()[0]);
    }

    [Fact]
    public void StrgEnter_behaelt_die_Zeilennummern()
    {
        string teil = SqlWerkbank.AnweisungMitVorlauf(Skript, OffsetVonZeile(Skript, 8));
        var zeilen = teil.Split('\n');
        Assert.StartsWith("SELECT x FROM t", zeilen[7]);
        Assert.StartsWith("CREATE TABLE t", zeilen[3]);
    }

    [Fact]
    public void StrgEnter_im_Kommentar_nimmt_die_erste_Anweisung()
    {
        string teil = SqlWerkbank.AnweisungMitVorlauf(Skript, 3);
        Assert.Contains("SELECT 1 AS a", teil);
        Assert.DoesNotContain("CREATE", teil);
    }

    [Theory]
    [InlineData("SELECT 1", true)]
    [InlineData("  -- x\n select * from t", true)]
    [InlineData("WITH a AS (SELECT 1) SELECT * FROM a", true)]
    [InlineData("PRAGMA table_info(t)", true)]
    [InlineData("PRAGMA foreign_keys = ON", false)]
    [InlineData("INSERT INTO t VALUES (1)", false)]
    [InlineData("UPDATE t SET x = 1", false)]
    [InlineData("WITH a AS (SELECT 1) INSERT INTO t SELECT * FROM a", false)]
    [InlineData("CREATE TABLE z (a INTEGER)", false)]
    public void Lesend_oder_aendernd(string sql, bool lesend) => Assert.Equal(lesend, SqlWerkbank.IstNurLesend(sql));
    [Fact]
    public void Aufteilen_ohne_Datenbank_beachtet_Texte_Kommentare_und_Trigger()
    {
        string sql = "-- Kopf\nSELECT 'a;b' AS x;\nCREATE TRIGGER tr AFTER INSERT ON t BEGIN\n  UPDATE t SET x = CASE WHEN x > 1 THEN 1 ELSE 0 END;\n  DELETE FROM u;\nEND;\n/* ; */ SELECT `a;b` FROM gibtsnochnicht;\n-- nur Kommentar;\n";
        var teile = SqlWerkbank.Anweisungen(sql);
        Assert.Equal(3, teile.Count);
        Assert.Equal(1, teile[0].Zeile);
        Assert.StartsWith("CREATE TRIGGER", teile[1].Sql);
        Assert.EndsWith("END;", teile[1].Sql);
        Assert.Equal(3, teile[1].Zeile);
        Assert.Equal(7, teile[2].Zeile);
        Assert.Contains("gibtsnochnicht", teile[2].Sql);
    }
}
