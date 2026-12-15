namespace SQLLab.Engine;

/// <summary>Ein Eintrag im Navigator: Datenbank, Ordner, Tabelle, Sicht, Spalte, Index oder Trigger.</summary>
public sealed record BaumKnoten(
    BaumArt Art,
    string Name,
    string? Typ = null,
    int? Anzahl = null,
    bool Primaer = false,
    string? Verweis = null,
    string? Sql = null,
    IReadOnlyList<BaumKnoten>? Kinder = null)
{
    public IReadOnlyList<BaumKnoten> Unter => Kinder ?? Array.Empty<BaumKnoten>();
    public bool Aufklappbar => Unter.Count > 0;
}

public enum BaumArt { Datenbank, Ordner, Tabelle, Sicht, Spalte, Index, Trigger }

/// <summary>
/// Der Navigator links im Code-Editor, aufgebaut wie in DBeaver: Datenbank › Tabellen (Anzahl) › Tabelle › Spalten
/// mit Typ und Schlüssel, dazu Views. Gelesen wird das echte Schema der aktiven Datenbank.
/// </summary>
public static class SchemaBaum
{
    static readonly StringComparer Reihenfolge = StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("de-DE"), true);

    public static BaumKnoten Bauen(string? datenbank, IReadOnlyList<SqlTabelleInfo>? tabellen, IReadOnlyList<SqlObjektInfo>? objekte)
    {
        tabellen ??= Array.Empty<SqlTabelleInfo>();
        objekte ??= Array.Empty<SqlObjektInfo>();
        var ordner = new List<BaumKnoten>();

        var tabKnoten = tabellen.OrderBy(t => t.Name, Reihenfolge)
            .Select(t => new BaumKnoten(BaumArt.Tabelle, t.Name, Sql: t.Sql, Kinder: SpaltenKnoten(t.Spalten)))
            .ToList();
        ordner.Add(new BaumKnoten(BaumArt.Ordner, "Tabellen", Anzahl: tabKnoten.Count, Kinder: tabKnoten));

        var sichten = objekte.Where(o => o.Art == "view").OrderBy(o => o.Name, Reihenfolge)
            .Select(o => new BaumKnoten(BaumArt.Sicht, o.Name, Sql: o.Sql, Kinder: SpaltenKnoten(o.Spalten)))
            .ToList();
        ordner.Add(new BaumKnoten(BaumArt.Ordner, "Views", Anzahl: sichten.Count, Kinder: sichten));

        foreach (var (art, titel, baumArt) in new[] { ("index", "Indizes", BaumArt.Index), ("trigger", "Trigger", BaumArt.Trigger) })
        {
            var liste = objekte.Where(o => o.Art == art).OrderBy(o => o.Name, Reihenfolge)
                .Select(o => new BaumKnoten(baumArt, o.Name, Typ: o.Tabelle, Sql: o.Sql))
                .ToList();
            if (liste.Count > 0) ordner.Add(new BaumKnoten(BaumArt.Ordner, titel, Anzahl: liste.Count, Kinder: liste));
        }

        string name = string.IsNullOrWhiteSpace(datenbank) ? "leer" : datenbank.Trim();
        return new BaumKnoten(BaumArt.Datenbank, name, Kinder: ordner);
    }

    static List<BaumKnoten> SpaltenKnoten(IReadOnlyList<SqlSpalte>? spalten) =>
        (spalten ?? Array.Empty<SqlSpalte>())
            .Select(s => new BaumKnoten(BaumArt.Spalte, s.Name, Typanzeige(s.Typ), Primaer: s.Primaer, Verweis: s.Verweis))
            .ToList();

    /// <summary>Typ wie in DBeaver klein geschrieben, z. B. varchar(5). Ohne Typ: leer.</summary>
    public static string Typanzeige(string? typ) =>
        string.IsNullOrWhiteSpace(typ) ? "" : typ.Trim().ToLowerInvariant().Replace(" (", "(");

    /// <summary>Name zum Einfügen in den Editor. Namen mit Bindestrich, Leerzeichen o. Ä. stehen in Backticks.</summary>
    public static string NameZumEinfuegen(string? name)
    {
        string n = name ?? "";
        if (n.Length == 0) return n;
        bool einfach = !char.IsDigit(n[0]) && n.All(c => char.IsLetterOrDigit(c) || c == '_');
        return einfach ? n : "`" + n.Replace("`", "``") + "`";
    }
}
