using System.Diagnostics;
using System.Globalization;

namespace SQLLab.Engine;

/// <summary>
/// Führt SQL mit der eingebetteten SQLite-Datenbank aus. Jeder Lauf bekommt eine frische
/// Datenbank im Speicher: zuerst die Vorbereitung der Aufgabe, dann die Anweisungen,
/// danach optional die Prüf-Abfrage. Es gibt keinen Server und keine Datei auf der Festplatte.
/// </summary>
public static class CodeAusfuehrer
{
    public const string Dateiname = "abfrage.sql";
    public static readonly CultureInfo Deutsch = CultureInfo.GetCultureInfo("de-DE");

    public static void Vorwaermen()
    {
        try { AusfuehrenAsync("SELECT 1 AS bereit\n").Wait(TimeSpan.FromSeconds(20)); } catch { /* egal */ }
    }

    public static async Task<IReadOnlyList<CompilerMeldung>> SyntaxPruefenAsync(string code, CancellationToken ct = default)
    {
        return await Task.Run(() => SqlMotor.Syntax(code, SqlKontext.Vorbereitung), ct).ConfigureAwait(false);
    }

    public static Task<Laufergebnis> AusfuehrenAsync(string code, Laufoptionen? optionen = null)
    {
        optionen ??= new Laufoptionen();
        var o = optionen;
        return Task.Run(() =>
        {
            var uhr = Stopwatch.StartNew();
            try
            {
                o.Abbruch.ThrowIfCancellationRequested();
                o.BeiStart?.Invoke();
                var lauf = SqlMotor.FuehreAus(o.Vorbereitung, code, o.Probe, o.Abbruch, o.Zeitlimit);
                if (lauf.Ausgang == Ausgang.Erfolg && lauf.Ausgabe.Length > 0)
                    o.BeiAusgabe?.Invoke(lauf.Ausgabe);
                return new Laufergebnis
                {
                    Ausgang = lauf.Ausgang,
                    Ausgabe = lauf.Ausgabe,
                    Kurz = lauf.Kurz,
                    Tabelle = lauf.Tabelle,
                    FehlerText = lauf.FehlerText,
                    FehlerTyp = lauf.FehlerTyp,
                    FehlerZeile = lauf.FehlerZeile,
                    Tipp = lauf.Tipp,
                    ProbeFehler = lauf.ProbeFehler,
                    Meldungen = lauf.Meldungen,
                    Dauer = uhr.Elapsed,
                };
            }
            catch (OperationCanceledException)
            {
                return new Laufergebnis { Ausgang = Ausgang.Abgebrochen, FehlerText = "Abfrage gestoppt.", Dauer = uhr.Elapsed };
            }
        });
    }
}
