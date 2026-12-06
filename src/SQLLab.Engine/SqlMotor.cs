using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace SQLLab.Engine;

/// <summary>Eine Spalte, wie sie die Seitenleiste zeigt.</summary>
public sealed record SqlSpalte(string Name, string Typ, bool Pflicht, bool Primaer, string? Verweis);

/// <summary>Eine Tabelle aus dem aktuellen Schema.</summary>
public sealed record SqlTabelleInfo(string Name, IReadOnlyList<SqlSpalte> Spalten);

/// <summary>Ergebnistabelle einer Abfrage. NULL ist eine echte leere Zelle, nicht der Text „NULL“.</summary>
public sealed class SqlTabelle
{
    public List<string> Spalten { get; init; } = new();
    public List<string?[]> Zeilen { get; init; } = new();
    public string Kurz { get; init; } = "";

    public bool HatSpalten => Spalten.Count > 0;
}

/// <summary>Aktives Schema für Autovervollständigung und die Seitenleiste.</summary>
public static class SqlKontext
{
    public static string Vorbereitung { get; private set; } = "";
    public static IReadOnlyList<SqlTabelleInfo> Schema { get; private set; } = Array.Empty<SqlTabelleInfo>();

    public static void Setzen(string? sql)
    {
        Vorbereitung = sql ?? "";
        try { Schema = SqlMotor.Schema(Vorbereitung); }
        catch { Schema = Array.Empty<SqlTabelleInfo>(); }
    }
}

/// <summary>
/// Führt SQL in einer frischen SQLite-Datenbank im Speicher aus.
/// Jeder Lauf beginnt bei null: Vorbereitung (Aufgabe oder Beispieldatenbank), dann die Anweisungen,
/// danach optional eine Prüf-Abfrage. Die Reihenfolge der Zeilen zählt nur, wenn die verglichene
/// Anweisung ORDER BY enthält.
/// </summary>
public static class SqlMotor
{
    public const int MaxZeilen = 5000;

    static readonly Regex Verboten = new(
        @"\b(ATTACH|DETACH)\b|\bload_extension\b|\bwritefile\s*\(|\breadfile\s*\(|VACUUM\s+INTO",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    static readonly Regex OrderBy = new(@"\border\s+by\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string Aufloesen(string? setup)
    {
        if (string.IsNullOrWhiteSpace(setup)) return "";
        string text = setup.Replace("\r\n", "\n");
        int nl = text.IndexOf('\n');
        string kopf = (nl < 0 ? text : text[..nl]).Trim();
        if (BeispielDatenbanken.Hat(kopf))
        {
            string rest = nl < 0 ? "" : text[(nl + 1)..];
            return BeispielDatenbanken.Sql(kopf) + (rest.Length == 0 ? "" : "\n" + rest);
        }
        return text;
    }

    public static bool HatOrderBy(string? sql) => OrderBy.IsMatch(Nackt(sql ?? ""));

    public static IReadOnlyList<string> TabellenNamen(string? setup)
    {
        try { return Schema(setup).Select(t => t.Name).ToList(); }
        catch { return Array.Empty<string>(); }
    }

    public static bool ErwaehntTabelle(string? code, IReadOnlyList<string> tabellen)
    {
        string nackt = Nackt(code ?? "");
        foreach (var t in tabellen)
            if (Regex.IsMatch(nackt, @"\b" + Regex.Escape(t) + @"\b", RegexOptions.IgnoreCase)) return true;
        return false;
    }

    public static bool IstStruktur(string? code) =>
        Regex.IsMatch(Nackt(code ?? ""), @"\b(CREATE|ALTER|DROP)\b", RegexOptions.IgnoreCase);

    public static IReadOnlyList<SqlTabelleInfo> Schema(string? setup)
    {
        using var conn = Oeffnen();
        var fehler = Skript(conn, Aufloesen(setup), null);
        if (fehler != null) return Array.Empty<SqlTabelleInfo>();
        using var namen = conn.CreateCommand();
        namen.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name";
        var liste = new List<SqlTabelleInfo>();
        using (var reader = namen.ExecuteReader())
        {
            var gefunden = new List<string>();
            while (reader.Read()) gefunden.Add(reader.GetString(0));
            foreach (var name in gefunden)
                liste.Add(new SqlTabelleInfo(name, Spalten(conn, name)));
        }
        return liste;
    }

    static List<SqlSpalte> Spalten(SqliteConnection conn, string tabelle)
    {
        var verweise = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        using (var fk = conn.CreateCommand())
        {
            fk.CommandText = "PRAGMA foreign_key_list(" + Zitat(tabelle) + ")";
            using var r = fk.ExecuteReader();
            while (r.Read())
            {
                string von = r.GetString(3);
                string ziel = r.GetString(2) + "." + r.GetString(4);
                verweise[von] = ziel;
            }
        }
        var spalten = new List<SqlSpalte>();
        using var info = conn.CreateCommand();
        info.CommandText = "PRAGMA table_info(" + Zitat(tabelle) + ")";
        using var ir = info.ExecuteReader();
        while (ir.Read())
        {
            string name = ir.GetString(1);
            spalten.Add(new SqlSpalte(
                name,
                ir.IsDBNull(2) ? "" : ir.GetString(2),
                ir.GetInt32(3) != 0,
                ir.GetInt32(5) != 0,
                verweise.TryGetValue(name, out var v) ? v : null));
        }
        return spalten;
    }

    static string Zitat(string name) => "'" + name.Replace("'", "''") + "'";

    public sealed class SqlLauf
    {
        public Ausgang Ausgang { get; init; }
        public string Ausgabe { get; init; } = "";
        public string Kurz { get; init; } = "";
        public SqlTabelle? Tabelle { get; init; }
        public string? FehlerText { get; init; }
        public string? FehlerTyp { get; init; }
        public int? FehlerZeile { get; init; }
        public string? Tipp { get; init; }
        public bool ProbeFehler { get; init; }
        public IReadOnlyList<CompilerMeldung> Meldungen { get; init; } = Array.Empty<CompilerMeldung>();
    }

    public static SqlLauf FuehreAus(string? vorbereitung, string? sql, string? probe, CancellationToken abbruch, TimeSpan zeitlimit)
    {
        abbruch.ThrowIfCancellationRequested();
        using var conn = Oeffnen();
        var vor = Skript(conn, Aufloesen(vorbereitung), abbruch);
        if (vor != null) return Fehler(vor, false);

        var nutzer = Skript(conn, sql ?? "", abbruch, zeitlimit, out var tabelle);
        if (nutzer != null) return Fehler(nutzer, false);

        if (!string.IsNullOrWhiteSpace(probe))
        {
            var pruef = Skript(conn, probe, abbruch, zeitlimit, out var probeTabelle);
            if (pruef != null) return Fehler(pruef, true);
            tabelle = probeTabelle;
        }

        tabelle ??= new SqlTabelle { Kurz = "Ausgeführt." };
        string text = tabelle.HatSpalten ? Format(tabelle) : tabelle.Kurz;
        return new SqlLauf { Ausgang = Ausgang.Erfolg, Ausgabe = text, Kurz = tabelle.Kurz, Tabelle = tabelle };
    }

    public static IReadOnlyList<CompilerMeldung> Syntax(string? sql, string? vorbereitung)
    {
        var meldungen = new List<CompilerMeldung>();
        using var conn = Oeffnen();
        Skript(conn, Aufloesen(vorbereitung), null);
        foreach (var (text, zeile) in Teile(sql ?? ""))
        {
            if (Verboten.IsMatch(Nackt(text)))
            {
                meldungen.Add(new CompilerMeldung(zeile, 1, "SQL", "Diese Anweisung ist in SQLLab nicht erlaubt.", "Bleib bei Abfragen und Änderungen an den Tabellen dieser Aufgabe."));
                continue;
            }
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "EXPLAIN " + text;
                using var r = cmd.ExecuteReader();
                while (r.Read()) { }
            }
            catch (SqliteException ex)
            {
                var (typ, anzeige, tipp, z) = Deute(ex, text, zeile);
                if (typ == "Syntax")
                    meldungen.Add(new CompilerMeldung(z, 1, "Syntax", anzeige, tipp));
            }
        }
        return meldungen;
    }

    static SqlLauf Fehler(SqlProblem p, bool probe) => new()
    {
        Ausgang = p.Syntax ? Ausgang.Kompilierfehler : p.Zeit ? Ausgang.Zeitueberschreitung : p.ZuViel ? Ausgang.ZuVielAusgabe : Ausgang.Laufzeitfehler,
        FehlerText = p.Text,
        FehlerTyp = p.Typ,
        FehlerZeile = p.Zeile,
        Tipp = p.Tipp,
        ProbeFehler = probe && !p.Syntax && !p.Zeit && !p.ZuViel,
        Meldungen = p.Syntax ? new[] { new CompilerMeldung(p.Zeile, 1, "Syntax", p.Text, p.Tipp) } : Array.Empty<CompilerMeldung>(),
    };

    sealed record SqlProblem(string Typ, string Text, string? Tipp, int Zeile, bool Syntax, bool Zeit, bool ZuViel);

    static SqliteConnection Oeffnen()
    {
        var conn = new SqliteConnection("Data Source=:memory:");
        conn.Open();
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON";
        pragma.ExecuteNonQuery();
        return conn;
    }

    static SqlProblem? Skript(SqliteConnection conn, string sql, CancellationToken? abbruch, TimeSpan? zeitlimit, out SqlTabelle? letzte)
    {
        letzte = null;
        int geaendertSumme = 0;
        string? letztesKurz = null;
        foreach (var (text, zeile) in Teile(sql))
        {
            if (abbruch?.IsCancellationRequested == true)
                return new SqlProblem("Abbruch", "Abfrage gestoppt.", null, zeile, false, false, false);
            if (Verboten.IsMatch(Nackt(text)))
                return new SqlProblem("SQL", "Diese Anweisung ist in SQLLab nicht erlaubt.", "Bleib bei Abfragen und Änderungen an den Tabellen dieser Aufgabe.", zeile, true, false, false);
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = text;
                cmd.CommandTimeout = Math.Max(1, (int)Math.Ceiling((zeitlimit ?? TimeSpan.FromSeconds(5)).TotalSeconds));
                using var reader = cmd.ExecuteReader();
                if (reader.FieldCount > 0)
                {
                    var spalten = new List<string>();
                    for (int i = 0; i < reader.FieldCount; i++) spalten.Add(reader.GetName(i));
                    var zeilen = new List<string?[]>();
                    while (reader.Read())
                    {
                        if (zeilen.Count >= MaxZeilen)
                            return new SqlProblem("SQL", "Die Abfrage liefert zu viele Zeilen.", "Grenze das Ergebnis ein.", zeile, false, false, true);
                        var z = new string?[reader.FieldCount];
                        for (int i = 0; i < reader.FieldCount; i++) z[i] = Zelle(reader.GetValue(i));
                        zeilen.Add(z);
                    }
                    letzte = new SqlTabelle
                    {
                        Spalten = spalten,
                        Zeilen = zeilen,
                        Kurz = zeilen.Count == 1 ? "1 Zeile" : $"{zeilen.Count} Zeilen",
                    };
                    letztesKurz = letzte.Kurz;
                }
                else
                {
                    int n = Aenderungen(conn);
                    geaendertSumme += Math.Max(0, n);
                    letztesKurz = Kurztext(text, n);
                    letzte = new SqlTabelle { Kurz = letztesKurz };
                }
            }
            catch (SqliteException ex)
            {
                var (typ, anzeige, tipp, z) = Deute(ex, text, zeile);
                bool zeit = ex.SqliteErrorCode == 9 || anzeige.Contains("interrupted", StringComparison.OrdinalIgnoreCase);
                return new SqlProblem(typ, anzeige, tipp, z, typ == "Syntax", zeit, false);
            }
        }
        if (letzte == null && letztesKurz == null && geaendertSumme == 0)
            letzte = new SqlTabelle { Kurz = Teile(sql).Count == 0 ? "" : "Ausgeführt." };
        return null;
    }

    static SqlProblem? Skript(SqliteConnection conn, string sql, CancellationToken? abbruch)
        => Skript(conn, sql, abbruch, TimeSpan.FromSeconds(5), out _);

    static int Aenderungen(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT changes()";
        var wert = cmd.ExecuteScalar();
        return wert is long l ? (int)l : wert is int i ? i : 0;
    }

    static string Kurztext(string sql, int n)
    {
        var m = Regex.Match(Nackt(sql), @"\b(INSERT|UPDATE|DELETE|CREATE|DROP|ALTER)\b", RegexOptions.IgnoreCase);
        string art = m.Success ? m.Groups[1].Value.ToUpperInvariant() : "";
        return art switch
        {
            "INSERT" => n == 1 ? "1 Zeile eingefügt." : $"{n} Zeilen eingefügt.",
            "UPDATE" => n == 1 ? "1 Zeile geändert." : $"{n} Zeilen geändert.",
            "DELETE" => n == 1 ? "1 Zeile gelöscht." : $"{n} Zeilen gelöscht.",
            "CREATE" => "Angelegt.",
            "DROP" => "Entfernt.",
            "ALTER" => "Tabelle geändert.",
            _ => "Ausgeführt.",
        };
    }

    public static string? Zelle(object? wert)
    {
        if (wert is null or DBNull) return null;
        switch (wert)
        {
            case long l: return l.ToString(CultureInfo.InvariantCulture);
            case int i: return i.ToString(CultureInfo.InvariantCulture);
            case short s: return s.ToString(CultureInfo.InvariantCulture);
            case byte b: return b.ToString(CultureInfo.InvariantCulture);
            case double d:
                if (!double.IsFinite(d)) return d.ToString(CultureInfo.InvariantCulture);
                if (Math.Abs(d) < 1e15 && Math.Abs(d - Math.Round(d)) < 1e-9)
                    return ((long)Math.Round(d)).ToString(CultureInfo.InvariantCulture);
                return d.ToString("G15", CultureInfo.InvariantCulture);
            case float f: return Zelle((double)f);
            case decimal m: return m.ToString(CultureInfo.InvariantCulture);
            case byte[] raw: return Convert.ToHexString(raw);
            case string text: return text;
            default: return Convert.ToString(wert, CultureInfo.InvariantCulture);
        }
    }

    public static string Format(SqlTabelle t)
    {
        if (!t.HatSpalten) return t.Kurz;
        int n = t.Spalten.Count;
        var breite = new int[n];
        for (int i = 0; i < n; i++) breite[i] = t.Spalten[i].Length;
        foreach (var z in t.Zeilen)
            for (int i = 0; i < n; i++) breite[i] = Math.Max(breite[i], Anzeige(z[i]).Length);
        var sb = new StringBuilder();
        sb.AppendLine(Zeile(t.Spalten.Select(s => (string?)s).ToArray(), breite));
        sb.AppendLine(string.Join("-+-", breite.Select(b => new string('-', Math.Max(b, 1)))));
        foreach (var z in t.Zeilen) sb.AppendLine(Zeile(z, breite));
        if (sb.Length > 0 && sb[^1] == '\n') sb.Length--;
        if (sb.Length > 0 && sb[^1] == '\r') sb.Length--;
        if (t.Kurz.Length > 0) sb.Append("\n\n").Append(t.Kurz);
        return sb.ToString();
    }

    static string Zeile(string?[] zellen, int[] breite)
    {
        var teile = new string[zellen.Length];
        for (int i = 0; i < zellen.Length; i++) teile[i] = Anzeige(zellen[i]).PadRight(breite[i]);
        return string.Join(" | ", teile).TrimEnd();
    }

    public static string Anzeige(string? zelle) => zelle ?? "NULL";

    /// <summary>Kommentare und Texte durch Leerzeichen ersetzen, damit Schlüsselwörter nicht in Texten zählen.</summary>
    public static string Nackt(string sql)
    {
        var sb = new StringBuilder(sql.Length);
        int i = 0, n = sql.Length;
        while (i < n)
        {
            char c = sql[i];
            if (c == '-' && i + 1 < n && sql[i + 1] == '-')
            {
                while (i < n && sql[i] != '\n') { sb.Append(' '); i++; }
                continue;
            }
            if (c == '/' && i + 1 < n && sql[i + 1] == '*')
            {
                sb.Append(' ').Append(' ');
                i += 2;
                while (i < n && !(sql[i] == '*' && i + 1 < n && sql[i + 1] == '/')) { sb.Append(sql[i] == '\n' ? '\n' : ' '); i++; }
                if (i < n) { sb.Append(' ').Append(' '); i += 2; }
                continue;
            }
            if (c is '\'' or '"')
            {
                sb.Append(' ');
                i++;
                while (i < n)
                {
                    if (sql[i] == c && i + 1 < n && sql[i + 1] == c) { sb.Append(' ').Append(' '); i += 2; continue; }
                    if (sql[i] == c) { sb.Append(' '); i++; break; }
                    sb.Append(sql[i] == '\n' ? '\n' : ' ');
                    i++;
                }
                continue;
            }
            sb.Append(c);
            i++;
        }
        return sb.ToString();
    }

    public static List<(string Sql, int Zeile)> Teile(string sql)
    {
        var liste = new List<(string, int)>();
        var sb = new StringBuilder();
        int i = 0, n = sql.Length, start = 0, zeile = 1, startZeile = 1;
        void NeuZeile(char c) { if (c == '\n') zeile++; }

        while (i < n)
        {
            char c = sql[i];
            if (c == '-' && i + 1 < n && sql[i + 1] == '-')
            {
                while (i < n && sql[i] != '\n') { sb.Append(sql[i]); i++; }
                continue;
            }
            if (c == '/' && i + 1 < n && sql[i + 1] == '*')
            {
                sb.Append(sql[i]).Append(sql[i + 1]);
                i += 2;
                while (i < n && !(sql[i] == '*' && i + 1 < n && sql[i + 1] == '/')) { sb.Append(sql[i]); NeuZeile(sql[i]); i++; }
                if (i < n) { sb.Append(sql[i]).Append(sql[i + 1]); i += 2; }
                continue;
            }
            if (c is '\'' or '"')
            {
                sb.Append(c);
                i++;
                while (i < n)
                {
                    sb.Append(sql[i]);
                    if (sql[i] == c && i + 1 < n && sql[i + 1] == c) { sb.Append(sql[i + 1]); i += 2; continue; }
                    if (sql[i] == c) { i++; break; }
                    NeuZeile(sql[i]);
                    i++;
                }
                continue;
            }
            if (c == ';')
            {
                string st = sb.ToString().Trim();
                if (st.Length > 0) liste.Add((st, startZeile));
                sb.Clear();
                i++;
                start = i;
                startZeile = zeile;
                continue;
            }
            if (sb.Length == 0 && !char.IsWhiteSpace(c)) startZeile = zeile;
            if (!(sb.Length == 0 && char.IsWhiteSpace(c))) sb.Append(c);
            NeuZeile(c);
            i++;
            _ = start;
        }
        string rest = sb.ToString().Trim();
        if (rest.Length > 0) liste.Add((rest, startZeile));
        return liste;
    }

    public static (string Typ, string Text, string? Tipp, int Zeile) Deute(SqliteException ex, string sql, int zeile)
    {
        string m = ex.Message ?? "";
        int z = zeile;
        var near = Regex.Match(m, "near \"([^\"]*)\"");
        if (near.Success && near.Groups[1].Value.Length > 0)
        {
            // SQLite nennt das Token, an dem es hängen bleibt. Steht dasselbe Wort
            // vorher noch einmal (zwei Anweisungen ohne Strichpunkt), zählt das letzte.
            int pos = LetztesVorkommen(sql, near.Groups[1].Value);
            if (pos >= 0) z = zeile + sql[..pos].Count(c => c == '\n');
        }
        if (m.Contains("syntax error", StringComparison.OrdinalIgnoreCase) || m.Contains("unrecognized token", StringComparison.OrdinalIgnoreCase))
            return ("Syntax", "SQL versteht diese Stelle nicht. " + KurzMeldung(m), "Prüfe Kommas, Klammern und Anführungszeichen. Texte stehen in einfachen Anführungszeichen: 'Lena'.", z);
        if (m.Contains("no such table", StringComparison.OrdinalIgnoreCase))
        {
            string name = NameNach(m, "no such table: ");
            return ("Tabelle", name.Length > 0 ? $"Die Tabelle „{name}“ gibt es hier nicht." : "Diese Tabelle gibt es hier nicht.", "Die Namen stehen links unter „Tabellen“.", z);
        }
        if (m.Contains("no such column", StringComparison.OrdinalIgnoreCase))
        {
            string name = NameNach(m, "no such column: ");
            return ("Spalte", name.Length > 0 ? $"Die Spalte „{name}“ gibt es hier nicht." : "Diese Spalte gibt es hier nicht.", "Schau links, welche Spalten die Tabelle hat.", z);
        }
        if (m.Contains("ambiguous column", StringComparison.OrdinalIgnoreCase))
            return ("Spalte", "Der Spaltenname ist nicht eindeutig.", "Setze den Tabellennamen davor, zum Beispiel schueler.vorname.", z);
        if (m.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
            return ("UNIQUE", "Dieser Wert darf in der Spalte nur einmal vorkommen.", null, z);
        if (m.Contains("NOT NULL", StringComparison.OrdinalIgnoreCase))
            return ("NOT NULL", "In dieser Spalte fehlt ein Wert.", null, z);
        if (m.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            return ("FOREIGN KEY", "Der Verweis passt zu keiner Zeile der anderen Tabelle.", null, z);
        if (m.Contains("CHECK", StringComparison.OrdinalIgnoreCase))
            return ("CHECK", "Der Wert verletzt eine Regel der Tabelle.", null, z);
        if (m.Contains("interrupted", StringComparison.OrdinalIgnoreCase))
            return ("Zeit", "Die Abfrage hat zu lange gebraucht und wurde gestoppt.", "Grenze das Ergebnis ein.", z);
        return ("SQL", KurzMeldung(m), null, z);
    }

    static int LetztesVorkommen(string sql, string wort)
    {
        if (wort.Length == 0) return -1;
        bool name = wort.All(IstSqlName);
        int von = sql.Length;
        while (von > 0)
        {
            int pos = sql.LastIndexOf(wort, von - 1, StringComparison.Ordinal);
            if (pos < 0) pos = sql.LastIndexOf(wort, von - 1, StringComparison.OrdinalIgnoreCase);
            if (pos < 0) return -1;
            if (!name) return pos;
            int ende = pos + wort.Length;
            bool links = pos == 0 || !IstSqlName(sql[pos - 1]);
            bool rechts = ende >= sql.Length || !IstSqlName(sql[ende]);
            if (links && rechts) return pos;
            von = pos;
        }
        return -1;
    }

    static bool IstSqlName(char c) => char.IsLetterOrDigit(c) || c == '_';

    static string NameNach(string meldung, string prefix)
    {
        int i = meldung.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
        if (i < 0) return "";
        return meldung[(i + prefix.Length)..].Trim().TrimEnd('.');
    }

    static string KurzMeldung(string m)
    {
        int nl = m.IndexOf('\n');
        return (nl < 0 ? m : m[..nl]).Trim();
    }

    public static bool Gleich(SqlTabelle erwartet, SqlTabelle ist, bool geordnet, out string erklaerung)
    {
        if (erwartet.Spalten.Count != ist.Spalten.Count)
        {
            erklaerung = $"Es wurden {erwartet.Spalten.Count} Spalten erwartet, dein Ergebnis hat {ist.Spalten.Count}.";
            return false;
        }
        for (int i = 0; i < erwartet.Spalten.Count; i++)
        {
            if (!string.Equals(erwartet.Spalten[i], ist.Spalten[i], StringComparison.OrdinalIgnoreCase))
            {
                erklaerung = $"Spalte {i + 1} heißt „{ist.Spalten[i]}“, erwartet ist „{erwartet.Spalten[i]}“.";
                return false;
            }
        }
        if (geordnet)
        {
            if (!GleichInReihenfolge(erwartet.Zeilen, ist.Zeilen))
            {
                erklaerung = erwartet.Zeilen.Count == ist.Zeilen.Count
                    ? "Die Werte stimmen nicht in dieser Reihenfolge."
                    : $"Es wurden {erwartet.Zeilen.Count} Zeilen erwartet, dein Ergebnis hat {ist.Zeilen.Count}.";
                return false;
            }
        }
        else if (!GleichAlsMenge(erwartet.Zeilen, ist.Zeilen))
        {
            erklaerung = erwartet.Zeilen.Count == ist.Zeilen.Count
                ? "Die Zeilen stimmen nicht mit dem erwarteten Ergebnis überein."
                : $"Es wurden {erwartet.Zeilen.Count} Zeilen erwartet, dein Ergebnis hat {ist.Zeilen.Count}.";
            return false;
        }
        erklaerung = "";
        return true;
    }

    static bool GleichInReihenfolge(List<string?[]> a, List<string?[]> b)
    {
        if (a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++)
            if (!ZeileGleich(a[i], b[i])) return false;
        return true;
    }

    static bool GleichAlsMenge(List<string?[]> a, List<string?[]> b)
    {
        if (a.Count != b.Count) return false;
        var x = a.Select(Schluessel).OrderBy(s => s, StringComparer.Ordinal).ToList();
        var y = b.Select(Schluessel).OrderBy(s => s, StringComparer.Ordinal).ToList();
        for (int i = 0; i < x.Count; i++)
            if (x[i] != y[i]) return false;
        return true;
    }

    static bool ZeileGleich(string?[] a, string?[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (a[i] != b[i]) return false;
        return true;
    }

    static string Schluessel(string?[] zeile) =>
        string.Join("\u001f", zeile.Select(z => z == null ? "\u0000" : "\u0001" + z));

    public static SqlTabelle AusZellen(IReadOnlyList<string> spalten, IReadOnlyList<IReadOnlyList<string?>> zeilen)
    {
        var z = zeilen.Select(r => r.ToArray()).ToList();
        return new SqlTabelle
        {
            Spalten = spalten.ToList(),
            Zeilen = z,
            Kurz = z.Count == 1 ? "1 Zeile" : $"{z.Count} Zeilen",
        };
    }
}
