using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SQLLab.Engine;

namespace SQLLab;

public partial class MainWindow
{
    Button werkstattCommit;
    Button werkstattRollback;
    WrapPanel werkstattReiterLeiste;
    int werkstattReiter = 1;

    bool IstWerkstattEditor() =>
        editorSchluessel == "werkstatt"
        || (editorSchluessel != null && editorSchluessel.StartsWith("werkstatt:", StringComparison.Ordinal));

    static string WerkstattSchluessel(int n) => n <= 1 ? "werkstatt" : "werkstatt:" + n;

    static string WerkstattStandard(int n) => n <= 1 ? WerkstattStart : "-- Abfrage " + n + "\n\n";

    int BekannteWerkstattReiter()
    {
        int max = Math.Max(1, werkstattReiter);
        foreach (var key in fortschritt.Code.Keys)
        {
            if (key == "werkstatt") max = Math.Max(max, 1);
            else if (key.StartsWith("werkstatt:", StringComparison.Ordinal)
                && int.TryParse(key["werkstatt:".Length..], out int n))
                max = Math.Max(max, n);
        }
        return Math.Clamp(max, 1, 6);
    }

    void WerkstattReiterZeichnen()
    {
        if (werkstattReiterLeiste == null) return;
        werkstattReiterLeiste.Children.Clear();
        int bis = BekannteWerkstattReiter();
        for (int i = 1; i <= bis; i++)
        {
            int nr = i;
            var knopf = Ui.Knopf("Abfrage " + i, (_, _) => WerkstattReiterWaehlen(nr), i == werkstattReiter);
            knopf.Margin = new Thickness(0, 0, 8, 8);
            werkstattReiterLeiste.Children.Add(knopf);
        }
        if (bis < 6)
        {
            var neu = Ui.Knopf("Weitere Abfrage", (_, _) => WerkstattReiterWaehlen(bis + 1), false, "\uE710");
            neu.Margin = new Thickness(0, 0, 8, 8);
            werkstattReiterLeiste.Children.Add(neu);
        }
    }

    void WerkstattReiterWaehlen(int n)
    {
        werkstattReiter = Math.Clamp(n, 1, 6);
        string key = WerkstattSchluessel(werkstattReiter);
        if (editorSchluessel != key)
            SetzeEditorKontext(key, WerkstattStandard(werkstattReiter), Array.Empty<string>(), "Werkstatt · Abfrage " + werkstattReiter);
        WerkstattReiterZeichnen();
    }

    void WerkstattLeiste(WrapPanel aktionen)
    {
        aktionen.Children.Add(WerkstattKnopf("Nur Struktur", async (_, _) => await WerkstattStruktur(), "\uE8A5"));
        aktionen.Children.Add(WerkstattKnopf("JSON", async (_, _) => await WerkstattJson(), "\uE8A5"));
        aktionen.Children.Add(WerkstattKnopf("CSV importieren", async (_, _) => await WerkstattCsv(), "\uE8E5"));
        aktionen.Children.Add(WerkstattKnopf("Tabelle entwerfen", (_, _) => WerkstattEntwurf(null), "\uE8A5"));
        aktionen.Children.Add(WerkstattKnopf("ER-Diagramm", (_, _) => WerkstattEr(), "\uE8F1"));
        aktionen.Children.Add(WerkstattKnopf("SQL formatieren", (_, _) => CodeInEditor(SqlWerkbank.Formatieren(Editor.Text)), "\uE70F"));
        aktionen.Children.Add(WerkstattKnopf("Auswahl ausführen", async (_, _) => await WerkstattAuswahl(), "\uE768"));
        aktionen.Children.Add(WerkstattKnopf("Aktuelle Anweisung", async (_, _) => await WerkstattAktuelleAnweisung(), "\uE768"));
        werkstattCommit = WerkstattKnopf("COMMIT", async (_, _) => await WerkstattTransaktion("COMMIT"), "\uE73E");
        werkstattRollback = WerkstattKnopf("ROLLBACK", async (_, _) => await WerkstattTransaktion("ROLLBACK"), "\uE7A7");
        werkstattCommit.IsEnabled = false;
        werkstattRollback.IsEnabled = false;
        aktionen.Children.Add(werkstattCommit);
        aktionen.Children.Add(werkstattRollback);
    }

    void WerkstattVerlaufZeigen(Panel ziel)
    {
        var letzte = fortschritt.WerkstattVerlauf.Where(s => !string.IsNullOrWhiteSpace(s)).TakeLast(8).Reverse().ToList();
        if (letzte.Count == 0) return;
        ziel.Children.Add(Ui.Text("Zuletzt ausgeführt", 12, "TextGedimmt", rand: new Thickness(0, 14, 0, 6)));
        foreach (var eintrag in letzte)
        {
            string text = eintrag.Replace("\r", " ").Replace("\n", " ");
            if (text.Length > 80) text = text[..80] + "…";
            string code = eintrag;
            var knopf = Ui.Knopf(text, (_, _) => CodeInEditor(code.EndsWith('\n') ? code : code + "\n"), false);
            knopf.Margin = new Thickness(0, 0, 8, 8);
            knopf.HorizontalAlignment = HorizontalAlignment.Left;
            ziel.Children.Add(knopf);
        }
    }

    void WerkstattVerlaufMerken(string code)
    {
        string eintrag = (code ?? "").Trim();
        if (eintrag.Length == 0) return;
        if (eintrag.Length > 400) eintrag = eintrag[..400];
        if (fortschritt.WerkstattVerlauf.Count > 0 && fortschritt.WerkstattVerlauf[^1] == eintrag) return;
        fortschritt.WerkstattVerlauf.Add(eintrag);
        if (fortschritt.WerkstattVerlauf.Count > 30)
            fortschritt.WerkstattVerlauf.RemoveRange(0, fortschritt.WerkstattVerlauf.Count - 30);
    }

    ContextMenu WerkstattMenue(SqlTabelleInfo tabelle)
    {
        var menu = new ContextMenu();
        menu.Items.Add(WerkstattEintrag("Daten anzeigen", async () => await Ausfuehren(SqlWerkbank.SelectAlles(tabelle))));
        menu.Items.Add(WerkstattEintrag("Struktur", () => WerkstattStrukturZeigen(tabelle)));
        menu.Items.Add(WerkstattEintrag("SELECT erzeugen", () => WerkstattEinfuegen(SqlWerkbank.SelectAlles(tabelle))));
        menu.Items.Add(WerkstattEintrag("INSERT erzeugen", () => WerkstattEinfuegen(SqlWerkbank.InsertVorlage(tabelle))));
        menu.Items.Add(WerkstattEintrag("CREATE anzeigen", () => WerkstattStrukturZeigen(tabelle)));
        menu.Items.Add(WerkstattEintrag("Im Entwurf öffnen", () => WerkstattEntwurf(tabelle)));
        menu.Items.Add(WerkstattEintrag("Umbenennen", async () => await WerkstattUmbenennen(tabelle)));
        menu.Items.Add(WerkstattEintrag("Exportieren", async () => await WerkstattTabelleExportieren(tabelle)));
        menu.Items.Add(WerkstattEintrag("Löschen", async () => await WerkstattTabelleLoeschen(tabelle)));
        return menu;
    }

    static MenuItem WerkstattEintrag(string text, Action aktion)
    {
        var item = new MenuItem { Header = text };
        item.Click += (_, _) => aktion();
        return item;
    }

    void WerkstattEinfuegen(string sql)
    {
        string text = Editor.Text;
        if (text.Length > 0 && !text.EndsWith('\n')) text += "\n";
        CodeInEditor(text + sql);
    }

    void WerkstattStrukturZeigen(SqlTabelleInfo tabelle)
    {
        string sql = SqlWerkbank.CreateAnzeigen(tabelle);
        _ = DialogService.ShowAsync("Struktur von " + tabelle.Name, sql, DialogKind.Info, "Schließen");
    }

    async Task WerkstattAuswahl()
    {
        if (!IstWerkstattEditor()) return;
        string auswahl = Editor.SelectedText;
        if (string.IsNullOrWhiteSpace(auswahl))
        {
            Status("Markiere zuerst den SQL-Text, der laufen soll. F5 führt weiter alles aus.", "TextGedimmt");
            return;
        }
        await Ausfuehren(auswahl);
    }

    async Task WerkstattAktuelleAnweisung()
    {
        if (!IstWerkstattEditor()) return;
        string sql = SqlWerkbank.AnweisungBei(Editor.Text, Editor.CaretOffset);
        if (string.IsNullOrWhiteSpace(sql))
        {
            Status("An der Cursorposition steht keine Anweisung.", "TextGedimmt");
            return;
        }
        await Ausfuehren(sql);
    }

    async Task WerkstattTransaktion(string befehl)
    {
        if (werkstattCommit?.IsEnabled != true) return;
        if (befehl == "ROLLBACK")
        {
            var antwort = await DialogService.ShowAsync(
                "Transaktion verwerfen",
                "ROLLBACK nimmt die offenen Änderungen dieser Transaktion zurück.",
                DialogKind.Warnung, "Verwerfen", cancelText: "Abbrechen");
            if (antwort != DialogAntwort.Primaer) return;
        }
        await Ausfuehren(befehl);
    }

    async Task WerkstattStruktur()
    {
        var dlg = new SaveFileDialog { Filter = "SQL-Dateien (*.sql)|*.sql", FileName = "werkstatt-struktur.sql", Title = "Nur die Struktur speichern" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            string sql = await Werkstatt(db =>
            {
                var katalog = db.Katalog();
                return SqlWerkbank.StrukturSql(katalog.Tabellen, katalog.Objekte);
            });
            File.WriteAllText(dlg.FileName, sql, new UTF8Encoding(false));
            Status("Struktur gespeichert. Die Werkstatt selbst bleibt unverändert.", "Akzent");
        }
        catch (Exception ex) { Status("Die Struktur konnte nicht gespeichert werden: " + ex.Message, "Rot"); }
    }

    async Task WerkstattJson()
    {
        if (letzteTabelle == null || !letzteTabelle.HatSpalten)
        {
            Status("Es gibt noch keine Ergebnistabelle für JSON.", "TextGedimmt");
            return;
        }
        var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "ergebnis.json", Title = "Ergebnis als JSON speichern" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            File.WriteAllText(dlg.FileName, SqlWerkbank.AlsJson(letzteTabelle), new UTF8Encoding(false));
            Status("JSON gespeichert. NULL und leerer Text bleiben unterscheidbar.", "Akzent");
        }
        catch (Exception ex) { Status("JSON konnte nicht gespeichert werden: " + ex.Message, "Rot"); }
    }

    async Task WerkstattCsv()
    {
        var dlg = new OpenFileDialog { Filter = "CSV (*.csv;*.txt)|*.csv;*.txt|Alle Dateien (*.*)|*.*", Title = "CSV importieren" };
        if (dlg.ShowDialog() != true) return;
        string quelle = dlg.FileName;
        string text;
        try { text = File.ReadAllText(quelle); }
        catch (Exception ex) { Status("Die Datei ließ sich nicht lesen: " + ex.Message, "Rot"); return; }
        SqlWerkbank.CsvTabelle csv;
        try { csv = SqlWerkbank.CsvLesen(text); }
        catch (Exception ex) { Status("Die CSV ließ sich nicht lesen: " + ex.Message, "Rot"); return; }
        if (csv.Spalten.Count == 0) { Status("Die CSV hat keine Kopfzeile.", "Rot"); return; }
        var fenster = new CsvImportFenster(csv, SqlKontext.Schema.ToList(), quelle) { Owner = this };
        if (fenster.ShowDialog() != true || string.IsNullOrWhiteSpace(fenster.Sql)) return;
        var antwort = await DialogService.ShowAsync(
            "CSV einfügen",
            "Diese Anweisungen legen Zeilen in der Werkstatt an. Die gewählte Datei bleibt unverändert.\n\n" + Kuerze(fenster.Sql),
            DialogKind.Warnung, "Ausführen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        await Ausfuehren(fenster.Sql);
    }

    void WerkstattEntwurf(SqlTabelleInfo tabelle)
    {
        TabellenEntwurf start = tabelle == null
            ? new TabellenEntwurf("neue_tabelle", new[] { new SpaltenEntwurf("id", "INTEGER", true, true, false, null, null, "id") })
            : SqlWerkbank.AusTabelle(tabelle);
        var fenster = new EntwurfFenster(start, tabelle != null) { Owner = this };
        if (fenster.ShowDialog() != true || string.IsNullOrWhiteSpace(fenster.Sql)) return;
        _ = WerkstattEntwurfAusfuehren(fenster.Sql);
    }

    async Task WerkstattEntwurfAusfuehren(string sql)
    {
        var antwort = await DialogService.ShowAsync(
            "Entwurf ausführen",
            "Prüfe das SQL. Erst danach ändert es die Werkstatt.\n\n" + Kuerze(sql),
            DialogKind.Warnung, "Ausführen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        await Ausfuehren(sql);
    }

    void WerkstattEr()
    {
        if (SqlKontext.Schema.Count == 0)
        {
            Status("Die Werkstatt hat noch keine Tabelle für ein Diagramm.", "TextGedimmt");
            return;
        }
        new ErDiagrammFenster(SqlKontext.Schema.ToList()) { Owner = this }.Show();
    }

    async Task WerkstattUmbenennen(SqlTabelleInfo tabelle)
    {
        var fenster = new Window
        {
            Title = "Tabelle umbenennen",
            Width = 420,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = this,
            Background = Ui.B("Hintergrund"),
            ResizeMode = ResizeMode.NoResize,
        };
        var box = new TextBox
        {
            Text = tabelle.Name,
            Margin = new Thickness(16, 16, 16, 8),
            FontFamily = Ui.CodeSchrift,
            FontSize = 14,
            Padding = new Thickness(6, 4, 6, 4),
        };
        var leiste = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16) };
        leiste.Children.Add(Ui.Knopf("Abbrechen", (_, _) => fenster.DialogResult = false));
        var ok = Ui.Knopf("SQL anzeigen", (_, _) => fenster.DialogResult = true, true);
        ok.Margin = new Thickness(8, 0, 0, 0);
        leiste.Children.Add(ok);
        DockPanel.SetDock(leiste, Dock.Bottom);
        var wurzel = new DockPanel();
        wurzel.Children.Add(leiste);
        wurzel.Children.Add(box);
        fenster.Content = wurzel;
        if (fenster.ShowDialog() != true) return;
        string sql;
        try { sql = SqlWerkbank.UmbenennenSql(tabelle.Name, box.Text.Trim()); }
        catch (Exception ex) { Status(ex.Message, "Rot"); return; }
        var antwort = await DialogService.ShowAsync("Umbenennen", sql, DialogKind.Warnung, "Ausführen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        await Ausfuehren(sql);
    }

    async Task WerkstattTabelleLoeschen(SqlTabelleInfo tabelle)
    {
        string sql = SqlWerkbank.LoeschenSql(tabelle.Name);
        var antwort = await DialogService.ShowAsync(
            "Tabelle löschen",
            "Diese Anweisung entfernt die Tabelle und ihre Zeilen.\n\n" + sql,
            DialogKind.Warnung, "Löschen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        await Ausfuehren(sql);
    }

    async Task WerkstattTabelleExportieren(SqlTabelleInfo tabelle)
    {
        var dlg = new SaveFileDialog
        {
            Filter = "SQL-Dateien (*.sql)|*.sql",
            FileName = tabelle.Name + ".sql",
            Title = "Tabelle exportieren",
        };
        if (dlg.ShowDialog() != true) return;
        try
        {
            string sql = await Werkstatt(db =>
            {
                var lauf = db.Ausfuehren(SqlWerkbank.SelectAlles(tabelle), CancellationToken.None, TimeSpan.FromSeconds(8));
                var sb = new StringBuilder();
                sb.Append(SqlWerkbank.CreateAnzeigen(tabelle));
                if (lauf.Tabelle != null) sb.Append(SqlWerkbank.Inserts(tabelle.Name, lauf.Tabelle));
                return sb.ToString();
            });
            File.WriteAllText(dlg.FileName, sql, new UTF8Encoding(false));
            Status("Tabelle exportiert. Die Werkstatt selbst bleibt unverändert.", "Akzent");
        }
        catch (Exception ex) { Status("Export fehlgeschlagen: " + ex.Message, "Rot"); }
    }

    static string Kuerze(string text)
    {
        text = text ?? "";
        return text.Length <= 1200 ? text : text[..1200] + "\n…";
    }
}
