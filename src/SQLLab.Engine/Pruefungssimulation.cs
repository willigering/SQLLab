namespace SQLLab.Engine;

/// <summary>Eine gezogene Aufgabe. Die Punkte vergibt die App selbst, nicht die KI.</summary>
public sealed record PruefAufgabe(string AufgabenId, string LektionId, string Lektionstitel, int Punkte);

/// <summary>Ein gezogener Bogen. <see cref="Kennzeichnung"/> sagt, dass das keine amtliche Prüfung ist.</summary>
public sealed record PruefZettel(string Titel, string Kennzeichnung, IReadOnlyList<PruefAufgabe> Aufgaben, int Minuten);

public sealed record ThemenStand(string Thema, int Richtig, int Gesamt);

/// <summary>
/// Übungssimulation im Stil einer schriftlichen Fachinformatik-Prüfung.
/// Das ist keine offizielle IHK-Prüfung und ersetzt keine Anmeldung, keinen Ausschuss und kein Zeugnis.
/// </summary>
public static class Pruefungssimulation
{
    public const string Kennzeichnung = "Übungssimulation, keine offizielle IHK-Prüfung.";

    public static PruefZettel Ziehen(Kurs kurs, int anzahl, int seed)
    {
        var alle = (kurs?.Lektionen ?? new List<Lektion>())
            .OrderBy(l => l.Stufe).ThenBy(l => l.Id, StringComparer.Ordinal)
            .SelectMany(l => l.Aufgaben.Select(a => (Lektion: l, Aufgabe: a)))
            .ToList();
        if (alle.Count == 0)
            return new PruefZettel("Prüfungssimulation", Kennzeichnung, Array.Empty<PruefAufgabe>(), 20);
        anzahl = Math.Clamp(anzahl, 1, alle.Count);
        int gruppen = Math.Min(4, alle.Count);
        var rng = new Random(seed);
        var gewaehlt = new List<(Lektion Lektion, Aufgabe Aufgabe)>();
        int je = anzahl / gruppen;
        int rest = anzahl % gruppen;
        for (int g = 0; g < gruppen; g++)
        {
            int von = alle.Count * g / gruppen;
            int bis = alle.Count * (g + 1) / gruppen;
            var topf = alle.GetRange(von, bis - von);
            for (int i = topf.Count - 1; i > 0; i--)
            {
                int tausch = rng.Next(i + 1);
                (topf[i], topf[tausch]) = (topf[tausch], topf[i]);
            }
            int n = Math.Min(topf.Count, je + (g < rest ? 1 : 0));
            gewaehlt.AddRange(topf.Take(n));
        }
        var aufgaben = gewaehlt
            .OrderBy(x => x.Lektion.Stufe).ThenBy(x => x.Aufgabe.Id, StringComparer.Ordinal)
            .Select(x => new PruefAufgabe(x.Aufgabe.Id, x.Lektion.Id, x.Lektion.Titel, 5))
            .ToList();
        return new PruefZettel("Prüfungssimulation", Kennzeichnung, aufgaben, Math.Max(20, aufgaben.Count * 3));
    }

    /// <summary>IHK-ähnliche Notenstufen nach dem Anteil der erreichten Punkte. Unter 30 Prozent: ungenügend.</summary>
    public static string Note(int erreicht, int maximal)
    {
        if (maximal <= 0 || erreicht <= 0) return "ungenügend";
        if (erreicht > maximal) erreicht = maximal;
        if (erreicht * 100 >= 92 * maximal) return "sehr gut";
        if (erreicht * 100 >= 81 * maximal) return "gut";
        if (erreicht * 100 >= 67 * maximal) return "befriedigend";
        if (erreicht * 100 >= 50 * maximal) return "ausreichend";
        if (erreicht * 100 >= 30 * maximal) return "mangelhaft";
        return "ungenügend";
    }

    public static IReadOnlyList<ThemenStand> Schwaechen(IReadOnlyList<(string Thema, bool Richtig)> antworten)
    {
        return (antworten ?? Array.Empty<(string, bool)>())
            .GroupBy(a => string.IsNullOrWhiteSpace(a.Thema) ? "Ohne Thema" : a.Thema)
            .Select(g => new ThemenStand(g.Key, g.Count(x => x.Richtig), g.Count()))
            .Where(t => t.Richtig < t.Gesamt)
            .OrderBy(t => (double)t.Richtig / t.Gesamt)
            .ThenBy(t => t.Thema, StringComparer.Ordinal)
            .ToList();
    }
}
