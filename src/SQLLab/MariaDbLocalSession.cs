using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using MySqlConnector;

namespace SQLLab;

// Development preview: must pass the Windows integration/security gates before release.
internal sealed class MariaDbLocalSession : IAsyncDisposable
{
    internal const uint Port = 3307;
    static string Instance => Path.Combine(MariaDbRuntimeDownload.Root, "instance");
    static string Data => Path.Combine(Instance, "data");
    static string Secret => Path.Combine(Instance, "admin.dpapi");
    static string Ready => Path.Combine(Instance, "initialized");
    readonly FileStream exclusive;
    Process server;
    MySqlConnection admin;
    internal MySqlConnection Connection { get; private set; }

    MariaDbLocalSession(FileStream exclusive) => this.exclusive = exclusive;

    static string RandomPassword() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    static string NativeHash(string password) => "*" + Convert.ToHexString(SHA1.HashData(SHA1.HashData(Encoding.UTF8.GetBytes(password))));

    static void SecureDirectory(string path)
    {
        Directory.CreateDirectory(path);
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Umgeleitete Instanzordner sind nicht zulässig.");
        using var identity = WindowsIdentity.GetCurrent();
        var user = identity.User ?? throw new InvalidOperationException("Windows-Benutzer nicht ermittelbar.");
        var security = new DirectorySecurity();
        security.SetOwner(user);
        security.SetAccessRuleProtection(true, false);
        foreach (var sid in new[] { user, new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null) })
            security.AddAccessRule(new FileSystemAccessRule(sid, FileSystemRights.FullControl,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
        new DirectoryInfo(path).SetAccessControl(security);
    }

    static ProcessStartInfo StartInfo(string name, params string[] args)
    {
        var info = new ProcessStartInfo(Path.Combine(MariaDbRuntimeDownload.Runtime, "bin", name))
        {
            UseShellExecute = false, CreateNoWindow = true,
            WorkingDirectory = MariaDbRuntimeDownload.Runtime
        };
        foreach (string arg in args) info.ArgumentList.Add(arg);
        return info;
    }

    internal static Action<string> TestDiagnostic { get; set; }

    static async Task OfflineProcessAsync(ProcessStartInfo info, string script, CancellationToken ct)
    {
        info.RedirectStandardOutput = true;
        info.RedirectStandardError = true;
        info.RedirectStandardInput = script != null;
        using var process = Process.Start(info) ?? throw new IOException("MariaDB-Hilfsprozess konnte nicht gestartet werden.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        // Drain output, but never store bootstrap output or credentials in SQLLab logs.
        var stdout = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var stderr = process.StandardError.ReadToEndAsync(timeout.Token);
        try
        {
            if (script != null)
            {
                await process.StandardInput.WriteAsync(script.AsMemory(), timeout.Token);
                process.StandardInput.Close();
            }
            await process.WaitForExitAsync(timeout.Token);
            await Task.WhenAll(stdout, stderr);
            if (process.ExitCode != 0)
            {
                TestDiagnostic?.Invoke(Path.GetFileName(info.FileName) + " exit " + process.ExitCode +
                    "\n" + Regex.Replace((await stdout) + "\n" + (await stderr), @"(?i)\*?[a-f0-9]{40,64}", "[redacted]"));
                throw new IOException("MariaDB-Initialisierung fehlgeschlagen (" + Path.GetFileName(info.FileName) + ", Exitcode " + process.ExitCode + ").");
            }
        }
        catch
        {
            if (!process.HasExited) { process.Kill(entireProcessTree: true); await process.WaitForExitAsync(); }
            throw;
        }
    }

    static async Task<string> InitializeAsync(CancellationToken ct)
    {
        if (File.Exists(Ready))
        {
            if (!Directory.Exists(Data) || !File.Exists(Secret))
                throw new IOException("Instanzdaten oder geschütztes Administrationsgeheimnis fehlen. Keine Daten überschrieben.");
            if ((File.GetAttributes(Secret) & FileAttributes.ReparsePoint) != 0 ||
                (File.GetAttributes(Data) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Umgeleitete Instanzdaten sind nicht zulässig.");
            SecureDirectory(Instance);
            var plain = ProtectedData.Unprotect(File.ReadAllBytes(Secret), null, DataProtectionScope.CurrentUser);
            try { return Encoding.UTF8.GetString(plain); }
            finally { CryptographicOperations.ZeroMemory(plain); }
        }
        if (Directory.Exists(Instance))
            throw new IOException("Unvollständige Initialisierung vorhanden. Nicht automatisch löschen; Instanzordner prüfen.");
        SecureDirectory(Instance);
        string password = RandomPassword();
        var bytes = Encoding.UTF8.GetBytes(password);
        try { File.WriteAllBytes(Secret, ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser)); }
        finally { CryptographicOperations.ZeroMemory(bytes); }

        // Initial system tables are created OFFLINE, without service registration.
        await OfflineProcessAsync(StartInfo("mariadb-install-db.exe", "--datadir=" + Data, "--skip-networking"), null, ct);

        // A second offline bootstrap sets a random native authentication hash. No secret on
        // a command line or in an init-file; no TCP listener exists during these two phases.
        // This is MariaDB 11.4-specific and intentionally must be integration-tested.
        string hash = NativeHash(password);
        string bootstrap = "UPDATE mysql.global_priv SET Priv=JSON_REMOVE(JSON_SET(Priv, '$.plugin', 'mysql_native_password', '$.authentication_string', '" + hash +
            "', '$.password_last_changed', UNIX_TIMESTAMP()), '$.auth_or') WHERE User='root';\n" +
            "DELETE FROM mysql.global_priv WHERE User='' OR (User='root' AND Host NOT IN ('localhost','127.0.0.1','::1'));\n" +
            "DROP DATABASE IF EXISTS test;\n-- end";
        await OfflineProcessAsync(StartInfo("mariadbd.exe", "--no-defaults", "--bootstrap",
            "--basedir=" + MariaDbRuntimeDownload.Runtime, "--datadir=" + Data, "--skip-networking",
            "--skip-log-bin", "--general-log=0", "--slow-query-log=0", "--console"), bootstrap, ct);
        File.WriteAllText(Ready, MariaDbRuntimeDownload.Version);
        return password;
    }

    static MySqlConnection NewConnection(string user, string password, string schema = "") =>
        new(new MySqlConnectionStringBuilder
        {
            Server = "127.0.0.1", Port = Port, UserID = user, Password = password,
            Database = schema, Pooling = false, PersistSecurityInfo = false,
            ConnectionTimeout = 2, DefaultCommandTimeout = 30,
            AllowLoadLocalInfile = false, AllowUserVariables = true,
            SslMode = MySqlSslMode.Preferred
        }.ConnectionString);

    static void CheckPort()
    {
        var listener = new TcpListener(IPAddress.Loopback, (int)Port);
        try { listener.Start(); }
        catch (SocketException) { throw new IOException("Port 3307 ist belegt. Keine fremden Prozesse werden verändert."); }
        finally { listener.Stop(); }
    }

    async Task ExecuteAdmin(string sql, CancellationToken ct)
    {
        using var command = admin.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(ct);
    }

    async Task VerifyIdentity(CancellationToken ct)
    {
        using var command = admin.CreateCommand();
        command.CommandText = "SELECT @@datadir, @@port, @@version";
        using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct) ||
            !string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(reader.GetString(0))),
                Path.TrimEndingDirectorySeparator(Path.GetFullPath(Data)), StringComparison.OrdinalIgnoreCase) ||
            Convert.ToUInt32(reader.GetValue(1)) != Port ||
            !reader.GetString(2).StartsWith(MariaDbRuntimeDownload.Version + "-", StringComparison.Ordinal))
            throw new IOException("Die gestartete Serverinstanz konnte nicht eindeutig verifiziert werden.");
    }

    internal static async Task<MariaDbLocalSession> StartAsync(string schema, CancellationToken ct)
    {
        if (!MariaDbRuntimeDownload.Prepared) throw new IOException("Zuerst die geprüfte MariaDB-Runtime herunterladen.");
        // GRANT treats _ and % as patterns. Only literal ASCII alphanumeric schema names are allowed in this preview.
        if (!Regex.IsMatch(schema, @"\A[A-Za-z][A-Za-z0-9]{0,62}\z") ||
            new[] { "mysql", "sys", "information_schema", "performance_schema", "test" }.Contains(schema, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Bitte einen eigenen Datenbanknamen aus Buchstaben und Ziffern eingeben, z. B. photoladen.");
        Directory.CreateDirectory(MariaDbRuntimeDownload.Root);
        var lease = new FileStream(Path.Combine(MariaDbRuntimeDownload.Root, "server.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var session = new MariaDbLocalSession(lease);
        try
        {
            CheckPort();
            string password = await InitializeAsync(ct);
            if (File.ReadAllText(Ready) != MariaDbRuntimeDownload.Version)
                throw new IOException("Engine-Version und Datenverzeichnis passen nicht zusammen. Migration erforderlich.");
            CheckPort();
            session.server = Process.Start(StartInfo("mariadbd.exe", "--no-defaults",
                "--basedir=" + MariaDbRuntimeDownload.Runtime, "--datadir=" + Data,
                "--bind-address=127.0.0.1", "--port=" + Port, "--skip-named-pipe",
                "--skip-shared-memory", "--local-infile=0", "--skip-log-bin",
                "--general-log=0", "--slow-query-log=0", "--log-error=" + Path.Combine(Instance, "mariadb-error.log")))
                ?? throw new IOException("MariaDB konnte nicht gestartet werden.");
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(35));
            while (true)
            {
                timeout.Token.ThrowIfCancellationRequested();
                if (session.server.HasExited) throw new IOException("MariaDB hat den Start abgebrochen. Lokales Fehlerprotokoll prüfen.");
                var candidate = NewConnection("root", password);
                try { await candidate.OpenAsync(timeout.Token); session.admin = candidate; break; }
                catch (MySqlException) { await candidate.DisposeAsync(); await Task.Delay(350, timeout.Token); }
                catch { await candidate.DisposeAsync(); throw; }
            }
            await session.VerifyIdentity(timeout.Token);
            // Reject a passwordless root connection. A network error is not proof of correct authentication.
            await using (var probe = NewConnection("root", ""))
            {
                try { await probe.OpenAsync(timeout.Token); throw new IOException("Unsicherer Root-Zugang erkannt."); }
                catch (MySqlException e) when (e.Number == 1045) { }
            }
            string worker = RandomPassword();
            await session.ExecuteAdmin("CREATE DATABASE IF NOT EXISTS \x60" + schema + "\x60", ct);
            foreach (string host in new[] { "localhost", "127.0.0.1" })
            {
                string account = "'sqllab_local'@'" + host + "'";
                await session.ExecuteAdmin("DROP USER IF EXISTS " + account, ct);
                await session.ExecuteAdmin("CREATE USER " + account + " IDENTIFIED BY '" + worker + "'", ct);
                await session.ExecuteAdmin("GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, DROP, INDEX, ALTER, REFERENCES, CREATE VIEW, SHOW VIEW, CREATE TEMPORARY TABLES ON \x60" +
                    schema + "\x60.* TO " + account, ct);
            }
            session.Connection = NewConnection("sqllab_local", worker, schema);
            await session.Connection.OpenAsync(ct);
            return session;
        }
        catch (Exception ex)
        {
            TestDiagnostic?.Invoke(ex.GetType().Name + ": " + Regex.Replace(ex.Message, @"(?i)\*?[a-f0-9]{40,64}", "[redacted]"));
            // Only a process launched by this instance may be terminated. No foreign server is stopped.
            try { await session.DisposeAsync(); } catch { }
            throw new IOException("Lokaler MariaDB-Start fehlgeschlagen oder abgebrochen. Daten wurden nicht gelöscht; ggf. Port und lokales Fehlerprotokoll prüfen.", ex);
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (Connection != null) { await Connection.DisposeAsync(); Connection = null; }
            if (server != null && !server.HasExited)
            {
                if (admin?.State == System.Data.ConnectionState.Open)
                {
                    try { using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(8)); await VerifyIdentity(stop.Token); await ExecuteAdmin("SHUTDOWN", stop.Token); }
                    catch (Exception) { /* SHUTDOWN can close the socket before acknowledging. */ }
                }
                else
                {
                    // Start failed before authentication; there is no safe SQL shutdown channel.
                    server.Kill(entireProcessTree: true);
                }
                using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                try { await server.WaitForExitAsync(deadline.Token); }
                catch (OperationCanceledException) { throw new IOException("MariaDB wurde nicht beendet. Kein erzwungenes Beenden der laufenden Datenbank; Port bleibt belegt."); }
            }
        }
        finally
        {
            if (admin != null) await admin.DisposeAsync();
            server?.Dispose();
            exclusive.Dispose();
        }
    }
}
