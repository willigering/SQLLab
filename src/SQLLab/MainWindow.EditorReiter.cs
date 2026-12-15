using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>
/// Editor-Reiter wie in DBeaver („Editor 1“, „Editor 2“, „+“) und die aktuelle Aufgabe als SQL-Kommentar oben im Editor
/// samt Aufgabenleiste unten.
/// </summary>
public partial class MainWindow
{
    const string PlatzhalterStart = "-- Schreib hier deine Abfrage";
    const int MaxEditorReiter = 6;

    /// <summary>Der Aufgaben-Kommentar über dem Code („-- Aufgabe 2: …“). Leer außerhalb von Aufgaben.</summary>
    string aufgabenKopf = "";
    Aufgabe aufgabeImEditor;
    int? aufgabenNummer;
    int spielwieseReiter = 1;

    bool IstSpielwieseEditor() =>
        editorSchluessel == "spielwiese"
        || (editorSchluessel != null && editorSchluessel.StartsWith("spielwiese:", StringComparison.Ordinal));

    static string SpielwieseSchluessel(int n) => n <= 1 ? "spielwiese" : "spielwiese:" + n;

    static string SpielwieseStandard(int n) => n <= 1 ? SpielwieseStart : "";

    int AktiverSpielwieseReiter() =>
        editorSchluessel != null && editorSchluessel.StartsWith("spielwiese:", StringComparison.Ordinal)
        && int.TryParse(editorSchluessel["spielwiese:".Length..], out int n) ? n : 1;

    int BekannteSpielwieseReiter()
    {
        int max = Math.Max(1, spielwieseReiter);
        foreach (var key in fortschritt.Code.Keys)
            if (key.StartsWith("spielwiese:", StringComparison.Ordinal) && int.TryParse(key["spielwiese:".Length..], out int n))
                max = Math.Max(max, n);
        return Math.Clamp(max, 1, MaxEditorReiter);
    }

    void SpielwieseReiterWaehlen(int n)
    {
        spielwieseReiter = Math.Clamp(n, 1, MaxEditorReiter);
        SetzeEditorKontext(SpielwieseSchluessel(spielwieseReiter), SpielwieseStandard(spielwieseReiter), Array.Empty<string>(), "Spielwiese");
        EditorReiterZeichnen();
    }

    /// <summary>Baut die Reiterleiste über dem Editor. Der aktive Reiter ist <see cref="DateiReiter"/>.</summary>
    void EditorReiterZeichnen()
    {
        if (EditorReiterLeiste == null) return;
        EditorReiterLeiste.Children.Clear();
        var reiter = new List<(string Titel, Action Waehlen)>();
        int aktiv = 0;
        Action neu = null;
        bool schliessbar = false;
        if (IstSpielwieseEditor())
        {
            int bis = BekannteSpielwieseReiter();
            aktiv = AktiverSpielwieseReiter() - 1;
            for (int i = 1; i <= bis; i++) { int nr = i; reiter.Add(("Editor " + i, () => SpielwieseReiterWaehlen(nr))); }
            if (bis < MaxEditorReiter) neu = () => SpielwieseReiterWaehlen(bis + 1);
            schliessbar = aktiv > 0;
        }
        else if (IstWerkstattEditor())
        {
            int bis = BekannteWerkstattReiter();
            aktiv = Math.Clamp(werkstattReiter, 1, bis) - 1;
            for (int i = 1; i <= bis; i++) { int nr = i; reiter.Add(("Abfrage " + i, () => WerkstattReiterWaehlen(nr))); }
            if (bis < MaxEditorReiter) neu = () => WerkstattReiterWaehlen(bis + 1);
        }
        else
        {
            string titel = aufgabenNummer is int n ? "Aufgabe " + n
                : editorSchluessel != null && editorSchluessel.StartsWith("bsp:", StringComparison.Ordinal) ? "Beispiel"
                : editorSchluessel == "pruefung" ? "Prüfung"
                : string.IsNullOrWhiteSpace(EditorKontext.Text) ? "Editor" : EditorKontext.Text;
            reiter.Add((titel, null));
        }
        for (int i = 0; i < reiter.Count; i++)
        {
            if (i == aktiv)
            {
                DateiName.Text = reiter[i].Titel;
                EditorReiterLeiste.Children.Add(DateiReiter);
            }
            else EditorReiterLeiste.Children.Add(InaktiverReiter(reiter[i].Titel, reiter[i].Waehlen));
        }
        if (neu != null)
        {
            var plus = new Button
            {
                Style = (Style)FindResource("IconKnopf"),
                Content = "\uE710",
                FontSize = 11,
                ToolTip = "Neuer Editor",
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0, 0, 0),
            };
            System.Windows.Automation.AutomationProperties.SetName(plus, "Neuer Editor");
            plus.Click += (_, _) => neu();
            EditorReiterLeiste.Children.Add(plus);
        }
        ReiterSchliessen.Visibility = schliessbar ? Visibility.Visible : Visibility.Collapsed;
    }

    FrameworkElement InaktiverReiter(string titel, Action waehlen)
    {
        var text = new TextBlock
        {
            Text = titel,
            FontFamily = Ui.CodeSchrift,
            FontSize = 11.5,
            Foreground = Ui.B("TextGedimmt"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var rahmen = new Border
        {
            Child = text,
            Padding = new Thickness(12, 7, 12, 8),
            BorderBrush = Ui.B("Rand"),
            BorderThickness = new Thickness(0, 1, 1, 0),
            Background = System.Windows.Media.Brushes.Transparent,
            Cursor = Cursors.Hand,
            ToolTip = titel + " öffnen",
        };
        rahmen.MouseEnter += (_, _) => text.Foreground = Ui.B("TextHell");
        rahmen.MouseLeave += (_, _) => text.Foreground = Ui.B("TextGedimmt");
        rahmen.MouseLeftButtonUp += (_, _) => waehlen?.Invoke();
        return rahmen;
    }

    async void ReiterSchliessen_Click(object sender, RoutedEventArgs e)
    {
        if (!IstSpielwieseEditor()) return;
        int n = AktiverSpielwieseReiter();
        if (n <= 1) return;
        if (Editor.Text.Trim().Length > 0
            && await DialogService.ShowAsync("Editor schließen?", $"Der Text in „Editor {n}“ wird gelöscht.",
                DialogKind.Frage, "Schließen", "Abbrechen", "Die anderen Editoren bleiben, wie sie sind.") != DialogAntwort.Primaer)
            return;
        int bis = BekannteSpielwieseReiter();
        for (int k = n; k < bis; k++)
        {
            if (fortschritt.Code.TryGetValue(SpielwieseSchluessel(k + 1), out var naechster)) fortschritt.Code[SpielwieseSchluessel(k)] = naechster;
            else fortschritt.Code.Remove(SpielwieseSchluessel(k));
        }
        fortschritt.Code.Remove(SpielwieseSchluessel(bis));
        fortschritt.Speichern();
        editorGeaendert = false;
        editorSchluessel = null;   // nichts mehr unter dem alten Schlüssel speichern
        spielwieseReiter = Math.Min(n, bis - 1);
        SpielwieseReiterWaehlen(spielwieseReiter);
    }

    // ===================================================== Aufgabe als Kommentar

    /// <summary>Wie viele Zeichen passen in eine Editorzeile? Danach bricht der Aufgaben-Kommentar um.</summary>
    int KommentarBreite()
    {
        var ansicht = Editor.TextArea.TextView;
        double breite = ansicht.ActualWidth;
        double zeichen = ansicht.WideSpaceWidth;
        if (breite < 50 || zeichen <= 0) return AufgabenKommentar.StandardBreite;
        return (int)Math.Floor(breite / zeichen) - 2;
    }

    /// <summary>Der Startcode unter dem Aufgaben-Kommentar: Der alte Platzhalter-Kommentar entfällt, es bleibt die Leerzeile.</summary>
    string StandardRumpf(string start)
    {
        start ??= "";
        return aufgabenKopf.Length > 0 && start.Trim() == PlatzhalterStart ? "" : start;
    }

    /// <summary>Der Code ohne Aufgaben-Kommentar, so wie er gespeichert wird.</summary>
    string EditorRumpf() => AufgabenKommentar.Entfernen(Editor.Text, aufgabenKopf);

    /// <summary>Der Code für Ausführen und Prüfen: Der Kommentar wird zu Leerzeilen, die Zeilennummern bleiben.</summary>
    string EditorCodeFuerLauf() => AufgabenKommentar.Ausblenden(Editor.Text, aufgabenKopf);

    /// <summary>Erstes Zeichen unter dem Aufgaben-Kommentar (0 ohne Kommentar).</summary>
    int AufgabenKopfEnde()
    {
        int zeilen = AufgabenKommentar.KopfZeilen(Editor.Text, aufgabenKopf);
        if (zeilen <= 0) return 0;
        int zeile = Math.Min(zeilen + 1, Editor.Document.LineCount);
        return Editor.Document.GetLineByNumber(zeile).Offset;
    }

    void AufgabenLeisteZeigen()
    {
        var absaetze = aufgabeImEditor == null ? Array.Empty<string>() : AufgabenKommentar.Absaetze(aufgabeImEditor.Aufgabentext);
        if (absaetze.Count == 0)
        {
            AufgabenLeiste.Visibility = Visibility.Collapsed;
            return;
        }
        AufgabenLeisteNummer.Text = aufgabenNummer is int n ? "Aufgabe " + n : "Aufgabe";
        AufgabenLeisteText.Text = string.Join(" ", absaetze);
        AufgabenLeiste.Visibility = Visibility.Visible;
    }

    /// <summary>Strg+Enter (wie in DBeaver): die Anweisung am Cursor.</summary>
    void AnweisungAmCursorAusfuehren()
    {
        if (!AusfuehrenKnopf.IsEnabled) return;
        string code = EditorCodeFuerLauf();
        string teil = SqlWerkbank.AnweisungMitVorlauf(code, Editor.CaretOffset);
        _ = Ausfuehren(string.IsNullOrWhiteSpace(teil) ? null : teil);
    }

    /// <summary>Alt+X (wie in DBeaver): das ganze Skript, oder nur die Markierung, wenn etwas markiert ist.</summary>
    void SkriptAusfuehren()
    {
        if (!AusfuehrenKnopf.IsEnabled) return;
        string auswahl = Editor.SelectionLength > 0 ? Editor.SelectedText : null;
        if (auswahl != null && aufgabenKopf.Length > 0)
        {
            // Ist der Aufgaben-Kommentar mitmarkiert, läuft er nicht mit (er ist ohnehin nur Kommentar).
            int start = Editor.SelectionStart, ende = start + Editor.SelectionLength, kopfEnde = AufgabenKopfEnde();
            if (start < kopfEnde) auswahl = ende > kopfEnde ? Editor.Document.GetText(kopfEnde, ende - kopfEnde) : "";
        }
        _ = Ausfuehren(string.IsNullOrWhiteSpace(auswahl) ? null : auswahl);
    }
}
