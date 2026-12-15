using System.Text;

namespace SQLLab.Engine;

/// <summary>Die Farben einer SQL-Hervorhebung als Hex-Werte (#RRGGBB).</summary>
public sealed record SqlPalette(
    string Schluesselwort, string Funktion, string Datentyp, string Text, string Zahl, string Kommentar,
    string Trenner, string Parameter, string Bezeichner, string Tabelle, string Spalte, string Schema);

/// <summary>
/// Syntaxfarben und Wortlisten des SQL-Editors (Dialekt: SQLite, dazu die MariaDB-Wörter der Serverwerkstatt).
/// Die Farben stammen aus DBeaver Community (Apache License 2.0), siehe THIRD-PARTY-NOTICES.txt:
///   dunkel: plugins/org.jkiss.dbeaver.ui.editors.sql/css/e4-dark-sql-editor.css
///   hell:   plugins/org.jkiss.dbeaver.ui.editors.sql/plugin.xml (SWT-Standardfarben, Tabelle/Spalte/Schema als RGB)
/// Die AvalonEdit-Definition (XSHD) entsteht aus diesen Listen – so bleiben Editor, Lektionstexte und Tests deckungsgleich.
/// </summary>
public static class SqlSyntax
{
    /// <summary>DBeaver, dunkles Thema: …-color-keyword/datatype/function/string/number/comment/delimiter/parameter/table/column/schema-foreground.</summary>
    public static readonly SqlPalette Dunkel = new(
        Schluesselwort: "#739ECA", Funktion: "#C1AA6C", Datentyp: "#C1AA6C", Text: "#CAC580", Zahl: "#C0C0C0",
        Kommentar: "#669768", Trenner: "#EECC64", Parameter: "#7EBAD3", Bezeichner: "#9E9E9E",
        Tabelle: "#B788D3", Spalte: "#00B8B8", Schema: "#CC9B75");

    /// <summary>DBeaver, helles Thema (Standardfarben aus plugin.xml).</summary>
    public static readonly SqlPalette Hell = new(
        Schluesselwort: "#800000", Funktion: "#000080", Datentyp: "#000080", Text: "#008000", Zahl: "#0000FF",
        Kommentar: "#808080", Trenner: "#FF0000", Parameter: "#000080", Bezeichner: "#000000",
        Tabelle: "#8E00C6", Spalte: "#006464", Schema: "#956037");

    /// <summary>Alle Schlüsselwörter von SQLite (sqlite.org/lang_keywords.html) – in DBeaver fett.</summary>
    public static readonly IReadOnlyList<string> SqliteSchluesselwoerter = Liste(@"
        abort action add after all alter always analyze and as asc attach autoincrement before begin between by
        cascade case cast check collate column commit conflict constraint create cross current deferrable deferred
        default delete desc detach distinct do drop each else end escape except exclude exclusive exists explain fail
        filter first following for foreign from full generated glob group groups having if ignore immediate in index
        indexed initially inner insert instead intersect into is isnull join key last left like limit match
        materialized natural no not nothing notnull null nulls of offset on or order others outer over partition plan
        pragma preceding primary query raise range recursive references regexp reindex release rename replace
        restrict returning right rollback row rows savepoint select set table temp temporary then ties to
        transaction trigger unbounded union unique update using vacuum values view virtual when where window with
        without strict true false rowid");

    /// <summary>Weitere Wörter, die in der MariaDB/MySQL-Serverwerkstatt vorkommen.</summary>
    public static readonly IReadOnlyList<string> ServerSchluesselwoerter = Liste(@"
        database databases schema use show describe auto_increment unsigned zerofill modify change truncate engine
        grant revoke tables columns status variables processlist kill lock unlock charset character_set names
        duplicate straight_join div mod xor sql_no_cache distinctrow high_priority low_priority delayed");

    /// <summary>Datentypen: die SQLite-Typnamen aus der Affinitätsregel und die üblichen MariaDB-Typen.</summary>
    public static readonly IReadOnlyList<string> Datentypen = Liste(@"
        int integer tinyint smallint mediumint bigint int2 int8 unsigned varchar char character nchar nvarchar varying
        native text tinytext mediumtext longtext clob blob tinyblob mediumblob longblob real double precision float
        numeric decimal dec number boolean bool bit date datetime timestamp time year binary varbinary json enum serial
        uuid");

    /// <summary>Funktionen (Kern-, Aggregat-, Datums-, Fenster-, Mathe- und JSON-Funktionen von SQLite plus gängige MariaDB-Funktionen).</summary>
    public static readonly IReadOnlyList<string> Funktionen = Liste(@"
        abs changes char coalesce concat concat_ws format glob hex ifnull iif instr last_insert_rowid length like
        likelihood likely lower ltrim max min nullif octet_length printf quote random randomblob replace round rtrim
        sign soundex sqlite_version substr substring total_changes trim typeof unhex unicode unlikely upper zeroblob
        avg count group_concat string_agg sum total
        date time datetime julianday unixepoch strftime timediff
        row_number rank dense_rank percent_rank cume_dist ntile lag lead first_value last_value nth_value
        acos acosh asin asinh atan atan2 atanh ceil ceiling cos cosh degrees exp floor ln log log10 log2 mod pi pow
        power radians sin sinh sqrt tan tanh trunc
        json json_array json_array_length json_extract json_insert json_object json_patch json_remove json_replace
        json_set json_type json_valid json_quote json_group_array json_group_object json_each json_tree
        now curdate curtime date_format datediff date_add date_sub timestampdiff left right if ifnull lcase ucase
        char_length length concat_ws");

    /// <summary>Funktionen ohne Klammern, die wie Schlüsselwörter geschrieben werden.</summary>
    public static readonly IReadOnlyList<string> KonstantenFunktionen = Liste("current_date current_time current_timestamp");

    /// <summary>
    /// Wörter, die nie als Tabelle, Spalte oder Alias gefärbt werden: die echten SQLite-Schlüsselwörter.
    /// Weiche Wörter wie key, first, last, action, row oder range dürfen auch Spaltennamen sein.
    /// </summary>
    public static readonly IReadOnlySet<string> Reserviert = new HashSet<string>(
        Liste(@"
        abort add after all alter analyze and as asc attach autoincrement before begin between by cascade case cast
        check collate column commit conflict constraint create cross default delete desc detach distinct drop each
        else end escape except exists explain fail for foreign from full glob group having if ignore immediate in
        index indexed initially inner insert instead intersect into is isnull join left like limit match natural not
        notnull null of offset on or order outer plan pragma primary query raise recursive references regexp reindex
        release rename replace restrict right rollback savepoint select set table temp temporary then to
        transaction trigger union unique update using vacuum values view virtual when where with without"),
        StringComparer.OrdinalIgnoreCase);

    static IReadOnlyList<string> Liste(string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

    /// <summary>Alle Schlüsselwörter (SQLite, Server, Konstanten) ohne Doppelte.</summary>
    public static IReadOnlyList<string> AlleSchluesselwoerter { get; } =
        SqliteSchluesselwoerter.Concat(ServerSchluesselwoerter).Concat(KonstantenFunktionen).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

    public static bool IstSchluesselwort(string wort) =>
        Schluessel.Contains(wort);

    public static bool IstDatentyp(string wort) => DatentypMenge.Contains(wort);

    public static bool IstFunktion(string wort) => FunktionsMenge.Contains(wort);

    static readonly HashSet<string> Schluessel = new(AlleSchluesselwoerter, StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> DatentypMenge = new(Datentypen, StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> FunktionsMenge = new(Funktionen, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Die AvalonEdit-Syntaxdefinition (XSHD). <paramref name="sqlite"/>: "…" ist ein Bezeichner (SQLite), sonst eine Zeichenkette (MariaDB).
    /// Schlüsselwörter sind fett wie in DBeaver (Einstellung „Schlüsselwörter fett“, Standard an).
    /// </summary>
    public static string Xshd(bool hell, bool sqlite = true)
    {
        var f = hell ? Hell : Dunkel;
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\"?>");
        sb.AppendLine(hell
            ? "<!-- SQLLab: DBeaver-Hellpalette (Upstream plugin.xml); erzeugt aus SqlSyntax.cs. -->"
            : "<!-- SQLLab: DBeaver-Dunkelpalette (Upstream e4-dark-sql-editor.css); erzeugt aus SqlSyntax.cs. -->");
        sb.AppendLine("<SyntaxDefinition name=\"SQL\" extensions=\".sql\" xmlns=\"http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008\">");
        sb.AppendLine($"  <Color name=\"Kommentar\" foreground=\"{f.Kommentar}\" />");
        sb.AppendLine($"  <Color name=\"Text\" foreground=\"{f.Text}\" />");
        sb.AppendLine($"  <Color name=\"Bezeichner\" foreground=\"{f.Bezeichner}\" />");
        sb.AppendLine($"  <Color name=\"Zahl\" foreground=\"{f.Zahl}\" />");
        sb.AppendLine($"  <Color name=\"Schluesselwort\" foreground=\"{f.Schluesselwort}\" fontWeight=\"bold\" />");
        sb.AppendLine($"  <Color name=\"Funktion\" foreground=\"{f.Funktion}\" />");
        sb.AppendLine($"  <Color name=\"Datentyp\" foreground=\"{f.Datentyp}\" />");
        sb.AppendLine($"  <Color name=\"Trenner\" foreground=\"{f.Trenner}\" />");
        sb.AppendLine($"  <Color name=\"Variable\" foreground=\"{f.Parameter}\" />");
        sb.AppendLine();
        sb.AppendLine("  <RuleSet ignoreCase=\"true\">");
        sb.AppendLine("    <Span color=\"Kommentar\" begin=\"--\" />");
        sb.AppendLine("    <Span color=\"Kommentar\" multiline=\"true\" begin=\"/\\*\" end=\"\\*/\" />");
        sb.AppendLine("    <Span color=\"Text\" multiline=\"true\"><Begin>'</Begin><End>'</End><RuleSet><Rule>''</Rule></RuleSet></Span>");
        string dq = sqlite ? "Bezeichner" : "Text";
        sb.AppendLine($"    <Span color=\"{dq}\"><Begin>\"</Begin><End>\"</End><RuleSet><Rule>\"\"</Rule></RuleSet></Span>");
        if (sqlite)
        {
            sb.AppendLine("    <Span color=\"Bezeichner\"><Begin>\\[</Begin><End>\\]</End></Span>");
            sb.AppendLine("    <Span color=\"Bezeichner\"><Begin>`</Begin><End>`</End></Span>");
        }
        else
        {
            sb.AppendLine("    <Span color=\"Bezeichner\"><Begin>`</Begin><End>`</End><RuleSet><Rule>``</Rule></RuleSet></Span>");
        }
        sb.AppendLine("    <!-- Funktionen nur mit Klammer dahinter: replace(…) ist eine Funktion, REPLACE INTO ein Schlüsselwort -->");
        sb.AppendLine("    <Rule color=\"Funktion\">\\b(?:" + string.Join("|", Funktionen) + ")\\b(?=\\s*\\()</Rule>");
        sb.AppendLine("    <Keywords color=\"Schluesselwort\">");
        sb.AppendLine("      " + string.Join("", AlleSchluesselwoerter.Where(w => !KonstantenFunktionen.Contains(w, StringComparer.OrdinalIgnoreCase)).Select(w => $"<Word>{w}</Word>")));
        sb.AppendLine("    </Keywords>");
        sb.AppendLine("    <Keywords color=\"Funktion\">");
        sb.AppendLine("      " + string.Join("", KonstantenFunktionen.Select(w => $"<Word>{w}</Word>")));
        sb.AppendLine("    </Keywords>");
        sb.AppendLine("    <Keywords color=\"Datentyp\">");
        sb.AppendLine("      " + string.Join("", Datentypen.Select(w => $"<Word>{w}</Word>")));
        sb.AppendLine("    </Keywords>");
        sb.AppendLine("    <Rule color=\"Trenner\">;</Rule>");
        sb.AppendLine("    <Rule color=\"Variable\">@@?[a-zA-Z_][a-zA-Z_0-9.]*|[:$][A-Za-z_][A-Za-z_0-9]*|\\?\\d*</Rule>");
        sb.AppendLine("    <Rule color=\"Zahl\">\\b0[xX][0-9A-Fa-f]+\\b|\\b\\d+(\\.\\d+)?([eE][+-]?\\d+)?\\b|(?&lt;![\\w.])\\.\\d+\\b</Rule>");
        sb.AppendLine("  </RuleSet>");
        sb.AppendLine("</SyntaxDefinition>");
        return sb.ToString();
    }
}
