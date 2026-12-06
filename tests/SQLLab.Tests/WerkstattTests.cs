using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Dauerhafte Werkstatt-Datenbank, getrennt von den flüchtigen Lernläufen.</summary>
public class WerkstattTests : IDisposable
{
    readonly string ordner = Path.Combine(Path.GetTempPath(), "sqllab-werkstatt-" + Guid.NewGuid().ToString("N"));

    public WerkstattTests() => Directory.CreateDirectory(ordner);

    public void Dispose()
    {
        try { Directory.Delete(ordner, true); } catch { /* Datei noch kurz gesperrt */ }
    }

    string Pfad(string name) => Path.Combine(ordner, name);

    [Fact]
    public void Anlegen_Einfuegen_Abfragen_und_erneutes_Oeffnen_behaelt_die_Daten()
    {
        string datei = Pfad("ablauf.sqlite");
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
        {
            var anlegen = db.Ausfuehren("CREATE TABLE person (id INTEGER PRIMARY KEY, name TEXT NOT NULL)", default, TimeSpan.FromSeconds(5));
            Assert.Equal(Ausgang.Erfolg, anlegen.Ausgang);
        }
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
        {
            var ein = db.Ausfuehren("INSERT INTO person (id, name) VALUES (1, 'Ada')", default, TimeSpan.FromSeconds(5));
            Assert.Equal(Ausgang.Erfolg, ein.Ausgang);
        }
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
        {
            var lesen = db.Ausfuehren("SELECT name FROM person", default, TimeSpan.FromSeconds(5));
            Assert.Equal(Ausgang.Erfolg, lesen.Ausgang);
            Assert.Equal("Ada", Assert.Single(Assert.Single(lesen.Tabelle!.Zeilen)));
        }
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
        {
            var nochmal = db.Ausfuehren("SELECT name FROM person", default, TimeSpan.FromSeconds(5));
            Assert.Equal("Ada", Assert.Single(Assert.Single(nochmal.Tabelle!.Zeilen)));
        }
    }

    [Fact]
    public void Lernlauf_sieht_die_Werkstatt_nicht_und_eine_Kopie_aendert_das_Beispiel_nicht()
    {
        string datei = Pfad("kopie.sqlite");
        var vorher = SqlMotor.FuehreAus("schule", "SELECT COUNT(*) AS n FROM schueler", null, default, TimeSpan.FromSeconds(5));
        Assert.Equal(Ausgang.Erfolg, vorher.Ausgang);
        string anzahl = Assert.Single(Assert.Single(vorher.Tabelle!.Zeilen))!;

        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
        {
            var kopie = db.InhaltErsetzen(BeispielDatenbanken.Sql("schule"));
            Assert.Equal(Ausgang.Erfolg, kopie.Ausgang);
            var weg = db.Ausfuehren("UPDATE klasse SET name = 'WerkstattKopie' WHERE id = 1", default, TimeSpan.FromSeconds(5));
            Assert.Equal(Ausgang.Erfolg, weg.Ausgang);
            var inDatei = db.Ausfuehren("SELECT name FROM klasse WHERE id = 1", default, TimeSpan.FromSeconds(5));
            Assert.Equal("WerkstattKopie", Assert.Single(Assert.Single(inDatei.Tabelle!.Zeilen)));
        }

        var fremd = SqlMotor.FuehreAus("", "SELECT name FROM person", null, default, TimeSpan.FromSeconds(5));
        Assert.NotEqual(Ausgang.Erfolg, fremd.Ausgang);

        var nachher = SqlMotor.FuehreAus("schule", "SELECT COUNT(*) AS n FROM schueler", null, default, TimeSpan.FromSeconds(5));
        Assert.Equal(anzahl, Assert.Single(Assert.Single(nachher.Tabelle!.Zeilen)));
        var name = SqlMotor.FuehreAus("schule", "SELECT name FROM klasse WHERE id = 1", null, default, TimeSpan.FromSeconds(5));
        Assert.Equal("7a", Assert.Single(Assert.Single(name.Tabelle!.Zeilen)));
    }

    [Fact]
    public void Transaktion_bleibt_offen_und_Rollback_nimmt_sie_zurueck()
    {
        using var db = SqlMotor.DauerDatenbank.Oeffnen(Pfad("tx.sqlite"));
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("CREATE TABLE t (id INTEGER)", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("BEGIN", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("INSERT INTO t VALUES (1)", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.True(db.TransaktionOffen);
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("ROLLBACK", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.False(db.TransaktionOffen);
        var leer = db.Ausfuehren("SELECT COUNT(*) AS n FROM t", default, TimeSpan.FromSeconds(5));
        Assert.Equal("0", Assert.Single(Assert.Single(leer.Tabelle!.Zeilen)));

        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("BEGIN", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("INSERT INTO t VALUES (2)", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("COMMIT", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.False(db.TransaktionOffen);
        var da = db.Ausfuehren("SELECT id FROM t", default, TimeSpan.FromSeconds(5));
        Assert.Equal("2", Assert.Single(Assert.Single(da.Tabelle!.Zeilen)));
    }

    [Fact]
    public void Anfang_stellt_den_Stand_beim_Anlegen_wieder_her()
    {
        string datei = Pfad("anfang.sqlite");
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
        {
            Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("CREATE TABLE t (id INTEGER)", default, TimeSpan.FromSeconds(5)).Ausgang);
            db.AufAnfang();
            Assert.Empty(db.Schema());
        }
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(datei))
            Assert.Empty(db.Schema());
    }

    [Fact]
    public void Abbruch_auf_derselben_Datei_blockiert_die_naechste_Abfrage_nicht()
    {
        using var db = SqlMotor.DauerDatenbank.Oeffnen(Pfad("stopp.sqlite"));
        using var cts = new CancellationTokenSource();
        using var timer = new Timer(_ => cts.Cancel(), null, 80, Timeout.Infinite);
        var lauf = db.Ausfuehren(
            "WITH RECURSIVE c(x) AS (SELECT 1 UNION ALL SELECT x + 1 FROM c) SELECT max(x) FROM c",
            cts.Token, TimeSpan.FromSeconds(30));
        Assert.Equal(Ausgang.Abgebrochen, lauf.Ausgang);
        var danach = db.Ausfuehren("SELECT 1 AS a", default, TimeSpan.FromSeconds(3));
        Assert.Equal(Ausgang.Erfolg, danach.Ausgang);
        Assert.Equal("1", Assert.Single(Assert.Single(danach.Tabelle!.Zeilen)));
    }

    [Fact]
    public void Attach_in_der_Datei_bleibt_verboten()
    {
        using var db = SqlMotor.DauerDatenbank.Oeffnen(Pfad("sicher.sqlite"));
        var r = db.Ausfuehren("ATTACH DATABASE ':memory:' AS extra", default, TimeSpan.FromSeconds(5));
        Assert.NotEqual(Ausgang.Erfolg, r.Ausgang);
    }

    [Fact]
    public void Sicherung_behaelt_den_Stand_vor_dem_Ersetzen()
    {
        using var db = SqlMotor.DauerDatenbank.Oeffnen(Pfad("sicherungsquelle.sqlite"));
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("CREATE TABLE person (id INTEGER PRIMARY KEY, name TEXT)", default, TimeSpan.FromSeconds(5)).Ausgang);
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("INSERT INTO person VALUES (1, 'Ada')", default, TimeSpan.FromSeconds(5)).Ausgang);
        string sicherung = db.SicherungSchreiben();
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("DELETE FROM person", default, TimeSpan.FromSeconds(5)).Ausgang);

        using var alt = SqlMotor.DauerDatenbank.Oeffnen(sicherung);
        var name = alt.Ausfuehren("SELECT name FROM person", default, TimeSpan.FromSeconds(5));
        Assert.Equal("Ada", Assert.Single(Assert.Single(name.Tabelle!.Zeilen)));
    }

    [Fact]
    public void Sql_Dump_rundlauf_unterscheidet_NULL_und_leeren_Text()
    {
        string dump;
        using (var db = SqlMotor.DauerDatenbank.Oeffnen(Pfad("dump.sqlite")))
        {
            Assert.Equal(Ausgang.Erfolg, db.Ausfuehren(
                "CREATE TABLE person (id INTEGER PRIMARY KEY, name TEXT)", default, TimeSpan.FromSeconds(5)).Ausgang);
            Assert.Equal(Ausgang.Erfolg, db.Ausfuehren(
                "INSERT INTO person VALUES (1, 'Ada'), (2, NULL), (3, '')", default, TimeSpan.FromSeconds(5)).Ausgang);
            dump = db.AlsSql();
        }
        Assert.Contains("NULL", dump);
        Assert.Contains("''", dump);

        using var neu = SqlMotor.DauerDatenbank.Oeffnen(Pfad("dump-neu.sqlite"));
        Assert.Equal(Ausgang.Erfolg, neu.Ausfuehren(dump, default, TimeSpan.FromSeconds(5)).Ausgang);
        var zeilen = neu.Ausfuehren("SELECT name FROM person ORDER BY id", default, TimeSpan.FromSeconds(5)).Tabelle!.Zeilen;
        Assert.Equal("Ada", zeilen[0][0]);
        Assert.Null(zeilen[1][0]);
        Assert.Equal("", zeilen[2][0]);
    }

    [Fact]
    public void Dateiuebernahme_aendert_die_Quelle_nicht()
    {
        string quelle = Pfad("quelle.sqlite");
        using (var q = SqlMotor.DauerDatenbank.Oeffnen(quelle))
        {
            Assert.Equal(Ausgang.Erfolg, q.Ausfuehren("CREATE TABLE t (id INTEGER PRIMARY KEY, name TEXT)", default, TimeSpan.FromSeconds(5)).Ausgang);
            Assert.Equal(Ausgang.Erfolg, q.Ausfuehren("INSERT INTO t VALUES (1, 'Quelle')", default, TimeSpan.FromSeconds(5)).Ausgang);
        }
        using (var ziel = SqlMotor.DauerDatenbank.Oeffnen(Pfad("ziel.sqlite")))
        {
            Assert.Equal(Ausgang.Erfolg, ziel.Ausfuehren("CREATE TABLE andere (id INTEGER)", default, TimeSpan.FromSeconds(5)).Ausgang);
            ziel.DateiUebernehmen(quelle);
            var name = ziel.Ausfuehren("SELECT name FROM t", default, TimeSpan.FromSeconds(5));
            Assert.Equal("Quelle", Assert.Single(Assert.Single(name.Tabelle!.Zeilen)));
            Assert.DoesNotContain(ziel.Schema(), t => t.Name == "andere");
        }
        using var nochmal = SqlMotor.DauerDatenbank.Oeffnen(quelle);
        var bleibt = nochmal.Ausfuehren("SELECT name FROM t ORDER BY id", default, TimeSpan.FromSeconds(5));
        Assert.Equal("Quelle", Assert.Single(Assert.Single(bleibt.Tabelle!.Zeilen)));
        Assert.Equal(Ausgang.Erfolg, nochmal.Ausfuehren("INSERT INTO t VALUES (2, 'Bleibt')", default, TimeSpan.FromSeconds(5)).Ausgang);
    }

    [Fact]
    public void Katalog_nennt_Sicht_Index_und_Trigger()
    {
        using var db = SqlMotor.DauerDatenbank.Oeffnen(Pfad("katalog.sqlite"));
        Assert.Equal(Ausgang.Erfolg, db.Ausfuehren("""
            CREATE TABLE t (id INTEGER PRIMARY KEY, name TEXT);
            CREATE INDEX ix_t_name ON t(name);
            CREATE VIEW v AS SELECT id, name FROM t;
            CREATE TRIGGER tr AFTER INSERT ON t BEGIN SELECT 1; END;
            """, default, TimeSpan.FromSeconds(5)).Ausgang);
        var katalog = db.Katalog();
        Assert.Contains(katalog.Tabellen, t => t.Name == "t");
        Assert.Contains(katalog.Objekte, o => o.Art == "index" && o.Name == "ix_t_name" && o.Tabelle == "t");
        Assert.Contains(katalog.Objekte, o => o.Art == "view" && o.Name == "v");
        Assert.Contains(katalog.Objekte, o => o.Art == "trigger" && o.Name == "tr" && o.Tabelle == "t");
    }

    [Fact]
    public void Fehlende_Schreibstelle_meldet_den_Ordner()
    {
        string datei = Pfad("keine-stelle");
        File.WriteAllText(datei, "das ist eine Datei");
        var ex = Assert.ThrowsAny<IOException>(() => SqlMotor.DauerDatenbank.Oeffnen(Path.Combine(datei, "werkstatt.sqlite")));
        Assert.Contains("nicht beschreibbar", ex.Message);
    }

    [Fact]
    public void Csv_unterscheidet_NULL_leeren_Text_und_das_Wort_NULL()
    {
        var tabelle = new SqlTabelle
        {
            Spalten = new List<string> { "name" },
            Zeilen = new List<string?[]> { new string?[] { null }, new string?[] { "" }, new string?[] { "NULL" }, new string?[] { "Ada;B" } },
        };
        string csv = SqlMotor.AlsCsv(tabelle);
        Assert.Equal("name\r\nNULL\r\n\"\"\r\n\"NULL\"\r\n\"Ada;B\"\r\n", csv.Replace("\n", "\r\n").Replace("\r\r\n", "\r\n"));
    }
}
