using System.Text;
using System.Text.RegularExpressions;

namespace SQLLab.Engine;

/// <summary>
/// Die aktuelle Aufgabe als SQL-Kommentar oben im Editor (wie in DBeaver: „-- Aufgabe 2: …“).
/// Der Kopf gehört nicht zum Code: gespeichert wird nur der Teil darunter, beim Ausführen und Prüfen
/// stehen an seiner Stelle leere Zeilen (die Zeilennummern bleiben gleich). Lange Texte werden umgebrochen, nie abgeschnitten.
/// </summary>
public static class AufgabenKommentar
{
    public const int StandardBreite = 80;
    const int MinBreite = 40;
    const int MaxBreite = 120;

    static readonly Regex KopfAnfang = new(@"^-- Aufgabe( \d+)?:", RegexOptions.Compiled);
    static readonly Regex Fett = new(@"(\*\*|__)(.+?)\1", RegexOptions.Compiled);
    static readonly Regex Kursiv = new(@"(?<![\w*])\*(?!\s)(.+?)(?<!\s)\*(?![\w*])", RegexOptions.Compiled);
    static readonly Regex Link = new(@"\[([^\]]+)\]\([^)]*\)", RegexOptions.Compiled);

    /// <summary>Die Absätze der Aufgabe ohne Code-Blöcke (erwartete Ausgabe) und ohne Markdown-Zeichen.</summary>
    public static IReadOnlyList<string> Absaetze(string? aufgabentext)
    {
        var absaetze = new List<string>();
        var aktuell = new StringBuilder();
        bool imBlock = false;
        void Abschliessen()
        {
            string text = aktuell.ToString().Trim();
            aktuell.Clear();
            if (text.Length == 0) return;
            // Der allgemeine Hinweis zum Prüfen ist keine Aufgabe; er steht weiter in der Übungsansicht.
            if (text.StartsWith("Beim Prüfen wird", StringComparison.Ordinal)) return;
            absaetze.Add(text);
        }
        foreach (string roh in (aufgabentext ?? "").Replace("\r\n", "\n").Split('\n'))
        {
            string zeile = roh.TrimEnd();
            if (zeile.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                Abschliessen();
                imBlock = !imBlock;
                continue;
            }
            if (imBlock) continue;
            if (zeile.Trim().Length == 0) { Abschliessen(); continue; }
            string t = zeile.Trim();
            bool aufzaehlung = t.StartsWith("- ", StringComparison.Ordinal) || t.StartsWith("* ", StringComparison.Ordinal)
                || Regex.IsMatch(t, @"^\d+[.)] ");
            if (aufzaehlung)
            {
                Abschliessen();
                if (t[0] is '-' or '*') t = "• " + t[2..];
            }
            if (t.StartsWith('#')) t = t.TrimStart('#').Trim();
            if (aktuell.Length > 0) aktuell.Append(' ');
            aktuell.Append(Markdownfrei(t));
        }
        Abschliessen();
        return absaetze;
    }

    static string Markdownfrei(string text)
    {
        text = Link.Replace(text, "$1");
        text = Fett.Replace(text, "$2");
        text = Kursiv.Replace(text, "$1");
        return text.Replace("`", "");
    }

    /// <summary>
    /// Baut den Kommentarkopf, z. B. „-- Aufgabe 2: Zeige alle Artikel …“. Folgezeilen sind eingerückt.
    /// Endet mit einem Zeilenumbruch. Ohne Text: leer.
    /// </summary>
    public static string Bauen(int? nummer, string? aufgabentext, int breite = StandardBreite)
    {
        var absaetze = Absaetze(aufgabentext);
        if (absaetze.Count == 0) return "";
        breite = Math.Clamp(breite, MinBreite, MaxBreite);
        string marke = nummer is int n ? $"Aufgabe {n}: " : "Aufgabe: ";
        string erste = "-- " + marke;
        string weiter = "-- " + new string(' ', marke.Length);
        var zeilen = new List<string>();
        for (int a = 0; a < absaetze.Count; a++)
        {
            if (a > 0) zeilen.Add("--");
            string praefix = a == 0 ? erste : weiter;
            var zeile = new StringBuilder(praefix);
            bool leer = true;
            foreach (string wort in absaetze[a].Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!leer && zeile.Length + 1 + wort.Length > breite)
                {
                    zeilen.Add(zeile.ToString());
                    zeile.Clear().Append(weiter);
                    leer = true;
                }
                if (!leer) zeile.Append(' ');
                zeile.Append(wort);   // ein überlanges Wort steht allein in seiner Zeile, abgeschnitten wird nichts
                leer = false;
            }
            zeilen.Add(zeile.ToString());
        }
        return string.Join("\n", zeilen) + "\n";
    }

    /// <summary>Setzt den Kopf über den Code. Zwischen Kopf und Code steht eine Leerzeile.</summary>
    public static string Voranstellen(string? kopf, string? rumpf)
    {
        rumpf ??= "";
        if (string.IsNullOrEmpty(kopf)) return rumpf;
        rumpf = Entfernen(rumpf, kopf);
        return kopf + "\n" + rumpf;
    }

    /// <summary>Der Code ohne den Kopf. Was der Nutzer unter dem Kopf geschrieben hat, bleibt unverändert.</summary>
    public static string Entfernen(string? text, string? kopf)
    {
        text ??= "";
        int laenge = KopfLaenge(text, kopf);
        if (laenge == 0) return text;
        string rest = text[laenge..];
        if (rest.StartsWith("\r\n", StringComparison.Ordinal)) rest = rest[2..];
        else if (rest.StartsWith('\n')) rest = rest[1..];
        return rest;
    }

    /// <summary>Für Ausführen und Prüfen: Die Kopfzeilen werden zu leeren Zeilen, die Zeilennummern bleiben gleich.</summary>
    public static string Ausblenden(string? text, string? kopf)
    {
        text ??= "";
        int laenge = KopfLaenge(text, kopf);
        if (laenge == 0) return text;
        var sb = new StringBuilder();
        foreach (char c in text.AsSpan(0, laenge))
            if (c is '\n' or '\r') sb.Append(c);
        return sb.Append(text, laenge, text.Length - laenge).ToString();
    }

    /// <summary>Anzahl der Kopfzeilen im Text (0, wenn kein Kopf darüber steht).</summary>
    public static int KopfZeilen(string? text, string? kopf)
    {
        text ??= "";
        int laenge = KopfLaenge(text, kopf);
        int n = 0;
        for (int i = 0; i < laenge; i++) if (text[i] == '\n') n++;
        return n;
    }

    /// <summary>
    /// Länge des Kopfes am Textanfang samt Zeilenumbruch. Erkannt wird der genaue Kopf; hat ihn jemand verändert,
    /// zählen nur die zusammenhängenden Kommentarzeilen ab „-- Aufgabe …:“ dazu. Ohne Kopf (z. B. in der Spielwiese): 0.
    /// </summary>
    static int KopfLaenge(string text, string? kopf)
    {
        if (string.IsNullOrEmpty(kopf) || text.Length == 0) return 0;
        int genau = GenauerKopf(text, kopf);
        if (genau > 0) return genau;
        if (!KopfAnfang.IsMatch(text)) return 0;
        int pos = 0;
        while (pos < text.Length)
        {
            int nl = text.IndexOf('\n', pos);
            int ende = nl < 0 ? text.Length : nl;
            string zeile = text[pos..ende].TrimEnd('\r');
            if (!zeile.StartsWith("--", StringComparison.Ordinal)) break;
            pos = nl < 0 ? text.Length : nl + 1;
        }
        return pos;
    }

    static int GenauerKopf(string text, string kopf)
    {
        string[] soll = kopf.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
        int pos = 0;
        foreach (string s in soll)
        {
            if (pos >= text.Length) return 0;
            int nl = text.IndexOf('\n', pos);
            int ende = nl < 0 ? text.Length : nl;
            if (text[pos..ende].TrimEnd('\r') != s) return 0;
            pos = nl < 0 ? text.Length : nl + 1;
        }
        return pos;
    }
}
