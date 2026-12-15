using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using MySqlConnector;
using SQLLab.Engine;

namespace SQLLab;

// Separater experimenteller Server-Arbeitsbereich: keine Verbindung zum Lernstand oder zur KI.
internal sealed class ServerWerkstattFenster : Window
{
    readonly TextBox host = new() { Text = "127.0.0.1" };
    readonly TextBox port = new() { Text = "3306" };
    readonly TextBox user = new();
    readonly PasswordBox password = new();
    readonly TextBox schema = new();
    readonly TextBlock status = new() { Text = "Nicht verbunden", TextWrapping = TextWrapping.Wrap };
    readonly TextEditor sql = new() { ShowLineNumbers = true, FontSize = 15, FontFamily = new FontFamily("Consolas"),
        Background = Brushes.Black, Foreground = new SolidColorBrush(Color.FromRgb(158,158,158)),
        Text = "-- MariaDB / MySQL\nSHOW DATABASES;\n" };
    readonly TabControl results = new();
    readonly ListBox tables = new();
    readonly Button connect = new() { Content = "Verbinden" };
    readonly Button disconnect = new() { Content = "Trennen", IsEnabled = false };
    readonly Button run = new() { Content = "SQL ausführen", IsEnabled = false };
    readonly Button refresh = new() { Content = "Tabellen aktualisieren", IsEnabled = false };
    readonly Button diagram = new() { Content = "ER-Diagramm", IsEnabled = false };
    readonly Button startLocal = new() { Content = "Lokalen Server starten (Entwurf)" };
    MariaDbLocalSession local;
    readonly Button prepareRuntime = new() { Content = "MariaDB lokal herunterladen (Vorschau)" };
    readonly Button backup = new() { Content = "SQL-Sicherung" };
    readonly Button restore = new() { Content = "SQL wiederherstellen" };
    readonly Button cancel = new() { Content = "Abbrechen", IsEnabled = false };
    MySqlConnection connection;
    CancellationTokenSource operation;
    bool busy;
    bool kursAktiv;
    bool kursBestanden;
    int kursIndex;
    readonly Button kursStart = new() { Content = "MariaDB-Lernpfad: Datenbankaufbau" };
    readonly Button kursPruefen = new() { Content = "Aufgabe prüfen", Margin = new Thickness(0,8,0,4) };
    readonly Button kursWeiter = new() { Content = "Nächste Lektion", Margin = new Thickness(0,4,0,4) };
    readonly Button kursHinweis = new() { Content = "Hinweis", Margin = new Thickness(0,4,0,4) };
    readonly Button kursBeispiel = new() { Content = "Lösung anzeigen", Margin = new Thickness(0,4,0,4) };
    readonly TextBlock kursText = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White, FontSize = 14 };
    readonly TextBlock kursFeedback = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White, Margin = new Thickness(0,8,0,0) };
    readonly TextBlock kursHilfe = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White, Margin = new Thickness(0,4,0,0) };
    readonly ScrollViewer kursPanel = new() { Width = 320, Margin = new Thickness(10,0,0,0), Visibility = Visibility.Collapsed, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

    public ServerWerkstattFenster()
    {
        Title = "SQLLab · MariaDB / MySQL (Vorschau)";
        Width = 1080; Height = 750; MinWidth = 720; MinHeight = 500;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(35,39,43));
        Foreground = Brushes.White;
        SetEditorTheme(false);
        var root = new DockPanel { Margin = new Thickness(12) };
        var settings = new WrapPanel();
        AddField(settings, "Server", host, 145); AddField(settings, "Port", port, 75);
        AddField(settings, "Benutzer", user, 135); AddField(settings, "Passwort", password, 135);
        AddField(settings, "Datenbank (optional)", schema, 160);
        DockPanel.SetDock(settings, Dock.Top); root.Children.Add(settings);
        var actions = new WrapPanel { Margin = new Thickness(0,8,0,8) };
        foreach (var b in new[] { connect, disconnect, run, refresh, diagram, prepareRuntime, startLocal, kursStart, backup, restore, cancel })
        {
            b.Margin = new Thickness(0,0,6,4); b.Padding = new Thickness(9,5,9,5); actions.Children.Add(b);
        }
        var theme = new CheckBox { Content = "DBeaver hell", Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8,0,0,0) };
        theme.Checked += (_, _) => SetEditorTheme(true);
        theme.Unchecked += (_, _) => SetEditorTheme(false);
        actions.Children.Add(theme);
        DockPanel.SetDock(actions, Dock.Top); root.Children.Add(actions);
        status.Margin = new Thickness(0,0,0,8); DockPanel.SetDock(status, Dock.Bottom); root.Children.Add(status);
        var side = new DockPanel { Width = 200, Margin = new Thickness(0,0,10,0) };
        var title = new TextBlock { Text = "Tabellen der gewählten Datenbank", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,6) };
        DockPanel.SetDock(title, Dock.Top); side.Children.Add(title); side.Children.Add(tables);
        DockPanel.SetDock(side, Dock.Left); root.Children.Add(side);
        var kursStack = new StackPanel { Margin = new Thickness(6) };
        foreach (var item in new UIElement[] { kursText, kursPruefen, kursWeiter, kursHinweis, kursBeispiel, kursHilfe, kursFeedback })
            kursStack.Children.Add(item);
        kursPanel.Content = kursStack;
        DockPanel.SetDock(kursPanel, Dock.Right); root.Children.Add(kursPanel);
        kursStart.Click += async (_, _) => await StartKursAsync();
        kursPruefen.Click += async (_, _) => await Work(async ct =>
        {
            kursBestanden = false;
            try
            {
                kursBestanden = await MariaDbAufbauKurs.PruefenAsync(connection, kursIndex, ct);
                bool genieJetzt = MainWindow.genie.Melde(kursBestanden);
                kursFeedback.Text = (kursBestanden ? "Richtig! Der erwartete Datenbankzustand ist vorhanden." :
                    "Noch nicht richtig. Vergleiche die erwartete Struktur mit deinem Ergebnis.")
                    + (genieJetzt ? "\n✨ " + GenieSerie.Spruch + " ✨" : "");
            }
            catch (MySqlException ex) when (ex.Number is 1046 or 1049 or 1054 or 1146)
            {
                MainWindow.genie.Melde(false);
                kursFeedback.Text = "Noch nicht richtig: benötigte Datenbank, Tabelle oder Spalte fehlt.";
            }
        });
        kursWeiter.Click += (_, _) =>
        {
            if (!kursBestanden || kursIndex >= MariaDbAufbauKurs.Lektionen.Count - 1) return;
            kursIndex++; ZeigeKurslektion();
        };
        kursHinweis.Click += (_, _) => kursHilfe.Text = MariaDbAufbauKurs.Lektionen[kursIndex].Hinweis;
        kursBeispiel.Click += (_, _) => kursHilfe.Text = MariaDbAufbauKurs.Lektionen[kursIndex].Beispiel;
        var main = new Grid();
        main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(3, GridUnitType.Star) });
        main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(2, GridUnitType.Star) });
        main.Children.Add(sql);
        var splitter = new GridSplitter { Height = 6, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brushes.DimGray };
        Grid.SetRow(splitter, 1); main.Children.Add(splitter);
        Grid.SetRow(results, 2); main.Children.Add(results); root.Children.Add(main); Content = root;
        connect.Click += async (_, _) => await Work(ConnectAsync);
        disconnect.Click += async (_, _) => await Work(async ct => { await DisconnectAsync(); status.Text = "Nicht verbunden"; });
        run.Click += async (_, _) => await ExecuteConfirmed();
        refresh.Click += async (_, _) => await Work(async ct => await CatalogAsync(ct));
        diagram.Click += async (_, _) => await Work(async ct => {
            var catalog = await CatalogAsync(ct);
            if (catalog.Count == 0) { status.Text = "Keine Tabellen in der aktuell gewählten Datenbank."; return; }
            new ErDiagrammFenster(catalog) { Owner = this }.ShowDialog();
        });
        startLocal.Click += async (_, _) =>
        {
            if (MessageBox.Show(this, "Experimenteller lokaler MariaDB-Server. Nur Testdaten verwenden. Im Feld Datenbank den Namen eingeben, z. B. photoladen. Der Server wird ausschließlich auf 127.0.0.1:3307 gestartet, ohne XAMPP oder Windows-Dienst. Fortfahren?", "Lokaler Server – Entwicklungsentwurf", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            await Work(async ct =>
            {
                await DisconnectAsync();
                local = await MariaDbLocalSession.StartAsync(schema.Text.Trim(), ct);
                connection = local.Connection;
                host.Text = "127.0.0.1"; port.Text = "3307"; user.Text = "sqllab_local"; password.Clear();
                status.Text = "Lokaler MariaDB-Server – Entwicklungsentwurf";
                await CatalogAsync(ct);
            });
        };
        prepareRuntime.Click += async (_, _) =>
        {
            if (MessageBox.Show(this,
                "SQLLab lädt MariaDB Community Server " + MariaDbRuntimeDownload.Version +
                " (GPLv2) direkt von der MariaDB Foundation bzw. ihrem Downloadspiegel. Dabei werden IP-Adresse und technische Verbindungsdaten an den Downloadanbieter übermittelt. SQLLab sendet keine SQL-Daten oder Zugangsdaten. Die Hersteller-Lizenzdateien bleiben erhalten. Die Runtime wird lokal bereitgestellt, nicht automatisch gestartet. Fortfahren?",
                "Optionaler MariaDB-Download", MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            await Work(ct => MariaDbRuntimeDownload.PrepareAsync(new Progress<string>(message => status.Text = message), ct));
        };
        backup.Click += async (_, _) =>
        {
            var dialog = new Microsoft.Win32.SaveFileDialog { Filter = "SQL-Sicherung (*.sql)|*.sql", FileName = "sqllab-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".sql", OverwritePrompt = true };
            if (dialog.ShowDialog(this) != true) return;
            if (MessageBox.Show(this, "Die Sicherungsdatei enthält deine Tabellendaten im Klartext. Wähle einen vertrauenswürdigen Speicherort. Fortfahren?", "SQL-Sicherung", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            await Work(async ct => { await local.BackupAsync(dialog.FileName, ct); status.Text = "SQL-Sicherung gespeichert."; });
        };
        restore.Click += async (_, _) =>
        {
            var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "SQL-Sicherung (*.sql)|*.sql" };
            if (dialog.ShowDialog(this) != true) return;
            if (MessageBox.Show(this, "Nur eigene, vertrauenswürdige Sicherungen importieren. Die gewählte Datenbank muss leer sein. Bei einem Fehler kann ein Teil der Tabellen bereits importiert sein. Fortfahren?", "SQL-Wiederherstellung", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            await Work(async ct => { await local.RestoreAsync(dialog.FileName, ct); await CatalogAsync(ct); status.Text = "SQL-Sicherung wiederhergestellt."; });
        };
        cancel.Click += (_, _) => operation?.Cancel();
        sql.PreviewKeyDown += async (_, e) => {
            if (e.Key == System.Windows.Input.Key.F5 ||
                (e.Key == System.Windows.Input.Key.Enter && System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Control))
            { e.Handled = true; if (run.IsEnabled) await ExecuteConfirmed(); }
        };
        Closing += async (_, e) => {
            if (busy) { e.Cancel = true; operation?.Cancel(); status.Text = "Abbruch angefordert. Danach erneut schließen."; return; }
            if (local != null) { e.Cancel = true; await Work(async ct => await DisconnectAsync()); if (local == null && !status.Text.StartsWith("Fehler:")) Close(); }
        };
        Closed += (_, _) => { connection?.Dispose(); password.Clear(); };
        UpdateButtons();
    }

    async Task StartKursAsync()
    {
        if (busy || connection != null || !MariaDbRuntimeDownload.Prepared) return;
        if (MessageBox.Show(this, "Der Lernpfad verwendet ausschließlich eine lokale Übungsdatenbank namens " +
            MariaDbAufbauKurs.Schema + ". Vorhandene Übungsdaten werden nicht gelöscht; du kannst sie erneut prüfen. " +
            "Starte mit Lektion 1 und führe deine eigenen SQL-Befehle aus. Fortfahren?", "MariaDB-Lernpfad",
            MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        await Work(async ct =>
        {
            local = await MariaDbLocalSession.StartAsync(MariaDbAufbauKurs.Schema, ct, createSchema: false);
            connection = local.Connection;
            host.Text = "127.0.0.1"; port.Text = "3307"; user.Text = "sqllab_local"; password.Clear();
            schema.Text = MariaDbAufbauKurs.Schema;
            kursAktiv = true; kursIndex = 0;
            kursPanel.Visibility = Visibility.Visible;
            sql.Text = "-- Schreibe deinen SQL-Befehl hier.\n";
            status.Text = "Lokaler MariaDB-Lernpfad: noch keine Datenbank ausgewählt.";
            ZeigeKurslektion();
            await CatalogAsync(ct);
        });
    }

    void ZeigeKurslektion()
    {
        var lektion = MariaDbAufbauKurs.Lektionen[kursIndex];
        kursText.Text = $"DATENBANKAUFBAU · {kursIndex + 1}/{MariaDbAufbauKurs.Lektionen.Count}\n\n" +
            lektion.Titel + "\n\nWAS UND WARUM?\n" + lektion.Theorie +
            "\n\nDEINE AUFGABE\n" + lektion.Aufgabe + "\n\nERWARTETES ERGEBNIS\n" + lektion.Erwartet;
        kursBestanden = false; kursHilfe.Text = ""; kursFeedback.Text = "";
        kursWeiter.Content = "Nächste Lektion";
        UpdateButtons();
    }

    void SetEditorTheme(bool light)
    {
        // MariaDB: "…" ist eine Zeichenkette, in SQLite ein Name – die Farben kommen aus SqlSyntax.
        using var reader = XmlReader.Create(new StringReader(SqlSyntax.Xshd(light, sqlite: false)));
        sql.SyntaxHighlighting = HighlightingLoader.Load(reader, HighlightingManager.Instance);
        sql.Background = light ? Brushes.White : Brushes.Black;
        sql.Foreground = light ? Brushes.Black : new SolidColorBrush(Color.FromRgb(158,158,158));
    }

    static void AddField(Panel panel, string label, Control field, double width)
    {
        var stack = new StackPanel { Width = width, Margin = new Thickness(0,0,8,0) };
        stack.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0,0,0,3) });
        stack.Children.Add(field); panel.Children.Add(stack);
    }

    void UpdateButtons()
    {
        bool online = connection?.State == ConnectionState.Open;
        connect.IsEnabled = !busy && !online;
        disconnect.IsEnabled = !busy && connection != null;
        run.IsEnabled = refresh.IsEnabled = diagram.IsEnabled = !busy && online;
        cancel.IsEnabled = busy;
        prepareRuntime.IsEnabled = !busy && !online;
        startLocal.IsEnabled = !busy && !online && MariaDbRuntimeDownload.Prepared;
        backup.IsEnabled = restore.IsEnabled = !busy && online && local != null && !kursAktiv;
        kursStart.IsEnabled = !busy && connection == null && MariaDbRuntimeDownload.Prepared;
        kursPruefen.IsEnabled = !busy && online && kursAktiv;
        kursWeiter.IsEnabled = !busy && online && kursAktiv && kursBestanden && kursIndex < MariaDbAufbauKurs.Lektionen.Count - 1;
        if (kursAktiv && kursBestanden && kursIndex == MariaDbAufbauKurs.Lektionen.Count - 1)
            kursFeedback.Text = "Richtig! Gitarrenshop-Lernprojekt abgeschlossen. Öffne das ER-Diagramm, um die Beziehungen zu überprüfen.";
        host.IsEnabled = port.IsEnabled = user.IsEnabled = password.IsEnabled = schema.IsEnabled = !busy && !online;
    }

    async Task Work(Func<CancellationToken,Task> action)
    {
        if (busy) return;
        busy = true;
        using var cts = new CancellationTokenSource();
        operation = cts; UpdateButtons();
        try { await action(cts.Token); }
        catch (OperationCanceledException) { status.Text = "Vorgang abgebrochen."; }
        catch (Exception ex) { status.Text = "Fehler: " + ex.Message; }
        finally { operation = null; busy = false; UpdateButtons(); }
    }

    async Task ConnectAsync(CancellationToken ct)
    {
        if (!uint.TryParse(port.Text, out uint number) || number < 1 || number > 65535)
            throw new InvalidOperationException("Port muss zwischen 1 und 65535 liegen.");
        string server = host.Text.Trim();
        if (server.Length == 0 || user.Text.Trim().Length == 0)
            throw new InvalidOperationException("Server und Benutzer sind erforderlich.");
        await DisconnectAsync();
        bool loopback = server.Equals("localhost", StringComparison.OrdinalIgnoreCase) || server == "127.0.0.1" || server == "::1";
        var builder = new MySqlConnectionStringBuilder {
            Server = server, Port = number, UserID = user.Text.Trim(), Password = password.Password,
            Database = schema.Text.Trim(), ConnectionTimeout = 8, DefaultCommandTimeout = 30,
            Pooling = false, PersistSecurityInfo = false, AllowLoadLocalInfile = false,
            AllowUserVariables = true,
            SslMode = loopback ? MySqlSslMode.Preferred : MySqlSslMode.VerifyFull
        };
        var candidate = new MySqlConnection(builder.ConnectionString);
        try { await candidate.OpenAsync(ct); }
        catch { await candidate.DisposeAsync(); throw; }
        connection = candidate; password.Clear();
        status.Text = "Verbunden: " + server + ":" + number + " · " + connection.ServerVersion;
        await CatalogAsync(ct);
    }

    async Task DisconnectAsync()
    {
        if (local != null) { var old = local; local = null; connection = null; await old.DisposeAsync(); }
        else if (connection != null) { await connection.DisposeAsync(); connection = null; }
        tables.ItemsSource = null; results.Items.Clear();
        kursAktiv = false; kursBestanden = false; kursPanel.Visibility = Visibility.Collapsed;
    }

    async Task ExecuteConfirmed()
    {
        if (busy || connection?.State != ConnectionState.Open) return;
        string text = sql.SelectionLength > 0 ? sql.SelectedText : sql.Text;
        if (string.IsNullOrWhiteSpace(text)) return;
        // Auch CTEs, Prozeduren und mehrteilige Skripte können schreiben: keine unsichere Wortfilterung.
        if (MessageBox.Show(this, "Dieses SQL wird auf dem verbundenen Server ausgeführt und kann Daten verändern oder löschen. Fortfahren?",
            "Server-SQL bestätigen", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        await Work(async ct => {
            if (kursAktiv) { kursBestanden = false; kursFeedback.Text = ""; }
            results.Items.Clear();
            using var command = connection.CreateCommand();
            command.CommandText = text; command.CommandTimeout = 30;
            using (var reader = await command.ExecuteReaderAsync(ct))
            {
                int n = 0;
                do
                {
                    if (reader.FieldCount == 0) continue;
                    var table = new DataTable();
                    for (int i = 0; i < reader.FieldCount; i++) table.Columns.Add("C" + i, typeof(string));
                    int count = 0;
                    while (await reader.ReadAsync(ct))
                    {
                        if (count++ >= 1000) break;
                        var values = new object[reader.FieldCount];
                        for (int i = 0; i < values.Length; i++)
                            values[i] = reader.IsDBNull(i) ? "(NULL)" : Convert.ToString(reader.GetValue(i)) ?? "";
                        table.Rows.Add(values);
                    }
                    var grid = new DataGrid { IsReadOnly = true, AutoGenerateColumns = false, ItemsSource = table.DefaultView };
                    for (int i = 0; i < reader.FieldCount; i++)
                        grid.Columns.Add(new DataGridTextColumn { Header = reader.GetName(i), Binding = new System.Windows.Data.Binding("C" + i) });
                    results.Items.Add(new TabItem { Header = "Ergebnis " + (++n) + (count > 1000 ? " (max. 1000)" : ""), Content = grid });
                } while (await reader.NextResultAsync(ct));
                status.Text = "SQL abgeschlossen. Betroffene Zeilen: " + reader.RecordsAffected;
                if (results.Items.Count > 0) results.SelectedIndex = 0;
            }
            await CatalogAsync(ct);
        });
    }

    async Task<IReadOnlyList<SqlTabelleInfo>> CatalogAsync(CancellationToken ct)
    {
        var catalog = await MariaDbCatalog.ReadAsync(connection, ct);
        tables.ItemsSource = catalog.Select(t => t.Name).ToArray();
        return catalog;
    }
}
