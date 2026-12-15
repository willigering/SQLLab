using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using SQLLab.Engine;

namespace SQLLab;

public partial class MainWindow
{
    string spielwieseDb = "schule";
    /// <summary>Zuletzt gewählte Übungsdatenbank, zu der „Übungsdatenbank“ im Umschalter zurückkehrt.</summary>
    string letzteUebungsDb = "schule";
    bool dbSync;

    void DatenbankenEinrichten()
    {
        dbSync = true;
        FrameworkAuswahl.Items.Clear();
        foreach (var (id, titel) in BeispielDatenbanken.MitNordwind)
            FrameworkAuswahl.Items.Add(new ComboBoxItem { Content = titel, Tag = id });
        FrameworkAuswahl.Items.Add(new ComboBoxItem { Content = "Leer", Tag = "" });
        FrameworkAuswahl.SelectedIndex = 0;
        FrameworkAuswahl.SelectionChanged += DatenbankGewaehlt;
        dbSync = false;
        // Die zuletzt gewählte Datenbank des Code-Editors bleibt über den Neustart erhalten.
        spielwieseDb = fortschritt.SpielwieseDatenbank ?? "schule";
        if (spielwieseDb.Length > 0 && !BeispielDatenbanken.IstNordwind(spielwieseDb)) letzteUebungsDb = spielwieseDb;
        ComboWaehlen(spielwieseDb);
    }

    void DatenbankGewaehlt(object sender, SelectionChangedEventArgs e)
    {
        if (dbSync) return;
        if (FrameworkAuswahl.SelectedItem is not ComboBoxItem item) return;
        SpielwieseDbMerken(item.Tag as string ?? "");
        if (editorSchluessel == "spielwiese") SchemaSetzen(spielwieseDb);
        DatenbankUmschalterZeigen(false);
    }

    /// <summary>Stellt die Datenbank der Spielwiese um (Übungsdatenbank, Nordwind oder leer) und lädt ihr Schema.</summary>
    void WaehleDatenbank(string id)
    {
        SpielwieseDbMerken(id ?? "");
        ComboWaehlen(spielwieseDb);
        if (editorSchluessel == "spielwiese") SchemaSetzen(spielwieseDb);
        DatenbankUmschalterZeigen(false);
    }

    void SpielwieseDbMerken(string id)
    {
        spielwieseDb = id;
        if (id.Length > 0 && !BeispielDatenbanken.IstNordwind(id)) letzteUebungsDb = id;
        if (fortschritt.SpielwieseDatenbank == id) return;
        fortschritt.SpielwieseDatenbank = id;
        fortschritt.Speichern();
    }

    /// <summary>Der Umschalter „Übungsdatenbank | Nordwind“ links im Code-Editor.</summary>
    void DatenbankArt_Checked(object sender, RoutedEventArgs e)
    {
        if (dbSync || !IsLoaded) return;
        if (!DbUebung.IsEnabled) return;
        WaehleDatenbank(DbNordwind.IsChecked == true ? BeispielDatenbanken.NordwindId : letzteUebungsDb);
    }

    /// <summary>
    /// Stellt den Umschalter passend zur gezeigten Datenbank. <paramref name="festgelegt"/>: Aufgabe oder Lektion,
    /// dort bestimmt der Kurs die Datenbank. In der Werkstatt gehört die Datenbank zur eigenen Kopie.
    /// </summary>
    void DatenbankUmschalterZeigen(bool festgelegt)
    {
        bool werkstatt = IstWerkstattEditor();
        bool frei = !festgelegt && !werkstatt && editorSchluessel == "spielwiese";
        dbSync = true;
        DbNordwind.IsChecked = frei && BeispielDatenbanken.IstNordwind(spielwieseDb);
        DbUebung.IsChecked = !DbNordwind.IsChecked;
        DbUebung.IsEnabled = DbNordwind.IsEnabled = frei;
        dbSync = false;
        DatenbankHinweis.Text = frei
            ? (BeispielDatenbanken.IstNordwind(spielwieseDb)
                ? "Nordwind: 11 Tabellen mit Kunden, Bestellungen und Artikeln. Jeder Lauf beginnt mit frischen Daten – nichts geht kaputt."
                : "Die Übungsdatenbank wählst du unten rechts.")
            : werkstatt
                ? "In der Werkstatt arbeitest du mit eigenen Kopien."
                : "Bei Aufgaben und Lektionen legt der Kurs die Datenbank fest.";
    }

    void ComboWaehlen(string id)
    {
        dbSync = true;
        int index = 0;
        for (int i = 0; i < FrameworkAuswahl.Items.Count; i++)
        {
            if (FrameworkAuswahl.Items[i] is ComboBoxItem item && (item.Tag as string ?? "") == (id ?? ""))
            {
                index = i;
                break;
            }
        }
        FrameworkAuswahl.SelectedIndex = index;
        dbSync = false;
    }

    void SchemaAktualisieren()
    {
        string setup;
        bool fest;
        if (IstWerkstattEditor())
        {
            FrameworkAuswahl.IsEnabled = false;
            DatenbankUmschalterZeigen(false);
            _ = WerkstattSchemaZeigen();
            return;
        }
        if (editorSchluessel == "spielwiese")
        {
            setup = spielwieseDb;
            fest = false;
        }
        else if (editorSchluessel != null && editorSchluessel.StartsWith("bsp:", StringComparison.Ordinal))
        {
            string id = editorSchluessel[4..];
            setup = lektionen.FirstOrDefault(l => l.Id == id)?.Datenbank ?? "";
            fest = true;
        }
        else
        {
            var aufgabe = AufgabeNachId(editorSchluessel);
            setup = aufgabe?.Tests.FirstOrDefault()?.Vorbereitung ?? "";
            fest = aufgabe != null;
        }

        FrameworkAuswahl.IsEnabled = !fest;
        if (fest) ComboWaehlen(DatenbankName(setup));
        else ComboWaehlen(spielwieseDb);
        SchemaSetzen(fest ? setup : spielwieseDb);
        DatenbankUmschalterZeigen(fest);
    }

    static string DatenbankName(string setup)
    {
        if (string.IsNullOrWhiteSpace(setup)) return "";
        string kopf = setup.Replace("\r\n", "\n").Split('\n')[0].Trim();
        return BeispielDatenbanken.Hat(kopf) ? BeispielDatenbanken.Alle.First(a => a.Id.Equals(kopf, StringComparison.OrdinalIgnoreCase)).Id : "";
    }

    Aufgabe AufgabeNachId(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (var l in lektionen)
        {
            var treffer = l.Aufgaben.FirstOrDefault(a => a.Id == id);
            if (treffer != null) return treffer;
        }
        try
        {
            return FreieAufgaben.Alle.FirstOrDefault(a => a.Id == id);
        }
        catch
        {
            return null;
        }
    }

    void SchemaSetzen(string setup)
    {
        SqlKontext.Setzen(setup);
        ZeichneSchema();
    }

    void ZeichneSchema()
    {
        sqlFarben?.Neuzeichnen();   // Tabellen- und Spaltennamen im Editor neu einfärben
        SchemaListe.Children.Clear();
        var schema = SqlKontext.Schema;
        if (schema.Count == 0 && SqlKontext.Objekte.Count == 0)
        {
            SchemaListe.Children.Add(new TextBlock
            {
                Text = "Keine Tabelle geladen.",
                Foreground = Ui.B("TextGedimmt"),
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2, 4, 2, 0),
            });
            return;
        }

        foreach (var tabelle in schema)
        {
            var box = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            box.Children.Add(new TextBlock
            {
                Text = tabelle.Name,
                FontFamily = Ui.CodeSchrift,
                FontWeight = FontWeights.SemiBold,
                Foreground = Ui.B("TextHell"),
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap,
            });
            foreach (var spalte in tabelle.Spalten)
            {
                var zeile = new TextBlock
                {
                    FontFamily = Ui.CodeSchrift,
                    FontSize = 11,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 2, 0, 0),
                };
                zeile.Inlines.Add(new System.Windows.Documents.Run(spalte.Name) { Foreground = Ui.B("Akzent") });
                if (!string.IsNullOrWhiteSpace(spalte.Typ))
                    zeile.Inlines.Add(new System.Windows.Documents.Run("  " + spalte.Typ) { Foreground = Ui.B("TextGedimmt") });
                if (spalte.Primaer)
                    zeile.Inlines.Add(new System.Windows.Documents.Run("  PK") { Foreground = Ui.B("TextMittel") });
                else if (spalte.Pflicht)
                    zeile.Inlines.Add(new System.Windows.Documents.Run("  Pflicht") { Foreground = Ui.B("TextMittel") });
                if (spalte.Einzigartig && !spalte.Primaer)
                    zeile.Inlines.Add(new System.Windows.Documents.Run("  eindeutig") { Foreground = Ui.B("TextMittel") });
                if (spalte.Verweis != null)
                    zeile.Inlines.Add(new System.Windows.Documents.Run("  → " + spalte.Verweis) { Foreground = Ui.B("TextMittel") });
                box.Children.Add(zeile);
            }
            if (IstWerkstattEditor()) box.ContextMenu = WerkstattMenue(tabelle);
            SchemaListe.Children.Add(box);
        }

        foreach (var (art, titel) in new (string, string)[] { ("view", "Sichten"), ("index", "Indizes"), ("trigger", "Trigger") })
        {
            var liste = SqlKontext.Objekte.Where(o => o.Art == art).ToList();
            if (liste.Count == 0) continue;
            SchemaListe.Children.Add(new TextBlock
            {
                Text = titel,
                Foreground = Ui.B("TextGedimmt"),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 4, 0, 2),
            });
            foreach (var objekt in liste)
            {
                string text = objekt.Name;
                if (!string.IsNullOrWhiteSpace(objekt.Tabelle) && art != "view") text += "  ·  " + objekt.Tabelle;
                SchemaListe.Children.Add(new TextBlock
                {
                    Text = text,
                    FontFamily = Ui.CodeSchrift,
                    FontSize = 11,
                    Foreground = Ui.B("TextHell"),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 1, 0, 0),
                    ToolTip = objekt.Sql,
                });
            }
        }
    }

    SqlTabelle letzteTabelle;
    List<(string Titel, SqlTabelle Tabelle)> ergebnisSeiten = new();

    void ZeigeErgebnis(SqlTabelle tabelle, string meldung)
    {
        ErgebnisReiter.Children.Clear();
        ErgebnisReiter.Visibility = Visibility.Collapsed;
        ErgebnisFuellen(tabelle, meldung);
    }

    void ErgebnisSeitenSetzen(IReadOnlyList<(string Titel, SqlTabelle Tabelle)> seiten)
    {
        ergebnisSeiten = seiten?.Where(s => s.Tabelle is { HatSpalten: true }).ToList() ?? new();
        ErgebnisReiter.Children.Clear();
        if (ergebnisSeiten.Count < 2)
        {
            ErgebnisReiter.Visibility = Visibility.Collapsed;
            return;
        }
        ErgebnisReiter.Visibility = Visibility.Visible;
        for (int i = 0; i < ergebnisSeiten.Count; i++)
        {
            int index = i;
            var knopf = new Button
            {
                Content = ergebnisSeiten[i].Titel,
                Margin = new Thickness(0, 0, 6, 4),
                Padding = new Thickness(8, 3, 8, 3),
                Background = Ui.B("Karte"),
                Foreground = Ui.B("TextHell"),
                BorderBrush = Ui.B("Rand"),
            };
            knopf.Click += (_, _) => ErgebnisFuellen(ergebnisSeiten[index].Tabelle, ergebnisSeiten[index].Tabelle.Kurz);
            ErgebnisReiter.Children.Add(knopf);
        }
    }

    void ErgebnisFuellen(SqlTabelle tabelle, string meldung)
    {
        letzteTabelle = tabelle;
        if (tabelle == null || !tabelle.HatSpalten)
        {
            ErgebnisGitter.Visibility = Visibility.Collapsed;
            ErgebnisGitter.ItemsSource = null;
            ErgebnisGitter.Columns.Clear();
            AusgabeBox.Visibility = Visibility.Visible;
            AusgabeBox.Text = string.IsNullOrWhiteSpace(meldung) ? "0 Zeilen" : meldung;
            return;
        }

        var daten = new DataTable();
        var namen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var spalte in tabelle.Spalten)
        {
            string name = string.IsNullOrWhiteSpace(spalte) ? "spalte" : spalte;
            string eindeutig = name;
            int n = 2;
            while (!namen.Add(eindeutig)) eindeutig = name + " (" + n++ + ")";
            daten.Columns.Add(eindeutig, typeof(string));
        }
        foreach (var zeile in tabelle.Zeilen)
        {
            var row = daten.NewRow();
            for (int i = 0; i < daten.Columns.Count; i++)
            {
                string wert = zeile != null && i < zeile.Length ? zeile[i] : null;
                row[i] = wert == null ? DBNull.Value : wert;
            }
            daten.Rows.Add(row);
        }
        ErgebnisGitter.Columns.Clear();
        foreach (DataColumn spalte in daten.Columns)
        {
            string pfad = spalte.ColumnName.IndexOfAny(new[] { ' ', '.', '/', '[', ']' }) >= 0
                ? "[" + spalte.ColumnName.Replace("]", "]]") + "]"
                : spalte.ColumnName;
            ErgebnisGitter.Columns.Add(new SqlErgebnisSpalte
            {
                Header = spalte.ColumnName,
                Binding = new Binding(pfad),
                SortMemberPath = spalte.ColumnName,
                IsReadOnly = true,
            });
        }
        ErgebnisGitter.ItemsSource = daten.DefaultView;
        ErgebnisGitter.Visibility = Visibility.Visible;
        AusgabeBox.Visibility = Visibility.Collapsed;
        AusgabeBox.Clear();
    }

    void ErgebnisKopieren(object sender, DataGridRowClipboardEventArgs e)
    {
        if (e.Item is not DataRowView view) return;
        for (int i = 0; i < e.ClipboardRowContent.Count; i++)
        {
            var inhalt = e.ClipboardRowContent[i];
            string name = inhalt.Column?.SortMemberPath;
            if (string.IsNullOrEmpty(name) || !view.Row.Table.Columns.Contains(name)) continue;
            object wert = view[name];
            string text = wert == null || wert == DBNull.Value ? "NULL" : wert.ToString();
            e.ClipboardRowContent[i] = new DataGridClipboardCellContent(e.Item, inhalt.Column, text);
        }
    }

    void ErgebnisLeeren()
    {
        ErgebnisReiter.Children.Clear();
        ErgebnisReiter.Visibility = Visibility.Collapsed;
        ergebnisSeiten.Clear();
        ErgebnisGitter.ItemsSource = null;
        ErgebnisGitter.Columns.Clear();
        ErgebnisGitter.Visibility = Visibility.Collapsed;
        AusgabeBox.Clear();
        AusgabeBox.Visibility = Visibility.Visible;
    }

    /// <summary>NULL steht kursiv, ein leerer Text bleibt leer und hat einen anderen Hintergrund.</summary>
    sealed class SqlErgebnisSpalte : DataGridTextColumn
    {
        protected override FrameworkElement GenerateElement(DataGridCell cell, object dataItem)
        {
            var block = (TextBlock)base.GenerateElement(cell, dataItem);
            object wert = null;
            string name = SortMemberPath;
            if (dataItem is DataRowView view && !string.IsNullOrEmpty(name) && view.Row.Table.Columns.Contains(name))
                wert = view[name];
            var anzeige = SqlWerkbank.Zelle(wert == null || wert == DBNull.Value ? null : wert.ToString());
            block.Text = anzeige.Text;
            block.FontStyle = anzeige.IstNull ? FontStyles.Italic : FontStyles.Normal;
            block.Foreground = anzeige.IstNull
                ? new SolidColorBrush(Color.FromRgb(0x8A, 0x93, 0xA3))
                : new SolidColorBrush(Color.FromRgb(0xD8, 0xDC, 0xE4));
            block.ToolTip = anzeige.IstNull ? "NULL, kein Wert" : anzeige.IstLeer ? "Leerer Text" : anzeige.Text == "NULL" ? "Text NULL" : null;
            cell.Background = anzeige.IstLeer
                ? new SolidColorBrush(Color.FromRgb(0x1A, 0x24, 0x33))
                : Brushes.Transparent;
            return block;
        }
    }
}
