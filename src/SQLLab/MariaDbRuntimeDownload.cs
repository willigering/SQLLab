using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace SQLLab;

// Only downloads and stages the official unmodified community ZIP. Never launches executables.
// SQLLab and DEV Suite do not redistribute the server binary.
internal static class MariaDbRuntimeDownload
{
    internal const string Version = "11.4.24";
    internal const string Archive = "mariadb-" + Version + "-winx64.zip";
    const string Api = "https://downloads.mariadb.org/rest-api/mariadb/" + Version + "/" + Archive;
    const long MaxBytes = 512L * 1024 * 1024;
    internal static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Gering Digital", "SQLLab", "MariaDB");
    internal static string Runtime => Path.Combine(Root, Version);
    internal static bool Prepared => File.Exists(Path.Combine(Runtime, "bin", "mariadbd.exe"))
        && File.Exists(Path.Combine(Runtime, "bin", "mariadb-install-db.exe"))
        && File.Exists(Path.Combine(Runtime, "COPYING"));

    internal static async Task PrepareAsync(IProgress<string> progress, CancellationToken ct)
    {
        if (!Environment.Is64BitOperatingSystem || !System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.Equals(System.Runtime.InteropServices.Architecture.X64))
            throw new PlatformNotSupportedException("Diese Runtime ist ausschließlich für Windows x64 vorgesehen.");
        Directory.CreateDirectory(Root);
        if ((File.GetAttributes(Root) & FileAttributes.ReparsePoint) != 0) throw new IOException("Umgeleiteter Runtime-Ordner ist nicht zulässig.");
        using var exclusive = new FileStream(Path.Combine(Root, "download.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (Prepared) { progress.Report("MariaDB " + Version + " liegt bereits lokal vor. Noch nicht gestartet."); return; }
        if (Directory.Exists(Runtime)) throw new IOException("Unvollständige Runtime vorhanden. Keine vorhandenen Dateien überschrieben.");
        string staging = Path.Combine(Root, "staging-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try
        {
            using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromMinutes(10) };
            progress.Report("Offizielle SHA-256-Prüfsumme abrufen …");
            using var checksumResponse = await http.GetAsync(Api + "/checksum", ct);
            checksumResponse.EnsureSuccessStatusCode();
            using var checksum = JsonDocument.Parse(await checksumResponse.Content.ReadAsStringAsync(ct));
            string expected = checksum.RootElement.GetProperty("response").GetProperty("checksum").GetProperty("sha256sum").GetString();
            if (expected == null || expected.Length != 64 || !expected.All(Uri.IsHexDigit))
                throw new InvalidDataException("Keine gültige SHA-256-Prüfsumme. Download abgebrochen.");
            string zip = Path.Combine(staging, Archive);
            progress.Report("MariaDB Community Server " + Version + " vom Hersteller laden …");
            using (var response = await GetHttpsAsync(http, new Uri(Api), ct))
            {
                response.EnsureSuccessStatusCode();
                if (response.Content.Headers.ContentLength is long length && length > MaxBytes)
                    throw new InvalidDataException("Download überschreitet die Größenbegrenzung.");
                await using var source = await response.Content.ReadAsStreamAsync(ct);
                await using var target = new FileStream(zip, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
                var buffer = new byte[81920];
                long total = 0;
                int count;
                while ((count = await source.ReadAsync(buffer.AsMemory(), ct)) != 0)
                {
                    total += count;
                    if (total > MaxBytes) throw new InvalidDataException("Download überschreitet die Größenbegrenzung.");
                    await target.WriteAsync(buffer.AsMemory(0, count), ct);
                }
            }
            progress.Report("SHA-256 prüfen …");
            await using (var input = File.OpenRead(zip))
            {
                string actual = Convert.ToHexString(await SHA256.HashDataAsync(input, ct));
                if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Prüfsumme stimmt nicht überein. Keine Installation.");
            }
            await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                string extracted = Path.Combine(staging, "unpacked");
                using (var package = ZipFile.OpenRead(zip))
                {
                    if (package.Entries.Count > 25000 || package.Entries.Sum(x => x.Length) > 2L * 1024 * 1024 * 1024)
                        throw new InvalidDataException("Unzulässige Archivgröße.");
                    // .NET rejects paths leaving the extraction directory. Reject symlinks and NTFS streams as well.
                    if (package.Entries.Any(x => ((x.ExternalAttributes >> 16) & 0xF000) == 0xA000 || x.FullName.Contains(':')))
                        throw new InvalidDataException("Unzulässiger Archiveintrag.");
                    package.ExtractToDirectory(extracted, false);
                }
                string dir = Path.Combine(extracted, "mariadb-" + Version + "-winx64");
                if (!File.Exists(Path.Combine(dir, "bin", "mariadbd.exe")) ||
                    !File.Exists(Path.Combine(dir, "bin", "mariadb-install-db.exe")) ||
                    !File.Exists(Path.Combine(dir, "COPYING")))
                    throw new InvalidDataException("Serverdateien oder GPL-Lizenz fehlen im Herstellerarchiv.");
                ct.ThrowIfCancellationRequested();
                File.WriteAllText(Path.Combine(dir, "sqllab-download-info.txt"), "MariaDB Community Server " + Version + "\nQuelle: " + Api + "\nSHA-256: " + expected + "\n");
                Directory.Move(dir, Runtime);
            }, ct);
            progress.Report("Runtime " + Version + " geprüft und lokal bereitgestellt. Lokaler Serverstart ist als ungetesteter Entwicklungsentwurf verfügbar.");
        }
        finally
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
        }
    }

    static async Task<HttpResponseMessage> GetHttpsAsync(HttpClient client, Uri url, CancellationToken ct)
    {
        for (int i = 0; i < 6; i++)
        {
            if (url.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(url.UserInfo))
                throw new InvalidDataException("Unsicheres Downloadziel.");
            var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            if ((int)response.StatusCode is >= 300 and < 400)
            {
                var location = response.Headers.Location;
                response.Dispose();
                if (location == null) throw new InvalidDataException("Downloadumleitung ohne Ziel.");
                url = location.IsAbsoluteUri ? location : new Uri(url, location);
            }
            else return response;
        }
        throw new InvalidDataException("Zu viele Downloadumleitungen.");
    }

    internal static void OpenOfficialDownload() => Process.Start(new ProcessStartInfo("https://mariadb.org/download/") { UseShellExecute = true });
}
