using System.Reflection;

namespace SQLLab.Engine;

/// <summary>Die mitgelieferten Beispieldatenbanken. Dieselben Skripte nutzt der Kursgenerator.</summary>
public static class BeispielDatenbanken
{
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

    public static bool Hat(string? name) =>
        !string.IsNullOrWhiteSpace(name) && Alle.Any(a => a.Id.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    public static string Sql(string name)
    {
        string id = Alle.First(a => a.Id.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)).Id;
        string ressource = "SQLLab.Daten." + id + ".sql";
        using var stream = typeof(BeispielDatenbanken).Assembly.GetManifestResourceStream(ressource)
            ?? throw new InvalidOperationException("Beispieldatenbank fehlt: " + id);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
