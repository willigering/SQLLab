using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

public class SqlWerkbankTests : IDisposable
{
    readonly string ordner = Path.Combine(Path.GetTempPath(), "sqllab-werkbank-" + Guid.NewGuid().ToString("N"));

    public SqlWerkbankTests() => Directory.CreateDirectory(ordner);
    public void Dispose() { try { Directory.Delete(ordner, true); } catch { } }

    [Fact]
    public void Katalog_erzeugt_Abfrage_Einfuegen_und_Create()
    {
        var t = SqlMotor.Katalog("""
            CREATE TABLE person (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL
            );
            """).Tabellen.Single();
        Assert.Contains("\"name\"", SqlWerkbank.SelectAlles(t));
        Assert.Contains("FROM \"person\"", SqlWerkbank.SelectAlles(t));
        string insert = SqlWerkbank.InsertVorlage(t);
        Assert.Contains("INSERT INTO \"person\"", insert);
        Assert.Contains("NULL", insert);
        Assert.Contains("''", insert);
        Assert.Contains("CREATE TABLE", SqlWerkbank.CreateAnzeigen(t));
        Assert.Contains("person", SqlWerkbank.CreateAnzeigen(t));
    }

    [Fact]
    public void Umbau_behaelt_vorhandene_Zeilen()
    {
        using var db = SqlMotor.DauerDatenbank.Oeffnen(Path.Combine(ordner, "t.sqlite"));
        var anlegen = db.Ausfuehren("""
            CREATE TABLE person (id INTEGER PRIMARY KEY, name TEXT NOT NULL);
            INSERT INTO person (id, name) VALUES (1, 'Ada');
            """, CancellationToken.None, TimeSpan.FromSeconds(5));
        Assert.Equal(Ausgang.Erfolg, anlegen.Ausgang);
        var alt = SqlWerkbank.AusTabelle(db.Katalog().Tabellen.Single(t => t.Name == "person"));
        var neu = new TabellenEntwurf("person", new[]
        {
            alt.Spalten[0],
            alt.Spalten[1] with { Name = "titel", BisherigerName = "name" },
            new SpaltenEntwurf("aktiv", "INTEGER", true, false, false, null, null),
        });
        string sql = SqlWerkbank.UmbauSql(alt, neu);
        Assert.Contains("CREATE TABLE", sql);
        Assert.Contains("DROP TABLE", sql);
        Assert.Contains("Platzhalter", sql);
        var umbau = db.Ausfuehren(sql, CancellationToken.None, TimeSpan.FromSeconds(5));
        Assert.Equal(Ausgang.Erfolg, umbau.Ausgang);
        var lese = db.Ausfuehren("SELECT titel, aktiv FROM person;", CancellationToken.None, TimeSpan.FromSeconds(5));
        Assert.Equal(Ausgang.Erfolg, lese.Ausgang);
        Assert.Equal("Ada", lese.Tabelle!.Zeilen[0][0]);
        Assert.Equal("0", lese.Tabelle.Zeilen[0][1]);
    }

    [Fact]
    public void Kraehenfuss_nur_wenn_der_Verweis_ihn_hergibt()
    {
        var katalog = SqlMotor.Katalog("""
            CREATE TABLE eltern (id INTEGER PRIMARY KEY, name TEXT);
            CREATE TABLE kind (
              id INTEGER PRIMARY KEY,
              eltern_id INTEGER NOT NULL,
              FOREIGN KEY (eltern_id) REFERENCES eltern(id)
            );
            CREATE TABLE pass (
              id INTEGER PRIMARY KEY,
              eltern_id INTEGER UNIQUE,
              FOREIGN KEY (eltern_id) REFERENCES eltern(id)
            );
            CREATE TABLE notiz (id INTEGER PRIMARY KEY, eltern_id INTEGER);
            """);
        var kanten = SqlWerkbank.Beziehungen(katalog.Tabellen);
        var kind = Assert.Single(kanten, k => k.VonTabelle == "kind");
        Assert.True(kind.Viele);
        Assert.True(kind.Pflicht);
        var pass = Assert.Single(kanten, k => k.VonTabelle == "pass");
        Assert.False(pass.Viele);
        Assert.False(pass.Pflicht);
        Assert.DoesNotContain(kanten, k => k.VonTabelle == "notiz");
        string svg = SqlWerkbank.Svg(katalog.Tabellen);
        Assert.Contains("data-kralle=\"viele\"", svg);
        Assert.Contains("data-kralle=\"eins\"", svg);
        Assert.Contains("data-tabelle=\"eltern\"", svg);
        Assert.DoesNotContain("data-von=\"notiz\"", svg);
    }

    [Fact]
    public void Csv_und_Json_trennen_NULL_leeren_Text_und_das_Wort()
    {
        var csv = SqlWerkbank.CsvLesen("name\nNULL\n\"\"\n\"NULL\"\n\"Ada;B\"\n");
        Assert.Equal(new[] { "name" }, csv.Spalten);
        Assert.Null(csv.Zeilen[0][0]);
        Assert.Equal("", csv.Zeilen[1][0]);
        Assert.Equal("NULL", csv.Zeilen[2][0]);
        Assert.Equal("Ada;B", csv.Zeilen[3][0]);
        string insert = SqlWerkbank.InsertAusCsv("person", csv, new Dictionary<string, string> { ["name"] = "name" });
        Assert.Contains("NULL", insert);
        Assert.Contains("''", insert);
        Assert.Contains("'NULL'", insert);
        Assert.Contains("'Ada;B'", insert);

        var tabelle = new SqlTabelle
        {
            Spalten = { "name" },
            Zeilen = { new string?[] { null }, new string?[] { "" }, new string?[] { "NULL" } },
            Typen = { new[] { SqlTyp.Null }, new[] { SqlTyp.Text }, new[] { SqlTyp.Text } },
        };
        Assert.Equal("[{\"name\":null},{\"name\":\"\"},{\"name\":\"NULL\"}]", SqlWerkbank.AlsJson(tabelle));
        Assert.True(SqlWerkbank.Zelle(null).IstNull);
        Assert.True(SqlWerkbank.Zelle("").IstLeer);
        Assert.Equal("NULL", SqlWerkbank.Zelle("NULL").Text);
        Assert.False(SqlWerkbank.Zelle("NULL").IstNull);
    }

    [Fact]
    public void Struktur_enthaelt_die_Tabelle_und_keine_Zeilen()
    {
        var katalog = SqlMotor.Katalog("""
            CREATE TABLE person (id INTEGER PRIMARY KEY, name TEXT);
            INSERT INTO person (id, name) VALUES (1, 'Ada');
            CREATE VIEW namen AS SELECT name FROM person;
            """);
        string sql = SqlWerkbank.StrukturSql(katalog.Tabellen, katalog.Objekte);
        Assert.Contains("CREATE TABLE", sql);
        Assert.Contains("CREATE VIEW", sql);
        Assert.DoesNotContain("INSERT", sql);
    }

    [Fact]
    public void Format_und_cursor_anfassen_keine_Texte()
    {
        string form = SqlWerkbank.Formatieren("select 'select' from t where id = 1");
        Assert.Contains("SELECT", form);
        Assert.Contains("'select'", form);
        Assert.Contains("\nFROM", form);
        Assert.Contains("\nWHERE", form);
        string sql = "SELECT 1;\nSELECT 2;\n";
        string zweite = SqlWerkbank.AnweisungBei(sql, sql.IndexOf("SELECT 2", StringComparison.Ordinal));
        Assert.Contains("2", zweite);
        Assert.DoesNotContain("SELECT 1", zweite);
    }

    [Fact]
    public void Noten_folgen_den_Schwellen_und_die_Ziehung_ist_stabil()
    {
        Assert.Equal("sehr gut", Pruefungssimulation.Note(92, 100));
        Assert.Equal("gut", Pruefungssimulation.Note(91, 100));
        Assert.Equal("gut", Pruefungssimulation.Note(81, 100));
        Assert.Equal("befriedigend", Pruefungssimulation.Note(80, 100));
        Assert.Equal("befriedigend", Pruefungssimulation.Note(67, 100));
        Assert.Equal("ausreichend", Pruefungssimulation.Note(66, 100));
        Assert.Equal("ausreichend", Pruefungssimulation.Note(50, 100));
        Assert.Equal("mangelhaft", Pruefungssimulation.Note(49, 100));
        Assert.Equal("mangelhaft", Pruefungssimulation.Note(30, 100));
        Assert.Equal("ungenügend", Pruefungssimulation.Note(29, 100));
        Assert.Contains("keine offizielle IHK-Prüfung", Pruefungssimulation.Kennzeichnung);

        var kurs = new Kurs
        {
            Lektionen = Enumerable.Range(1, 8).Select(i => new Lektion
            {
                Id = $"l{i:00}",
                Titel = "Thema " + i,
                Stufe = (i - 1) / 2 + 1,
                Aufgaben = new List<Aufgabe> { new() { Id = $"l{i:00}a1", Titel = "Aufgabe" } },
            }).ToList(),
        };
        var a = Pruefungssimulation.Ziehen(kurs, 4, 7);
        var b = Pruefungssimulation.Ziehen(kurs, 4, 7);
        Assert.Equal(4, a.Aufgaben.Count);
        Assert.Equal(a.Aufgaben.Select(x => x.AufgabenId), b.Aufgaben.Select(x => x.AufgabenId));
        Assert.Equal(a.Aufgaben.Select(x => x.AufgabenId).OrderBy(x => x, StringComparer.Ordinal), a.Aufgaben.Select(x => x.AufgabenId));
        Assert.Contains("keine offizielle IHK-Prüfung", a.Kennzeichnung);
        var schwach = Pruefungssimulation.Schwaechen(new (string, bool)[] { ("Schlüssel", false), ("Schlüssel", true), ("Sichten", true) });
        Assert.Equal("Schlüssel", Assert.Single(schwach).Thema);
    }
}
