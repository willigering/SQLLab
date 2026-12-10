using MySqlConnector;

namespace SQLLab;

// First guided MariaDB project. All probes are read-only and use the restricted local connection.
internal static class MariaDbAufbauKurs
{
    internal const string Schema = "sqllabkursgitarren";
    internal sealed record Lektion(string Titel, string Theorie, string Aufgabe, string Erwartet, string Hinweis, string Beispiel, string Probe, int Anzahl);
    const string C = " FROM information_schema.COLUMNS WHERE TABLE_SCHEMA='" + Schema + "' AND ";
    const string K = " FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA='" + Schema + "' AND ";
    const string Id = "COLUMN_NAME='id' AND DATA_TYPE='int' AND COLUMN_KEY='PRI' AND EXTRA LIKE '%auto_increment%'";
    const string IdCount = "(SELECT COUNT(*)" + K + "TABLE_NAME='{0}' AND CONSTRAINT_NAME='PRIMARY')=1";
    static string Pk(string table) => " AND " + string.Format(IdCount, table);
    static string Fk(string table, string column, string target) =>
        "TABLE_NAME='" + table + "' AND COLUMN_NAME='" + column + "' AND REFERENCED_TABLE_SCHEMA='" + Schema + "' AND REFERENCED_TABLE_NAME='" + target + "' AND REFERENCED_COLUMN_NAME='id'";
    internal static IReadOnlyList<Lektion> Lektionen { get; } = new Lektion[]
    {
        new("Datenbank anlegen",
            "MariaDB ist das Datenbankmanagementsystem. Eine Datenbank (Schema) gruppiert Tabellen und weitere Objekte. CREATE DATABASE legt diesen Container an; IF NOT EXISTS verhindert einen Fehler bei einem vorhandenen Namen.",
            "Lege die Datenbank " + Schema + " an. Sie ist der Container für dein Gitarrengeschäft.",
            "Das Schema " + Schema + " existiert.", "CREATE DATABASE gefolgt vom Namen.",
            "CREATE DATABASE IF NOT EXISTS " + Schema + ";",
            "SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME='" + Schema + "'", 1),
        new("Datenbank auswählen",
            "USE legt fest, in welcher Datenbank nicht vollständig qualifizierte Tabellennamen gesucht werden. SHOW DATABASES zeigt sichtbare Datenbanken; SELECT DATABASE() zeigt die aktuelle.",
            "Wähle deine Datenbank aus.", "SELECT DATABASE() liefert " + Schema + ".", "USE gefolgt vom Datenbanknamen.",
            "USE " + Schema + ";", "SELECT IF(DATABASE()='" + Schema + "',1,0)", 1),
        new("Kunden: Datentypen und Primärschlüssel",
            "INT speichert ganze Zahlen, VARCHAR(n) Texte mit variabler Länge bis n Zeichen. PRIMARY KEY identifiziert eine Zeile eindeutig. AUTO_INCREMENT erzeugt fortlaufende IDs, NOT NULL macht einen Wert verpflichtend.",
            "Erstelle kunden mit id (INT, Primärschlüssel, AUTO_INCREMENT) und name (VARCHAR(80), NOT NULL).",
            "kunden.id: INT, PK, AUTO_INCREMENT; kunden.name: VARCHAR(80), NOT NULL.", "CREATE TABLE mit zwei Spaltendefinitionen.",
            "CREATE TABLE kunden (id INT AUTO_INCREMENT PRIMARY KEY, name VARCHAR(80) NOT NULL);",
            "SELECT COUNT(*)"+C+"TABLE_NAME='kunden' AND (("+Id+Pk("kunden")+") OR (COLUMN_NAME='name' AND DATA_TYPE='varchar' AND CHARACTER_MAXIMUM_LENGTH=80 AND IS_NULLABLE='NO'))", 2),
        new("Gitarren: Geldbeträge",
            "DECIMAL(p,s) speichert exakte Dezimalzahlen. p ist die Gesamtzahl der Stellen, s die Nachkommastellen. DECIMAL(8,2) ist für Preise geeignet; FLOAT ist für exakte Geldbeträge ungeeignet.",
            "Erstelle gitarren mit id wie zuvor, modell (VARCHAR(100), NOT NULL) und preis (DECIMAL(8,2), NOT NULL).",
            "Drei Spalten mit den geforderten Typen und Schlüsselmerkmalen.", "Nutze dieselbe ID-Definition und DECIMAL(8,2).",
            "CREATE TABLE gitarren (id INT AUTO_INCREMENT PRIMARY KEY, modell VARCHAR(100) NOT NULL, preis DECIMAL(8,2) NOT NULL);",
            "SELECT COUNT(*)"+C+"TABLE_NAME='gitarren' AND (("+Id+Pk("gitarren")+") OR (COLUMN_NAME='modell' AND DATA_TYPE='varchar' AND CHARACTER_MAXIMUM_LENGTH=100 AND IS_NULLABLE='NO') OR (COLUMN_NAME='preis' AND DATA_TYPE='decimal' AND NUMERIC_PRECISION=8 AND NUMERIC_SCALE=2 AND IS_NULLABLE='NO'))", 3),
        new("Bestellungen: erste Beziehung",
            "DATE speichert ein Kalenderdatum. Ein Fremdschlüssel verweist auf einen Schlüssel einer anderen Tabelle. Er verhindert Bestellungen mit einer nicht existierenden Kunden-ID (bei aktiver FK-Prüfung).",
            "Erstelle bestellungen mit id (INT, PK, AUTO_INCREMENT), kunden_id (INT NOT NULL), datum (DATE NOT NULL) und Fremdschlüssel auf kunden(id).",
            "Drei Spalten und eine echte Beziehung bestellungen.kunden_id → kunden.id.", "FOREIGN KEY (kunden_id) REFERENCES kunden(id).",
            "CREATE TABLE bestellungen (id INT AUTO_INCREMENT PRIMARY KEY, kunden_id INT NOT NULL, datum DATE NOT NULL, FOREIGN KEY (kunden_id) REFERENCES kunden(id));",
            "SELECT (SELECT COUNT(*)"+C+"TABLE_NAME='bestellungen' AND (("+Id+Pk("bestellungen")+") OR (COLUMN_NAME='kunden_id' AND DATA_TYPE='int' AND IS_NULLABLE='NO') OR (COLUMN_NAME='datum' AND DATA_TYPE='date' AND IS_NULLABLE='NO')))+(SELECT COUNT(*)"+K+Fk("bestellungen","kunden_id","kunden")+")", 4),
        new("Bestellpositionen: Beziehungen kombinieren",
            "Eine Bestellung kann mehrere Gitarren enthalten; dieselbe Gitarre kann in verschiedenen Bestellungen vorkommen. Eine Zwischentabelle löst diese n:m-Beziehung in zwei 1:n-Beziehungen auf.",
            "Erstelle bestellpositionen mit id (INT, PK, AUTO_INCREMENT), bestellung_id, gitarre_id und menge (je INT NOT NULL). Lege beide Fremdschlüssel an.",
            "Vier Spalten und zwei Fremdschlüssel zu bestellungen(id) und gitarren(id).", "Jede FOREIGN-KEY-Klausel wird durch ein Komma getrennt.",
            "CREATE TABLE bestellpositionen (id INT AUTO_INCREMENT PRIMARY KEY, bestellung_id INT NOT NULL, gitarre_id INT NOT NULL, menge INT NOT NULL, FOREIGN KEY (bestellung_id) REFERENCES bestellungen(id), FOREIGN KEY (gitarre_id) REFERENCES gitarren(id));",
            "SELECT (SELECT COUNT(*)"+C+"TABLE_NAME='bestellpositionen' AND (("+Id+Pk("bestellpositionen")+") OR (COLUMN_NAME IN ('bestellung_id','gitarre_id','menge') AND DATA_TYPE='int' AND IS_NULLABLE='NO')))+(SELECT COUNT(*)"+K+"("+Fk("bestellpositionen","bestellung_id","bestellungen")+" OR "+Fk("bestellpositionen","gitarre_id","gitarren")+"))", 6),
        new("Tabellen ändern",
            "ALTER TABLE verändert die Struktur einer bestehenden Tabelle. ADD COLUMN ergänzt eine Spalte; RENAME COLUMN benennt sie um. DROP COLUMN entfernt eine Spalte einschließlich ihrer Daten.",
            "Ergänze kunden um email als VARCHAR(120). Die E-Mail darf NULL sein.",
            "kunden.email: VARCHAR(120), NULL erlaubt.", "ALTER TABLE kunden ADD COLUMN ...",
            "ALTER TABLE kunden ADD COLUMN email VARCHAR(120);",
            "SELECT COUNT(*)"+C+"TABLE_NAME='kunden' AND COLUMN_NAME='email' AND DATA_TYPE='varchar' AND CHARACTER_MAXIMUM_LENGTH=120 AND IS_NULLABLE='YES'", 1),
        new("Daten einfügen",
            "INSERT INTO fügt neue Zeilen ein. Bei automatisch erzeugten IDs lässt du die ID aus der Spaltenliste weg. Texte und Datumswerte stehen in einfachen Anführungszeichen. Preise werden mit Dezimalpunkt geschrieben.",
            "Füge einen Kunden Max Muster und die Gitarre Strat mit dem Preis 499.90 ein.",
            "Mindestens ein passender Kunde und mindestens eine passende Gitarre existieren.", "INSERT INTO kunden (name) VALUES (...); danach INSERT INTO gitarren.",
            "INSERT INTO kunden (name) VALUES ('Max Muster');\nINSERT INTO gitarren (modell, preis) VALUES ('Strat', 499.90);",
            "SELECT IF(EXISTS(SELECT 1 FROM "+Schema+".kunden WHERE name='Max Muster') AND EXISTS(SELECT 1 FROM "+Schema+".gitarren WHERE modell='Strat' AND preis=499.90),1,0)", 1),
        new("Bestellung erfassen",
            "Ermittle die tatsächlich erzeugten IDs mit SELECT. Trage erst die Bestellung und danach die Position ein, weil Fremdschlüssel auf vorhandene Datensätze verweisen. Die Reihenfolge ist wichtig.",
            "Erfasse für Max Muster am 2026-01-15 eine Bestellung mit zwei Strat-Gitarren.",
            "Eine verknüpfte Bestellposition mit menge=2, Datum und den passenden Kundendaten.", "SELECT id FROM kunden WHERE name='Max Muster'; nutze die ermittelten IDs.",
            "INSERT INTO bestellungen (kunden_id, datum) SELECT id, '2026-01-15' FROM kunden WHERE name='Max Muster' LIMIT 1;\nINSERT INTO bestellpositionen (bestellung_id, gitarre_id, menge) SELECT b.id, g.id, 2 FROM bestellungen b JOIN kunden k ON k.id=b.kunden_id CROSS JOIN gitarren g WHERE k.name='Max Muster' AND b.datum='2026-01-15' AND g.modell='Strat' LIMIT 1;",
            "SELECT IF(EXISTS(SELECT 1 FROM "+Schema+".bestellpositionen p JOIN "+Schema+".bestellungen b ON b.id=p.bestellung_id JOIN "+Schema+".kunden k ON k.id=b.kunden_id JOIN "+Schema+".gitarren g ON g.id=p.gitarre_id WHERE k.name='Max Muster' AND b.datum='2026-01-15' AND g.modell='Strat' AND g.preis=499.90 AND p.menge=2),1,0)", 1)
    };

    internal static async Task<bool> PruefenAsync(MySqlConnection connection, int index, CancellationToken ct)
    {
        var lesson = Lektionen[index];
        using var command = connection.CreateCommand();
        command.CommandText = lesson.Probe;
        command.CommandTimeout = 10;
        return Convert.ToInt32(await command.ExecuteScalarAsync(ct)) == lesson.Anzahl;
    }
}
