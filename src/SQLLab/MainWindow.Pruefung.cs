using System.Windows;
using System.Windows.Controls;
using SQLLab.Engine;

namespace SQLLab;

public partial class MainWindow
{
    bool pruefungAktiv;
    PruefZettel pruefZettel;
    int pruefIndex;
    int pruefPunkte;
    readonly List<(string Thema, bool Richtig)> pruefAntworten = new();

    void SeitePruefung()
    {
        PruefenKnopf.Visibility = Visibility.Collapsed;
        SeitenKopf("Prüfungssimulation", Pruefungssimulation.Kennzeichnung + " Die Wertung macht SQLLab selbst. Musterlösung und KI bleiben während der Simulation aus.", "\uE8D7");
        if (pruefungAktiv && pruefZettel != null && pruefIndex < pruefZettel.Aufgaben.Count)
            PruefAufgabeZeigen();
        else
            PruefStartZeigen();
    }

    void PruefStartZeigen()
    {
        SeitenInhalt.Children.Add(Ui.Text("Zwanzig Aufgaben aus dem Kurs, über die Stufen verteilt. Jede richtige Antwort gibt 5 Punkte. Die Note folgt den Stufen sehr gut, gut, befriedigend, ausreichend, mangelhaft und ungenügend.", 13, "TextMittel", rand: new Thickness(0, 0, 0, 8)));
        SeitenInhalt.Children.Add(Ui.Text("Die Richtzeit steht nur zur Orientierung. Es gibt keinen Ausschuss und kein Zeugnis.", 12.5, "TextGedimmt", rand: new Thickness(0, 0, 0, 12)));
        SeitenInhalt.Children.Add(Ui.Knopf("Simulation starten", (_, _) => PruefungStarten(), true, "\uE768"));
        if (fortschritt.Pruefungen.Count == 0) return;
        SeitenInhalt.Children.Add(Ui.Text("Bisherige Simulationen", 14, "TextHell", FontWeights.SemiBold, new Thickness(0, 18, 0, 8)));
        foreach (var p in fortschritt.Pruefungen.AsEnumerable().Reverse().Take(8))
        {
            SeitenInhalt.Children.Add(Ui.Text(
                $"{p.Am.ToLocalTime():dd.MM.yyyy HH:mm} · {p.Erreicht} von {p.Maximal} · {p.Note}",
                12.5, "TextMittel", rand: new Thickness(0, 0, 0, 4)));
            SeitenInhalt.Children.Add(Ui.Text(p.Hinweis ?? Pruefungssimulation.Kennzeichnung, 11, "TextGedimmt", rand: new Thickness(0, 0, 0, 8)));
        }
    }

    void PruefungStarten()
    {
        pruefZettel = Pruefungssimulation.Ziehen(kurs, 20, Environment.TickCount);
        if (pruefZettel.Aufgaben.Count == 0)
        {
            Status("Der Kurs hat noch keine Aufgaben.", "Rot");
            return;
        }
        pruefIndex = 0;
        pruefPunkte = 0;
        pruefAntworten.Clear();
        pruefungAktiv = true;
        SeitePruefung();
    }

    void PruefAufgabeZeigen()
    {
        var eintrag = pruefZettel.Aufgaben[pruefIndex];
        var aufgabe = AufgabeNachId(eintrag.AufgabenId);
        if (aufgabe == null)
        {
            pruefIndex++;
            if (pruefIndex >= pruefZettel.Aufgaben.Count) PruefungAbschliessen();
            else PruefAufgabeZeigen();
            return;
        }
        int maximal = pruefZettel.Aufgaben.Sum(a => a.Punkte);
        SeitenInhalt.Children.Add(Ui.Text(
            $"Aufgabe {pruefIndex + 1} von {pruefZettel.Aufgaben.Count} · {eintrag.Lektionstitel} · Richtzeit {pruefZettel.Minuten} Minuten · {pruefPunkte} von {maximal} Punkten",
            12, "TextGedimmt", rand: new Thickness(0, 0, 0, 8)));
        SeitenInhalt.Children.Add(Ui.Text(aufgabe.Titel, 18, "TextHell", FontWeights.SemiBold, new Thickness(0, 0, 0, 8)));
        Ui.Markdown(SeitenInhalt, aufgabe.Aufgabentext, null);
        var leiste = new WrapPanel();
        leiste.Children.Add(Ui.Knopf("Antwort werten", async (_, _) => await PruefAntwortWerten(aufgabe, eintrag), true, "\uE73E"));
        var abbruch = Ui.Knopf("Simulation abbrechen", (_, _) => { pruefungAktiv = false; SeitePruefung(); });
        abbruch.Margin = new Thickness(8, 0, 0, 0);
        leiste.Children.Add(abbruch);
        SeitenInhalt.Children.Add(leiste);
        PruefEditorSetzen(aufgabe);
    }

    void PruefEditorSetzen(Aufgabe aufgabe)
    {
        string code = string.IsNullOrWhiteSpace(aufgabe.Startcode) ? "-- Schreib hier deine Abfrage\n" : aufgabe.Startcode;
        SpeichereEditor();
        editorSchluessel = "pruefung";
        aufgabenKopf = "";
        aufgabeImEditor = null;
        aufgabenNummer = null;
        editorStandardCode = code;
        ladeEditor = true;
        Editor.Text = code;
        Editor.Document.UndoStack.ClearAll();
        ladeEditor = false;
        editorGeaendert = false;
        UngespeichertPunkt.Visibility = Visibility.Collapsed;
        EditorKontext.Text = "Prüfungssimulation · ohne Musterlösung";
        AufgabenLeisteZeigen();
        EditorReiterZeichnen();
        KonsoleZuruecksetzen();
        SqlKontext.Setzen(aufgabe.Tests.FirstOrDefault()?.Vorbereitung ?? "");
        ZeichneSchema();
        FrameworkAuswahl.IsEnabled = false;
    }

    async Task PruefAntwortWerten(Aufgabe aufgabe, PruefAufgabe eintrag)
    {
        if (!pruefungAktiv || laeuft) return;
        int nr = LaufStart();
        Status("⏳ Die Simulation wertet die Antwort …", "TextMittel");
        Pruefergebnis ergebnis;
        try
        {
            AufgabenPruefer.Zeitlimit = TimeSpan.FromSeconds(Math.Clamp(fortschritt.Zeitlimit, 3, 10));
            ergebnis = await AufgabenPruefer.PruefenAsync(aufgabe, Editor.Text, laufCts.Token);
        }
        finally { LaufEnde(); }
        if (nr != laufNr || !pruefungAktiv) return;
        bool richtig = ergebnis.Bestanden;
        if (richtig) pruefPunkte += eintrag.Punkte;
        pruefAntworten.Add((eintrag.Lektionstitel, richtig));
        string meldung = richtig
            ? "Richtig. " + eintrag.Punkte + " Punkte."
            : "Noch nicht. Diese Aufgabe bleibt offen. " + (ergebnis.Lauf?.FehlerText ?? "");
        if (genie.Melde(richtig)) meldung += "\n\n✨ " + GenieSerie.Spruch + " ✨";
        await DialogService.ShowAsync(richtig ? "Richtig" : "Noch nicht", meldung.Trim(), richtig ? DialogKind.Info : DialogKind.Warnung, "Weiter");
        pruefIndex++;
        if (pruefIndex >= pruefZettel.Aufgaben.Count) PruefungAbschliessen();
        else SeitePruefung();
    }

    void PruefungAbschliessen()
    {
        int maximal = pruefZettel.Aufgaben.Sum(a => a.Punkte);
        string note = Pruefungssimulation.Note(pruefPunkte, maximal);
        fortschritt.Pruefungen.Add(new GespeichertePruefung
        {
            Am = DateTime.Now,
            Erreicht = pruefPunkte,
            Maximal = maximal,
            Note = note,
            Hinweis = Pruefungssimulation.Kennzeichnung,
        });
        fortschritt.Speichern();
        pruefungAktiv = false;
        var schwach = Pruefungssimulation.Schwaechen(pruefAntworten);
        SeitenInhalt.Children.Clear();
        SeitenKopf("Prüfungssimulation", Pruefungssimulation.Kennzeichnung, "\uE8D7");
        SeitenInhalt.Children.Add(Ui.Text($"{pruefPunkte} von {maximal} Punkten · {note}", 20, "TextHell", FontWeights.Bold, new Thickness(0, 0, 0, 8)));
        SeitenInhalt.Children.Add(Ui.Text("Die Kursaufgaben und dein Lernstand wurden durch diese Wertung nicht verändert.", 12.5, "TextMittel", rand: new Thickness(0, 0, 0, 12)));
        if (schwach.Count == 0)
            SeitenInhalt.Children.Add(Ui.Text("In dieser Ziehung war kein Thema offen.", 13, "TextHell"));
        else
        {
            SeitenInhalt.Children.Add(Ui.Text("Offene Themen", 14, "TextHell", FontWeights.SemiBold, new Thickness(0, 0, 0, 6)));
            foreach (var thema in schwach)
                SeitenInhalt.Children.Add(Ui.Text($"{thema.Thema}: {thema.Richtig} von {thema.Gesamt}", 12.5, "TextMittel", rand: new Thickness(0, 0, 0, 4)));
        }
        SeitenInhalt.Children.Add(Ui.Knopf("Zurück zur Übersicht", (_, _) => SeitePruefung(), false, "\uE72B"));
        EditorKontext.Text = "Prüfungssimulation beendet";
    }
}
