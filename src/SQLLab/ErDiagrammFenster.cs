using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>ER-Diagramm. Linien nur für echte Fremdschlüssel, Krähenfuß nur bei einer Mehrfachseite.</summary>
public sealed class ErDiagrammFenster : Window
{
    readonly List<SqlTabelleInfo> tabellen;
    readonly Canvas flaeche = new() { Background = new SolidColorBrush(Color.FromRgb(0x12, 0x16, 0x1C)) };
    readonly Canvas karten = new();
    readonly Canvas linien = new();
    readonly Dictionary<string, Border> kartenNachName = new(StringComparer.OrdinalIgnoreCase);
    readonly ScaleTransform zoom = new(1, 1);
    Point? schieben;

    public ErDiagrammFenster(IReadOnlyList<SqlTabelleInfo> tabellen)
    {
        this.tabellen = tabellen.ToList();
        Title = "ER-Diagramm";
        Width = 980;
        Height = 680;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(0x12, 0x16, 0x1C));
        var wurzel = new DockPanel();
        var leiste = new WrapPanel { Margin = new Thickness(12, 10, 12, 8) };
        leiste.Children.Add(Knopf("SVG speichern", (_, _) => Speichern("svg")));
        leiste.Children.Add(Knopf("PNG speichern", (_, _) => Speichern("png")));
        leiste.Children.Add(new TextBlock
        {
            Text = "Ziehen bewegt eine Tabelle. Das Mausrad zoomt. Leere Fläche verschiebt die Ansicht.",
            Foreground = new SolidColorBrush(Color.FromRgb(0x9A, 0xA3, 0xB2)),
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(8, 4, 0, 0),
        });
        DockPanel.SetDock(leiste, Dock.Top);
        wurzel.Children.Add(leiste);
        flaeche.Children.Add(linien);
        flaeche.Children.Add(karten);
        flaeche.LayoutTransform = zoom;
        flaeche.MouseWheel += (_, e) =>
        {
            double faktor = e.Delta > 0 ? 1.1 : 0.9;
            zoom.ScaleX = Math.Clamp(zoom.ScaleX * faktor, 0.4, 2.5);
            zoom.ScaleY = zoom.ScaleX;
            e.Handled = true;
        };
        flaeche.MouseLeftButtonDown += FlaecheZiehenStart;
        flaeche.MouseLeftButtonUp += (_, _) => schieben = null;
        flaeche.MouseMove += FlaecheZiehen;
        var sicht = new ScrollViewer { Content = flaeche, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        wurzel.Children.Add(sicht);
        Content = wurzel;
        Loaded += (_, _) => Aufbau();
    }

    void Aufbau()
    {
        karten.Children.Clear();
        kartenNachName.Clear();
        for (int i = 0; i < tabellen.Count; i++)
        {
            var tabelle = tabellen[i];
            var kasten = Karte(tabelle);
            Canvas.SetLeft(kasten, 40 + (i % 3) * 280);
            Canvas.SetTop(kasten, 40 + (i / 3) * 200);
            karten.Children.Add(kasten);
            kartenNachName[tabelle.Name] = kasten;
            kasten.MouseLeftButtonDown += KarteZiehenStart;
            kasten.MouseMove += KarteZiehen;
            kasten.MouseLeftButtonUp += (_, e) => kasten.ReleaseMouseCapture();
        }
        flaeche.Width = Math.Max(900, 80 + ((Math.Min(tabellen.Count, 3)) * 280));
        flaeche.Height = Math.Max(600, 80 + ((tabellen.Count + 2) / 3) * 200);
        Linien();
    }

    Border Karte(SqlTabelleInfo tabelle)
    {
        var spalten = new StackPanel();
        spalten.Children.Add(new TextBlock
        {
            Text = tabelle.Name,
            FontWeight = FontWeights.SemiBold,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 0, 0, 6),
        });
        foreach (var s in tabelle.Spalten)
        {
            string mark = s.Primaer ? "  PK" : s.Pflicht ? "  Pflicht" : "";
            if (s.Verweis != null) mark += "  → " + s.Verweis;
            spalten.Children.Add(new TextBlock
            {
                Text = s.Name + "  " + s.Typ + mark,
                Foreground = new SolidColorBrush(Color.FromRgb(0xC5, 0xD0, 0xDE)),
                FontFamily = Ui.CodeSchrift,
                FontSize = 11,
            });
        }
        return new Border
        {
            Width = 220,
            Background = new SolidColorBrush(Color.FromRgb(0x1A, 0x23, 0x30)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0x3A, 0xA0, 0xFF)),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(10, 8, 10, 8),
            Child = spalten,
            Cursor = Cursors.SizeAll,
            Tag = tabelle.Name,
        };
    }

    void Linien()
    {
        linien.Children.Clear();
        var pinsel = new SolidColorBrush(Color.FromRgb(0x3A, 0xA0, 0xFF));
        foreach (var kante in SqlWerkbank.Beziehungen(tabellen))
        {
            if (!kartenNachName.TryGetValue(kante.VonTabelle, out var von) || !kartenNachName.TryGetValue(kante.NachTabelle, out var nach))
                continue;
            double x1 = Canvas.GetLeft(von);
            double y1 = Canvas.GetTop(von) + 28;
            double x2 = Canvas.GetLeft(nach) + nach.Width;
            double y2 = Canvas.GetTop(nach) + 28;
            if (x1 > Canvas.GetLeft(nach)) { x1 += von.Width; x2 = Canvas.GetLeft(nach); }
            linien.Children.Add(new Line { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = pinsel, StrokeThickness = 1.4 });
            Kralle(x1, y1, x2, y2, kante.Viele, kante.Pflicht, pinsel);
        }
    }

    void Kralle(double x1, double y1, double x2, double y2, bool viele, bool pflicht, Brush pinsel)
    {
        double dx = x1 - x2, dy = y1 - y2;
        double laenge = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        double ux = dx / laenge, uy = dy / laenge, px = -uy, py = ux;
        double bx = x1 - ux * 14, by = y1 - uy * 14;
        linien.Children.Add(new Line { X1 = bx + px * 7, Y1 = by + py * 7, X2 = bx - px * 7, Y2 = by - py * 7, Stroke = pinsel, StrokeThickness = 1.4 });
        if (viele)
        {
            linien.Children.Add(Strich(x1, y1, bx + px * 8, by + py * 8, pinsel));
            linien.Children.Add(Strich(x1, y1, bx, by, pinsel));
            linien.Children.Add(Strich(x1, y1, bx - px * 8, by - py * 8, pinsel));
        }
        if (!pflicht)
        {
            linien.Children.Add(new Ellipse
            {
                Width = 8, Height = 8, Stroke = pinsel, Fill = Brushes.Transparent,
            });
            Canvas.SetLeft(linien.Children[^1], x1 - ux * 24 - 4);
            Canvas.SetTop(linien.Children[^1], y1 - uy * 24 - 4);
        }
    }

    static Line Strich(double x1, double y1, double x2, double y2, Brush pinsel) =>
        new() { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = pinsel, StrokeThickness = 1.4 };

    void KarteZiehenStart(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Border kasten) return;
        kasten.Tag = e.GetPosition(karten);
        kasten.CaptureMouse();
        e.Handled = true;
    }

    void KarteZiehen(object sender, MouseEventArgs e)
    {
        if (sender is not Border kasten || e.LeftButton != MouseButtonState.Pressed || kasten.Tag is not Point start) return;
        var jetzt = e.GetPosition(karten);
        Canvas.SetLeft(kasten, Canvas.GetLeft(kasten) + jetzt.X - start.X);
        Canvas.SetTop(kasten, Canvas.GetTop(kasten) + jetzt.Y - start.Y);
        kasten.Tag = jetzt;
        Linien();
    }

    void FlaecheZiehenStart(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource != flaeche && e.OriginalSource != linien) return;
        schieben = e.GetPosition(this);
        flaeche.CaptureMouse();
    }

    void FlaecheZiehen(object sender, MouseEventArgs e)
    {
        if (schieben == null || e.LeftButton != MouseButtonState.Pressed) return;
        var jetzt = e.GetPosition(this);
        var versatz = jetzt - schieben.Value;
        if (Content is DockPanel dock && dock.Children.OfType<ScrollViewer>().FirstOrDefault() is ScrollViewer sicht)
        {
            sicht.ScrollToHorizontalOffset(sicht.HorizontalOffset - versatz.X);
            sicht.ScrollToVerticalOffset(sicht.VerticalOffset - versatz.Y);
            schieben = jetzt;
        }
    }

    void Speichern(string art)
    {
        var dlg = new SaveFileDialog
        {
            Filter = art == "png" ? "PNG (*.png)|*.png" : "SVG (*.svg)|*.svg",
            FileName = art == "png" ? "er-diagramm.png" : "er-diagramm.svg",
        };
        if (dlg.ShowDialog() != true) return;
        try
        {
            if (art == "svg")
            {
                var orte = kartenNachName.ToDictionary(kv => kv.Key, kv => (Canvas.GetLeft(kv.Value), Canvas.GetTop(kv.Value)), StringComparer.OrdinalIgnoreCase);
                File.WriteAllText(dlg.FileName, SqlWerkbank.Svg(tabellen, orte), new UTF8Encoding(false));
            }
            else
            {
                flaeche.Measure(new Size(flaeche.Width, flaeche.Height));
                flaeche.Arrange(new Rect(0, 0, flaeche.Width, flaeche.Height));
                var bild = new RenderTargetBitmap((int)Math.Ceiling(flaeche.Width), (int)Math.Ceiling(flaeche.Height), 96, 96, PixelFormats.Pbgra32);
                bild.Render(flaeche);
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bild));
                using var strom = File.Create(dlg.FileName);
                encoder.Save(strom);
            }
        }
        catch (Exception ex)
        {
            _ = DialogService.ShowAsync("Diagramm", ex.Message, DialogKind.Warnung, "OK");
        }
    }

    static Button Knopf(string text, RoutedEventHandler klick)
    {
        var knopf = Ui.Knopf(text, klick, false);
        knopf.Margin = new Thickness(0, 0, 8, 0);
        return knopf;
    }
}
