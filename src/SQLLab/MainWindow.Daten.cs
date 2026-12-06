using System.Data;
using System.Windows;
using System.Windows.Controls;
using SQLLab.Engine;

namespace SQLLab;

public partial class MainWindow
{
    string spielwieseDb = "schule";
    bool dbSync;

    void DatenbankenEinrichten()
    {
        dbSync = true;
        FrameworkAuswahl.Items.Clear();
        foreach (var (id, titel) in BeispielDatenbanken.Alle)
            FrameworkAuswahl.Items.Add(new ComboBoxItem { Content = titel, Tag = id });
        FrameworkAuswahl.Items.Add(new ComboBoxItem { Content = "Leer", Tag = "" });
        FrameworkAuswahl.SelectedIndex = 0;
        FrameworkAuswahl.SelectionChanged += DatenbankGewaehlt;
        dbSync = false;
    }

    void DatenbankGewaehlt(object sender, SelectionChangedEventArgs e)
    {
        if (dbSync) return;
        if (FrameworkAuswahl.SelectedItem is not ComboBoxItem item) return;
        spielwieseDb = item.Tag as string ?? "";
        if (editorSchluessel == "spielwiese") SchemaSetzen(spielwieseDb);
    }

    /// <summary>Stellt die Beispieldatenbank der Spielwiese um und lädt ihr Schema.</summary>
    void WaehleDatenbank(string id)
    {
        spielwieseDb = id ?? "";
        ComboWaehlen(spielwieseDb);
        if (editorSchluessel == "spielwiese") SchemaSetzen(spielwieseDb);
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
        SchemaListe.Children.Clear();
        var schema = SqlKontext.Schema;
        if (schema.Count == 0)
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
                if (spalte.Verweis != null)
                    zeile.Inlines.Add(new System.Windows.Documents.Run("  → " + spalte.Verweis) { Foreground = Ui.B("TextMittel") });
                box.Children.Add(zeile);
            }
            SchemaListe.Children.Add(box);
        }
    }

    void ZeigeErgebnis(SqlTabelle tabelle, string meldung)
    {
        if (tabelle == null || !tabelle.HatSpalten)
        {
            ErgebnisGitter.Visibility = Visibility.Collapsed;
            ErgebnisGitter.ItemsSource = null;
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
            daten.Columns.Add(eindeutig);
        }
        foreach (var zeile in tabelle.Zeilen)
        {
            var row = daten.NewRow();
            for (int i = 0; i < daten.Columns.Count; i++)
                row[i] = zeile != null && i < zeile.Length && zeile[i] != null ? zeile[i] : "NULL";
            daten.Rows.Add(row);
        }
        ErgebnisGitter.ItemsSource = daten.DefaultView;
        ErgebnisGitter.Visibility = Visibility.Visible;
        AusgabeBox.Visibility = Visibility.Collapsed;
        AusgabeBox.Clear();
    }

    void ErgebnisLeeren()
    {
        ErgebnisGitter.ItemsSource = null;
        ErgebnisGitter.Visibility = Visibility.Collapsed;
        AusgabeBox.Clear();
        AusgabeBox.Visibility = Visibility.Visible;
    }
}
