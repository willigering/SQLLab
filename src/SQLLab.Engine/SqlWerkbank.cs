using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SQLLab.Engine;

/// <summary>Spalte im Tabellenentwurf. <see cref="BisherigerName"/> verbindet sie mit der vorhandenen Spalte, damit Zeilen erhalten bleiben.</summary>
public sealed record SpaltenEntwurf(
    string Name,
    string Typ,
    bool Pflicht,
    bool Primaer,
    bool Einzigartig,
    string? VerweisTabelle,
    string? VerweisSpalte,
    string? BisherigerName = null);

/// <summary>Entwurf einer Tabelle. Das erzeugte SQL wird vor dem Ausführen gezeigt.</summary>
public sealed record TabellenEntwurf(string Name, IReadOnlyList<SpaltenEntwurf> Spalten);

/// <summary>Eine Fremdschlüssel-Kante. Krähenfuß nur, wenn die Spalte nicht eindeutig ist.</summary>
public sealed record Beziehung(string VonTabelle, string VonSpalte, string NachTabelle, string NachSpalte, bool Viele, bool Pflicht);

/// <summary>Sichtbare Zelle: NULL, leerer Text und das Wort NULL bleiben unterscheidbar.</summary>
public readonly record struct ZellAnzeige(string Text, bool IstNull, bool IstLeer);

/// <summary>SQL aus dem Katalog, Entwurf, CSV, JSON und das ER-Bild. Ohne Oberfläche, damit die Regeln testbar sind.</summary>
public static class SqlWerkbank
{
    static readonly Regex Bezeichner = new(@"^[\p{L}_][\p{L}\p{N}_]*$", RegexOptions.Compiled);
    static readonly Regex TypMuster = new(@"^(INTEGER|INT|TEXT|REAL|BLOB|NUMERIC|VARCHAR|CHAR|DATE|DATETIME|BOOLEAN|DECIMAL)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    static readonly HashSet<string> Schluessel = new(StringComparer.OrdinalIgnoreCase)
    {
        "SELECT", "FROM", "WHERE", "AND", "OR", "NOT", "IN", "IS", "NULL", "LIKE", "BETWEEN",
        "GROUP", "BY", "HAVING", "ORDER", "LIMIT", "OFFSET", "JOIN", "LEFT", "RIGHT", "INNER",
        "OUTER", "CROSS", "ON", "AS", "DISTINCT", "INSERT", "INTO", "VALUES", "UPDATE", "SET",
        "DELETE", "CREATE", "TABLE", "VIEW", "INDEX", "TRIGGER", "ALTER", "DROP", "WITH",
        "UNION", "ALL", "EXISTS", "CASE", "WHEN", "THEN", "ELSE", "END", "BEGIN", "COMMIT",
        "ROLLBACK", "PRIMARY", "KEY", "FOREIGN", "REFERENCES", "UNIQUE", "CHECK", "DEFAULT",
        "PRAGMA", "EXPLAIN", "QUERY", "PLAN",
    };

    public static string Ident(string name)
    {
        string text = name ?? "";
        if (!Bezeichner.IsMatch(text))
            throw new ArgumentException("Der Name „" + text + "“ ist kein gültiger Bezeichner.");
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    public static ZellAnzeige Zelle(string? wert) =>
        wert == null ? new ZellAnzeige("NULL", true, false)
        : wert.Length == 0 ? new ZellAnzeige("", false, true)
        : new ZellAnzeige(wert, false, false);

    public static string SelectAlles(SqlTabelleInfo tabelle)
    {
        string spalten = tabelle.Spalten.Count == 0
            ? "*"
            : string.Join(", ", tabelle.Spalten.Select(s => Ident(s.Name)));
        return "SELECT " + spalten + "\nFROM " + Ident(tabelle.Name) + ";\n";
    }

    public static string InsertVorlage(SqlTabelleInfo tabelle)
    {
        if (tabelle.Spalten.Count == 0)
            throw new ArgumentException("Die Tabelle „" + tabelle.Name + "“ hat keine Spalten.");
        string namen = string.Join(", ", tabelle.Spalten.Select(s => Ident(s.Name)));
        string werte = string.Join(", ", tabelle.Spalten.Select(Platzhalter));
        return "INSERT INTO " + Ident(tabelle.Name) + " (" + namen + ")\nVALUES (" + werte + ");\n";
    }

    static string Platzhalter(SqlSpalte spalte)
    {
        if (spalte.Primaer && spalte.Typ.Contains("INT", StringComparison.OrdinalIgnoreCase)) return "NULL";
        if (!spalte.Pflicht) return "NULL";
        if (spalte.Typ.Contains("INT", StringComparison.OrdinalIgnoreCase)
            || spalte.Typ.Contains("REAL", StringComparison.OrdinalIgnoreCase)
            || spalte.Typ.Contains("NUM", StringComparison.OrdinalIgnoreCase))
            return "0";
        return "''";
    }

    public static string CreateAnzeigen(SqlTabelleInfo tabelle) =>
        string.IsNullOrWhiteSpace(tabelle.Sql) ? CreateSql(AusTabelle(tabelle)) : tabelle.Sql.Trim().TrimEnd(';') + ";\n";

    public static TabellenEntwurf AusTabelle(SqlTabelleInfo tabelle)
    {
        var spalten = tabelle.Spalten.Select(s =>
        {
            string? zielTabelle = null, zielSpalte = null;
            if (!string.IsNullOrEmpty(s.Verweis))
            {
                int punkt = s.Verweis.LastIndexOf('.');
                if (punkt > 0)
                {
                    zielTabelle = s.Verweis[..punkt];
                    zielSpalte = s.Verweis[(punkt + 1)..];
                }
            }
            return new SpaltenEntwurf(s.Name, s.Typ, s.Pflicht, s.Primaer, s.Einzigartig && !s.Primaer, zielTabelle, zielSpalte, s.Name);
        }).ToList();
        return new TabellenEntwurf(tabelle.Name, spalten);
    }

    public static string CreateSql(TabellenEntwurf entwurf) => CreateSql(entwurf, entwurf.Name);

    public static string CreateSql(TabellenEntwurf entwurf, string tabellenName)
    {
        PruefeEntwurf(entwurf, tabellenName);
        var zeilen = new List<string>();
        foreach (var s in entwurf.Spalten)
        {
            var teile = new StringBuilder(Ident(s.Name));
            if (!string.IsNullOrWhiteSpace(s.Typ)) teile.Append(' ').Append(s.Typ.Trim().ToUpperInvariant());
            if (s.Primaer) teile.Append(" PRIMARY KEY");
            else if (s.Pflicht) teile.Append(" NOT NULL");
            if (s.Einzigartig && !s.Primaer) teile.Append(" UNIQUE");
            if (!string.IsNullOrWhiteSpace(s.VerweisTabelle))
                teile.Append(" REFERENCES ").Append(Ident(s.VerweisTabelle!)).Append(" (").Append(Ident(s.VerweisSpalte!)).Append(')');
            zeilen.Add("  " + teile);
        }
        return "CREATE TABLE " + Ident(tabellenName) + " (\n" + string.Join(",\n", zeilen) + "\n);\n";
    }

    /// <summary>
    /// SQLite kann den Typ einer Spalte nicht mit ALTER ändern. Der Umbau legt eine neue Tabelle an,
    /// übernimmt passende Spalten und benennt sie um. Neue Pflichtspalten bekommen einen Platzhalter,
    /// damit vorhandene Zeilen bleiben. Entfernte Spalten stehen im SQL nicht mehr.
    /// </summary>
    public static string UmbauSql(TabellenEntwurf alt, TabellenEntwurf neu)
    {
        PruefeEntwurf(neu, neu.Name);
        if (Gleich(alt, neu))
            return "-- Nichts zu ändern.\n";
        if (GleichBisAufNamen(alt, neu))
            return "ALTER TABLE " + Ident(alt.Name) + " RENAME TO " + Ident(neu.Name) + ";\n";

        string temp = neu.Name + "__sqllab_neu";
        if (temp.Equals(alt.Name, StringComparison.OrdinalIgnoreCase)) temp += "2";
        var sb = new StringBuilder();
        sb.AppendLine("-- Vorhandene Zeilen werden übernommen. Eine neue Pflichtspalte bekommt einen Platzhalter.");
        sb.AppendLine("-- Eine entfernte Spalte steht hier nicht mehr. SQLite ändert den Spaltentyp nicht direkt.");
        sb.AppendLine("PRAGMA foreign_keys = OFF;");
        sb.Append(CreateSql(neu, temp));
        var ziel = new List<string>();
        var quelle = new List<string>();
        foreach (var s in neu.Spalten)
        {
            ziel.Add(Ident(s.Name));
            var bisher = alt.Spalten.FirstOrDefault(a =>
                string.Equals(a.Name, s.BisherigerName ?? s.Name, StringComparison.OrdinalIgnoreCase));
            if (bisher != null) quelle.Add(Ident(bisher.Name));
            else quelle.Add(s.Pflicht ? Platzhalter(new SqlSpalte(s.Name, s.Typ, true, false, null)) : "NULL");
        }
        sb.Append("INSERT INTO ").Append(Ident(temp)).Append(" (").Append(string.Join(", ", ziel)).Append(")\nSELECT ")
            .Append(string.Join(", ", quelle)).Append(" FROM ").Append(Ident(alt.Name)).AppendLine(";");
        sb.Append("DROP TABLE ").Append(Ident(alt.Name)).AppendLine(";");
        sb.Append("ALTER TABLE ").Append(Ident(temp)).Append(" RENAME TO ").Append(Ident(neu.Name)).AppendLine(";");
        sb.AppendLine("PRAGMA foreign_keys = ON;");
        return sb.ToString();
    }

    public static string UmbenennenSql(string alt, string neu) =>
        "ALTER TABLE " + Ident(alt) + " RENAME TO " + Ident(neu) + ";\n";

    public static string LoeschenSql(string name) => "DROP TABLE " + Ident(name) + ";\n";

    static void PruefeEntwurf(TabellenEntwurf entwurf, string tabellenName)
    {
        Ident(tabellenName);
        if (entwurf.Spalten == null || entwurf.Spalten.Count == 0)
            throw new ArgumentException("Die Tabelle braucht mindestens eine Spalte.");
        var namen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int schluessel = 0;
        foreach (var s in entwurf.Spalten)
        {
            Ident(s.Name);
            if (!namen.Add(s.Name))
                throw new ArgumentException("Die Spalte „" + s.Name + "“ kommt doppelt vor.");
            if (!TypMuster.IsMatch((s.Typ ?? "").Trim()))
                throw new ArgumentException("Der Typ „" + s.Typ + "“ ist hier nicht erlaubt.");
            bool verweis = !string.IsNullOrWhiteSpace(s.VerweisTabelle) || !string.IsNullOrWhiteSpace(s.VerweisSpalte);
            if (verweis)
            {
                if (string.IsNullOrWhiteSpace(s.VerweisTabelle) || string.IsNullOrWhiteSpace(s.VerweisSpalte))
                    throw new ArgumentException("Ein Verweis braucht Tabelle und Spalte.");
                Ident(s.VerweisTabelle!);
                Ident(s.VerweisSpalte!);
            }
            if (s.Primaer) schluessel++;
        }
        if (schluessel > 1)
            throw new ArgumentException("Nur eine Spalte darf hier der Schlüssel sein. Einen zusammengesetzten Schlüssel trägst du als SQL ein.");
    }

    static bool GleichBisAufNamen(TabellenEntwurf alt, TabellenEntwurf neu) =>
        alt.Spalten.Count == neu.Spalten.Count
        && alt.Spalten.Zip(neu.Spalten).All(p => SpalteGleich(p.First, p.Second));

    static bool Gleich(TabellenEntwurf alt, TabellenEntwurf neu) =>
        string.Equals(alt.Name, neu.Name, StringComparison.OrdinalIgnoreCase) && GleichBisAufNamen(alt, neu);

    static bool SpalteGleich(SpaltenEntwurf a, SpaltenEntwurf b) =>
        string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase)
        && string.Equals((a.Typ ?? "").Trim(), (b.Typ ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
        && a.Pflicht == b.Pflicht && a.Primaer == b.Primaer && a.Einzigartig == b.Einzigartig
        && string.Equals(a.VerweisTabelle ?? "", b.VerweisTabelle ?? "", StringComparison.OrdinalIgnoreCase)
        && string.Equals(a.VerweisSpalte ?? "", b.VerweisSpalte ?? "", StringComparison.OrdinalIgnoreCase);

    public static IReadOnlyList<Beziehung> Beziehungen(IReadOnlyList<SqlTabelleInfo> tabellen)
    {
        var liste = new List<Beziehung>();
        foreach (var tabelle in tabellen)
        {
            foreach (var spalte in tabelle.Spalten)
            {
                if (string.IsNullOrWhiteSpace(spalte.Verweis)) continue;
                int punkt = spalte.Verweis.LastIndexOf('.');
                if (punkt <= 0) continue;
                string nachTabelle = spalte.Verweis[..punkt];
                string nachSpalte = spalte.Verweis[(punkt + 1)..];
                if (!tabellen.Any(t => t.Name.Equals(nachTabelle, StringComparison.OrdinalIgnoreCase))) continue;
                bool viele = !(spalte.Einzigartig || spalte.Primaer);
                liste.Add(new Beziehung(tabelle.Name, spalte.Name, nachTabelle, nachSpalte, viele, spalte.Pflicht));
            }
        }
        return liste;
    }

    public static string Svg(IReadOnlyList<SqlTabelleInfo> tabellen, IReadOnlyDictionary<string, (double X, double Y)>? positionen = null)
    {
        const double breite = 220, kopf = 28, zeile = 18, abstandX = 280;
        var orte = new Dictionary<string, (double X, double Y)>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < tabellen.Count; i++)
        {
            string name = tabellen[i].Name;
            if (positionen != null && positionen.TryGetValue(name, out var p)) orte[name] = p;
            else orte[name] = (40 + (i % 3) * abstandX, 40 + (i / 3) * 220);
        }
        double maxX = 640, maxY = 360;
        foreach (var t in tabellen)
        {
            var o = orte[t.Name];
            double h = kopf + 12 + Math.Max(1, t.Spalten.Count) * zeile;
            maxX = Math.Max(maxX, o.X + breite + 80);
            maxY = Math.Max(maxY, o.Y + h + 80);
        }
        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"").Append(maxX.ToString(CultureInfo.InvariantCulture))
            .Append("\" height=\"").Append(maxY.ToString(CultureInfo.InvariantCulture))
            .Append("\" viewBox=\"0 0 ").Append(maxX.ToString(CultureInfo.InvariantCulture)).Append(' ')
            .Append(maxY.ToString(CultureInfo.InvariantCulture)).AppendLine("\">");
        sb.AppendLine("<rect width=\"100%\" height=\"100%\" fill=\"#12161C\"/>");
        foreach (var kante in Beziehungen(tabellen))
        {
            if (!orte.TryGetValue(kante.VonTabelle, out var von) || !orte.TryGetValue(kante.NachTabelle, out var nach)) continue;
            var vonTabelle = tabellen.First(t => t.Name.Equals(kante.VonTabelle, StringComparison.OrdinalIgnoreCase));
            var nachTabelle = tabellen.First(t => t.Name.Equals(kante.NachTabelle, StringComparison.OrdinalIgnoreCase));
            double y1 = von.Y + kopf + 8 + SpaltenIndex(vonTabelle, kante.VonSpalte) * zeile;
            double y2 = nach.Y + kopf + 8 + SpaltenIndex(nachTabelle, kante.NachSpalte) * zeile;
            double x1 = von.X;
            double x2 = nach.X + breite;
            if (von.X > nach.X) { x1 = von.X + breite; x2 = nach.X; }
            sb.Append("<g data-von=\"").Append(Xml(kante.VonTabelle)).Append("\" data-nach=\"").Append(Xml(kante.NachTabelle))
                .Append("\" data-kralle=\"").Append(kante.Viele ? "viele" : "eins")
                .Append("\" data-pflicht=\"").Append(kante.Pflicht ? "ja" : "nein").AppendLine("\">");
            sb.Append("<line x1=\"").Append(F(x1)).Append("\" y1=\"").Append(F(y1))
                .Append("\" x2=\"").Append(F(x2)).Append("\" y2=\"").Append(F(y2))
                .AppendLine("\" stroke=\"#3AA0FF\" stroke-width=\"1.4\"/>");
            Kralle(sb, x1, y1, x2, y2, kante.Viele, kante.Pflicht);
            sb.AppendLine("</g>");
        }
        foreach (var tabelle in tabellen)
        {
            var o = orte[tabelle.Name];
            double h = kopf + 12 + Math.Max(1, tabelle.Spalten.Count) * zeile;
            sb.Append("<g data-tabelle=\"").Append(Xml(tabelle.Name)).AppendLine("\">");
            sb.Append("<rect x=\"").Append(F(o.X)).Append("\" y=\"").Append(F(o.Y))
                .Append("\" width=\"").Append(F(breite)).Append("\" height=\"").Append(F(h))
                .AppendLine("\" fill=\"#1A2330\" stroke=\"#3AA0FF\"/>");
            sb.Append("<text x=\"").Append(F(o.X + 10)).Append("\" y=\"").Append(F(o.Y + 18))
                .Append("\" fill=\"#D8DCE4\" font-size=\"13\" font-family=\"sans-serif\">")
                .Append(Xml(tabelle.Name)).AppendLine("</text>");
            for (int i = 0; i < tabelle.Spalten.Count; i++)
            {
                var s = tabelle.Spalten[i];
                string mark = s.Primaer ? " PK" : s.Pflicht ? " *" : "";
                if (s.Verweis != null) mark += " →";
                sb.Append("<text x=\"").Append(F(o.X + 10)).Append("\" y=\"").Append(F(o.Y + kopf + 16 + i * zeile))
                    .Append("\" fill=\"#9AA3B2\" font-size=\"11\" font-family=\"sans-serif\">")
                    .Append(Xml(s.Name + " " + s.Typ + mark)).AppendLine("</text>");
            }
            sb.AppendLine("</g>");
        }
        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    static int SpaltenIndex(SqlTabelleInfo tabelle, string name)
    {
        for (int i = 0; i < tabelle.Spalten.Count; i++)
            if (tabelle.Spalten[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return i;
        return 0;
    }

    static void Kralle(StringBuilder sb, double x1, double y1, double x2, double y2, bool viele, bool pflicht)
    {
        double dx = x1 - x2, dy = y1 - y2;
        double laenge = Math.Sqrt(dx * dx + dy * dy);
        if (laenge < 1) laenge = 1;
        double ux = dx / laenge, uy = dy / laenge;
        double px = -uy, py = ux;
        double bx = x1 - ux * 14, by = y1 - uy * 14;
        sb.Append("<line x1=\"").Append(F(bx + px * 7)).Append("\" y1=\"").Append(F(by + py * 7))
            .Append("\" x2=\"").Append(F(bx - px * 7)).Append("\" y2=\"").Append(F(by - py * 7))
            .AppendLine("\" stroke=\"#3AA0FF\" stroke-width=\"1.4\"/>");
        if (viele)
        {
            sb.Append("<polyline fill=\"none\" stroke=\"#3AA0FF\" stroke-width=\"1.4\" points=\"")
                .Append(F(x1)).Append(',').Append(F(y1)).Append(' ')
                .Append(F(bx + px * 8)).Append(',').Append(F(by + py * 8)).Append(' ')
                .Append(F(x1)).Append(',').Append(F(y1)).Append(' ')
                .Append(F(bx)).Append(',').Append(F(by)).Append(' ')
                .Append(F(x1)).Append(',').Append(F(y1)).Append(' ')
                .Append(F(bx - px * 8)).Append(',').Append(F(by - py * 8))
                .AppendLine("\"/>");
        }
        if (!pflicht)
        {
            double cx = x1 - ux * 24, cy = y1 - uy * 24;
            sb.Append("<circle cx=\"").Append(F(cx)).Append("\" cy=\"").Append(F(cy))
                .AppendLine("\" r=\"4\" fill=\"none\" stroke=\"#3AA0FF\"/>");
        }
    }

    static string F(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);
    static string Xml(string text) => (text ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");

    public static string StrukturSql(IReadOnlyList<SqlTabelleInfo> tabellen, IReadOnlyList<SqlObjektInfo> objekte)
    {
        var sb = new StringBuilder();
        sb.AppendLine("PRAGMA foreign_keys = OFF;");
        foreach (var tabelle in ElternZuerst(tabellen))
            sb.Append(CreateAnzeigen(tabelle));
        foreach (var art in new[] { "index", "view", "trigger" })
        {
            foreach (var objekt in objekte.Where(o => o.Art == art && !string.IsNullOrWhiteSpace(o.Sql)))
                sb.AppendLine(objekt.Sql!.Trim().TrimEnd(';') + ";");
        }
        sb.AppendLine("PRAGMA foreign_keys = ON;");
        return sb.ToString();
    }

    static IEnumerable<SqlTabelleInfo> ElternZuerst(IReadOnlyList<SqlTabelleInfo> tabellen)
    {
        var namen = tabellen.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var wartet = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var tabelle in tabellen)
        {
            var ziele = new List<string>();
            foreach (var spalte in tabelle.Spalten)
            {
                if (string.IsNullOrEmpty(spalte.Verweis)) continue;
                string ziel = spalte.Verweis.Split('.')[0];
                if (namen.Contains(ziel) && !ziel.Equals(tabelle.Name, StringComparison.OrdinalIgnoreCase) && !ziele.Contains(ziel, StringComparer.OrdinalIgnoreCase))
                    ziele.Add(ziel);
            }
            wartet[tabelle.Name] = ziele;
        }
        var fertig = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (fertig.Count < tabellen.Count)
        {
            var naechste = tabellen.Where(t => !fertig.Contains(t.Name) && wartet[t.Name].All(fertig.Contains)).ToList();
            if (naechste.Count == 0)
            {
                foreach (var rest in tabellen.Where(t => !fertig.Contains(t.Name))) yield return rest;
                yield break;
            }
            foreach (var t in naechste)
            {
                fertig.Add(t.Name);
                yield return t;
            }
        }
    }

    public static string Inserts(string tabelle, SqlTabelle daten)
    {
        if (daten == null || !daten.HatSpalten) return "";
        var sb = new StringBuilder();
        string namen = string.Join(", ", daten.Spalten.Select(Ident));
        for (int z = 0; z < daten.Zeilen.Count; z++)
        {
            var zeile = daten.Zeilen[z];
            var werte = new string[daten.Spalten.Count];
            for (int i = 0; i < werte.Length; i++)
            {
                string? wert = zeile != null && i < zeile.Length ? zeile[i] : null;
                SqlTyp? typ = daten.Typen.Count > z && daten.Typen[z] != null && i < daten.Typen[z].Length ? daten.Typen[z][i] : null;
                werte[i] = SqlLiteral(wert, typ);
            }
            sb.Append("INSERT INTO ").Append(Ident(tabelle)).Append(" (").Append(namen).Append(") VALUES (")
                .Append(string.Join(", ", werte)).AppendLine(");");
        }
        return sb.ToString();
    }

    public static string SqlLiteral(string? wert, SqlTyp? typ)
    {
        if (wert == null || typ == SqlTyp.Null) return "NULL";
        if (typ == SqlTyp.Integer && long.TryParse(wert, NumberStyles.Integer, CultureInfo.InvariantCulture, out long ganz))
            return ganz.ToString(CultureInfo.InvariantCulture);
        if (typ == SqlTyp.Real && double.TryParse(wert, NumberStyles.Float, CultureInfo.InvariantCulture, out double komma))
            return komma.ToString("G17", CultureInfo.InvariantCulture);
        if (typ == SqlTyp.Blob && wert.All(Uri.IsHexDigit))
            return "X'" + wert + "'";
        return "'" + wert.Replace("'", "''") + "'";
    }

    public static string AlsJson(SqlTabelle? tabelle)
    {
        if (tabelle == null || !tabelle.HatSpalten) return "[]";
        var zeilen = new List<Dictionary<string, object?>>();
        for (int z = 0; z < tabelle.Zeilen.Count; z++)
        {
            var zeile = tabelle.Zeilen[z];
            var obj = new Dictionary<string, object?>();
            for (int i = 0; i < tabelle.Spalten.Count; i++)
            {
                bool leer = zeile == null || i >= zeile.Length || zeile[i] == null
                    || (tabelle.Typen.Count > z && tabelle.Typen[z] != null && i < tabelle.Typen[z].Length && tabelle.Typen[z][i] == SqlTyp.Null);
                obj[tabelle.Spalten[i]] = leer ? null : zeile![i];
            }
            zeilen.Add(obj);
        }
        return JsonSerializer.Serialize(zeilen);
    }

    public sealed record CsvTabelle(IReadOnlyList<string> Spalten, IReadOnlyList<string?[]> Zeilen);

    /// <summary>Semikolon. Das bloße Wort NULL ist ein leerer Wert, "" ist ein leerer Text, "NULL" ist das Wort.</summary>
    public static CsvTabelle CsvLesen(string? text)
    {
        var zeilen = new List<string?[]>();
        var felder = new List<string?>();
        var zelle = new StringBuilder();
        bool inText = false, hatText = false, irgendwas = false;
        string quelle = (text ?? "").Replace("\r\n", "\n").Replace('\r', '\n');
        void Abschluss(bool neueZeile)
        {
            if (!irgendwas && felder.Count == 0 && zelle.Length == 0 && !hatText) { if (neueZeile) return; }
            string roh = zelle.ToString();
            string? wert = !hatText && roh.Equals("NULL", StringComparison.Ordinal) ? null : roh;
            felder.Add(wert);
            zelle.Clear();
            hatText = false;
            irgendwas = false;
            if (neueZeile)
            {
                zeilen.Add(felder.ToArray());
                felder.Clear();
            }
        }
        for (int i = 0; i < quelle.Length; i++)
        {
            char c = quelle[i];
            if (inText)
            {
                if (c == '"')
                {
                    if (i + 1 < quelle.Length && quelle[i + 1] == '"') { zelle.Append('"'); i++; }
                    else inText = false;
                }
                else zelle.Append(c);
                continue;
            }
            if (c == '"') { inText = true; hatText = true; irgendwas = true; continue; }
            if (c == ';') { Abschluss(false); continue; }
            if (c == '\n') { Abschluss(true); continue; }
            zelle.Append(c);
            irgendwas = true;
        }
        if (irgendwas || felder.Count > 0 || hatText) Abschluss(true);
        if (zeilen.Count == 0) return new CsvTabelle(Array.Empty<string>(), Array.Empty<string?[]>());
        var kopf = zeilen[0].Select(s => s ?? "").ToList();
        return new CsvTabelle(kopf, zeilen.Skip(1).ToList());
    }

    public static string InsertAusCsv(string tabelle, CsvTabelle csv, IReadOnlyDictionary<string, string> zuordnung)
    {
        Ident(tabelle);
        var csvNachZiel = new List<(int Index, string Ziel)>();
        for (int i = 0; i < csv.Spalten.Count; i++)
        {
            if (zuordnung.TryGetValue(csv.Spalten[i], out var ziel) && !string.IsNullOrWhiteSpace(ziel))
                csvNachZiel.Add((i, ziel));
        }
        if (csvNachZiel.Count == 0) throw new ArgumentException("Keine Spalte ist zugeordnet.");
        foreach (var ziel in csvNachZiel.Select(z => z.Ziel)) Ident(ziel);
        var sb = new StringBuilder();
        string namen = string.Join(", ", csvNachZiel.Select(z => Ident(z.Ziel)));
        foreach (var zeile in csv.Zeilen)
        {
            var werte = csvNachZiel.Select(z => SqlLiteral(zeile != null && z.Index < zeile.Length ? zeile[z.Index] : null, null));
            sb.Append("INSERT INTO ").Append(Ident(tabelle)).Append(" (").Append(namen).Append(") VALUES (")
                .Append(string.Join(", ", werte)).AppendLine(");");
        }
        return sb.ToString();
    }

    public static string Formatieren(string? sql)
    {
        if (string.IsNullOrWhiteSpace(sql)) return sql ?? "";
        var sb = new StringBuilder();
        int i = 0, n = sql.Length;
        bool zeilenanfang = true;
        while (i < n)
        {
            char c = sql[i];
            if (c == '-' && i + 1 < n && sql[i + 1] == '-')
            {
                int bis = sql.IndexOf('\n', i);
                if (bis < 0) bis = n;
                else bis++;
                sb.Append(sql, i, bis - i);
                i = bis;
                zeilenanfang = true;
                continue;
            }
            if (c is '\'' or '"')
            {
                int start = i++;
                while (i < n)
                {
                    if (sql[i] == c) { i++; if (i < n && sql[i] == c) { i++; continue; } break; }
                    i++;
                }
                sb.Append(sql, start, i - start);
                zeilenanfang = false;
                continue;
            }
            if (char.IsLetter(c) || c == '_')
            {
                int start = i++;
                while (i < n && (char.IsLetterOrDigit(sql[i]) || sql[i] == '_')) i++;
                string wort = sql[start..i];
                if (Schluessel.Contains(wort))
                {
                    bool umbruch = wort.Equals("SELECT", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("FROM", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("WHERE", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("GROUP", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("ORDER", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("HAVING", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("LIMIT", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("JOIN", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("LEFT", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("INNER", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("VALUES", StringComparison.OrdinalIgnoreCase)
                        || wort.Equals("SET", StringComparison.OrdinalIgnoreCase);
                    if (umbruch && sb.Length > 0 && !zeilenanfang)
                    {
                        if (sb[^1] == ' ') sb.Length--;
                        sb.Append('\n');
                    }
                    sb.Append(wort.ToUpperInvariant());
                }
                else sb.Append(wort);
                zeilenanfang = false;
                continue;
            }
            if (c is ' ' or '\t' or '\r')
            {
                if (sb.Length > 0 && sb[^1] is not (' ' or '\n')) sb.Append(' ');
                i++;
                continue;
            }
            if (c == '\n')
            {
                if (sb.Length > 0 && sb[^1] == ' ') sb.Length--;
                sb.Append('\n');
                zeilenanfang = true;
                i++;
                continue;
            }
            sb.Append(c);
            zeilenanfang = false;
            i++;
        }
        return sb.ToString().Trim() + (sql.TrimEnd().EndsWith(';') ? "" : "");
    }

    /// <summary>
    /// Strg+Enter im Lernmodus (wie in DBeaver): die Anweisung am Cursor. Weil jeder Lauf mit frischen Daten beginnt,
    /// laufen ändernde Anweisungen darüber (CREATE, INSERT, UPDATE …) vorher mit, reine Abfragen darüber nicht.
    /// Jede Anweisung bleibt in ihrer Zeile, damit Fehlermeldungen auf die richtige Zeile zeigen.
    /// </summary>
    public static string AnweisungMitVorlauf(string? sql, int offset)
    {
        string text = sql ?? "";
        var teile = Anweisungen(text);
        if (teile.Count == 0) return text;
        int zeile = 1;
        int bis = Math.Clamp(offset, 0, text.Length);
        for (int i = 0; i < bis; i++)
            if (text[i] == '\n') zeile++;
        int treffer = 0;
        for (int i = 0; i < teile.Count; i++)
            if (teile[i].Zeile <= zeile) treffer = i;
        var sb = new StringBuilder();
        int aktuelleZeile = 1;
        for (int i = 0; i <= treffer; i++)
        {
            if (i < treffer && IstNurLesend(teile[i].Sql)) continue;
            while (aktuelleZeile < teile[i].Zeile) { sb.Append('\n'); aktuelleZeile++; }
            string teil = teile[i].Sql;
            sb.Append(teil);
            aktuelleZeile += teil.Count(c => c == '\n');
            if (i < treffer && !teil.TrimEnd().EndsWith(';')) sb.Append(';');
        }
        return sb.ToString();
    }

    /// <summary>
    /// Teilt ein Skript an den Semikolons in Anweisungen, ohne die Datenbank zu fragen (Tabellen, die erst ein
    /// CREATE darüber anlegt, stören also nicht). Beachtet Texte, Namen in Anführungszeichen, Backticks und Klammern,
    /// Kommentare und die BEGIN … END-Blöcke von Triggern. <c>Zeile</c> ist die erste Zeile mit Inhalt.
    /// </summary>
    public static List<(string Sql, int Zeile)> Anweisungen(string? sql)
    {
        var liste = new List<(string, int)>();
        string text = sql ?? "";
        int n = text.Length, start = 0, zeile = 1;
        int startZeile = -1;          // erste Zeile mit Inhalt (auch Kommentar) im aktuellen Stück
        bool inhalt = false;          // Code außerhalb von Kommentaren gesehen
        var woerter = new List<string>();
        bool trigger = false;
        int tiefe = 0;
        bool begonnen = false;

        void Abschliessen(int ende)
        {
            string stueck = text[start..ende].Trim();
            if (inhalt && stueck.Length > 0) liste.Add((stueck, startZeile < 0 ? zeile : startZeile));
            start = ende;
            startZeile = -1;
            inhalt = false;
            woerter.Clear();
            trigger = false;
            tiefe = 0;
            begonnen = false;
        }

        int i = 0;
        while (i < n)
        {
            char c = text[i];
            if (c == '\n') { zeile++; i++; continue; }
            if (char.IsWhiteSpace(c)) { i++; continue; }
            if (startZeile < 0) startZeile = zeile;
            if (c == '-' && i + 1 < n && text[i + 1] == '-')
            {
                while (i < n && text[i] != '\n') i++;
                continue;
            }
            if (c == '/' && i + 1 < n && text[i + 1] == '*')
            {
                int e = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                int bis = e < 0 ? n : e + 2;
                for (int k = i; k < bis; k++) if (text[k] == '\n') zeile++;
                i = bis;
                continue;
            }
            inhalt = true;
            if (c is '\'' or '"' or '\u0060' or '[')
            {
                char zu = c == '[' ? ']' : c;
                i++;
                while (i < n)
                {
                    if (text[i] == '\n') zeile++;
                    if (text[i] == zu)
                    {
                        if (zu != ']' && i + 1 < n && text[i + 1] == zu) { i += 2; continue; }
                        break;
                    }
                    i++;
                }
                i++;
                continue;
            }
            if (char.IsLetter(c) || c == '_')
            {
                int w = i;
                while (i < n && (char.IsLetterOrDigit(text[i]) || text[i] == '_')) i++;
                string wort = text[w..i].ToUpperInvariant();
                if (woerter.Count < 4)
                {
                    woerter.Add(wort);
                    if (woerter.Count >= 2 && woerter[0] == "CREATE"
                        && (woerter[1] == "TRIGGER" || (woerter.Count >= 3 && woerter[1] is "TEMP" or "TEMPORARY" && woerter[2] == "TRIGGER")))
                        trigger = true;
                }
                if (trigger)
                {
                    if (wort is "BEGIN" or "CASE") { tiefe++; begonnen = true; }
                    else if (wort == "END" && tiefe > 0) tiefe--;
                }
                continue;
            }
            if (c == ';' && (!trigger || (begonnen && tiefe == 0)))
            {
                Abschliessen(i + 1);
                i++;
                continue;
            }
            i++;
        }
        Abschliessen(n);
        return liste;
    }

    /// <summary>SELECT, WITH … SELECT, VALUES, EXPLAIN oder ein lesendes PRAGMA ändert nichts.</summary>
    public static bool IstNurLesend(string? sql)
    {
        string nackt = System.Text.RegularExpressions.Regex.Replace(sql ?? "", @"--[^\n]*|/\*[\s\S]*?\*/", " ").Trim();
        var m = System.Text.RegularExpressions.Regex.Match(nackt, @"^\(*\s*([A-Za-z]+)");
        if (!m.Success) return true;
        string wort = m.Groups[1].Value.ToUpperInvariant();
        if (wort == "PRAGMA") return !nackt.Contains('=');
        if (wort == "WITH")
            return !System.Text.RegularExpressions.Regex.IsMatch(nackt, @"\)\s*(INSERT|UPDATE|DELETE|REPLACE)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return wort is "SELECT" or "VALUES" or "EXPLAIN";
    }

    /// <summary>Die Anweisung, in der der Cursor steht. F5 führt weiter das ganze Skript aus.</summary>
    public static string AnweisungBei(string? sql, int offset)
    {
        string text = sql ?? "";
        var teile = Anweisungen(text);
        if (teile.Count == 0) return text;
        int zeile = 1;
        int bis = Math.Clamp(offset, 0, text.Length);
        for (int i = 0; i < bis; i++)
            if (text[i] == '\n') zeile++;
        var treffer = teile[0];
        foreach (var teil in teile)
            if (teil.Zeile <= zeile) treffer = teil;
        return treffer.Sql;
    }
}
