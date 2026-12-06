using System.Windows;
using System.Windows.Controls;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>Grafischer Tabellenentwurf. Das SQL wird zurückgegeben und erst nach Bestätigung ausgeführt.</summary>
public sealed class EntwurfFenster : Window
{
    readonly List<Zeile> zeilen = new();
    readonly StackPanel liste = new();
    readonly TextBox name = new() { FontFamily = Ui.CodeSchrift, FontSize = 14, Padding = new Thickness(6, 4, 6, 4) };
    readonly bool umbau;
    readonly TabellenEntwurf ausgang;

    public string Sql { get; private set; }

    public EntwurfFenster(TabellenEntwurf entwurf, bool vorhanden)
    {
        umbau = vorhanden;
        ausgang = entwurf;
        Title = vorhanden ? "Tabelle ändern" : "Tabelle entwerfen";
        Width = 760;
        Height = 560;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = Ui.B("Hintergrund");
        Foreground = Ui.B("TextHell");
        var wurzel = new DockPanel { Margin = new Thickness(16) };
        var kopf = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
        kopf.Children.Add(new TextBlock
        {
            Text = vorhanden
                ? "SQLite ändert einen Spaltentyp nicht direkt. Der Umbau legt die Tabelle neu an und übernimmt die Zeilen."
                : "Lege die Spalten fest. Das SQL siehst du, bevor es ausgeführt wird.",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 8),
        });
        var namensZeile = new DockPanel();
        namensZeile.Children.Add(new TextBlock { Text = "Tabellenname", VerticalAlignment = VerticalAlignment.Center, Width = 120 });
        namensZeile.Children.Add(name);
        kopf.Children.Add(namensZeile);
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

        var plus = Ui.Knopf("Spalte hinzufügen", (_, _) => NeueZeile(new SpaltenEntwurf("spalte", "TEXT", false, false, false, null, null)), false, "\uE710");
        plus.HorizontalAlignment = HorizontalAlignment.Left;
        plus.Margin = new Thickness(0, 0, 0, 8);
        DockPanel.SetDock(plus, Dock.Top);
        wurzel.Children.Add(plus);

        wurzel.Children.Add(new ScrollViewer { Content = liste, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = wurzel;
        name.Text = entwurf.Name;
        foreach (var spalte in entwurf.Spalten) NeueZeile(spalte);
    }

    void NeueZeile(SpaltenEntwurf s)
    {
        var zeile = new Zeile(s);
        var loeschen = Ui.Knopf("Entfernen", (_, _) => { zeilen.Remove(zeile); liste.Children.Remove(zeile.Panel); });
        loeschen.Margin = new Thickness(8, 0, 0, 0);
        DockPanel.SetDock(loeschen, Dock.Right);
        zeile.Panel.Children.Add(loeschen);
        zeilen.Add(zeile);
        liste.Children.Add(zeile.Panel);
    }

    void Uebernehmen()
    {
        try
        {
            var entwurf = new TabellenEntwurf(name.Text.Trim(), zeilen.Select(z => z.Lesen()).ToList());
            Sql = umbau ? SqlWerkbank.UmbauSql(ausgang, entwurf) : SqlWerkbank.CreateSql(entwurf);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            _ = DialogService.ShowAsync("Entwurf", ex.Message, DialogKind.Warnung, "OK");
        }
    }

    sealed class Zeile
    {
        readonly TextBox name = Feld();
        readonly TextBox typ = Feld();
        readonly CheckBox primaer = Haken("Schlüssel");
        readonly CheckBox pflicht = Haken("Pflicht");
        readonly CheckBox einzig = Haken("Eindeutig");
        readonly TextBox verweisTabelle = Feld();
        readonly TextBox verweisSpalte = Feld();
        readonly string bisher;
        public DockPanel Panel { get; } = new() { Margin = new Thickness(0, 0, 0, 8) };

        public Zeile(SpaltenEntwurf s)
        {
            bisher = s.BisherigerName ?? s.Name;
            name.Text = s.Name;
            typ.Text = string.IsNullOrWhiteSpace(s.Typ) ? "TEXT" : s.Typ;
            primaer.IsChecked = s.Primaer;
            pflicht.IsChecked = s.Pflicht;
            einzig.IsChecked = s.Einzigartig;
            verweisTabelle.Text = s.VerweisTabelle ?? "";
            verweisSpalte.Text = s.VerweisSpalte ?? "";
            Panel.Children.Add(name);
            Panel.Children.Add(typ);
            Panel.Children.Add(primaer);
            Panel.Children.Add(pflicht);
            Panel.Children.Add(einzig);
            Panel.Children.Add(verweisTabelle);
            Panel.Children.Add(verweisSpalte);
            name.Width = typ.Width = 110;
            verweisTabelle.Width = verweisSpalte.Width = 90;
            name.ToolTip = "Spaltenname";
            typ.ToolTip = "INTEGER, TEXT, REAL oder BLOB";
            verweisTabelle.ToolTip = "Verweist auf Tabelle";
            verweisSpalte.ToolTip = "Verweist auf Spalte";
        }

        public SpaltenEntwurf Lesen() => new(
            name.Text.Trim(),
            typ.Text.Trim(),
            pflicht.IsChecked == true || primaer.IsChecked == true,
            primaer.IsChecked == true,
            einzig.IsChecked == true,
            Leer(verweisTabelle.Text),
            Leer(verweisSpalte.Text),
            bisher);

        static string Leer(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        static TextBox Feld() => new() { FontFamily = Ui.CodeSchrift, Margin = new Thickness(0, 0, 6, 0), Padding = new Thickness(4, 3, 4, 3) };
        static CheckBox Haken(string text) => new() { Content = text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0), Foreground = Ui.B("TextHell") };
    }
}
