using System.Windows;
using System.Windows.Controls;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>CSV-Vorschau und Spaltenzuordnung. Die Quelldatei wird nicht beschrieben.</summary>
public sealed class CsvImportFenster : Window
{
    readonly SqlWerkbank.CsvTabelle csv;
    readonly ComboBox tabelle = new() { MinWidth = 180 };
    readonly List<ComboBox> ziele = new();

    public string Sql { get; private set; }
    public string Quelldatei { get; }

    public CsvImportFenster(SqlWerkbank.CsvTabelle csv, IReadOnlyList<SqlTabelleInfo> tabellen, string quelldatei)
    {
        this.csv = csv;
        Quelldatei = quelldatei;
        Title = "CSV importieren";
        Width = 720;
        Height = 520;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Ui.B("Hintergrund");
        Foreground = Ui.B("TextHell");
        var wurzel = new DockPanel { Margin = new Thickness(16) };
        var kopf = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        kopf.Children.Add(new TextBlock
        {
            Text = "Die Datei bleibt unverändert. NULL, ein leerer Text und das Wort NULL werden getrennt übernommen.",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 8),
        });
        var wahl = new StackPanel { Orientation = Orientation.Horizontal };
        wahl.Children.Add(new TextBlock { Text = "Zieltabelle", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
        foreach (var t in tabellen) tabelle.Items.Add(t.Name);
        if (tabelle.Items.Count > 0) tabelle.SelectedIndex = 0;
        tabelle.SelectionChanged += (_, _) => ZieleFuellen(tabellen);
        wahl.Children.Add(tabelle);
        kopf.Children.Add(wahl);
        DockPanel.SetDock(kopf, Dock.Top);
        wurzel.Children.Add(kopf);

        var fuss = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        var abbrechen = Ui.Knopf("Abbrechen", (_, _) => { DialogResult = false; Close(); });
        var ok = Ui.Knopf("SQL anzeigen", (_, _) => Uebernehmen(), true);
        ok.Margin = new Thickness(8, 0, 0, 0);
        fuss.Children.Add(abbrechen);
        fuss.Children.Add(ok);
        DockPanel.SetDock(fuss, Dock.Bottom);
        wurzel.Children.Add(fuss);

        var raster = new Grid { Margin = new Thickness(0, 8, 0, 0) };
        raster.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        raster.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        int zeile = 0;
        foreach (var spalte in csv.Spalten)
        {
            raster.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var links = new TextBlock { Text = spalte, Margin = new Thickness(0, 4, 8, 4), FontFamily = Ui.CodeSchrift };
            var ziel = new ComboBox { Margin = new Thickness(0, 2, 0, 2) };
            Grid.SetRow(links, zeile);
            Grid.SetRow(ziel, zeile);
            Grid.SetColumn(ziel, 1);
            raster.Children.Add(links);
            raster.Children.Add(ziel);
            ziele.Add(ziel);
            zeile++;
        }
        ZieleFuellen(tabellen);
        var vorschau = new TextBlock
        {
            FontFamily = Ui.CodeSchrift,
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 12, 0, 0),
            Text = Vorschau(),
        };
        var spalteInhalt = new StackPanel();
        spalteInhalt.Children.Add(raster);
        spalteInhalt.Children.Add(vorschau);
        wurzel.Children.Add(new ScrollViewer { Content = spalteInhalt, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = wurzel;
    }

    void ZieleFuellen(IReadOnlyList<SqlTabelleInfo> tabellen)
    {
        string gewaehlt = tabelle.SelectedItem as string ?? "";
        var spalten = tabellen.FirstOrDefault(t => t.Name == gewaehlt)?.Spalten.Select(s => s.Name).ToList() ?? new List<string>();
        for (int i = 0; i < ziele.Count; i++)
        {
            var box = ziele[i];
            box.Items.Clear();
            box.Items.Add("(nicht übernehmen)");
            foreach (var name in spalten) box.Items.Add(name);
            string kopf = csv.Spalten[i];
            int treffer = spalten.FindIndex(s => s.Equals(kopf, StringComparison.OrdinalIgnoreCase));
            box.SelectedIndex = treffer >= 0 ? treffer + 1 : 0;
        }
    }

    string Vorschau()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(string.Join(" | ", csv.Spalten));
        foreach (var zeile in csv.Zeilen.Take(8))
        {
            sb.AppendLine(string.Join(" | ", zeile.Select(z => z == null ? "NULL" : z.Length == 0 ? "\"\"" : z)));
        }
        if (csv.Zeilen.Count > 8) sb.Append('…');
        return sb.ToString();
    }

    void Uebernehmen()
    {
        try
        {
            string ziel = tabelle.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(ziel)) throw new ArgumentException("Wähle eine Zieltabelle.");
            var zuordnung = new Dictionary<string, string>();
            for (int i = 0; i < csv.Spalten.Count; i++)
            {
                string wert = ziele[i].SelectedItem as string;
                zuordnung[csv.Spalten[i]] = string.IsNullOrWhiteSpace(wert) || wert.StartsWith("(", StringComparison.Ordinal) ? "" : wert;
            }
            Sql = SqlWerkbank.InsertAusCsv(ziel, csv, zuordnung);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            _ = DialogService.ShowAsync("CSV", ex.Message, DialogKind.Warnung, "OK");
        }
    }
}
