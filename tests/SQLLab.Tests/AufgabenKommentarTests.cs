using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Die aktuelle Aufgabe als SQL-Kommentar oben im Editor: umbrechen statt abschneiden, nie den Code darunter anfassen.</summary>
public class AufgabenKommentarTests
{
    static readonly Kurs Kurs = KursLader.Laden();

    static IEnumerable<Aufgabe> AlleAufgaben() =>
        Kurs.Lektionen.SelectMany(l => l.Aufgaben).Concat(FreieAufgabenLader.Laden().Alle);

    [Fact]
    public void Kopf_wie_im_Bild()
    {
        string kopf = AufgabenKommentar.Bauen(2, "Zeige alle Artikel (Artikelname, Einzelpreis), die mehr als 50 kosten – der teuerste zuerst.", 120);
        Assert.Equal("-- Aufgabe 2: Zeige alle Artikel (Artikelname, Einzelpreis), die mehr als 50 kosten – der teuerste zuerst.\n", kopf);
        Assert.Equal(kopf + "\n", AufgabenKommentar.Voranstellen(kopf, ""));
    }

    [Fact]
    public void Lange_Texte_werden_umgebrochen_und_nicht_abgeschnitten()
    {
        string text = string.Join(" ", Enumerable.Range(1, 60).Select(i => "Wort" + i));
        string kopf = AufgabenKommentar.Bauen(7, text, 50);
        var zeilen = kopf.TrimEnd('\n').Split('\n');
        Assert.True(zeilen.Length > 3);
        Assert.All(zeilen, z => Assert.True(z.Length <= 50, z));
        Assert.All(zeilen, z => Assert.StartsWith("--", z));
        Assert.StartsWith("-- Aufgabe 7: Wort1 ", zeilen[0]);
        Assert.All(zeilen.Skip(1), z => Assert.StartsWith("--" + new string(' ', 1 + "Aufgabe 7: ".Length), z));
        string zusammen = string.Join(" ", zeilen.Select(z => z[2..].Replace("Aufgabe 7:", "").Trim()));
        Assert.Equal(text, zusammen);
    }

    [Fact]
    public void Ueberlange_Woerter_bleiben_ganz()
    {
        string wort = new string('x', 200);
        string kopf = AufgabenKommentar.Bauen(1, "Kurz " + wort + " Ende", 60);
        Assert.Contains(wort, kopf);
        Assert.Contains("Ende", kopf);
    }

    [Fact]
    public void Ausgabeblock_und_Markdown_stehen_nicht_im_Kommentar()
    {
        string text = "Zeige **Name** und `preis` aller Artikel.\n\n```ausgabe\nname | preis\n-----+------\nA    | 1\n```\n\nBeim Prüfen wird dieselbe Frage noch mit anderen Zeilen gestellt.";
        Assert.Equal(new[] { "Zeige Name und preis aller Artikel." }, AufgabenKommentar.Absaetze(text));
        string kopf = AufgabenKommentar.Bauen(3, text);
        Assert.DoesNotContain("|", kopf);
        Assert.DoesNotContain("**", kopf);
        Assert.Equal(1, kopf.Count(c => c == '\n'));
    }

    [Fact]
    public void Mehrere_Absaetze_mit_leerer_Kommentarzeile()
    {
        string kopf = AufgabenKommentar.Bauen(4, "Erster Satz.\n\nZweiter Satz.");
        Assert.Equal("-- Aufgabe 4: Erster Satz.\n--\n--            Zweiter Satz.\n", kopf);
    }

    [Theory]
    [InlineData("")]
    [InlineData("SELECT 1;\n")]
    [InlineData("\nSELECT 1;")]
    [InlineData("-- meine Notiz\nSELECT *\nFROM kunde;\n\n\n")]
    [InlineData("\n")]
    public void Kopf_drauf_und_wieder_runter_laesst_den_Code_gleich(string rumpf)
    {
        string kopf = AufgabenKommentar.Bauen(5, "Zeige alle Kunden aus Detmold, sortiert nach dem Namen.", 44);
        string imEditor = AufgabenKommentar.Voranstellen(kopf, rumpf);
        Assert.StartsWith(kopf, imEditor);
        Assert.Equal(rumpf, AufgabenKommentar.Entfernen(imEditor, kopf));
        // Auch mit Windows-Zeilenenden (Enter im Editor) bleibt der Code darunter erhalten.
        string windows = imEditor.Replace("\n", "\r\n");
        Assert.Equal(rumpf.Replace("\n", "\r\n"), AufgabenKommentar.Entfernen(windows, kopf));
    }

    [Fact]
    public void Doppelt_voranstellen_ergibt_nur_einen_Kopf()
    {
        string kopf = AufgabenKommentar.Bauen(1, "Zeige alle Schüler.");
        string einmal = AufgabenKommentar.Voranstellen(kopf, "SELECT 1;");
        Assert.Equal(einmal, AufgabenKommentar.Voranstellen(kopf, einmal));
    }

    [Fact]
    public void Neue_Aufgabe_ersetzt_nur_den_alten_Kopf()
    {
        string alt = AufgabenKommentar.Bauen(1, "Alte Aufgabe mit etwas mehr Text, damit sie umbricht und zwei Zeilen hat.", 40);
        string neu = AufgabenKommentar.Bauen(2, "Neue Aufgabe.");
        string imEditor = AufgabenKommentar.Voranstellen(alt, "SELECT name\nFROM kunde;");
        // Der alte Kopf wird über das Muster „-- Aufgabe N:“ erkannt, auch wenn er nicht mehr der aktuelle ist.
        Assert.Equal("SELECT name\nFROM kunde;", AufgabenKommentar.Entfernen(imEditor, neu));
        Assert.Equal(neu + "\nSELECT name\nFROM kunde;", AufgabenKommentar.Voranstellen(neu, imEditor));
    }

    [Fact]
    public void Eigener_Code_unter_dem_veraenderten_Kopf_bleibt()
    {
        string kopf = AufgabenKommentar.Bauen(3, "Zeige alle Artikel.");
        string imEditor = "-- Aufgabe 3: Zeige alle Artikel. (meine Ergänzung)\nSELECT * FROM artikel;";
        Assert.Equal("SELECT * FROM artikel;", AufgabenKommentar.Entfernen(imEditor, kopf));
        Assert.Contains("SELECT * FROM artikel;", AufgabenKommentar.Ausblenden(imEditor, kopf));
    }

    [Fact]
    public void Ohne_Aufgabe_bleibt_alles_wie_es_ist()
    {
        string code = "-- Aufgabe 1: eigene Notiz in der Spielwiese\nSELECT 1;";
        Assert.Equal(code, AufgabenKommentar.Entfernen(code, ""));
        Assert.Equal(code, AufgabenKommentar.Ausblenden(code, ""));
        Assert.Equal(code, AufgabenKommentar.Voranstellen("", code));
        Assert.Equal("", AufgabenKommentar.Bauen(1, ""));
    }

    [Fact]
    public void Ausblenden_behaelt_die_Zeilennummern()
    {
        string kopf = AufgabenKommentar.Bauen(2, string.Join(" ", Enumerable.Repeat("lang", 40)), 40);
        string imEditor = AufgabenKommentar.Voranstellen(kopf, "SELECT x FROM gibtsnicht;");
        string lauf = AufgabenKommentar.Ausblenden(imEditor, kopf);
        Assert.Equal(imEditor.Count(c => c == '\n'), lauf.Count(c => c == '\n'));
        Assert.DoesNotContain("--", lauf);
        Assert.EndsWith("SELECT x FROM gibtsnicht;", lauf);
        Assert.Equal(kopf.Count(c => c == '\n'), AufgabenKommentar.KopfZeilen(imEditor, kopf));
    }

    [Fact]
    public async Task Fehlerzeile_zeigt_trotz_Kopf_auf_die_richtige_Editorzeile()
    {
        string kopf = AufgabenKommentar.Bauen(2, "Zeige die Namen.");
        string imEditor = AufgabenKommentar.Voranstellen(kopf, "SELECT name\nFROM gibtsnicht;");
        var r = await CodeAusfuehrer.AusfuehrenAsync(AufgabenKommentar.Ausblenden(imEditor, kopf), new Laufoptionen { Vorbereitung = "shop" });
        Assert.NotEqual(Ausgang.Erfolg, r.Ausgang);
        int zeileImEditor = imEditor.Split('\n').ToList().FindIndex(z => z.Contains("gibtsnicht")) + 1;
        int? gemeldet = r.FehlerZeile ?? r.Meldungen.FirstOrDefault()?.Zeile;
        Assert.True(gemeldet == zeileImEditor || gemeldet == zeileImEditor - 1, $"gemeldet {gemeldet}, erwartet {zeileImEditor}");
    }

    [Fact]
    public void Jede_Aufgabe_hat_einen_Kopf_ohne_Ausgabetabelle()
    {
        foreach (var a in AlleAufgaben())
        {
            string kopf = AufgabenKommentar.Bauen(1, a.Aufgabentext, 72);
            Assert.False(string.IsNullOrWhiteSpace(kopf), a.Id);
            foreach (string zeile in kopf.TrimEnd('\n').Split('\n'))
            {
                Assert.StartsWith("--", zeile);
                // Umgebrochen wird an Wortgrenzen; nur ein einzelnes überlanges Wort darf über den Rand gehen.
                if (zeile.Length > 72) Assert.DoesNotContain(' ', zeile.Trim().Split(' ', 4).Last().Trim());
            }
            // Jedes Wort der Aufgabe steht im Kommentar (nichts abgeschnitten).
            foreach (string absatz in AufgabenKommentar.Absaetze(a.Aufgabentext))
                foreach (string wort in absatz.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    Assert.Contains(wort, kopf);
        }
    }

    [Fact]
    public async Task Musterloesungen_bestehen_auch_mit_Kopf_darueber()
    {
        var fehler = new List<string>();
        foreach (var a in AlleAufgaben())
        {
            string kopf = AufgabenKommentar.Bauen(1, a.Aufgabentext, 60);
            string imEditor = AufgabenKommentar.Voranstellen(kopf, a.Loesung);
            var r = await AufgabenPruefer.PruefenAsync(a, AufgabenKommentar.Ausblenden(imEditor, kopf));
            if (!r.Bestanden) fehler.Add(a.Id + ": " + r.Titel);
            Assert.Equal(a.Loesung, AufgabenKommentar.Entfernen(imEditor, kopf));
        }
        Assert.Empty(fehler);
    }

    [Fact]
    public async Task Startcode_mit_Kopf_loest_keine_Aufgabe()
    {
        foreach (var a in AlleAufgaben().Take(40))
        {
            string kopf = AufgabenKommentar.Bauen(1, a.Aufgabentext);
            var r = await AufgabenPruefer.PruefenAsync(a, AufgabenKommentar.Ausblenden(AufgabenKommentar.Voranstellen(kopf, ""), kopf));
            Assert.False(r.Bestanden, a.Id);
        }
    }
}
