using System.Text;
using System.Text.RegularExpressions;
using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>
/// Aufgabentexte nennen nur das Ziel, nicht den Lösungsweg (Wunsch von Willi, Nov 2026):
/// keine SQL-Wörter, die die Technik verraten. „in“ bleibt erlaubt, das ist ein deutsches Wort.
/// Ausnahmen stehen mit Begründung in <see cref="Erlaubt"/>. Geprüft wird der Aufgabentext ohne die Codeblöcke mit der
/// erwarteten Ausgabe. Dieselbe Liste steht in werkzeuge/sql-kurs/kurs.py.
/// </summary>
public class AufgabentextTests
{
    static readonly Kurs Kurs = Lade();

    static Kurs Lade()
    {
        using var s = typeof(KursLader).Assembly.GetManifestResourceStream(KursLader.RessourcenName)!;
        using var r = new StreamReader(s, Encoding.UTF8);
        return KursLader.AusJson(r.ReadToEnd());
    }

    /// <summary>Lektionsaufgaben und freie Aufgaben – für beide gelten dieselben Regeln.</summary>
    static IEnumerable<Aufgabe> Alle => Kurs.Lektionen.SelectMany(l => l.Aufgaben).Concat(FreieAufgabenLader.Laden().Alle);

    /// <summary>Verräterische Bausteine (Name → Muster), gleiche Liste wie im Kursgenerator. Großschreibung egal. „IN“ fehlt absichtlich.</summary>
    static readonly (string Name, string Muster)[] Verraeter =
    {
        ("SELECT", @"\bSELECT\b"), ("FROM", @"\bFROM\b"), ("WHERE", @"\bWHERE\b"),
        ("JOIN", @"\bJOIN\b"), ("GROUP", @"\bGROUP\b"), ("HAVING", @"\bHAVING\b"),
        ("ORDER BY", @"\bORDER\s+BY\b"), ("DISTINCT", @"\bDISTINCT\b"), ("LIMIT", @"\bLIMIT\b"),
        ("INSERT", @"\bINSERT\b"), ("UPDATE", @"\bUPDATE\b"), ("DELETE", @"\bDELETE\b"),
        ("CREATE", @"\bCREATE\b"), ("ALTER", @"\bALTER\b"), ("DROP", @"\bDROP\b"),
        ("UNION", @"\bUNION\b"), ("EXISTS", @"\bEXISTS\b"), ("BETWEEN", @"\bBETWEEN\b"),
        ("LIKE", @"\bLIKE\b"), ("COUNT", @"\bCOUNT\b"), ("SUM", @"\bSUM\b"), ("AVG", @"\bAVG\b"),
        ("NULL", @"\bNULL\b"), ("PRIMARY", @"\bPRIMARY\b"), ("FOREIGN", @"\bFOREIGN\b"),
        ("WITH", @"\bWITH\b"), ("OVER", @"\bOVER\b"), ("PARTITION", @"\bPARTITION\b"),
    };

    /// <summary>Ausnahmen mit Begründung (aktuell keine: alle Aufgabentexte kommen ohne verratene Bausteine aus).</summary>
    static readonly Dictionary<string, (string[] Namen, string Grund)> Erlaubt = new()
    {
    };

    [Fact]
    public void Aufgabentexte_verraten_keine_Loesung()
    {
        var fehler = new List<string>();
        foreach (var a in Alle)
            foreach (var (name, muster) in Verraeter)
            {
                if (!Regex.IsMatch(OhneAusgabeBloecke(a.Aufgabentext), muster, RegexOptions.IgnoreCase)) continue;
                if (Erlaubt.TryGetValue(a.Id, out var e) && e.Namen.Contains(name)) continue;
                fehler.Add($"{a.Id}: „{name}“ im Aufgabentext");
            }
        Assert.True(fehler.Count == 0, string.Join(Environment.NewLine, fehler));
    }

    static string OhneAusgabeBloecke(string text) => Regex.Replace(text ?? "", "```[\\s\\S]*?```", "");

    [Fact]
    public void Ausnahmen_sind_noch_noetig()
    {
        foreach (var (id, (namen, grund)) in Erlaubt)
        {
            Assert.False(string.IsNullOrWhiteSpace(grund));
            var a = Alle.Single(x => x.Id == id);
            foreach (var n in namen)
                Assert.Matches(new Regex(Verraeter.Single(v => v.Name == n).Muster, RegexOptions.IgnoreCase), a.Aufgabentext);
        }
    }

    /// <summary>Tipps zeigen die Richtung, verraten aber nicht die Lösung; Meldungen sind Stupser ohne fertigen Code.</summary>
    [Fact]
    public void Tipps_und_Meldungen_ohne_fertige_Syntax()
    {
        var fehler = new List<string>();
        foreach (var a in Alle)
        {
            foreach (var (name, muster) in Verraeter)
            {
                if (Regex.IsMatch(a.Tipp, muster, RegexOptions.IgnoreCase))
                    fehler.Add($"{a.Id}: Tipp enthält {name}");
                foreach (var r in a.Anforderungen)
                    if (Regex.IsMatch(r.Meldung, muster, RegexOptions.IgnoreCase))
                        fehler.Add($"{a.Id}: Meldung „{r.Meldung}“ enthält {name}");
            }
        }
        Assert.True(fehler.Count == 0, string.Join(Environment.NewLine, fehler));
    }
}
