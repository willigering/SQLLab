using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>
/// Navigator links im Code-Editor, aufgebaut wie in DBeaver: Datenbank › Tabellen (Anzahl) › Tabelle › Spalten mit Typ
/// und Schlüssel-Symbol, dazu Views. Klick klappt auf und zu, Doppelklick fügt den Namen in den Editor ein.
/// </summary>
public partial class MainWindow
{
    /// <summary>Aufgeklappte Einträge (Pfad wie „nordwind/Tabellen/Kunden“). Bleibt beim Neu-Lesen erhalten.</summary>
    readonly HashSet<string> navigatorOffen = new(StringComparer.Ordinal);
    readonly HashSet<string> navigatorBekannt = new(StringComparer.Ordinal);

    /// <summary>Name der Datenbank, die der Navigator gerade zeigt.</summary>
    string NavigatorDatenbank()
    {
        if (IstWerkstattEditor()) return "werkstatt";
        string vorbereitung = SqlKontext.Vorbereitung ?? "";
        if (vorbereitung.Trim().Length == 0) return "leer";
        string kopf = vorbereitung.Replace("\r\n", "\n").Split('\n')[0].Trim();
        if (BeispielDatenbanken.IstNordwind(kopf)) return BeispielDatenbanken.NordwindId;
        string name = DatenbankName(vorbereitung);
        return name.Length > 0 ? name : "aufgabe";
    }

    void NavigatorNeu_Click(object sender, RoutedEventArgs e)
    {
        if (IstWerkstattEditor()) _ = WerkstattSchemaZeigen();
        else if (editorSchluessel == "pruefung") { SqlKontext.Setzen(SqlKontext.Vorbereitung); ZeichneSchema(); }
        else SchemaAktualisieren();
        Status("Navigator neu gelesen.", "TextGedimmt");
    }

    void ZeichneNavigator()
    {
        SchemaListe.Children.Clear();
        var wurzel = SchemaBaum.Bauen(NavigatorDatenbank(), SqlKontext.Schema, SqlKontext.Objekte);
        // Beim ersten Anblick sind Datenbank und Tabellen-Ordner offen, wie in DBeaver nach dem Verbinden.
        foreach (string pfad in new[] { wurzel.Name, wurzel.Name + "/Tabellen" })
            if (navigatorBekannt.Add(pfad)) navigatorOffen.Add(pfad);
        SchemaListe.Children.Add(NavigatorKnoten(wurzel, wurzel.Name, 0, null));
        if (SqlKontext.Schema.Count == 0 && SqlKontext.Objekte.Count == 0)
            SchemaListe.Children.Add(new TextBlock
            {
                Text = "Keine Tabelle geladen.",
                Foreground = Ui.B("TextGedimmt"),
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(30, 4, 4, 0),
            });
    }

    /// <summary>Ein Eintrag samt Unterpunkten. Auf- und Zuklappen baut nichts neu, damit ein Doppelklick beim selben Eintrag ankommt.</summary>
    FrameworkElement NavigatorKnoten(BaumKnoten k, string pfad, int tiefe, SqlTabelleInfo tabelle)
    {
        bool offen = navigatorOffen.Contains(pfad);
        var block = new StackPanel();
        StackPanel kinder = null;
        TextBlock pfeil = null;
        var zeile = new Grid { Margin = new Thickness(0, 0, 0, 0), Background = Brushes.Transparent, Cursor = Cursors.Hand, MinHeight = 22 };
        zeile.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(6 + tiefe * 14) });
        zeile.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
        zeile.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        zeile.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        zeile.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        if (k.Aufklappbar)
        {
            pfeil = new TextBlock
            {
                Text = offen ? "\uE70D" : "\uE76C",
                FontFamily = Ui.Icons,
                FontSize = 8,
                Foreground = Ui.B("TextGedimmt"),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            Grid.SetColumn(pfeil, 1);
            zeile.Children.Add(pfeil);
        }
        var symbol = NavigatorSymbol(k);
        Grid.SetColumn(symbol, 2);
        zeile.Children.Add(symbol);

        var name = new TextBlock
        {
            Text = k.Name,
            FontSize = 12,
            Foreground = Ui.B("TextHell"),
            FontWeight = k.Art == BaumArt.Datenbank ? FontWeights.Bold : FontWeights.Normal,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,   // lange Namen werden umgebrochen, nicht abgeschnitten
            Margin = new Thickness(2, 3, 6, 3),
        };
        Grid.SetColumn(name, 3);
        zeile.Children.Add(name);

        string rechts = k.Art == BaumArt.Ordner ? (k.Anzahl ?? 0).ToString() : k.Art == BaumArt.Spalte ? k.Typ ?? "" : "";
        if (rechts.Length > 0)
        {
            var info = new TextBlock
            {
                Text = rechts,
                FontFamily = Ui.CodeSchrift,
                FontSize = 10.5,
                Foreground = Ui.B("TextGedimmt"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0, 8, 0),
            };
            Grid.SetColumn(info, 4);
            zeile.Children.Add(info);
        }

        zeile.ToolTip = k.Art switch
        {
            BaumArt.Spalte => (k.Primaer ? "Primärschlüssel · " : "") + (string.IsNullOrEmpty(k.Typ) ? "ohne Typ" : k.Typ)
                + (k.Verweis != null ? " · verweist auf " + k.Verweis : "") + "\nDoppelklick fügt den Namen in den Editor ein.",
            BaumArt.Tabelle or BaumArt.Sicht => (k.Sql ?? k.Name) + "\n\nDoppelklick fügt den Namen in den Editor ein.",
            BaumArt.Index or BaumArt.Trigger => k.Sql ?? k.Name,
            _ => null,
        };
        zeile.MouseEnter += (_, _) => zeile.Background = Ui.B("EditorZeile");
        zeile.MouseLeave += (_, _) => zeile.Background = Brushes.Transparent;
        zeile.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ClickCount == 2 && k.Art is BaumArt.Tabelle or BaumArt.Sicht or BaumArt.Spalte)
            {
                // Der erste Klick hat schon auf- oder zugeklappt: wieder herstellen und den Namen einfügen.
                if (k.Aufklappbar) Umschalten();
                NameInEditor(k.Name);
                e.Handled = true;
                return;
            }
            if (e.ClickCount == 1 && k.Aufklappbar) { Umschalten(); e.Handled = true; }
        };

        void KinderBauen()
        {
            if (kinder != null) return;
            kinder = new StackPanel();
            foreach (var kind in k.Unter)
            {
                SqlTabelleInfo info = kind.Art == BaumArt.Tabelle ? SqlKontext.Schema.FirstOrDefault(t => t.Name == kind.Name) : tabelle;
                kinder.Children.Add(NavigatorKnoten(kind, pfad + "/" + kind.Name, tiefe + 1, info));
            }
            block.Children.Add(kinder);
        }

        void Umschalten()
        {
            bool jetztOffen = !navigatorOffen.Remove(pfad);
            if (jetztOffen) { navigatorOffen.Add(pfad); KinderBauen(); }
            if (kinder != null) kinder.Visibility = jetztOffen ? Visibility.Visible : Visibility.Collapsed;
            if (pfeil != null) pfeil.Text = jetztOffen ? "\uE70D" : "\uE76C";
        }
        if (k.Art == BaumArt.Tabelle && tabelle != null && IstWerkstattEditor()) zeile.ContextMenu = WerkstattMenue(tabelle);
        block.Children.Add(zeile);
        if (offen && k.Aufklappbar) KinderBauen();
        return block;
    }

    /// <summary>Fügt einen Tabellen- oder Spaltennamen am Cursor ein, mit Backticks, wenn der Name einen Bindestrich o. Ä. hat.</summary>
    void NameInEditor(string name)
    {
        string text = SchemaBaum.NameZumEinfuegen(name);
        int pos = Math.Clamp(Editor.CaretOffset, 0, Editor.Document.TextLength);
        // Steht der Cursor noch im Aufgaben-Kommentar, kommt der Name in die Zeile darunter.
        int kopfEnde = AufgabenKopfEnde();
        if (pos < kopfEnde) pos = Math.Min(kopfEnde, Editor.Document.TextLength);
        if (pos > 0)
        {
            char vor = Editor.Document.GetCharAt(pos - 1);
            if (char.IsLetterOrDigit(vor) || vor is '_' or '`' or ')') text = " " + text;
        }
        Editor.Document.Insert(pos, text);
        Editor.CaretOffset = pos + text.Length;
        Editor.Focus();
    }

    /// <summary>Kleine Symbole wie in DBeaver: Datenbank, Ordner, Tabelle, Sicht, Spalte und Schlüssel.</summary>
    FrameworkElement NavigatorSymbol(BaumKnoten k)
    {
        (string geometrie, string farbe, bool gefuellt) = k.Art switch
        {
            BaumArt.Datenbank => ("M1,3 C1,0.5 13,0.5 13,3 L13,11 C13,13.5 1,13.5 1,11 Z M1,3 C1,5.5 13,5.5 13,3 M1,7 C1,9.5 13,9.5 13,7", "Gelb", false),
            BaumArt.Ordner => ("M0.5,2.5 L5,2.5 L6.5,4 L13.5,4 L13.5,12 L0.5,12 Z", "TextGedimmt", false),
            BaumArt.Tabelle => ("M1,2 L13,2 L13,12 L1,12 Z M1,5 L13,5 M1,8.5 L13,8.5 M5,5 L5,12", "Akzent", false),
            BaumArt.Sicht => ("M1,2 L13,2 L13,12 L1,12 Z M1,5 L13,5 M4,8.5 C6,6.5 8,6.5 10,8.5 C8,10.5 6,10.5 4,8.5", "Zweitfarbe", false),
            BaumArt.Index => ("M2,2 L2,12 M5,4 L12,4 M5,7 L12,7 M5,10 L12,10", "TextGedimmt", false),
            BaumArt.Trigger => ("M8,1 L3,8 L7,8 L6,13 L11,6 L7,6 Z", "TextGedimmt", false),
            _ when k.Primaer => ("M4.5,4 m-3,0 a3,3 0 1,0 6,0 a3,3 0 1,0 -6,0 M7.5,4 L13,4 M11,4 L11,7 M13,4 L13,6.5", "Gelb", false),
            _ => ("M3,2 L11,2 L11,12 L3,12 Z", "TextGedimmt", false),
        };
        Brush pinsel;
        try { pinsel = Ui.B(farbe); } catch { pinsel = Ui.B("TextGedimmt"); }
        var pfad = new Path
        {
            Data = Geometry.Parse(geometrie),
            Stroke = pinsel,
            StrokeThickness = 1.2,
            Fill = gefuellt ? pinsel : null,
            Width = 14,
            Height = 14,
            Stretch = Stretch.None,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            SnapsToDevicePixels = true,
        };
        if (k.Art == BaumArt.Spalte && k.Primaer) pfad.Margin = new Thickness(0, 2, 0, 0);
        return pfad;
    }
}
