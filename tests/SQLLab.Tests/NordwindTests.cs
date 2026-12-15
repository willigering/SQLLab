using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Nordwind im Code-Editor: Daten, frischer Stand je Lauf, Umschalten, Merken und unveränderte Aufgaben.</summary>
public class NordwindTests
{
    static async Task<string[][]> Zeilen(string sql, string vorbereitung = "nordwind")
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync(sql, new Laufoptionen { Vorbereitung = vorbereitung });
        Assert.True(r.Ausgang == Ausgang.Erfolg, r.FehlerText);
        return r.Tabelle!.Zeilen.Select(z => z.Select(x => x ?? "NULL").ToArray()).ToArray();
    }

    static async Task<string> Wert(string sql) => (await Zeilen(sql))[0][0];

    [Fact]
    public void Nordwind_ist_bekannt_aber_keine_Uebungsdatenbank()
    {
        Assert.True(BeispielDatenbanken.Hat("nordwind"));
        Assert.True(BeispielDatenbanken.Hat(" Nordwind "));
        Assert.True(BeispielDatenbanken.IstNordwind("NORDWIND"));
        Assert.False(BeispielDatenbanken.IstNordwind("schule"));
        Assert.DoesNotContain(BeispielDatenbanken.Alle, a => a.Id == "nordwind");
        Assert.Equal(BeispielDatenbanken.Alle.Count + 1, BeispielDatenbanken.MitNordwind.Count);
        Assert.Equal("Nordwind", BeispielDatenbanken.MitNordwind.Single(a => a.Id == "nordwind").Titel);
    }

    [Fact]
    public void Nordwind_hat_acht_Tabellen_und_drei_Sichten_wie_in_Access()
    {
        var namen = SqlMotor.TabellenNamen("nordwind");
        Assert.Equal(new[] { "Artikel", "Bestelldetails", "Bestellungen", "Kategorien", "Kunden", "Lieferanten", "Personal", "Versandfirmen" },
            namen.OrderBy(n => n, StringComparer.Ordinal).ToArray());
        var sichten = SqlMotor.Katalog("nordwind").Objekte.Where(o => o.Art == "view").Select(o => o.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        Assert.Equal(new[] { "Artikelliste", "Bestellsummen", "Kategorieumsätze" }, sichten);
    }

    [Fact]
    public void Kunden_hat_die_Spalten_und_Typen_aus_dem_Bild()
    {
        var kunden = SqlMotor.Schema("nordwind").Single(t => t.Name == "Kunden");
        var erwartet = new (string Name, string Typ)[]
        {
            ("Kunden-Code", "VARCHAR(5)"), ("Firma", "VARCHAR(40)"), ("Kontaktperson", "VARCHAR(30)"), ("Position", "VARCHAR(30)"),
            ("Straße", "VARCHAR(60)"), ("Ort", "VARCHAR(15)"), ("Region", "VARCHAR(15)"), ("PLZ", "VARCHAR(10)"),
            ("Land", "VARCHAR(15)"), ("Telefon", "VARCHAR(24)"), ("Telefax", "VARCHAR(24)"),
        };
        Assert.Equal(erwartet.Select(e => e.Name), kunden.Spalten.Select(s => s.Name));
        Assert.Equal(erwartet.Select(e => e.Typ), kunden.Spalten.Select(s => s.Typ.ToUpperInvariant()));
        Assert.True(kunden.Spalten[0].Primaer);
        Assert.Equal(1, kunden.Spalten.Count(s => s.Primaer));
    }

    [Theory]
    [InlineData("Artikel", "Artikel-Nr")]
    [InlineData("Bestellungen", "Bestell-Nr")]
    [InlineData("Kategorien", "Kategorie-Nr")]
    [InlineData("Lieferanten", "Lieferanten-Nr")]
    [InlineData("Personal", "Personal-Nr")]
    [InlineData("Versandfirmen", "Firmen-Nr")]
    public void Schluessel_heissen_wie_in_Access(string tabelle, string schluessel) =>
        Assert.Equal(schluessel, SqlMotor.Schema("nordwind").Single(t => t.Name == tabelle).Spalten.Single(s => s.Primaer).Name);

    [Fact]
    public async Task Sichten_liefern_Daten()
    {
        Assert.Equal("69", await Wert("SELECT COUNT(*) FROM Artikelliste"));
        Assert.Equal("830", await Wert("SELECT COUNT(*) FROM Bestellsummen"));
        Assert.Equal("8", await Wert("SELECT COUNT(*) FROM Kategorieumsätze"));
    }

    [Theory]
    [InlineData("Kunden", "91")]
    [InlineData("Bestellungen", "830")]
    [InlineData("Bestelldetails", "2155")]
    [InlineData("Artikel", "77")]
    [InlineData("Lieferanten", "29")]
    [InlineData("Personal", "9")]
    [InlineData("Kategorien", "8")]
    public async Task Zeilenzahlen_wie_im_Original(string tabelle, string erwartet) =>
        Assert.Equal(erwartet, await Wert("SELECT COUNT(*) FROM " + tabelle));

    [Fact]
    public async Task Gesamtumsatz_stimmt_mit_dem_Original_ueberein() =>
        Assert.Equal("1265793.04", await Wert("SELECT ROUND(SUM(Einzelpreis * Anzahl * (1 - Rabatt)), 2) FROM Bestelldetails"));

    [Fact]
    public async Task Laender_stehen_auf_Deutsch()
    {
        // Land (Kunden, Lieferanten, Personal) und Bestimmungsland (Bestellungen) auf Deutsch; Firmennamen bleiben wie im Original.
        Assert.Equal("11", await Wert("SELECT COUNT(*) FROM Kunden WHERE Land = 'Deutschland'"));
        Assert.Equal("122", await Wert("SELECT COUNT(*) FROM Bestellungen WHERE Bestimmungsland = 'Deutschland'"));
        Assert.Equal("4", await Wert("SELECT COUNT(*) FROM Personal WHERE Land = 'Großbritannien'"));
        Assert.Equal("Frankreich", await Wert("SELECT Land FROM Kunden WHERE `Kunden-Code` = 'FRANR'"));
        Assert.Equal("France restauration", await Wert("SELECT Firma FROM Kunden WHERE `Kunden-Code` = 'FRANR'"));
        Assert.Equal("0", await Wert("SELECT COUNT(*) FROM (SELECT Land AS l FROM Kunden UNION ALL SELECT Land FROM Lieferanten " +
            "UNION ALL SELECT Land FROM Personal UNION ALL SELECT Bestimmungsland FROM Bestellungen) " +
            "WHERE l IN ('Germany', 'UK', 'France', 'Brazil', 'Sweden', 'Sweden ', 'Austria', 'Spain', 'Italy', 'Mexico') OR l <> TRIM(l)"));
    }

    [Fact]
    public async Task Fremdschluessel_sind_in_Ordnung()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("PRAGMA foreign_key_check", new Laufoptionen { Vorbereitung = "nordwind" });
        Assert.Equal(Ausgang.Erfolg, r.Ausgang);
        Assert.True(r.Tabelle == null || r.Tabelle.Zeilen.Count == 0);
    }

    [Fact]
    public async Task Join_ueber_vier_Tabellen_klappt()
    {
        string ergebnis = await Wert("SELECT COUNT(*) FROM Kunden k JOIN Bestellungen b ON b.`Kunden-Code` = k.`Kunden-Code` " +
            "JOIN Bestelldetails d ON d.`Bestell-Nr` = b.`Bestell-Nr` JOIN Artikel a ON a.`Artikel-Nr` = d.`Artikel-Nr` WHERE k.`Kunden-Code` = 'ALFKI'");
        Assert.Equal("12", ergebnis);
        Assert.Equal("Getränke", await Wert("SELECT Kategoriename FROM Kategorien WHERE `Kategorie-Nr` = 1"));
        Assert.Equal("Chai", await Wert("SELECT Artikelname FROM Artikel WHERE [Artikel-Nr] = 1"));
    }

    [Fact]
    public async Task Namen_haben_keine_Leerzeichen()
    {
        // Wie in Access: Bindestrich in Schlüsseln (Kunden-Code), Umlaute und ß erlaubt (Straße), aber nie Leerzeichen.
        foreach (var t in SqlMotor.Schema("nordwind"))
        {
            Assert.Matches(@"^[\p{L}_][\p{L}0-9_]*$", t.Name);
            foreach (var s in t.Spalten) Assert.Matches(@"^[\p{L}_][\p{L}0-9_-]*$", s.Name);
        }
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Jeder_Lauf_beginnt_mit_frischen_Daten()
    {
        // Ein Lauf zerstört Daten – der nächste sieht trotzdem wieder alles (nichts bleibt kaputt).
        var kaputt = await CodeAusfuehrer.AusfuehrenAsync("DELETE FROM Bestelldetails;\nDELETE FROM Bestellungen;\nDROP TABLE Versandfirmen;\n", new Laufoptionen { Vorbereitung = "nordwind" });
        Assert.Equal(Ausgang.Erfolg, kaputt.Ausgang);
        Assert.Equal("91", await Wert("SELECT COUNT(*) FROM Kunden"));
        Assert.Equal("830", await Wert("SELECT COUNT(*) FROM Bestellungen"));
        Assert.Equal("3", await Wert("SELECT COUNT(*) FROM Versandfirmen"));
    }

    [Fact]
    public async Task Laden_dauert_nicht_lange()
    {
        var uhr = System.Diagnostics.Stopwatch.StartNew();
        await Wert("SELECT 1");
        Assert.True(uhr.Elapsed < TimeSpan.FromSeconds(5), uhr.Elapsed.ToString());
    }

    [Fact]
    public void Umschalten_tauscht_Schema_und_Vorschlaege()
    {
        SqlKontext.Setzen("nordwind");
        Assert.Equal(8, SqlKontext.Schema.Count);
        Assert.Contains(SqlKontext.Schema, t => t.Name == "Bestelldetails");
        SqlKontext.Setzen("schule");
        Assert.DoesNotContain(SqlKontext.Schema, t => t.Name == "Kunden");
        Assert.Contains(SqlKontext.Schema, t => t.Name == "schueler");
        SqlKontext.Setzen("nordwind");
        Assert.Contains(SqlKontext.Schema, t => t.Name == "Kunden");
    }

    [Fact]
    public async Task Vorschlaege_kennen_die_deutschen_Namen()
    {
        SqlKontext.Setzen("nordwind");
        try
        {
            var liste = await Vervollstaendigung.Standard.VorschlaegeAsync("", 0);
            foreach (var n in new[] { "Artikel", "Bestelldetails", "Kunden", "Artikelname", "Einzelpreis", "Frachtkosten", "Bestelldatum", "Straße" })
                Assert.Equal(n, liste!.Vorschlaege.Single(x => x.FilterText == n).Einfuegen);
            Assert.Equal("`Kunden-Code`", liste!.Vorschlaege.Single(x => x.FilterText == "Kunden-Code").Einfuegen);
            Assert.Equal("ORDER", liste!.Vorschlaege.First(x => x.FilterText == "ORDER").Einfuegen);
        }
        finally { SqlKontext.Setzen("schule"); }
    }

    [Fact]
    public async Task Vorschlag_setzt_Namen_mit_Leerzeichen_in_Backticks()
    {
        SqlKontext.Setzen("CREATE TABLE \"Mein Ding\" (\"a b\" INTEGER, c INTEGER);");
        try
        {
            var liste = await Vervollstaendigung.Standard.VorschlaegeAsync("", 0);
            Assert.Equal("`Mein Ding`", liste!.Vorschlaege.Single(x => x.FilterText == "Mein Ding").Einfuegen);
            Assert.Equal("`a b`", liste.Vorschlaege.Single(x => x.FilterText == "a b").Einfuegen);
            Assert.Equal("c", liste.Vorschlaege.Single(x => x.FilterText == "c").Einfuegen);
        }
        finally { SqlKontext.Setzen("schule"); }
    }

    [Fact]
    public void Kein_Kurs_und_keine_Aufgabe_nutzt_Nordwind()
    {
        var kurs = KursLader.Laden();
        Assert.All(kurs.Lektionen, l => Assert.False(BeispielDatenbanken.IstNordwind(l.Datenbank), l.Id));
        foreach (var a in kurs.Lektionen.SelectMany(l => l.Aufgaben))
            Assert.All(a.Tests, t => Assert.DoesNotContain("nordwind", t.Vorbereitung ?? "", StringComparison.OrdinalIgnoreCase));
        foreach (var a in FreieAufgabenLader.Laden().Alle)
            Assert.All(a.Tests, t => Assert.DoesNotContain("nordwind", t.Vorbereitung ?? "", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("""{"SpielwieseDatenbank":"nordwind"}""", "nordwind")]
    [InlineData("""{"SpielwieseDatenbank":" Nordwind "}""", "nordwind")]
    [InlineData("""{"SpielwieseDatenbank":"shop"}""", "shop")]
    [InlineData("""{"SpielwieseDatenbank":""}""", "")]
    [InlineData("""{"SpielwieseDatenbank":"gibt_es_nicht"}""", "schule")]
    [InlineData("""{"SpielwieseDatenbank":null}""", "schule")]
    [InlineData("""{}""", "schule")]
    public void Auswahl_wird_gemerkt_und_ungueltiges_wird_ersetzt(string json, string erwartet) =>
        Assert.Equal(erwartet, Fortschritt.AusJson(json).SpielwieseDatenbank);

    [Fact]
    public void Auswahl_ueberlebt_Speichern_und_Laden()
    {
        var f = Fortschritt.AusJson("""{"SpielwieseDatenbank":"nordwind"}""");
        string json = System.Text.Json.JsonSerializer.Serialize(f);
        Assert.Equal("nordwind", Fortschritt.AusJson(json).SpielwieseDatenbank);
    }
}
