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
        foreach (var b in new[] { connect, disconnect, run, refresh, diagram, prepareRuntime, startLocal, backup, restore, cancel })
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

    void SetEditorTheme(bool light)
    {
        string resource = light ? "SQLLab.SqlHell.xshd" : "SQLLab.SqlDunkel.xshd";
        using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream(resource);
        using var reader = XmlReader.Create(stream);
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
        backup.IsEnabled = restore.IsEnabled = !busy && online && local != null;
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
        var catalog = new Dictionary<string,List<SqlSpalte>>(StringComparer.Ordinal);
        using var command = connection.CreateCommand();
        // Nur echte, einspaltige Schlüssel im gewählten Schema; zusammengesetzte Beziehungen
        // werden nicht fälschlich als unabhängige 1:1-Beziehungen dargestellt.
        command.CommandText = """
            SELECT c.TABLE_NAME,c.COLUMN_NAME,c.COLUMN_TYPE,c.IS_NULLABLE,
                (c.COLUMN_KEY='PRI') AS is_pk,
                (SELECT CONCAT(k.REFERENCED_TABLE_NAME,'.',k.REFERENCED_COLUMN_NAME)
                 FROM information_schema.KEY_COLUMN_USAGE k
                 WHERE k.TABLE_SCHEMA=c.TABLE_SCHEMA AND k.TABLE_NAME=c.TABLE_NAME
                   AND k.COLUMN_NAME=c.COLUMN_NAME AND k.REFERENCED_TABLE_SCHEMA=c.TABLE_SCHEMA
                   AND k.REFERENCED_TABLE_NAME IS NOT NULL
                   AND (SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE q
                        WHERE q.CONSTRAINT_SCHEMA=k.CONSTRAINT_SCHEMA AND q.TABLE_NAME=k.TABLE_NAME
                          AND q.CONSTRAINT_NAME=k.CONSTRAINT_NAME)=1
                 ORDER BY k.CONSTRAINT_NAME LIMIT 1) AS ref,
                (SELECT COUNT(*) FROM information_schema.STATISTICS s
                 WHERE s.TABLE_SCHEMA=c.TABLE_SCHEMA AND s.TABLE_NAME=c.TABLE_NAME
                   AND s.COLUMN_NAME=c.COLUMN_NAME AND s.NON_UNIQUE=0
                   AND (SELECT COUNT(*) FROM information_schema.STATISTICS x
                        WHERE x.TABLE_SCHEMA=s.TABLE_SCHEMA AND x.TABLE_NAME=s.TABLE_NAME
                          AND x.INDEX_NAME=s.INDEX_NAME)=1)>0 AS is_unique
            FROM information_schema.COLUMNS c
            JOIN information_schema.TABLES t ON t.TABLE_SCHEMA=c.TABLE_SCHEMA AND t.TABLE_NAME=c.TABLE_NAME
            WHERE c.TABLE_SCHEMA=DATABASE() AND t.TABLE_TYPE='BASE TABLE'
            ORDER BY c.TABLE_NAME,c.ORDINAL_POSITION
            """;
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            string table = reader.GetString(0);
            if (!catalog.TryGetValue(table, out var columns)) catalog[table] = columns = new();
            bool pk = reader.GetBoolean(4), unique = reader.GetBoolean(6);
            columns.Add(new SqlSpalte(reader.GetString(1), reader.GetString(2), reader.GetString(3) == "NO",
                pk, reader.IsDBNull(5) || (pk && !unique) ? null : reader.GetString(5), unique));
        }
        tables.ItemsSource = catalog.Keys.ToArray();
        return catalog.Select(k => new SqlTabelleInfo(k.Key,k.Value)).ToArray();
    }
}
