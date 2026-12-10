using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using MySqlConnector;
using SQLLab;
using SQLLab.Engine;

if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
if (Directory.Exists(MariaDbRuntimeDownload.Root))
    throw new IOException("Smoke test requires a clean disposable Windows runner. Existing runtime is not touched.");
using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(12));
var ct = timeout.Token;
await MariaDbRuntimeDownload.PrepareAsync(new Progress<string>(Console.WriteLine), ct);
if (!MariaDbRuntimeDownload.Prepared) throw new Exception("Runtime missing");
MariaDbLocalSession.TestDiagnostic = Console.WriteLine;
const string db = "photoladen";
string backup = Path.Combine(Path.GetTempPath(), "sqllab-" + Guid.NewGuid().ToString("N") + ".sql");
async Task<object> Execute(MySqlConnection c, string sql)
{
    using var cmd = c.CreateCommand();
    cmd.CommandText = sql;
    return await cmd.ExecuteScalarAsync(ct);
}
async Task Denied(MySqlConnection c, string sql)
{
    try { await Execute(c, sql); }
    catch (MySqlException e) when (e.Number is 1044 or 1045 or 1142 or 1227 or 1370) { return; }
    throw new Exception("Unexpected permission: " + sql);
}
using (var blocker = new TcpListener(IPAddress.Loopback, (int)MariaDbLocalSession.Port))
{
    blocker.Start();
    bool rejected = false;
    try { await using var unexpected = await MariaDbLocalSession.StartAsync(db, ct); }
    catch (IOException) { rejected = true; }
    if (!rejected) throw new Exception("Port conflict was not rejected.");
}
await using (var session = await StartWithDiagnostics())
{
    var c = session.Connection;
    var listeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()
        .Where(x => x.Port == MariaDbLocalSession.Port).ToArray();
    if (listeners.Length == 0 || listeners.Any(x => !IPAddress.IsLoopback(x.Address)))
        throw new Exception("Server is not exclusively bound to loopback.");
    if (!Convert.ToString(await Execute(c, "SELECT CURRENT_USER()")).StartsWith("sqllab_local@"))
        throw new Exception("Unexpected SQL account.");
    await Execute(c, "CREATE DATABASE IF NOT EXISTS photoladen;");
    await Execute(c, "USE photoladen;");
    await Execute(c, "CREATE TABLE Kunden (Kunden_ID INT AUTO_INCREMENT PRIMARY KEY, Vorname VARCHAR(30));");
    await Execute(c, "CREATE TABLE Objektiv (Objektiv_ID INT AUTO_INCREMENT PRIMARY KEY, Preis DECIMAL(7,2));");
    await Execute(c, "CREATE TABLE Bestellung (Bestell_ID INT AUTO_INCREMENT PRIMARY KEY, Kunden_ID INT, FOREIGN KEY (Kunden_ID) REFERENCES Kunden(Kunden_ID));");
    await Execute(c, "CREATE TABLE bestellposition (Position_ID INT AUTO_INCREMENT PRIMARY KEY, Bestell_ID INT, Objektiv_ID INT, FOREIGN KEY (Bestell_ID) REFERENCES Bestellung(Bestell_ID), FOREIGN KEY (Objektiv_ID) REFERENCES Objektiv(Objektiv_ID));");
    await Execute(c, "ALTER TABLE Kunden ADD COLUMN Nachname VARCHAR(30);");
    await Execute(c, "INSERT INTO Kunden (Vorname,Nachname) VALUES ('Ada','Test');");
    await Execute(c, "INSERT INTO Objektiv (Preis) VALUES (10.50);");
    await Execute(c, "INSERT INTO Bestellung (Kunden_ID) VALUES (1);");
    await Execute(c, "INSERT INTO bestellposition (Bestell_ID,Objektiv_ID) VALUES (1,1);");
    if (Convert.ToInt32(await Execute(c, "SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND REFERENCED_TABLE_NAME IS NOT NULL;")) != 3)
        throw new Exception("Foreign keys missing");
    var catalog = await MariaDbCatalog.ReadAsync(c, ct);
    var edges = SqlWerkbank.Beziehungen(catalog);
    if (catalog.Count != 4 || edges.Count != 3 || !edges.All(x => x.Viele) || !edges.Any(x => x.VonSpalte.Equals("Kunden_ID", StringComparison.OrdinalIgnoreCase)))
        throw new Exception("ER diagram catalog did not report the expected 1:n foreign keys.");
    if (!SqlWerkbank.Svg(catalog).Contains("Kunden_ID", StringComparison.OrdinalIgnoreCase))
        throw new Exception("ER diagram SVG export missing expected column.");
    try { await Execute(c, "INSERT INTO Bestellung (Kunden_ID) VALUES (999);"); throw new Exception("Foreign key not enforced."); }
    catch (MySqlException e) when (e.Number == 1452) { }
    await Denied(c, "SELECT * FROM mysql.global_priv");
    await Denied(c, "CREATE DATABASE forbidden");
    await Denied(c, "CREATE USER 'forbidden'@'localhost'");
    await Denied(c, "SHUTDOWN");
    await session.BackupAsync(backup, ct);
    if (!File.Exists(backup)) throw new Exception("Backup missing.");
    bool refused = false;
    try { await session.RestoreAsync(backup, ct); } catch (IOException) { refused = true; }
    if (!refused) throw new Exception("Restore into populated schema was not refused.");
}
if (IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(x => x.Port == MariaDbLocalSession.Port))
    throw new Exception("Listener survived shutdown.");
await using (var session = await MariaDbLocalSession.StartAsync(db, ct))
{
    if (Convert.ToInt32(await Execute(session.Connection, "SELECT COUNT(*) FROM Kunden")) != 1)
        throw new Exception("Data did not persist.");
    if (Convert.ToInt32(await Execute(session.Connection, "SELECT COUNT(*) FROM bestellposition")) != 1)
        throw new Exception("Foreign key data did not persist.");
}
await using (var restored = await MariaDbLocalSession.StartAsync("photoladenrestore", ct))
{
    await restored.RestoreAsync(backup, ct);
    if (Convert.ToInt32(await Execute(restored.Connection, "SELECT COUNT(*) FROM bestellposition")) != 1)
        throw new Exception("Restored data missing.");
    if (Convert.ToInt32(await Execute(restored.Connection, "SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND REFERENCED_TABLE_NAME IS NOT NULL;")) != 3)
        throw new Exception("Restored foreign keys missing.");
}
await using (var kurs = await MariaDbLocalSession.StartAsync(MariaDbAufbauKurs.Schema, ct, createSchema: false))
{
    var c = kurs.Connection;
    if (await MariaDbAufbauKurs.PruefenAsync(c, 0, ct))
        throw new Exception("Course schema was created before the first lesson.");
    await Denied(c, "CREATE DATABASE forbidden");
    await Denied(c, "SELECT * FROM mysql.global_priv");
    for (int i = 0; i < MariaDbAufbauKurs.Lektionen.Count; i++)
    {
        bool alreadySolved = false;
        try { alreadySolved = await MariaDbAufbauKurs.PruefenAsync(c, i, ct); }
        catch (MySqlException e) when (e.Number is 1046 or 1049 or 1054 or 1146) { }
        if (alreadySolved) throw new Exception("Unexpected solved lesson before executing SQL: " + i);
        await Execute(c, MariaDbAufbauKurs.Lektionen[i].Beispiel);
        if (!await MariaDbAufbauKurs.PruefenAsync(c, i, ct))
            throw new Exception("Course check failed: " + MariaDbAufbauKurs.Lektionen[i].Titel);
    }
    var catalog = await MariaDbCatalog.ReadAsync(c, ct);
    if (catalog.Count != 4 || SqlWerkbank.Beziehungen(catalog).Count != 3)
        throw new Exception("Course ER diagram incomplete.");
}
File.Delete(backup);
Console.WriteLine("MariaDB real download, loopback, privilege restrictions, four tables, three foreign keys, persistence, SQL backup/restore and shutdown passed.");

async Task<MariaDbLocalSession> StartWithDiagnostics()
{
    try { return await MariaDbLocalSession.StartAsync(db, ct); }
    catch
    {
        string log = Path.Combine(MariaDbRuntimeDownload.Root, "instance", "mariadb-error.log");
        if (File.Exists(log))
            Console.Error.WriteLine(System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(log), @"(?i)\*?[a-f0-9]{40,64}", "[redacted]"));
        throw;
    }
}
