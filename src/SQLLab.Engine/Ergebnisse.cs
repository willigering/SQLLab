namespace SQLLab.Engine;

public enum Ausgang
{
    Erfolg,
    Kompilierfehler,
    Laufzeitfehler,
    Zeitueberschreitung,
    Abgebrochen,
    ZuVielAusgabe,
}

/// <summary>Eine Fehlermeldung des Compilers, mit Zeilennummer und Anfänger-Tipp.</summary>
public sealed record CompilerMeldung(int Zeile, int Spalte, string Code, string Text, string? Tipp, bool IstWarnung = false)
{
    public string Anzeige => $"Zeile {Zeile}, Spalte {Spalte}: {Code} – {Text}";
}

public sealed class Laufergebnis
{
    public Ausgang Ausgang { get; init; }
    public IReadOnlyList<CompilerMeldung> Meldungen { get; init; } = Array.Empty<CompilerMeldung>();
    public string Ausgabe { get; init; } = "";
    /// <summary>Kurzer Satz unter der Tabelle, z. B. „3 Zeilen“ oder „1 Zeile eingefügt.“</summary>
    public string Kurz { get; init; } = "";
    /// <summary>Ergebnistabelle, wenn die letzte Anweisung Zeilen geliefert hat.</summary>
    public SqlTabelle? Tabelle { get; init; }
    /// <summary>Die Prüf-Abfrage nach der Nutzer-Anweisung ist fehlgeschlagen (z. B. eine Regel der Tabelle).</summary>
    public bool ProbeFehler { get; init; }
    /// <summary>Bei Laufzeitfehlern: der Fehler in Anfängersprache.</summary>
    public string? FehlerText { get; init; }
    public string? FehlerTyp { get; init; }
    public int? FehlerZeile { get; init; }
    public string? Tipp { get; init; }
    /// <summary>Bei Laufzeitfehlern: aufgeräumter Python-Traceback (nur Zeilen aus dem Code des Nutzers).</summary>
    public string? Traceback { get; init; }
    public TimeSpan Dauer { get; init; }
    /// <summary>Das Programm wollte mehr Eingaben lesen, als vorhanden waren.</summary>
    public bool EingabeAufgebraucht { get; init; }

    public bool Erfolgreich => Ausgang == Ausgang.Erfolg;
}

public sealed class Laufoptionen
{
    /// <summary>Vorab eingegebene Zeilen für input(). SQLLab benutzt das Feld nicht.</summary>
    public IReadOnlyList<string> Eingabe { get; init; } = Array.Empty<string>();

    /// <summary>SQL, das vor der Nutzer-Abfrage in der frischen Datenbank läuft (Aufgabe oder Beispiel).</summary>
    public string Vorbereitung { get; init; } = "";

    /// <summary>SQL, das nach der Nutzer-Abfrage läuft. Dessen Ergebnistabelle wird verglichen (für INSERT, UPDATE, CREATE).</summary>
    public string Probe { get; init; } = "";

    /// <summary>
    /// Wird aufgerufen (im Hintergrund-Thread), wenn das Programm eine Eingabe braucht und keine vorab
    /// eingegebene Zeile mehr übrig ist. Soll blockieren, bis der Nutzer etwas eingibt; null = keine Eingabe.
    /// Wenn nicht gesetzt, bekommt input() dann EOFError (wie Dateiende).
    /// </summary>
    public Func<CancellationToken, string?>? InteraktiveEingabe { get; init; }

    /// <summary>Neue Ausgabe (Text-Stück). Wird im Hintergrund-Thread aufgerufen.</summary>
    public Action<string>? BeiAusgabe { get; init; }

    /// <summary>Das Übersetzen hat geklappt, das Programm startet jetzt.</summary>
    public Action? BeiStart { get; init; }

    /// <summary>Console.Clear() wurde aufgerufen.</summary>
    public Action? BeiLoeschen { get; init; }

    /// <summary>Rechenzeit, nach der abgebrochen wird. Wartezeit auf Eingaben zählt nicht mit.</summary>
    public TimeSpan Zeitlimit { get; init; } = TimeSpan.FromSeconds(10);

    public int MaxAusgabeZeichen { get; init; } = 200_000;

    public CancellationToken Abbruch { get; init; }
}
