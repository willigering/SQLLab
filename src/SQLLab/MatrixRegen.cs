using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace SQLLab;

/// <summary>
/// Ruhiger Datenbank-Hintergrund. Stilisierte Tabellen schweben langsam, feine Linien bleiben
/// an ihren Kanten hängen. Gelegentlich wandert ein Lichtimpuls über eine Verbindung.
/// Ein Ausführen-Impuls läuft einmal durch das Schema. Kein Text, keine fallenden Zeichen.
/// </summary>
public sealed class MatrixRegen : FrameworkElement
{
    readonly record struct Tabelle(double X, double Y, double Breite, int Zeilen, double Tiefe, double Phase, double TempoFaktor, double Drift, bool Tuerkis, int Muster);
    readonly record struct Kante(int Von, int Nach, int Schritt, double Versatz, bool Tuerkis);

    // Ein zusammenhängendes Schema. „Schritt“ ist der Abstand vom Ursprung, damit der Ausführen-Impuls nach außen läuft.
    static readonly Tabelle[] Tabellen =
    {
        new(0.16, 0.22, 0.20, 3, 0.08, 0.4, 0.82, 24, false, 0),
        new(0.40, 0.15, 0.155, 3, 0.42, 2.1, 0.64, 16, true, 1),
        new(0.24, 0.54, 0.185, 4, 0.00, 1.2, 1.00, 28, false, 2),
        new(0.50, 0.46, 0.17, 3, 0.26, 2.8, 0.76, 18, true, 3),
        new(0.73, 0.22, 0.125, 2, 0.74, 0.2, 0.52, 12, false, 1),
        new(0.70, 0.56, 0.16, 3, 0.38, 1.8, 0.70, 16, true, 0),
        new(0.40, 0.80, 0.145, 2, 0.56, 3.3, 0.58, 14, false, 2),
        new(0.80, 0.80, 0.12, 2, 0.84, 0.9, 0.46, 11, true, 3),
    };

    static readonly Kante[] Kanten =
    {
        new(0, 1, 0, 0.0, false),
        new(0, 2, 0, 4.6, false),
        new(1, 3, 1, 8.2, true),
        new(2, 3, 1, 1.5, false),
        new(1, 4, 1, 11.4, true),
        new(3, 5, 2, 6.1, true),
        new(4, 5, 2, 13.8, false),
        new(2, 6, 1, 9.4, false),
        new(5, 7, 3, 3.2, true),
        new(6, 7, 2, 15.6, true),
        new(3, 6, 2, 7.3, false),
    };

    // Weit entfernte Tabellen zuerst, damit nähere darüber liegen.
    static readonly int[] Zeichenfolge = { 7, 4, 6, 1, 5, 3, 0, 2 };

    static readonly double[][] Muster =
    {
        new[] { 0.78, 0.46, 0.86, 0.40 },
        new[] { 0.52, 0.74, 0.36, 0.64 },
        new[] { 0.88, 0.42, 0.68, 0.54 },
        new[] { 0.44, 0.70, 0.58, 0.82 },
    };

    static readonly SolidColorBrush Flaeche = Farbe(168, 0x0C, 0x14, 0x1C);
    static readonly SolidColorBrush KopfBlau = Farbe(188, 0x1A, 0x4E, 0x86);
    static readonly SolidColorBrush KopfTuerkis = Farbe(176, 0x14, 0x64, 0x68);
    static readonly SolidColorBrush ZeileBlau = Farbe(92, 0x3A, 0xA0, 0xFF);
    static readonly SolidColorBrush ZeileTuerkis = Farbe(84, 0x2E, 0xD3, 0xC0);
    static readonly SolidColorBrush MarkierungBlau = Farbe(210, 0x7C, 0xC4, 0xFF);
    static readonly SolidColorBrush MarkierungTuerkis = Farbe(200, 0x8A, 0xF0, 0xE4);
    static readonly Pen RandBlau = Stift(120, 0x3A, 0xA0, 0xFF, 1);
    static readonly Pen RandTuerkis = Stift(110, 0x2E, 0xD3, 0xC0, 1);
    static readonly Pen LinieBlau = Stift(78, 0x3A, 0xA0, 0xFF, 1);
    static readonly Pen LinieTuerkis = Stift(72, 0x2E, 0xD3, 0xC0, 1);
    static readonly Pen SchweifBlau = Stift(150, 0x9E, 0xD4, 0xFF, 2.2);
    static readonly Pen SchweifTuerkis = Stift(140, 0xA8, 0xF6, 0xEE, 2.2);
    static readonly SolidColorBrush KernBlau = Farbe(230, 0xE4, 0xF4, 0xFF);
    static readonly SolidColorBrush KernTuerkis = Farbe(220, 0xD8, 0xFF, 0xF8);
    static readonly SolidColorBrush HofBlau = Farbe(70, 0x3A, 0xA0, 0xFF);
    static readonly SolidColorBrush HofTuerkis = Farbe(64, 0x2E, 0xD3, 0xC0);

    readonly System.Diagnostics.Stopwatch uhr = System.Diagnostics.Stopwatch.StartNew();
    readonly Rect[] rahmen = new Rect[Tabellen.Length];
    readonly double[] deckung = new double[Tabellen.Length];
    Window fenster;
    bool laeuft, aktiv, reduziert;
    double staerke = 0.7;
    double tempo = 1;
    double letzteZeit;
    double animationszeit;
    double impulsStart = -1;
    TimeSpan letzterFrame;

    public MatrixRegen()
    {
        IsHitTestVisible = false;
        Focusable = false;
        ClipToBounds = true;
        Loaded += (_, _) =>
        {
            fenster = Window.GetWindow(this);
            if (fenster != null) fenster.StateChanged += FensterZustand;
            SystemParameters.StaticPropertyChanged += BeiSystemParameter;
            laeuft = true;
            Aktualisieren();
        };
        Unloaded += (_, _) =>
        {
            if (fenster != null) fenster.StateChanged -= FensterZustand;
            fenster = null;
            SystemParameters.StaticPropertyChanged -= BeiSystemParameter;
            laeuft = false;
            Aktualisieren();
        };
        IsVisibleChanged += (_, _) => Aktualisieren();
    }

    public double Staerke
    {
        get => staerke;
        set { staerke = Math.Clamp(value, 0, 1); Opacity = 0.12 + 0.55 * staerke; InvalidateVisual(); }
    }

    public double Tempo
    {
        get => tempo;
        set => tempo = Math.Clamp(value, 0.3, 2.5);
    }

    public void Starten() { laeuft = true; Aktualisieren(); }
    public void Anhalten() { laeuft = false; Aktualisieren(); }

    /// <summary>Einmaliger Lichtimpuls nach einem echten Abfrage-Start. Bei reduzierter Bewegung bleibt das Schema still.</summary>
    public void Impuls()
    {
        if (!IsVisible || WenigBewegung()) return;
        impulsStart = animationszeit;
        InvalidateVisual();
    }

    protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters) => null;
    protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters) => null;

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        if (!aktiv) InvalidateVisual();
    }

    void FensterZustand(object sender, EventArgs e) => Aktualisieren();

    void BeiSystemParameter(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(SystemParameters.ClientAreaAnimation))
            Dispatcher.BeginInvoke(Aktualisieren);
    }

    void Aktualisieren()
    {
        reduziert = WenigBewegung();
        bool soll = laeuft && IsVisible && !reduziert && (fenster == null || fenster.WindowState != WindowState.Minimized);
        if (soll != aktiv)
        {
            aktiv = soll;
            if (soll)
            {
                letzteZeit = uhr.Elapsed.TotalSeconds;
                CompositionTarget.Rendering -= BeiRendern;
                CompositionTarget.Rendering += BeiRendern;
            }
            else CompositionTarget.Rendering -= BeiRendern;
        }
        if (!aktiv) InvalidateVisual();
    }

    void BeiRendern(object sender, EventArgs e)
    {
        if (e is not RenderingEventArgs re || re.RenderingTime == letzterFrame) return;
        letzterFrame = re.RenderingTime;
        double jetzt = uhr.Elapsed.TotalSeconds;
        double dt = jetzt - letzteZeit;
        letzteZeit = jetzt;
        if (dt < 0 || dt > 0.05) dt = 0.016;
        animationszeit += dt * tempo;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        if (w < 40 || h < 40) return;
        bool still = !aktiv || reduziert;
        double zeit = still ? 0 : animationszeit;
        LegeTabellen(w, h, zeit, still);
        ZeichneVerbindungen(dc, still ? -1 : zeit);
        for (int n = 0; n < Zeichenfolge.Length; n++)
            ZeichneTabelle(dc, Zeichenfolge[n]);
    }

    void LegeTabellen(double w, double h, double zeit, bool still)
    {
        for (int i = 0; i < Tabellen.Length; i++)
        {
            var t = Tabellen[i];
            double breite = Math.Clamp(t.Breite * Math.Min(w, h) * (1 - 0.28 * t.Tiefe), 96, 228);
            double mass = Math.Clamp(breite / 200, 0.74, 1.12);
            // Dieselbe Aufteilung wie in ZeichneTabelle: Rand, Kopfzeile, Abstand, Zeilen, Rand.
            double hoehe = (8 + 11 + 5 + t.Zeilen * (5.5 + 5) + 8) * mass;
            double phase = still ? t.Phase : zeit * 0.15 * t.TempoFaktor + t.Phase;
            double reichweite = t.Drift * (1 - 0.35 * t.Tiefe);
            double cx = t.X * w + Math.Sin(phase) * reichweite;
            double cy = t.Y * h + Math.Cos(phase * 0.79 + 1.1) * reichweite * 0.68;
            cx = Math.Clamp(cx, breite / 2 + 14, Math.Max(breite / 2 + 14, w - breite / 2 - 14));
            cy = Math.Clamp(cy, hoehe / 2 + 14, Math.Max(hoehe / 2 + 14, h - hoehe / 2 - 14));
            rahmen[i] = new Rect(cx - breite / 2, cy - hoehe / 2, breite, hoehe);
            deckung[i] = still ? 0.82 : Atem(zeit, t.Phase, 0.40 + 0.38 * (1 - t.Tiefe));
            deckung[i] *= 1 - 0.28 * t.Tiefe;
        }
    }

    void ZeichneVerbindungen(DrawingContext dc, double zeit)
    {
        bool welle = zeit >= 0 && impulsStart >= 0;
        double alter = welle ? zeit - impulsStart : 0;
        if (welle && alter > 4.2) { impulsStart = -1; welle = false; }
        foreach (var k in Kanten)
        {
            var a = rahmen[k.Von];
            var b = rahmen[k.Nach];
            var von = Randpunkt(a, Mitte(b));
            var nach = Randpunkt(b, Mitte(a));
            double linie = Math.Min(deckung[k.Von], deckung[k.Nach]);
            if (linie < 0.04 || (von - nach).Length < 6) continue;
            dc.PushOpacity(linie);
            dc.DrawLine(k.Tuerkis ? LinieTuerkis : LinieBlau, von, nach);
            dc.Pop();
            if (zeit < 0) continue;

            if (welle)
            {
                double start = k.Schritt * 0.52;
                const double dauer = 1.15;
                double u = (alter - start) / dauer;
                if (u is >= 0 and <= 1)
                    Licht(dc, von, nach, Glatt(u), Math.Sin(u * Math.PI) * 0.9 * linie, k.Tuerkis);
            }
            else
            {
                double lokal = PositivMod(zeit + k.Versatz, 18.5);
                const double dauer = 1.45;
                if (lokal < dauer)
                {
                    double u = lokal / dauer;
                    Licht(dc, von, nach, Glatt(u), Math.Sin(u * Math.PI) * 0.42 * linie, k.Tuerkis);
                }
            }
        }
    }

    static void Licht(DrawingContext dc, Point von, Point nach, double strecke, double hell, bool tuerkis)
    {
        if (hell < 0.03) return;
        double rest = 1 - strecke;
        var kopf = new Point(von.X * rest + nach.X * strecke, von.Y * rest + nach.Y * strecke);
        double schweif = Math.Max(0, strecke - 0.14);
        double restSchweif = 1 - schweif;
        var ende = new Point(von.X * restSchweif + nach.X * schweif, von.Y * restSchweif + nach.Y * schweif);
        dc.PushOpacity(hell);
        dc.DrawLine(tuerkis ? SchweifTuerkis : SchweifBlau, ende, kopf);
        dc.DrawEllipse(tuerkis ? HofTuerkis : HofBlau, null, kopf, 8, 8);
        dc.DrawEllipse(tuerkis ? KernTuerkis : KernBlau, null, kopf, 2.3, 2.3);
        dc.Pop();
    }

    void ZeichneTabelle(DrawingContext dc, int index)
    {
        var t = Tabellen[index];
        var r = rahmen[index];
        double d = deckung[index];
        if (d < 0.04 || r.Width < 8) return;
        double mass = Math.Clamp(r.Width / 200, 0.74, 1.12);
        double pad = 8 * mass;
        double kopfHoehe = 11 * mass;
        double zeileHoehe = 5.5 * mass;
        double luecke = 5 * mass;
        bool tuerkis = t.Tuerkis;
        var muster = Muster[t.Muster];

        dc.PushOpacity(d);
        dc.DrawRoundedRectangle(Flaeche, tuerkis ? RandTuerkis : RandBlau, r, 4, 4);
        dc.DrawRoundedRectangle(tuerkis ? KopfTuerkis : KopfBlau, null,
            new Rect(r.X + pad, r.Y + pad, r.Width - pad * 2, kopfHoehe), 2, 2);
        dc.DrawRoundedRectangle(tuerkis ? MarkierungTuerkis : MarkierungBlau, null,
            new Rect(r.X + pad + 3 * mass, r.Y + pad + (kopfHoehe - 5 * mass) / 2, 5 * mass, 5 * mass), 1.2, 1.2);

        double y = r.Y + pad + kopfHoehe + luecke;
        double innen = r.Width - pad * 2;
        for (int z = 0; z < t.Zeilen; z++)
        {
            double breit = innen * muster[z % muster.Length];
            dc.DrawRoundedRectangle(tuerkis ? ZeileTuerkis : ZeileBlau, null,
                new Rect(r.X + pad, y, Math.Max(12, breit), zeileHoehe), 1.5, 1.5);
            y += zeileHoehe + luecke;
        }
        dc.Pop();
    }

    /// <summary>Sanftes Ein- und Ausblenden zwischen Boden und 1. Nichts blinkt und nichts verschwindet ganz.</summary>
    static double Atem(double zeit, double phase, double boden)
    {
        double u = PositivMod(zeit + phase * 7, 30) / 30;
        double kurs;
        if (u < 0.20) kurs = Glatt(u / 0.20);
        else if (u < 0.66) kurs = 1;
        else if (u < 0.88) kurs = 1 - Glatt((u - 0.66) / 0.22);
        else kurs = 0;
        return boden + (1 - boden) * kurs;
    }

    static Point Mitte(Rect r) => new(r.X + r.Width / 2, r.Y + r.Height / 2);

    static Point Randpunkt(Rect r, Point ziel)
    {
        double cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
        double dx = ziel.X - cx, dy = ziel.Y - cy;
        if (Math.Abs(dx) < 0.001 && Math.Abs(dy) < 0.001) return new Point(cx, cy);
        double sx = Math.Abs(dx) < 0.001 ? double.PositiveInfinity : (r.Width / 2) / Math.Abs(dx);
        double sy = Math.Abs(dy) < 0.001 ? double.PositiveInfinity : (r.Height / 2) / Math.Abs(dy);
        double s = Math.Min(sx, sy);
        return new Point(cx + dx * s, cy + dy * s);
    }

    /// <summary>Windows-Gegenstück zu „prefers-reduced-motion“: Animationen der Fensterfläche sind aus.</summary>
    static bool WenigBewegung()
    {
        try { return !SystemParameters.ClientAreaAnimation; }
        catch { return false; }
    }

    static double Glatt(double p)
    {
        p = Math.Clamp(p, 0, 1);
        return p * p * (3 - 2 * p);
    }

    static double PositivMod(double wert, double modul)
    {
        double r = wert % modul;
        return r < 0 ? r + modul : r;
    }

    static SolidColorBrush Farbe(byte a, byte r, byte g, byte b)
    {
        var pinsel = new SolidColorBrush(Color.FromArgb(a, r, g, b));
        pinsel.Freeze();
        return pinsel;
    }

    static Pen Stift(byte a, byte r, byte g, byte b, double staerke)
    {
        var stift = new Pen(Farbe(a, r, g, b), staerke) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        stift.Freeze();
        return stift;
    }
}
