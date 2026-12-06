using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Die SQL-Ausführung: Ergebnistabelle, Fehler, Reihenfolge, Prüf-Abfrage, Zeitlimit, Abbruch.</summary>
public class MotorTests
{
    [Fact]
    public async Task Select_liefert_eine_Tabelle()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT 'Hallo' AS gruss\n");
        Assert.Equal(Ausgang.Erfolg, r.Ausgang);
        Assert.NotNull(r.Tabelle);
        Assert.Equal("gruss", Assert.Single(r.Tabelle!.Spalten));
        Assert.Equal("Hallo", Assert.Single(Assert.Single(r.Tabelle.Zeilen)));
        Assert.Equal("1 Zeile", r.Kurz);
    }

    [Fact]
    public async Task Kommentar_ist_kein_Fehler_und_liefert_kein_Ergebnis()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("-- Schreib hier deine Abfrage\n");
        Assert.Equal(Ausgang.Erfolg, r.Ausgang);
        Assert.True(r.Tabelle == null || !r.Tabelle.HatSpalten);
    }

    [Fact]
    public async Task Syntaxfehler_nennt_die_Zeile()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT 1 AS a\nSELECT FROM\n");
        Assert.Equal(Ausgang.Kompilierfehler, r.Ausgang);
        Assert.Equal(2, r.FehlerZeile);
    }

    [Fact]
    public async Task Unbekannte_Tabelle_ist_ein_Laufzeitfehler()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT * FROM gibt_es_nicht\n");
        Assert.Equal(Ausgang.Laufzeitfehler, r.Ausgang);
        Assert.False(string.IsNullOrWhiteSpace(r.FehlerText));
    }

    [Fact]
    public async Task Beispieldatenbank_wird_vorbereitet()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync(
            "SELECT vorname FROM schueler WHERE klasse_id IS NULL\n",
            new Laufoptionen { Vorbereitung = "schule" });
        Assert.Equal(Ausgang.Erfolg, r.Ausgang);
        Assert.Equal("Noel", Assert.Single(Assert.Single(r.Tabelle!.Zeilen)));
    }

    [Fact]
    public async Task Order_By_verlangt_die_Reihenfolge_ein_Multiset_nicht()
    {
        var geordnet = AufgabeMit("SELECT vorname FROM schueler ORDER BY vorname\n", geordnet: true, new[]
        {
            "Ayla", "Eli", "Jonas", "Lena", "Mara", "Noel", "Tim",
        });
        Assert.True((await AufgabenPruefer.PruefenAsync(geordnet, geordnet.Loesung)).Bestanden);
        Assert.False((await AufgabenPruefer.PruefenAsync(geordnet, "SELECT vorname FROM schueler\n")).Bestanden);

        var menge = AufgabeMit("SELECT vorname FROM schueler\n", geordnet: false, new[]
        {
            "Lena", "Tim", "Ayla", "Jonas", "Mara", "Eli", "Noel",
        });
        Assert.True((await AufgabenPruefer.PruefenAsync(menge, "SELECT vorname FROM schueler ORDER BY vorname DESC\n")).Bestanden);
    }

    [Fact]
    public async Task Probe_sieht_die_Aenderung_und_eine_feste_Zahl_scheitert()
    {
        var a = new Aufgabe
        {
            Loesung = "INSERT INTO klasse (id, name, raum) VALUES (4, '9b', 'R30')\n",
            Tests =
            {
                new Testfall
                {
                    Vorbereitung = "schule",
                    Probe = "SELECT name FROM klasse WHERE id = 4",
                    Spalten = { "name" },
                    Zeilen = { new() { "9b" } },
                },
            },
        };
        Assert.True((await AufgabenPruefer.PruefenAsync(a, a.Loesung)).Bestanden);
        var fest = await AufgabenPruefer.PruefenAsync(a, "SELECT '9b' AS name\n");
        Assert.False(fest.Bestanden);
    }

    [Fact]
    public async Task Zu_viele_Zeilen_werden_gestoppt()
    {
        var r = await CodeAusfuehrer.AusfuehrenAsync(
            "WITH RECURSIVE c(x) AS (SELECT 1 UNION ALL SELECT x + 1 FROM c LIMIT 20000) SELECT x FROM c\n",
            new Laufoptionen { Zeitlimit = TimeSpan.FromSeconds(5) });
        Assert.Equal(Ausgang.ZuVielAusgabe, r.Ausgang);
    }

    [Fact]
    public async Task Abbruch_vor_dem_Start_stoppt()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var r = await CodeAusfuehrer.AusfuehrenAsync("SELECT 1 AS a\n", new Laufoptionen { Abbruch = cts.Token });
        Assert.Equal(Ausgang.Abgebrochen, r.Ausgang);
    }

    static Aufgabe AufgabeMit(string loesung, bool geordnet, string[] vornamen) => new()
    {
        Loesung = loesung,
        Tests =
        {
            new Testfall
            {
                Vorbereitung = "schule",
                Geordnet = geordnet,
                Spalten = { "vorname" },
                Zeilen = vornamen.Select(v => new List<string?> { v }).ToList(),
            },
        },
    };
}
