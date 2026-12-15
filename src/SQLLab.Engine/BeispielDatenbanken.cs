using System.Reflection;

namespace SQLLab.Engine;

/// <summary>Die mitgelieferten Beispieldatenbanken. Dieselben Skripte nutzt der Kursgenerator.</summary>
public static class BeispielDatenbanken
{
    /// <summary>Kennung der Nordwind-Datenbank (Code-Editor und Werkstatt, nicht in den Aufgaben).</summary>
    public const string NordwindId = "nordwind";

    /// <summary>Die Übungsdatenbanken, auf denen alle Lektionen und Aufgaben laufen.</summary>
    public static readonly IReadOnlyList<(string Id, string Titel)> Alle = new (string, string)[]
    {
        ("schule", "Schule"),
        ("bibliothek", "Bibliothek"),
        ("shop", "Shop"),
        ("fussball", "Fußballliga"),
        ("ticket", "IT-Tickets"),
        ("netz", "Netzwerkgeräte"),
        ("klinik", "Klinik (erfunden)"),
        ("personal", "Personal"),
        ("lager", "Warenlager"),
    };

    /// <summary>Die Übungsdatenbanken und dazu Nordwind (für den Umschalter im Code-Editor).</summary>
    public static readonly IReadOnlyList<(string Id, string Titel)> MitNordwind =
        Alle.Append((NordwindId, "Nordwind")).ToArray();

    public static bool IstNordwind(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Equals(NordwindId, StringComparison.OrdinalIgnoreCase);

    public static bool Hat(string? name) =>
        !string.IsNullOrWhiteSpace(name) && MitNordwind.Any(a => a.Id.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string Sql(string name)
    {
        string id = MitNordwind.First(a => a.Id.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)).Id;
        string ressource = "SQLLab.Daten." + id + ".sql";
        using var stream = typeof(BeispielDatenbanken).Assembly.GetManifestResourceStream(ressource)
            ?? throw new InvalidOperationException("Beispieldatenbank fehlt: " + id);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
