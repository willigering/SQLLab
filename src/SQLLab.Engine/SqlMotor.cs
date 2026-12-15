using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using SQLitePCL;

namespace SQLLab.Engine;

/// <summary>Eine Spalte, wie sie die Seitenleiste zeigt. <see cref="Einzigartig"/> gilt auch für den Primärschlüssel.</summary>
public sealed record SqlSpalte(string Name, string Typ, bool Pflicht, bool Primaer, string? Verweis, bool Einzigartig = false);

/// <summary>Eine Tabelle aus dem aktuellen Schema. <see cref="Sql"/> ist das CREATE aus sqlite_master, falls vorhanden.</summary>
public sealed record SqlTabelleInfo(string Name, IReadOnlyList<SqlSpalte> Spalten, string? Sql = null);

/// <summary>Sicht, Index oder Trigger. <see cref="Art"/> ist view, index oder trigger.</summary>
public sealed record SqlObjektInfo(string Art, string Name, string? Tabelle, string? Sql, IReadOnlyList<SqlSpalte>? Spalten = null);

/// <summary>Speicherklasse eines SQLite-Werts. NULL ist keine Zeichenkette.</summary>
public enum SqlTyp
{
    Null,
    Integer,
    Real,
    Text,
    Blob,
}

/// <summary>Ergebnistabelle einer Abfrage. NULL ist eine echte leere Zelle, nicht der Text „NULL“.</summary>
public sealed class SqlTabelle
{
    public List<string> Spalten { get; init; } = new();
    public List<string?[]> Zeilen { get; init; } = new();
    /// <summary>Speicherklasse je Zelle, parallel zu <see cref="Zeilen"/>. Leer, wenn die Tabelle nur aus erwarteten Texten gebaut wurde.</summary>
    public List<SqlTyp[]> Typen { get; init; } = new();
    public string Kurz { get; init; } = "";

    public bool HatSpalten => Spalten.Count > 0;
}

/// <summary>Aktives Schema für Autovervollständigung und die Seitenleiste.</summary>
public static class SqlKontext
{
    public static string Vorbereitung { get; private set; } = "";
    public static IReadOnlyList<SqlTabelleInfo> Schema { get; private set; } = Array.Empty<SqlTabelleInfo>();
    public static IReadOnlyList<SqlObjektInfo> Objekte { get; private set; } = Array.Empty<SqlObjektInfo>();

    public static void Setzen(string? sql)
    {
        Vorbereitung = sql ?? "";
        try
        {
            var katalog = SqlMotor.Katalog(Vorbereitung);
            Schema = katalog.Tabellen;
            Objekte = katalog.Objekte;
        }
        catch
        {
            Schema = Array.Empty<SqlTabelleInfo>();
            Objekte = Array.Empty<SqlObjektInfo>();
        }
    }

    /// <summary>Schema einer bereits geöffneten Datenbank, ohne die Lern-Datenbank zu verändern.</summary>
    public static void AusListe(IReadOnlyList<SqlTabelleInfo> schema, IReadOnlyList<SqlObjektInfo>? objekte = null)
    {
        Vorbereitung = "";
        Schema = schema ?? Array.Empty<SqlTabelleInfo>();
        Objekte = objekte ?? Array.Empty<SqlObjektInfo>();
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
    /// <summary>Obergrenze für das angezeigte Ergebnis, in Zeichen. Darüber wird abgebrochen.</summary>
    public const int MaxVolumen = 4_000_000;
    /// <summary>Harte Obergrenze für virtuelle Maschinen-Schritte. Die Zeitgrenze greift davor.</summary>
    const long MaxVmSchritte = 500_000_000;
    const int VmSchritt = 500;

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

    public static IReadOnlyList<SqlTabelleInfo> Schema(string? setup) => Katalog(setup).Tabellen;

    public static (IReadOnlyList<SqlTabelleInfo> Tabellen, IReadOnlyList<SqlObjektInfo> Objekte) Katalog(string? setup)
    {
        using var sitzung = Oeffnen();
        var fehler = Vorbereiten(sitzung, setup, null, null);
        if (fehler != null) return (Array.Empty<SqlTabelleInfo>(), Array.Empty<SqlObjektInfo>());
        return KatalogLesen(sitzung.Conn);
    }

    internal static IReadOnlyList<SqlTabelleInfo> SchemaLesen(SqliteConnection conn) => KatalogLesen(conn).Tabellen;

    internal static (IReadOnlyList<SqlTabelleInfo> Tabellen, IReadOnlyList<SqlObjektInfo> Objekte) KatalogLesen(SqliteConnection conn)
    {
        using var master = conn.CreateCommand();
        master.CommandTimeout = 0;
        master.CommandText = """
            SELECT type, name, tbl_name, sql
            FROM sqlite_master
            WHERE name NOT LIKE 'sqlite_%'
            ORDER BY name
            """;
        var tabellen = new List<(string Name, string? Sql)>();
        var objekte = new List<SqlObjektInfo>();
        using (var reader = master.ExecuteReader())
        {
            while (reader.Read())
            {
                string art = reader.GetString(0);
                string name = reader.GetString(1);
                string? tabelle = reader.IsDBNull(2) ? null : reader.GetString(2);
                string? sql = reader.IsDBNull(3) ? null : reader.GetString(3);
                if (art == "table") tabellen.Add((name, sql));
                else if (art is "view" or "index" or "trigger")
                    objekte.Add(new SqlObjektInfo(art, name, tabelle, sql));
            }
        }
        // Sichten zeigen im Navigator ihre Spalten wie Tabellen.
        for (int i = 0; i < objekte.Count; i++)
        {
            if (objekte[i].Art != "view") continue;
            try { objekte[i] = objekte[i] with { Spalten = SichtSpalten(conn, objekte[i].Name) }; }
            catch { /* Eine kaputte Sicht bleibt ohne Spalten sichtbar. */ }
        }
        var liste = tabellen.Select(t => new SqlTabelleInfo(t.Name, Spalten(conn, t.Name), t.Sql)).ToList();
        return (liste, objekte);
    }

    /// <summary>CSV mit Semikolon. NULL bleibt das Wort NULL, ein leerer Text steht in Anführungszeichen.</summary>
    public static string AlsCsv(SqlTabelle? tabelle)
    {
        if (tabelle == null || !tabelle.HatSpalten) return "";
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", tabelle.Spalten.Select(s => CsvFeld(s, false))));
        foreach (var zeile in tabelle.Zeilen)
        {
            var felder = new string[tabelle.Spalten.Count];
            for (int i = 0; i < felder.Length; i++)
            {
                bool leer = zeile == null || i >= zeile.Length || zeile[i] == null;
                felder[i] = CsvFeld(leer ? null : zeile![i], leer);
            }
            sb.AppendLine(string.Join(";", felder));
        }
        return sb.ToString();
    }

    static string CsvFeld(string? wert, bool istNull)
    {
        if (istNull || wert == null) return "NULL";
        bool muss = wert.Length == 0
            || wert.Contains(';') || wert.Contains('"') || wert.Contains('\n') || wert.Contains('\r')
            || wert.Equals("NULL", StringComparison.Ordinal);
        string escaped = wert.Replace("\"", "\"\"");
        return muss ? "\"" + escaped + "\"" : escaped;
    }

    static List<SqlSpalte> SichtSpalten(SqliteConnection conn, string sicht)
    {
        var spalten = new List<SqlSpalte>();
        using var info = conn.CreateCommand();
        info.CommandText = "PRAGMA table_info(" + Zitat(sicht) + ")";
        using var r = info.ExecuteReader();
        while (r.Read())
            spalten.Add(new SqlSpalte(r.GetString(1), r.IsDBNull(2) ? "" : r.GetString(2), false, false, null));
        return spalten;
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
        var einzig = EindeutigeSpalten(conn, tabelle);
        var spalten = new List<SqlSpalte>();
        using var info = conn.CreateCommand();
        info.CommandText = "PRAGMA table_info(" + Zitat(tabelle) + ")";
        using var ir = info.ExecuteReader();
        while (ir.Read())
        {
            string name = ir.GetString(1);
            bool primaer = ir.GetInt32(5) != 0;
            spalten.Add(new SqlSpalte(
                name,
                ir.IsDBNull(2) ? "" : ir.GetString(2),
                ir.GetInt32(3) != 0,
                primaer,
                verweise.TryGetValue(name, out var v) ? v : null,
                primaer || einzig.Contains(name)));
        }
        return spalten;
    }

    /// <summary>Spalten, die allein in einem eindeutigen Index stehen.</summary>
    static HashSet<string> EindeutigeSpalten(SqliteConnection conn, string tabelle)
    {
        var indexe = new List<string>();
        using (var idx = conn.CreateCommand())
        {
            idx.CommandText = "PRAGMA index_list(" + Zitat(tabelle) + ")";
            using var r = idx.ExecuteReader();
            while (r.Read())
                if (r.FieldCount > 2 && r.GetInt32(2) != 0 && !r.IsDBNull(1))
                    indexe.Add(r.GetString(1));
        }
        var namen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var index in indexe)
        {
            using var info = conn.CreateCommand();
            info.CommandText = "PRAGMA index_info(" + Zitat(index) + ")";
            string? einzige = null;
            int n = 0;
            using (var r = info.ExecuteReader())
            {
                while (r.Read())
                {
                    n++;
                    if (r.IsDBNull(2)) { n = 99; break; }
                    einzige = r.GetString(2);
                }
            }
            if (n == 1 && einzige != null) namen.Add(einzige);
        }
        return namen;
    }

    static string Zitat(string name) => "'" + name.Replace("'", "''") + "'";

    static string ZitatIdent(string name) => "\"" + name.Replace("\"", "\"\"") + "\"";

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
        using var sitzung = Oeffnen(abbruch, zeitlimit);
        var vor = Vorbereiten(sitzung, vorbereitung, abbruch, TimeSpan.FromSeconds(8));
        if (vor != null) return Fehler(vor, false);

        var nutzer = Skript(sitzung, sql ?? "", abbruch, zeitlimit, out var tabelle);
        if (nutzer != null) return Fehler(nutzer, false);

        if (!string.IsNullOrWhiteSpace(probe))
        {
            var pruef = Skript(sitzung, probe, abbruch, zeitlimit, out var probeTabelle);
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
        using var sitzung = Oeffnen();
        Vorbereiten(sitzung, vorbereitung, null, null);
        foreach (var (text, zeile) in Teile(sitzung.Db, sql ?? ""))
        {
            if (Verboten.IsMatch(Nackt(text)))
            {
                meldungen.Add(new CompilerMeldung(zeile, 1, "SQL", "Diese Anweisung ist in SQLLab nicht erlaubt.", "Bleib bei Abfragen und Änderungen an den Tabellen dieser Aufgabe."));
                continue;
            }
            try
            {
                using var cmd = sitzung.Conn.CreateCommand();
                cmd.CommandTimeout = 0;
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
        Ausgang = p.Gestoppt ? Ausgang.Abgebrochen
            : p.Syntax ? Ausgang.Kompilierfehler
            : p.Zeit ? Ausgang.Zeitueberschreitung
            : p.ZuViel ? Ausgang.ZuVielAusgabe
            : Ausgang.Laufzeitfehler,
        FehlerText = p.Text,
        FehlerTyp = p.Typ,
        FehlerZeile = p.Zeile,
        Tipp = p.Tipp,
        // Nur eine echte Constraint-Ablehnung gilt als bestandene Prüf-Abfrage. „no such table“ nicht.
        ProbeFehler = probe && IstConstraint(p.Typ),
        Meldungen = p.Syntax ? new[] { new CompilerMeldung(p.Zeile, 1, "Syntax", p.Text, p.Tipp) } : Array.Empty<CompilerMeldung>(),
    };

    /// <summary>CHECK, UNIQUE, NOT NULL, PRIMARY KEY und FOREIGN KEY. Alles andere ist kein bestandener Test.</summary>
    public static bool IstConstraint(string? typ) => typ is "CHECK" or "UNIQUE" or "NOT NULL" or "PRIMARY KEY" or "FOREIGN KEY";

    sealed record SqlProblem(string Typ, string Text, string? Tipp, int Zeile, bool Syntax, bool Zeit, bool ZuViel, bool Gestoppt = false);

    static Sitzung Oeffnen(CancellationToken abbruch = default, TimeSpan? zeitlimit = null) =>
        OeffnenQuelle("Data Source=:memory:", abbruch, zeitlimit);

    static Sitzung OeffnenQuelle(string verbindung, CancellationToken abbruch, TimeSpan? zeitlimit)
    {
        var conn = new SqliteConnection(verbindung);
        conn.Open();
        conn.DefaultTimeout = 0;
        using (var pragma = conn.CreateCommand())
        {
            pragma.CommandTimeout = 0;
            pragma.CommandText = "PRAGMA foreign_keys = ON";
            pragma.ExecuteNonQuery();
        }
        var sitzung = new Sitzung(conn);
        sitzung.Scharf(abbruch, zeitlimit ?? TimeSpan.FromSeconds(5));
        return sitzung;
    }

    /// <summary>Dieselbe Verbindung bleibt offen. Änderungen und offene Transaktionen überleben den nächsten Aufruf.</summary>
    static SqlLauf FuehreAuf(Sitzung sitzung, string? sql, CancellationToken abbruch, TimeSpan zeitlimit)
    {
        abbruch.ThrowIfCancellationRequested();
        sitzung.AbbruchSetzen(abbruch, zeitlimit);
        var lauf = Skript(sitzung, sql ?? "", abbruch, zeitlimit, out var tabelle);
        if (lauf != null) return Fehler(lauf, false);
        tabelle ??= new SqlTabelle { Kurz = "Ausgeführt." };
        string text = tabelle.HatSpalten ? Format(tabelle) : tabelle.Kurz;
        return new SqlLauf { Ausgang = Ausgang.Erfolg, Ausgabe = text, Kurz = tabelle.Kurz, Tabelle = tabelle };
    }

    /// <summary>Obergrenze für die Länge einer Eingabe, die der Nutzer schreibt (Bytes).</summary>
    const int MaxSqlLaenge = 200_000;
    /// <summary>Beispieldatenbanken und Aufgaben-Vorbereitungen sind eigene Skripte (Nordwind ist größer als 200 000 Bytes).</summary>
    const int MaxVorbereitungLaenge = 2_000_000;

    /// <summary>Führt die Vorbereitung (Beispieldatenbank oder Aufgaben-Setup) aus – mit der größeren Längengrenze für eigene Skripte.</summary>
    static SqlProblem? Vorbereiten(Sitzung sitzung, string? setup, CancellationToken? abbruch, TimeSpan? zeitlimit)
    {
        sitzung.SqlLaenge(MaxVorbereitungLaenge);
        try { return Skript(sitzung, Aufloesen(setup), abbruch, zeitlimit ?? TimeSpan.FromSeconds(5), out _); }
        finally { sitzung.SqlLaenge(MaxSqlLaenge); }
    }

    static SqlProblem? Skript(Sitzung sitzung, string sql, CancellationToken? abbruch, TimeSpan? zeitlimit, out SqlTabelle? letzte)
    {
        letzte = null;
        sitzung.ZeitNeu(zeitlimit ?? TimeSpan.FromSeconds(5));
        int geaendertSumme = 0;
        string? letztesKurz = null;
        if (string.IsNullOrWhiteSpace(sql))
        {
            letzte = new SqlTabelle { Kurz = "" };
            return null;
        }

        byte[] utf8 = Encoding.UTF8.GetBytes(sql);
        int pos = 0;
        int zeile = 1;
        int waechter = 0;
        while (pos < utf8.Length)
        {
            if (++waechter > 10_000)
                return new SqlProblem("SQL", "Zu viele Anweisungen.", null, zeile, true, false, false);
            if (abbruch?.IsCancellationRequested == true || sitzung.NutzerAbbruch)
                return Stopp(zeile);

            if (!Naechste(sitzung.Db, utf8, ref pos, ref zeile, out var text, out int startZeile, out bool syntax))
                break;
            if (text.Length == 0) continue;
            var fehler = AusfuehrenEine(sitzung, text, startZeile, abbruch, ref letzte, ref geaendertSumme, ref letztesKurz);
            if (fehler != null) return fehler;
            if (syntax) break;
        }
        if (letzte == null)
            letzte = new SqlTabelle { Kurz = letztesKurz ?? (geaendertSumme == 0 ? "" : "Ausgeführt.") };
        return null;
    }

    static SqlProblem? Skript(Sitzung sitzung, string sql, CancellationToken? abbruch)
        => Skript(sitzung, sql, abbruch, TimeSpan.FromSeconds(5), out _);

    /// <summary>
    /// Nächste Anweisung über sqlite3_prepare_v2. Semikolons in Texten, Kommentaren und Triggern
    /// bleiben in derselben Anweisung. Bei einem Prepare-Fehler ist der Rest eine Anweisung.
    /// </summary>
    static bool Naechste(sqlite3 db, byte[] utf8, ref int pos, ref int zeile, out string text, out int startZeile, out bool syntaxFehler)
    {
        text = "";
        startZeile = zeile;
        syntaxFehler = false;
        while (pos < utf8.Length)
        {
            int rc = raw.sqlite3_prepare_v2(db, utf8.AsSpan(pos), out sqlite3_stmt stmt, out ReadOnlySpan<byte> tail);
            int uebrig = utf8.Length - pos;
            int consumed = uebrig - tail.Length;
            if (consumed < 0 || consumed > uebrig) consumed = uebrig;
            bool leer = rc == raw.SQLITE_OK && (stmt == null || stmt.IsInvalid);
            try { stmt?.Dispose(); } catch { /* ungültiges Handle */ }

            if (rc != raw.SQLITE_OK || consumed <= 0)
            {
                syntaxFehler = rc != raw.SQLITE_OK;
                string rest = Encoding.UTF8.GetString(utf8, pos, utf8.Length - pos);
                startZeile = ErsteInhaltszeile(rest, zeile);
                text = rest.Trim();
                pos = utf8.Length;
                zeile += rest.Count(c => c == '\n');
                return text.Length > 0;
            }

            string stueck = Encoding.UTF8.GetString(utf8, pos, consumed);
            startZeile = ErsteInhaltszeile(stueck, zeile);
            zeile += stueck.Count(c => c == '\n');
            pos += consumed;
            // Kommentare und Leerzeilen erzeugen kein Statement. Sie dürfen nicht ausgeführt werden.
            if (leer) continue;
            string trim = stueck.Trim();
            if (trim.Length == 0) continue;
            text = trim;
            return true;
        }
        return false;
    }

    static int ErsteInhaltszeile(string text, int zeile)
    {
        int z = zeile;
        foreach (char c in text)
        {
            if (c == '\n') { z++; continue; }
            if (!char.IsWhiteSpace(c)) break;
        }
        return z;
    }

    static SqlProblem Stopp(int zeile) =>
        new("Abbruch", "Abfrage gestoppt.", null, zeile, false, false, false, true);

    static SqlProblem? AusfuehrenEine(
        Sitzung sitzung, string text, int zeile, CancellationToken? abbruch,
        ref SqlTabelle? letzte, ref int geaendertSumme, ref string? letztesKurz)
    {
        if (abbruch?.IsCancellationRequested == true || sitzung.NutzerAbbruch)
            return Stopp(zeile);
        if (Verboten.IsMatch(Nackt(text)))
            return new SqlProblem("SQL", "Diese Anweisung ist in SQLLab nicht erlaubt.", "Bleib bei Abfragen und Änderungen an den Tabellen dieser Aufgabe.", zeile, true, false, false);
        sitzung.HandlerHalten();
        try
        {
            using var cmd = sitzung.Conn.CreateCommand();
            cmd.CommandText = text;
            cmd.CommandTimeout = 0;
            using var reader = cmd.ExecuteReader();
            if (reader.FieldCount > 0)
            {
                var spalten = new List<string>();
                for (int i = 0; i < reader.FieldCount; i++) spalten.Add(reader.GetName(i));
                var zeilen = new List<string?[]>();
                var typen = new List<SqlTyp[]>();
                long volumen = 0;
                while (reader.Read())
                {
                    if (sitzung.NutzerAbbruch || abbruch?.IsCancellationRequested == true)
                        return Stopp(zeile);
                    if (sitzung.Grenze)
                        return new SqlProblem("Grenze", "Die Abfrage hat das Rechenlimit erreicht.", "Grenze das Ergebnis ein.", zeile, false, false, true);
                    if (sitzung.ZeitAbgelaufen)
                        return new SqlProblem("Zeit", "Die Abfrage hat zu lange gebraucht und wurde gestoppt.", "Grenze das Ergebnis ein.", zeile, false, true, false);
                    if (zeilen.Count >= MaxZeilen)
                        return new SqlProblem("Grenze", "Die Abfrage liefert zu viele Zeilen.", "Grenze das Ergebnis ein.", zeile, false, false, true);
                    var z = new string?[reader.FieldCount];
                    var typ = new SqlTyp[reader.FieldCount];
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        object? wert = reader.IsDBNull(i) ? null : reader.GetValue(i);
                        z[i] = Zelle(wert);
                        typ[i] = TypVon(wert);
                        volumen += z[i]?.Length ?? 0;
                    }
                    if (volumen > MaxVolumen)
                        return new SqlProblem("Grenze", "Das Ergebnis ist zu groß.", "Grenze die Abfrage ein.", zeile, false, false, true);
                    zeilen.Add(z);
                    typen.Add(typ);
                }
                letzte = new SqlTabelle
                {
                    Spalten = spalten,
                    Zeilen = zeilen,
                    Typen = typen,
                    Kurz = zeilen.Count == 1 ? "1 Zeile" : $"{zeilen.Count} Zeilen",
                };
                letztesKurz = letzte.Kurz;
            }
            else
            {
                int n = Aenderungen(sitzung.Conn);
                geaendertSumme += Math.Max(0, n);
                letztesKurz = Kurztext(text, n);
                letzte = new SqlTabelle { Kurz = letztesKurz };
            }
            return null;
        }
        catch (SqliteException ex)
        {
            if (sitzung.NutzerAbbruch || abbruch?.IsCancellationRequested == true)
                return Stopp(zeile);
            if (sitzung.Grenze)
                return new SqlProblem("Grenze", "Die Abfrage hat das Rechenlimit erreicht.", "Grenze das Ergebnis ein.", zeile, false, false, true);
            if (sitzung.ZeitAbgelaufen || ex.SqliteErrorCode == raw.SQLITE_INTERRUPT)
                return new SqlProblem("Zeit", "Die Abfrage hat zu lange gebraucht und wurde gestoppt.", "Grenze das Ergebnis ein.", zeile, false, true, false);
            var (typ, anzeige, tipp, z) = Deute(ex, text, zeile);
            bool zuviel = typ == "Grenze";
            return new SqlProblem(typ, anzeige, tipp, z, typ == "Syntax", false, zuviel);
        }
    }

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

    public static SqlTyp TypVon(object? wert)
    {
        if (wert is null or DBNull) return SqlTyp.Null;
        return wert switch
        {
            byte or sbyte or short or ushort or int or uint or long or ulong => SqlTyp.Integer,
            float or double or decimal => SqlTyp.Real,
            byte[] => SqlTyp.Blob,
            _ => SqlTyp.Text,
        };
    }

    public static SqlTyp TypAusText(string? name) => (name ?? "").Trim().ToLowerInvariant() switch
    {
        "null" => SqlTyp.Null,
        "integer" or "int" => SqlTyp.Integer,
        "real" or "float" or "double" => SqlTyp.Real,
        "blob" => SqlTyp.Blob,
        "text" or "string" => SqlTyp.Text,
        _ => SqlTyp.Text,
    };

    public static string TypName(SqlTyp typ) => typ switch
    {
        SqlTyp.Null => "NULL",
        SqlTyp.Integer => "INTEGER",
        SqlTyp.Real => "REAL",
        SqlTyp.Blob => "BLOB",
        _ => "TEXT",
    };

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
        using var sitzung = Oeffnen();
        return Teile(sitzung.Db, sql);
    }

    static List<(string Sql, int Zeile)> Teile(sqlite3 db, string sql)
    {
        var liste = new List<(string, int)>();
        if (string.IsNullOrWhiteSpace(sql)) return liste;
        byte[] utf8 = Encoding.UTF8.GetBytes(sql);
        int pos = 0, zeile = 1, wache = 0;
        while (wache++ < 10_000 && Naechste(db, utf8, ref pos, ref zeile, out var text, out int start, out bool syntax))
        {
            if (text.Length > 0) liste.Add((text, start));
            if (syntax) break;
        }
        return liste;
    }

    public static (string Typ, string Text, string? Tipp, int Zeile) Deute(SqliteException ex, string sql, int zeile)
    {
        string m = ex.Message ?? "";
        int z = zeile;
        switch (ex.SqliteExtendedErrorCode)
        {
            case raw.SQLITE_CONSTRAINT_CHECK:
                return ("CHECK", "Der Wert verletzt eine Regel der Tabelle.", null, z);
            case raw.SQLITE_CONSTRAINT_FOREIGNKEY:
                return ("FOREIGN KEY", "Der Verweis passt zu keiner Zeile der anderen Tabelle.", null, z);
            case raw.SQLITE_CONSTRAINT_NOTNULL:
                return ("NOT NULL", "In dieser Spalte fehlt ein Wert.", null, z);
            case raw.SQLITE_CONSTRAINT_PRIMARYKEY:
            case raw.SQLITE_CONSTRAINT_ROWID:
                return ("PRIMARY KEY", "Dieser Primärschlüssel ist schon vergeben.", null, z);
            case raw.SQLITE_CONSTRAINT_UNIQUE:
                return ("UNIQUE", "Dieser Wert darf in der Spalte nur einmal vorkommen.", null, z);
        }
        if (m.Contains("not authorized", StringComparison.OrdinalIgnoreCase) || ex.SqliteErrorCode == raw.SQLITE_AUTH)
            return ("SQL", "Diese Anweisung ist in SQLLab nicht erlaubt.", "Bleib bei Abfragen und Änderungen an den Tabellen dieser Aufgabe.", z);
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
        if (m.Contains("no such column", StringComparison.OrdinalIgnoreCase) || m.Contains("no column", StringComparison.OrdinalIgnoreCase))
        {
            string name = NameNach(m, "no such column: ");
            if (name.Length == 0) name = NameNach(m, "named ");
            // Kunden-Code ohne Backticks liest SQL als „Kunden minus Code“.
            if (name.Length > 0 && Regex.IsMatch(sql ?? "", @"(?<![\w`\[""-])" + Regex.Escape(name.Contains('.') ? name[(name.LastIndexOf('.') + 1)..] : name) + @"\s*-\s*[\p{L}_]", RegexOptions.IgnoreCase))
                return ("Spalte", $"Die Spalte „{name}“ gibt es hier nicht.", "Namen mit Bindestrich stehen in Backticks, zum Beispiel `Kunden-Code`. Ohne Backticks liest SQL den Bindestrich als Minus.", z);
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
        if (m.Contains("too many", StringComparison.OrdinalIgnoreCase) && m.Contains("instruction", StringComparison.OrdinalIgnoreCase))
            return ("Grenze", "Die Abfrage hat das Rechenlimit erreicht.", "Grenze das Ergebnis ein.", z);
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
        return meldung[(i + prefix.Length)..].Trim().TrimEnd('.').Trim('\'', '"');
    }

    static string KurzMeldung(string m)
    {
        int nl = m.IndexOf('\n');
        return (nl < 0 ? m : m[..nl]).Trim();
    }

    public static bool Gleich(SqlTabelle erwartet, SqlTabelle ist, bool geordnet, out string erklaerung, bool typenStreng = false)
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
        bool hatTypen = typenStreng && erwartet.Typen.Count == erwartet.Zeilen.Count && ist.Typen.Count == ist.Zeilen.Count;
        if (geordnet)
        {
            if (!GleichInReihenfolge(erwartet, ist, hatTypen, out erklaerung))
                return false;
        }
        else if (!GleichAlsMenge(erwartet, ist, hatTypen, out erklaerung))
            return false;
        erklaerung = "";
        return true;
    }

    static bool GleichInReihenfolge(SqlTabelle a, SqlTabelle b, bool typen, out string erklaerung)
    {
        erklaerung = "";
        if (a.Zeilen.Count != b.Zeilen.Count)
        {
            erklaerung = $"Es wurden {a.Zeilen.Count} Zeilen erwartet, dein Ergebnis hat {b.Zeilen.Count}.";
            return false;
        }
        for (int i = 0; i < a.Zeilen.Count; i++)
        {
            SqlTyp[]? ta = i < a.Typen.Count ? a.Typen[i] : null;
            SqlTyp[]? tb = i < b.Typen.Count ? b.Typen[i] : null;
            if (!ZeileGleich(a.Zeilen[i], b.Zeilen[i], ta, tb, typen, out var warum))
            {
                erklaerung = a.Zeilen.Count == b.Zeilen.Count && warum.Length > 0
                    ? warum
                    : "Die Werte stimmen nicht in dieser Reihenfolge.";
                return false;
            }
        }
        return true;
    }

    static bool GleichAlsMenge(SqlTabelle a, SqlTabelle b, bool typen, out string erklaerung)
    {
        erklaerung = "";
        if (a.Zeilen.Count != b.Zeilen.Count)
        {
            erklaerung = $"Es wurden {a.Zeilen.Count} Zeilen erwartet, dein Ergebnis hat {b.Zeilen.Count}.";
            return false;
        }
        var x = SchluesselListe(a, false);
        var y = SchluesselListe(b, false);
        bool werte = x.SequenceEqual(y);
        if (!werte && !typen)
            werte = PaareNumerisch(a, b);
        if (!werte)
        {
            erklaerung = "Die Zeilen stimmen nicht mit dem erwarteten Ergebnis überein.";
            return false;
        }
        if (typen && !SchluesselListe(a, true).SequenceEqual(SchluesselListe(b, true)))
        {
            erklaerung = "Die Werte stimmen, die Datentypen aber nicht. NULL ist kein Text, INTEGER kein TEXT.";
            return false;
        }
        return true;
    }

    static List<string> SchluesselListe(SqlTabelle t, bool mitTyp)
    {
        var liste = new List<string>(t.Zeilen.Count);
        for (int i = 0; i < t.Zeilen.Count; i++)
        {
            string s = Schluessel(t.Zeilen[i]);
            if (mitTyp && i < t.Typen.Count)
                s += "\u001e" + string.Join(",", t.Typen[i].Select(TypName));
            liste.Add(s);
        }
        liste.Sort(StringComparer.Ordinal);
        return liste;
    }

    static bool PaareNumerisch(SqlTabelle a, SqlTabelle b)
    {
        var benutzt = new bool[b.Zeilen.Count];
        for (int i = 0; i < a.Zeilen.Count; i++)
        {
            bool fand = false;
            var ta = i < a.Typen.Count ? a.Typen[i] : null;
            for (int j = 0; j < b.Zeilen.Count; j++)
            {
                if (benutzt[j]) continue;
                var tb = j < b.Typen.Count ? b.Typen[j] : null;
                if (!ZeileGleich(a.Zeilen[i], b.Zeilen[j], ta, tb, false, out _)) continue;
                benutzt[j] = true;
                fand = true;
                break;
            }
            if (!fand) return false;
        }
        return true;
    }

    static bool ZeileGleich(string?[] a, string?[] b, SqlTyp[]? ta, SqlTyp[]? tb, bool streng, out string warum)
    {
        warum = "";
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
        {
            SqlTyp? xa = ta != null && i < ta.Length ? ta[i] : null;
            SqlTyp? xb = tb != null && i < tb.Length ? tb[i] : null;
            if (!WertGleich(a[i], b[i], xa, xb, streng))
            {
                if (streng && xa is SqlTyp tx && xb is SqlTyp ty && tx != ty && string.Equals(a[i], b[i], StringComparison.Ordinal))
                    warum = $"Spalte {i + 1} ist {TypName(ty)}, erwartet ist {TypName(tx)}.";
                return false;
            }
        }
        return true;
    }

    static bool WertGleich(string? a, string? b, SqlTyp? ta, SqlTyp? tb, bool streng)
    {
        if (a is null || b is null) return a is null && b is null;
        if (string.Equals(a, b, StringComparison.Ordinal))
            return !streng || ta is null || tb is null || ta == tb;
        if (streng) return false;
        bool numerisch = ta is SqlTyp.Integer or SqlTyp.Real || tb is SqlTyp.Integer or SqlTyp.Real;
        // '01' bleibt Text und ist nicht die Zahl 1. Nur echte Zahlen werden angeglichen.
        if (!numerisch || FuehrendeNull(a) || FuehrendeNull(b)) return false;
        if (double.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out var da)
            && double.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out var db))
            return Math.Abs(da - db) <= 1e-9 * Math.Max(1, Math.Max(Math.Abs(da), Math.Abs(db)));
        return false;
    }

    static bool FuehrendeNull(string s) =>
        s.Length > 1 && s[0] == '0' && s[1] != '.' && s[1] != 'e' && s[1] != 'E';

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

    /// <summary>
    /// Eine Verbindung mit Fortschritts-Handler, Abbruch und Authorizer.
    /// Der Handler unterbricht sqlite3_step, auch mitten in einer Anweisung.
    /// </summary>
    sealed class Sitzung : IDisposable
    {
        public SqliteConnection Conn { get; }
        public sqlite3 Db { get; }
        int _nutzer;
        int _zeit;
        int _grenze;
        long _ops;
        TimeSpan _limit = TimeSpan.FromSeconds(5);
        readonly Stopwatch _uhr = new();
        CancellationToken _token;
        CancellationTokenRegistration _reg;
        readonly delegate_progress _fortschritt;
        readonly strdelegate_authorizer _autor;

        public bool NutzerAbbruch => Volatile.Read(ref _nutzer) != 0;
        public bool ZeitAbgelaufen => Volatile.Read(ref _zeit) != 0;
        public bool Grenze => Volatile.Read(ref _grenze) != 0;

        public Sitzung(SqliteConnection conn)
        {
            Conn = conn;
            Db = conn.Handle ?? throw new InvalidOperationException("Die SQLite-Verbindung ist nicht geöffnet.");
            _fortschritt = Fortschritt;
            _autor = Autor;
        }

        public void Scharf(CancellationToken token, TimeSpan limit)
        {
            _token = token;
            _limit = limit <= TimeSpan.Zero ? TimeSpan.FromSeconds(5) : limit;
            _uhr.Restart();
            DbConfig(raw.SQLITE_DBCONFIG_ENABLE_LOAD_EXTENSION, 0);
            DbConfig(raw.SQLITE_DBCONFIG_DEFENSIVE, 1);
            DbConfig(raw.SQLITE_DBCONFIG_TRUSTED_SCHEMA, 0);
            raw.sqlite3_enable_load_extension(Db, 0);
            raw.sqlite3_limit(Db, raw.SQLITE_LIMIT_LENGTH, 1_000_000);
            SqlLaenge(MaxSqlLaenge);
            raw.sqlite3_limit(Db, raw.SQLITE_LIMIT_VDBE_OP, 8_000_000);
            raw.sqlite3_limit(Db, raw.SQLITE_LIMIT_ATTACHED, 0);
            raw.sqlite3_limit(Db, raw.SQLITE_LIMIT_TRIGGER_DEPTH, 16);
            raw.sqlite3_set_authorizer(Db, _autor, this);
            HandlerHalten();
            _reg = token.Register(static s => ((Sitzung)s!).Abbrechen(), this);
        }

        public void SqlLaenge(int bytes) => raw.sqlite3_limit(Db, raw.SQLITE_LIMIT_SQL_LENGTH, bytes);

        public void AbbruchSetzen(CancellationToken token, TimeSpan limit)
        {
            _reg.Dispose();
            Volatile.Write(ref _nutzer, 0);
            _token = token;
            ZeitNeu(limit);
            if (token.CanBeCanceled)
                _reg = token.Register(static s => ((Sitzung)s!).Abbrechen(), this);
        }

        public void ZeitNeu(TimeSpan limit)
        {
            _limit = limit <= TimeSpan.Zero ? TimeSpan.FromSeconds(5) : limit;
            Volatile.Write(ref _zeit, 0);
            Volatile.Write(ref _grenze, 0);
            Interlocked.Exchange(ref _ops, 0);
            _uhr.Restart();
        }

        public void HandlerHalten() => raw.sqlite3_progress_handler(Db, VmSchritt, _fortschritt, this);

        void Abbrechen()
        {
            Volatile.Write(ref _nutzer, 1);
            try { raw.sqlite3_interrupt(Db); } catch { /* Verbindung schon zu */ }
        }

        int Fortschritt(object _)
        {
            long ops = Interlocked.Add(ref _ops, VmSchritt);
            if (_token.IsCancellationRequested || Volatile.Read(ref _nutzer) != 0)
            {
                Volatile.Write(ref _nutzer, 1);
                return 1;
            }
            if (_uhr.Elapsed > _limit)
            {
                Volatile.Write(ref _zeit, 1);
                return 1;
            }
            if (ops > MaxVmSchritte)
            {
                Volatile.Write(ref _grenze, 1);
                return 1;
            }
            return 0;
        }

        int Autor(object _, int action, string? p0, string? p1, string? db, string? inner)
        {
            if (action is raw.SQLITE_ATTACH or raw.SQLITE_DETACH) return raw.SQLITE_DENY;
            if (action == raw.SQLITE_PRAGMA && string.Equals(p0, "writable_schema", StringComparison.OrdinalIgnoreCase))
                return raw.SQLITE_DENY;
            if (action == raw.SQLITE_FUNCTION && Gefaehrlich(p0)) return raw.SQLITE_DENY;
            return raw.SQLITE_OK;
        }

        static bool Gefaehrlich(string? name) =>
            name != null && (
                name.Equals("load_extension", StringComparison.OrdinalIgnoreCase)
                || name.Equals("readfile", StringComparison.OrdinalIgnoreCase)
                || name.Equals("writefile", StringComparison.OrdinalIgnoreCase)
                || name.Equals("edit", StringComparison.OrdinalIgnoreCase)
                || name.Equals("fts3_tokenizer", StringComparison.OrdinalIgnoreCase));

        void DbConfig(int op, int val) => raw.sqlite3_db_config(Db, op, val, out int _);

        public void Dispose()
        {
            _reg.Dispose();
            try { raw.sqlite3_progress_handler(Db, 0, _fortschritt, this); } catch { /* schon geschlossen */ }
            Conn.Dispose();
        }
    }

    /// <summary>
    /// Dauerhafte SQLite-Datei für die Datenbankwerkstatt. Der Lernmodus benutzt sie nicht.
    /// Die Verbindung bleibt offen, damit eine Transaktion über mehrere Ausführungen reicht.
    /// </summary>
    public sealed class DauerDatenbank : IDisposable
    {
        Sitzung _sitzung;
        bool _zu;

        public string Pfad { get; }
        public string AnfangsPfad => Pfad + ".anfang";
        public bool TransaktionOffen => !_zu && raw.sqlite3_get_autocommit(_sitzung.Db) == 0;

        DauerDatenbank(Sitzung sitzung, string pfad)
        {
            _sitzung = sitzung;
            Pfad = pfad;
        }

        public static DauerDatenbank Oeffnen(string pfad)
        {
            if (string.IsNullOrWhiteSpace(pfad)) throw new ArgumentException("Der Datenbankpfad fehlt.", nameof(pfad));
            string voll = Path.GetFullPath(pfad);
            string ordner = Path.GetDirectoryName(voll)!;
            try { Directory.CreateDirectory(ordner); }
            catch (Exception ex)
            {
                throw new IOException($"Die Werkstatt kann unter „{ordner}“ nicht angelegt werden. Der Ordner ist nicht beschreibbar.", ex);
            }
            bool neu = !File.Exists(voll);
            var cs = new SqliteConnectionStringBuilder { DataSource = voll, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false };
            DauerDatenbank db;
            try { db = new DauerDatenbank(OeffnenQuelle(cs.ToString(), default, TimeSpan.FromSeconds(8)), voll); }
            catch (Exception ex) when (ex is not IOException)
            {
                throw new IOException($"Die Datei „{voll}“ lässt sich nicht öffnen.", ex);
            }
            if (neu) db.AnfangSichern();
            return db;
        }

        public SqlLauf Ausfuehren(string? sql, CancellationToken abbruch, TimeSpan zeitlimit) =>
            FuehreAuf(_sitzung, sql, abbruch, zeitlimit);

        public IReadOnlyList<SqlTabelleInfo> Schema() => SchemaLesen(_sitzung.Conn);

        public (IReadOnlyList<SqlTabelleInfo> Tabellen, IReadOnlyList<SqlObjektInfo> Objekte) Katalog() => KatalogLesen(_sitzung.Conn);

        /// <summary>Letzte Dateisicherung, die vor einem Ersetzen geschrieben wurde.</summary>
        public string? LetzteSicherung { get; private set; }

        /// <summary>Schreibt eine neue Sicherungsdatei neben der Datenbank. Vorhandene Sicherungen bleiben liegen.</summary>
        public string SicherungSchreiben()
        {
            string ordner = Path.GetDirectoryName(Pfad)!;
            string basis = Path.GetFileName(Pfad) + "." + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            string ziel = Path.Combine(ordner, basis + ".sicherung");
            for (int i = 2; File.Exists(ziel); i++)
                ziel = Path.Combine(ordner, basis + "-" + i + ".sicherung");
            KopierenNach(ziel);
            return ziel;
        }

        /// <summary>CREATE- und INSERT-Skript. NULL bleibt NULL, ein leerer Text bleibt ein leerer Text.</summary>
        public string AlsSql()
        {
            var (tabellen, objekte) = Katalog();
            var namen = ElternZuerst(_sitzung.Conn, tabellen.Select(t => t.Name).ToList());
            var sb = new StringBuilder();
            sb.AppendLine("PRAGMA foreign_keys = OFF;");
            foreach (var name in namen)
            {
                string? create = CreateSql(_sitzung.Conn, "table", name);
                if (!string.IsNullOrWhiteSpace(create))
                    sb.AppendLine(create.Trim().TrimEnd(';') + ";");
            }
            foreach (var art in new[] { "index", "view", "trigger" })
            {
                foreach (var objekt in objekte.Where(o => o.Art == art).OrderBy(o => o.Name, StringComparer.Ordinal))
                    if (!string.IsNullOrWhiteSpace(objekt.Sql))
                        sb.AppendLine(objekt.Sql.Trim().TrimEnd(';') + ";");
            }
            foreach (var name in namen)
                Inserts(_sitzung.Conn, name, sb);
            sb.AppendLine("PRAGMA foreign_keys = ON;");
            return sb.ToString();
        }

        /// <summary>Ersetzt den Inhalt durch eine andere SQLite-Datei. Die Quelldatei wird nicht verändert.</summary>
        public void DateiUebernehmen(string quelle)
        {
            if (string.IsNullOrWhiteSpace(quelle)) throw new ArgumentException("Die Quelldatei fehlt.", nameof(quelle));
            string voll = Path.GetFullPath(quelle);
            if (!File.Exists(voll)) throw new FileNotFoundException("Die Datei gibt es nicht.", voll);
            if (string.Equals(voll, Path.GetFullPath(Pfad), StringComparison.OrdinalIgnoreCase))
                throw new IOException("Die geöffnete Werkstatt kann nicht sich selbst ersetzen.");
            if (TransaktionOffen) Ausfuehren("ROLLBACK", CancellationToken.None, TimeSpan.FromSeconds(5));
            var cs = new SqliteConnectionStringBuilder { DataSource = voll, Mode = SqliteOpenMode.ReadOnly, Pooling = false };
            using (var src = new SqliteConnection(cs.ToString()))
            {
                src.Open();
                src.BackupDatabase(_sitzung.Conn);
            }
            using var pragma = _sitzung.Conn.CreateCommand();
            pragma.CommandTimeout = 0;
            pragma.CommandText = "PRAGMA foreign_keys = ON";
            pragma.ExecuteNonQuery();
            _sitzung.HandlerHalten();
            AnfangSichern();
        }

        /// <summary>Speichert den jetzigen Stand als Anfang, auf den <see cref="AufAnfang"/> zurücksetzt.</summary>
        public void AnfangSichern()
        {
            using var ziel = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = AnfangsPfad, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false }.ToString());
            ziel.Open();
            _sitzung.Conn.BackupDatabase(ziel);
        }

        /// <summary>Ersetzt den Inhalt durch die Anfangssicherung. Eine offene Transaktion wird vorher zurückgenommen.</summary>
        public void AufAnfang()
        {
            if (!File.Exists(AnfangsPfad)) throw new FileNotFoundException("Es gibt noch keine Anfangssicherung.", AnfangsPfad);
            if (TransaktionOffen) Ausfuehren("ROLLBACK", CancellationToken.None, TimeSpan.FromSeconds(5));
            using var quelle = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = AnfangsPfad, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString());
            quelle.Open();
            quelle.BackupDatabase(_sitzung.Conn);
            using var pragma = _sitzung.Conn.CreateCommand();
            pragma.CommandTimeout = 0;
            pragma.CommandText = "PRAGMA foreign_keys = ON";
            pragma.ExecuteNonQuery();
            _sitzung.HandlerHalten();
        }

        /// <summary>Ersetzt den gesamten Inhalt und macht diesen Stand zum neuen Anfang. Die Quelldatei bleibt unberührt.</summary>
        public SqlLauf InhaltErsetzen(string sql)
        {
            LetzteSicherung = SicherungSchreiben();
            if (TransaktionOffen) Ausfuehren("ROLLBACK", CancellationToken.None, TimeSpan.FromSeconds(5));
            Ausfuehren("PRAGMA foreign_keys = OFF", CancellationToken.None, TimeSpan.FromSeconds(5));
            var objekte = new List<(string Typ, string Name)>();
            using (var cmd = _sitzung.Conn.CreateCommand())
            {
                cmd.CommandTimeout = 0;
                cmd.CommandText = "SELECT type, name FROM sqlite_master WHERE name NOT LIKE 'sqlite_%'";
                using var r = cmd.ExecuteReader();
                while (r.Read()) objekte.Add((r.GetString(0), r.GetString(1)));
            }
            foreach (var (typ, name) in objekte.OrderBy(o => o.Typ switch { "trigger" => 0, "view" => 1, "index" => 2, _ => 3 }))
            {
                string art = typ switch { "view" => "VIEW", "trigger" => "TRIGGER", "index" => "INDEX", _ => "TABLE" };
                string zitiert = "\"" + name.Replace("\"", "\"\"") + "\"";
                var drop = Ausfuehren("DROP " + art + " IF EXISTS " + zitiert, CancellationToken.None, TimeSpan.FromSeconds(8));
                if (drop.Ausgang != Ausgang.Erfolg) return drop;
            }
            Ausfuehren("PRAGMA foreign_keys = ON", CancellationToken.None, TimeSpan.FromSeconds(5));
            SqlLauf lauf;
            _sitzung.SqlLaenge(MaxVorbereitungLaenge);   // die Beispieldatenbank ist ein eigenes, großes Skript
            try { lauf = Ausfuehren(sql, CancellationToken.None, TimeSpan.FromSeconds(20)); }
            finally { _sitzung.SqlLaenge(MaxSqlLaenge); }
            if (lauf.Ausgang == Ausgang.Erfolg) AnfangSichern();
            return lauf;
        }

        public void Dispose()
        {
            if (_zu) return;
            _zu = true;
            _sitzung.Dispose();
        }

        void KopierenNach(string ziel)
        {
            using var conn = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = ziel, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false }.ToString());
            conn.Open();
            _sitzung.Conn.BackupDatabase(conn);
        }

        static string? CreateSql(SqliteConnection conn, string art, string name)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandTimeout = 0;
            cmd.CommandText = "SELECT sql FROM sqlite_master WHERE type = $art AND name = $name";
            cmd.Parameters.AddWithValue("$art", art);
            cmd.Parameters.AddWithValue("$name", name);
            return cmd.ExecuteScalar() as string;
        }

        static void Inserts(SqliteConnection conn, string tabelle, StringBuilder sb)
        {
            var spalten = new List<string>();
            using (var info = conn.CreateCommand())
            {
                info.CommandTimeout = 0;
                info.CommandText = "PRAGMA table_info(" + Zitat(tabelle) + ")";
                using var ir = info.ExecuteReader();
                while (ir.Read()) spalten.Add(ir.GetString(1));
            }
            if (spalten.Count == 0) return;
            using var cmd = conn.CreateCommand();
            cmd.CommandTimeout = 0;
            cmd.CommandText = "SELECT " + string.Join(", ", spalten.Select(ZitatIdent)) + " FROM " + ZitatIdent(tabelle);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var werte = new string[spalten.Count];
                for (int i = 0; i < spalten.Count; i++) werte[i] = SqlLiteral(reader, i);
                sb.Append("INSERT INTO ").Append(ZitatIdent(tabelle)).Append(" (");
                sb.Append(string.Join(", ", spalten.Select(ZitatIdent)));
                sb.Append(") VALUES (");
                sb.Append(string.Join(", ", werte));
                sb.AppendLine(");");
            }
        }

        static string SqlLiteral(SqliteDataReader reader, int i)
        {
            if (reader.IsDBNull(i)) return "NULL";
            var typ = reader.GetFieldType(i);
            if (typ == typeof(long) || typ == typeof(int) || typ == typeof(short) || typ == typeof(byte))
                return reader.GetInt64(i).ToString(CultureInfo.InvariantCulture);
            if (typ == typeof(double) || typ == typeof(float) || typ == typeof(decimal))
                return reader.GetDouble(i).ToString("G17", CultureInfo.InvariantCulture);
            if (typ == typeof(byte[]))
                return "X'" + Convert.ToHexString(reader.GetFieldValue<byte[]>(i)) + "'";
            return "'" + reader.GetString(i).Replace("'", "''") + "'";
        }

        static List<string> ElternZuerst(SqliteConnection conn, IReadOnlyList<string> tabellen)
        {
            var deps = tabellen.ToDictionary(t => t, _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
            foreach (var name in tabellen)
            {
                using var fk = conn.CreateCommand();
                fk.CommandTimeout = 0;
                fk.CommandText = "PRAGMA foreign_key_list(" + Zitat(name) + ")";
                using var r = fk.ExecuteReader();
                while (r.Read())
                {
                    string eltern = r.GetString(2);
                    if (deps.ContainsKey(eltern) && !eltern.Equals(name, StringComparison.OrdinalIgnoreCase))
                        deps[name].Add(eltern);
                }
            }
            var fertig = new List<string>();
            var offen = new HashSet<string>(tabellen, StringComparer.OrdinalIgnoreCase);
            while (offen.Count > 0)
            {
                var frei = offen.Where(n => deps[n].All(d => fertig.Contains(d, StringComparer.OrdinalIgnoreCase))).OrderBy(n => n, StringComparer.Ordinal).ToList();
                if (frei.Count == 0) frei.Add(offen.OrderBy(n => n, StringComparer.Ordinal).First());
                foreach (var name in frei)
                {
                    fertig.Add(name);
                    offen.Remove(name);
                }
            }
            return fertig;
        }
    }
}
