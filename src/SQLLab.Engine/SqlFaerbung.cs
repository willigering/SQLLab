namespace SQLLab.Engine;

/// <summary>Wofür ein Name im SQL-Text steht (wie die „semantische Hervorhebung“ in DBeaver).</summary>
public enum SqlBezeichnerArt
{
    /// <summary>Name einer Tabelle aus dem aktuellen Schema.</summary>
    Tabelle,
    /// <summary>Kurzname einer Tabelle, z. B. s in „FROM schueler AS s“.</summary>
    Alias,
    /// <summary>Spalte einer Tabelle, die in der Anweisung vorkommt.</summary>
    Spalte,
    /// <summary>Name, den die Anweisung selbst mit AS vergibt (abgeleitete Spalte).</summary>
    Ableitung,
}

/// <summary>Ein gefundener Name: Start und Länge im Text (bei „…“ und [...] samt Anführungszeichen).</summary>
public readonly record struct SqlTreffer(int Start, int Laenge, SqlBezeichnerArt Art);

/// <summary>
/// Findet im SQL-Text Tabellen, Aliase, Spalten und mit AS vergebene Namen. Kommentare und Zeichenketten
/// bleiben unberührt. Die Suche arbeitet je Anweisung (getrennt durch ;) und kennt nur die Tabellen, die dort
/// hinter FROM, JOIN, INTO, UPDATE oder TABLE stehen. Das ist bewusst einfach gehalten: ein Name, den die
/// Suche nicht sicher zuordnen kann, bleibt in der normalen Textfarbe.
/// </summary>
public static class SqlFaerbung
{
    enum Art { Wort, Zitiert, Punkt, Komma, KlammerAuf, KlammerZu, Ende, Sonst }

    readonly record struct Zeichen(int Start, int Laenge, Art Art, string Name);

    public static IReadOnlyList<SqlTreffer> Analysieren(string? code, IReadOnlyList<SqlTabelleInfo> schema)
    {
        var ergebnis = new List<SqlTreffer>();
        if (string.IsNullOrEmpty(code) || schema.Count == 0) return ergebnis;
        var tabellen = new Dictionary<string, SqlTabelleInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var t in schema) tabellen[t.Name] = t;

        var anweisung = new List<Zeichen>();
        foreach (var z in Zerlegen(code))
        {
            if (z.Art == Art.Ende) { Auswerten(anweisung, tabellen, ergebnis); anweisung.Clear(); }
            else anweisung.Add(z);
        }
        Auswerten(anweisung, tabellen, ergebnis);
        ergebnis.Sort((a, b) => a.Start.CompareTo(b.Start));
        return ergebnis;
    }

    static List<Zeichen> Zerlegen(string s)
    {
        var liste = new List<Zeichen>();
        int i = 0, n = s.Length;
        while (i < n)
        {
            char c = s[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }
            if (c == '-' && i + 1 < n && s[i + 1] == '-')
            {
                while (i < n && s[i] != '\n') i++;
                continue;
            }
            if (c == '/' && i + 1 < n && s[i + 1] == '*')
            {
                int e = s.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = e < 0 ? n : e + 2;
                continue;
            }
            if (c == '\'')
            {
                int anfang = i++;
                while (i < n)
                {
                    if (s[i] == '\'') { if (i + 1 < n && s[i + 1] == '\'') { i += 2; continue; } break; }
                    i++;
                }
                i = Math.Min(n, i + 1);
                liste.Add(new Zeichen(anfang, i - anfang, Art.Sonst, ""));   // Zeichenkette: zählt als Wert, nie als Name
                continue;
            }
            if (c is '"' or '`' or '[')
            {
                char zu = c == '[' ? ']' : c;
                int start = i++;
                var name = new System.Text.StringBuilder();
                while (i < n)
                {
                    if (s[i] == zu)
                    {
                        if (c != '[' && i + 1 < n && s[i + 1] == zu) { name.Append(zu); i += 2; continue; }
                        break;
                    }
                    if (s[i] == '\n') break;
                    name.Append(s[i++]);
                }
                bool geschlossen = i < n && s[i] == zu;
                if (geschlossen) i++;
                liste.Add(geschlossen
                    ? new Zeichen(start, i - start, Art.Zitiert, name.ToString())
                    : new Zeichen(start, i - start, Art.Sonst, ""));
                continue;
            }
            if (char.IsLetter(c) || c == '_')
            {
                int start = i;
                while (i < n && (char.IsLetterOrDigit(s[i]) || s[i] == '_' || s[i] == '$')) i++;
                liste.Add(new Zeichen(start, i - start, Art.Wort, s.Substring(start, i - start)));
                continue;
            }
            if (char.IsDigit(c))
            {
                int start = i;
                while (i < n && (char.IsLetterOrDigit(s[i]) || s[i] == '.')) i++;
                liste.Add(new Zeichen(start, i - start, Art.Sonst, ""));
                continue;
            }
            var art = c switch
            {
                '.' => Art.Punkt,
                ',' => Art.Komma,
                '(' => Art.KlammerAuf,
                ')' => Art.KlammerZu,
                ';' => Art.Ende,
                _ => Art.Sonst,
            };
            liste.Add(new Zeichen(i, 1, art, c.ToString()));
            i++;
        }
        return liste;
    }

    static bool IstName(Zeichen z) => z.Art is Art.Wort or Art.Zitiert;

    static bool IstWort(Zeichen z, string wort) =>
        z.Art == Art.Wort && z.Name.Equals(wort, StringComparison.OrdinalIgnoreCase);

    static bool Reserviertes(Zeichen z) => z.Art == Art.Wort && SqlSyntax.Reserviert.Contains(z.Name);

    static void Auswerten(List<Zeichen> t, Dictionary<string, SqlTabelleInfo> schema, List<SqlTreffer> aus)
    {
        if (t.Count == 0) return;
        var art = new SqlBezeichnerArt?[t.Count];
        var aliase = new Dictionary<string, SqlTabelleInfo>(StringComparer.OrdinalIgnoreCase);
        var verwendet = new Dictionary<string, SqlTabelleInfo>(StringComparer.OrdinalIgnoreCase);
        var abgeleitet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // 1. Tabellen und ihre Aliase
        bool erwarte = false, imFrom = false;
        for (int i = 0; i < t.Count; i++)
        {
            var z = t[i];
            if (z.Art == Art.Wort)
            {
                string w = z.Name.ToUpperInvariant();
                if (w is "FROM" or "JOIN" or "INTO" or "UPDATE" or "TABLE")
                {
                    erwarte = true;
                    imFrom = w == "FROM" || w == "JOIN";
                    continue;
                }
                if (w is "WHERE" or "GROUP" or "ORDER" or "HAVING" or "LIMIT" or "UNION" or "INTERSECT" or "EXCEPT" or "SELECT" or "ON" or "SET" or "VALUES" or "USING")
                {
                    imFrom = false;
                    erwarte = false;
                }
                if (erwarte && w is "IF" or "NOT" or "EXISTS") continue;   // DROP TABLE IF EXISTS name
            }
            if (!erwarte) continue;
            if (z.Art == Art.Komma) continue;   // FROM a, b: nach dem Komma folgt die nächste Tabelle
            if (!IstName(z) || Reserviertes(z)) { erwarte = false; continue; }
            if (i + 1 < t.Count && t[i + 1].Art == Art.Punkt)
            {
                i++;   // Schemaname vor dem Punkt (main.tabelle): die Tabelle kommt danach
                continue;
            }
            erwarte = false;
            if (!schema.TryGetValue(z.Name, out var tabelle)) continue;
            art[i] = SqlBezeichnerArt.Tabelle;
            verwendet[tabelle.Name] = tabelle;
            int j = i + 1;
            if (j < t.Count && IstWort(t[j], "AS")) j++;
            if (j < t.Count && IstName(t[j]) && !Reserviertes(t[j]))
            {
                art[j] = SqlBezeichnerArt.Alias;
                aliase[t[j].Name] = tabelle;
                i = j;
            }
            if (imFrom && i + 1 < t.Count && t[i + 1].Art == Art.Komma) erwarte = true;
        }

        // 2. Namen, die die Anweisung mit AS selbst vergibt (nicht CAST(x AS typ), nicht WITH x AS (…))
        for (int i = 0; i + 1 < t.Count; i++)
        {
            if (!IstWort(t[i], "AS") || art[i + 1] != null || !IstName(t[i + 1]) || Reserviertes(t[i + 1])) continue;
            if (t[i + 1].Art == Art.Wort && SqlSyntax.IstDatentyp(t[i + 1].Name)) continue;
            if (i + 2 < t.Count && t[i + 2].Art == Art.KlammerAuf) continue;
            abgeleitet.Add(t[i + 1].Name);
            art[i + 1] = SqlBezeichnerArt.Ableitung;
        }

        // 3. Alle übrigen Namen
        for (int i = 0; i < t.Count; i++)
        {
            var z = t[i];
            if (art[i] != null || !IstName(z) || Reserviertes(z)) continue;
            bool davorPunkt = i > 0 && t[i - 1].Art == Art.Punkt;
            bool danachPunkt = i + 1 < t.Count && t[i + 1].Art == Art.Punkt;
            bool danachKlammer = i + 1 < t.Count && t[i + 1].Art == Art.KlammerAuf;
            if (z.Art == Art.Wort && danachKlammer && !davorPunkt) continue;   // Funktionsaufruf

            if (davorPunkt)
            {
                SqlTabelleInfo? besitzer = null;
                if (i >= 2 && IstName(t[i - 2]))
                {
                    string q = t[i - 2].Name;
                    if (!aliase.TryGetValue(q, out besitzer) && !schema.TryGetValue(q, out besitzer)) besitzer = null;
                }
                if (besitzer != null && !danachPunkt && besitzer.Spalten.Any(s => s.Name.Equals(z.Name, StringComparison.OrdinalIgnoreCase)))
                    art[i] = SqlBezeichnerArt.Spalte;
                continue;
            }
            if (danachPunkt)
            {
                if (aliase.ContainsKey(z.Name)) art[i] = SqlBezeichnerArt.Alias;
                else if (schema.ContainsKey(z.Name)) art[i] = SqlBezeichnerArt.Tabelle;
                continue;
            }
            if (verwendet.Values.Any(tb => tb.Spalten.Any(s => s.Name.Equals(z.Name, StringComparison.OrdinalIgnoreCase)))
                && !abgeleitet.Contains(z.Name))
                art[i] = SqlBezeichnerArt.Spalte;
            else if (abgeleitet.Contains(z.Name)) art[i] = SqlBezeichnerArt.Ableitung;
            else if (aliase.ContainsKey(z.Name)) art[i] = SqlBezeichnerArt.Alias;
            else if (schema.ContainsKey(z.Name)) art[i] = SqlBezeichnerArt.Tabelle;   // z. B. CREATE INDEX … ON tabelle, PRAGMA table_info(tabelle)
        }

        for (int i = 0; i < t.Count; i++)
            if (art[i] is { } a) aus.Add(new SqlTreffer(t[i].Start, t[i].Laenge, a));
    }
}
