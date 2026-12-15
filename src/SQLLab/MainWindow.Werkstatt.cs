using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SQLLab.Engine;

namespace SQLLab;

public partial class MainWindow
{
    const string WerkstattStart = """
-- Datenbankwerkstatt
-- F5 führt den Text aus. Die Datei bleibt gespeichert, auch nach dem Beenden.
-- 1. Diese CREATE-Anweisung ausführen.
-- 2. Den Text durch INSERT INTO person (id, name) VALUES (1, 'Ada'); ersetzen und ausführen.
-- 3. Den Text durch SELECT name FROM person; ersetzen und ausführen.

CREATE TABLE person (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL
);
""";

    SqlMotor.DauerDatenbank werkstattDb;
    BlockingCollection<Action> werkstattJobs;
    bool werkstattDarfSchliessen;

    static string WerkstattDatei() => Path.Combine(Fortschritt.Ordner, "werkstatt.sqlite");

    void WerkstattThreadSicher()
    {
        if (werkstattJobs != null) return;
        werkstattJobs = new BlockingCollection<Action>();
        var thread = new Thread(() =>
        {
            foreach (var job in werkstattJobs.GetConsumingEnumerable())
            {
                try { job(); }
                catch { /* Der Auftrag meldet seinen eigenen Fehler. */ }
            }
            try { werkstattDb?.Dispose(); } catch { }
            werkstattDb = null;
        })
        { IsBackground = true, Name = "SQLLab-Werkstatt" };
        thread.Start();
    }

    Task<T> Werkstatt<T>(Func<SqlMotor.DauerDatenbank, T> arbeit)
    {
        WerkstattThreadSicher();
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        werkstattJobs.Add(() =>
        {
            try
            {
                werkstattDb ??= SqlMotor.DauerDatenbank.Oeffnen(WerkstattDatei());
                tcs.SetResult(arbeit(werkstattDb));
            }
            catch (Exception ex) { tcs.TrySetException(ex); }
        });
        return tcs.Task;
    }

    void SeiteWerkstatt()
    {
        PruefenKnopf.Visibility = Visibility.Collapsed;
        SetzeEditorKontext(WerkstattSchluessel(werkstattReiter), WerkstattStandard(werkstattReiter), Array.Empty<string>(), "Werkstatt · Abfrage " + werkstattReiter);
        SeitenKopf("Datenbankwerkstatt", "Hier bleibt die Datenbank erhalten. Der Lernmodus und seine Aufgaben starten weiterhin jedes Mal mit denselben Ausgangsdaten.", "\uE8F1");
        SeitenInhalt.Children.Add(Ui.Hinweis("So geht der erste Versuch", "Führe rechts die vorbereitete CREATE-Anweisung mit **F5** aus. Ersetze den Text danach durch ein INSERT und führe es aus. Ersetze ihn danach durch ein SELECT. Nach dem neuesten Start von SQLLab sind Tabelle und Zeilen noch da. Ein Rechtsklick auf eine Tabelle links öffnet Daten, Struktur, SQL und Löschen."));
        werkstattReiterLeiste = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
        WerkstattReiterZeichnen();
        SeitenInhalt.Children.Add(werkstattReiterLeiste);

        var aktionen = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
        aktionen.Children.Add(Ui.Knopf("Auf Anfang zurücksetzen", async (_, _) => await WerkstattZuruecksetzen(), false, "\uE72C"));
        aktionen.Children.Add(WerkstattKnopf("Sicherung schreiben", async (_, _) => await WerkstattSichern(), "\uE74E"));
        aktionen.Children.Add(WerkstattKnopf("SQL-Dump speichern", async (_, _) => await WerkstattDump(), "\uE7B8"));
        aktionen.Children.Add(WerkstattKnopf("SQLite-Datei übernehmen", async (_, _) => await WerkstattDateiUebernehmen(), "\uE8E5"));
        foreach (var (id, titel) in BeispielDatenbanken.MitNordwind)
        {
            string beispiel = id;
            string name = titel;
            var knopf = Ui.Knopf(name + " als Kopie", async (_, _) => await WerkstattBeispiel(beispiel, name), false, "\uE8B7");
            knopf.Margin = new Thickness(8, 0, 0, 8);
            aktionen.Children.Add(knopf);
        }
        aktionen.Children.Add(WerkstattKnopf("MariaDB / MySQL (Vorschau)", (_, _) =>
            new ServerWerkstattFenster { Owner = this }.ShowDialog(), "\uE8F1"));
        WerkstattLeiste(aktionen);
        SeitenInhalt.Children.Add(aktionen);
        SeitenInhalt.Children.Add(Ui.Text("Eine Kopie ist eine eigene Datei. Änderungen daran ändern die Aufgaben nicht. „Auf Anfang“ stellt den Stand her, der beim Anlegen oder beim letzten Kopieren gesichert wurde. F5 führt das ganze Skript aus. „Auswahl“ und „Aktuelle Anweisung“ (Strg+Enter) führen nur einen Teil aus.", 12, "TextGedimmt", rand: new Thickness(0, 12, 0, 0)));
        WerkstattVerlaufZeigen(SeitenInhalt);
        _ = WerkstattSchemaZeigen();
    }

    async Task WerkstattSchemaZeigen()
    {
        try
        {
            var schema = await Werkstatt(db => (db.Katalog(), db.TransaktionOffen));
            if (editorSchluessel != "werkstatt") return;
            SqlKontext.AusListe(schema.Item1.Tabellen, schema.Item1.Objekte);
            ZeichneSchema();
            WerkstattStatus(schema.Item2);
        }
        catch (Exception ex)
        {
            Status("Werkstatt konnte nicht geöffnet werden: " + ex.Message, "Rot");
        }
    }

    void WerkstattStatus(bool transaktion)
    {
        EditorKontext.Text = transaktion
            ? "Werkstatt · Transaktion offen, noch nicht endgültig"
            : "Werkstatt · Abfrage " + werkstattReiter + " · gespeichert";
        if (werkstattCommit != null) werkstattCommit.IsEnabled = transaktion;
        if (werkstattRollback != null) werkstattRollback.IsEnabled = transaktion;
    }

    async Task WerkstattZuruecksetzen()
    {
        var antwort = await DialogService.ShowAsync(
            "Werkstatt zurücksetzen",
            "Alle Änderungen seit dem Anfang werden ersetzt. Dieser Schritt lässt sich nicht rückgängig machen.",
            DialogKind.Warnung, "Zurücksetzen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        try
        {
            var schema = await Werkstatt(db =>
            {
                db.AufAnfang();
                return db.Katalog();
            });
            if (IstWerkstattEditor())
            {
                SqlKontext.AusListe(schema.Tabellen, schema.Objekte);
                ZeichneSchema();
                WerkstattStatus(false);
            }
            Status("Die Werkstatt steht wieder auf dem Anfang.", "Akzent");
        }
        catch (Exception ex)
        {
            Status("Zurücksetzen fehlgeschlagen: " + ex.Message, "Rot");
        }
    }

    async Task WerkstattBeispiel(string id, string titel)
    {
        var antwort = await DialogService.ShowAsync(
            titel + " als Kopie laden",
            "Der jetzige Inhalt der Werkstatt wird ersetzt. Die Aufgaben und die Beispieldaten im Lernmodus bleiben unverändert. Die Kopie wird der neue Anfang.",
            DialogKind.Warnung, "Ersetzen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        try
        {
            string sql = BeispielDatenbanken.Sql(id);
            var ergebnis = await Werkstatt(db =>
            {
                var lauf = db.InhaltErsetzen(sql);
                return (lauf.Ausgang, lauf.FehlerText, db.Katalog(), db.TransaktionOffen);
            });
            if (IstWerkstattEditor())
            {
                SqlKontext.AusListe(ergebnis.Item3.Tabellen, ergebnis.Item3.Objekte);
                ZeichneSchema();
                WerkstattStatus(ergebnis.Item4);
            }
            if (ergebnis.Item1 != Ausgang.Erfolg)
                Status("Die Kopie konnte nicht geladen werden: " + ergebnis.Item2, "Rot");
            else
                Status(titel + " liegt jetzt als eigene Kopie in der Werkstatt.", "Akzent");
        }
        catch (Exception ex)
        {
            Status("Die Kopie konnte nicht geladen werden: " + ex.Message, "Rot");
        }
    }

    static Button WerkstattKnopf(string text, RoutedEventHandler klick, string icon)
    {
        var knopf = Ui.Knopf(text, klick, false, icon);
        knopf.Margin = new Thickness(8, 0, 0, 8);
        return knopf;
    }

    async Task WerkstattSichern()
    {
        try
        {
            string pfad = await Werkstatt(db => db.SicherungSchreiben());
            Status("Sicherung geschrieben: " + pfad, "Akzent");
        }
        catch (Exception ex)
        {
            Status("Sicherung fehlgeschlagen: " + ex.Message, "Rot");
        }
    }

    async Task WerkstattDump()
    {
        var dlg = new SaveFileDialog
        {
            Filter = "SQL-Dateien (*.sql)|*.sql",
            FileName = "werkstatt.sql",
            Title = "Werkstatt als SQL speichern",
        };
        if (dlg.ShowDialog() != true) return;
        try
        {
            string sql = await Werkstatt(db => db.AlsSql());
            File.WriteAllText(dlg.FileName, sql, new UTF8Encoding(false));
            Status("SQL-Dump gespeichert. Die Werkstatt selbst bleibt unverändert.", "Akzent");
        }
        catch (Exception ex)
        {
            Status("Der Dump konnte nicht gespeichert werden: " + ex.Message, "Rot");
        }
    }

    async Task WerkstattDateiUebernehmen()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "SQLite (*.sqlite;*.sqlite3;*.db)|*.sqlite;*.sqlite3;*.db|Alle Dateien (*.*)|*.*",
            Title = "SQLite-Datei übernehmen",
        };
        if (dlg.ShowDialog() != true) return;
        var antwort = await DialogService.ShowAsync(
            "Datei übernehmen",
            "Der jetzige Inhalt der Werkstatt wird durch diese Datei ersetzt. Die gewählte Datei selbst bleibt unverändert.",
            DialogKind.Warnung, "Übernehmen", cancelText: "Abbrechen");
        if (antwort != DialogAntwort.Primaer) return;
        try
        {
            string datei = dlg.FileName;
            var katalog = await Werkstatt(db =>
            {
                db.DateiUebernehmen(datei);
                return db.Katalog();
            });
            if (IstWerkstattEditor())
            {
                SqlKontext.AusListe(katalog.Tabellen, katalog.Objekte);
                ZeichneSchema();
                WerkstattStatus(false);
            }
            Status("Die Datei liegt jetzt in der Werkstatt. Die Quelle blieb unverändert.", "Akzent");
        }
        catch (Exception ex)
        {
            Status("Übernehmen fehlgeschlagen: " + ex.Message, "Rot");
        }
    }

    /// <summary>true = Schließen fortsetzen. false = der Handler hat das Schließen abgebrochen und fragt nach.</summary>
    bool WerkstattSchliessenPruefen()
    {
        if (werkstattJobs == null || werkstattDarfSchliessen) return true;
        bool offen;
        try { offen = Werkstatt(db => db.TransaktionOffen).GetAwaiter().GetResult(); }
        catch { return true; }
        if (!offen) return true;
        _ = WerkstattSchliessFrage();
        return false;
    }

    async Task WerkstattSchliessFrage()
    {
        var antwort = await DialogService.ShowAsync(
            "Transaktion ist noch offen",
            "In der Datenbankwerkstatt sind Änderungen noch nicht mit COMMIT gespeichert. Speichern übernimmt sie dauerhaft. Verwerfen macht sie mit ROLLBACK rückgängig.",
            DialogKind.Frage, "Speichern", "Verwerfen", cancelText: "Abbrechen");
        if (antwort == DialogAntwort.Abgebrochen) return;
        try
        {
            await Werkstatt(db =>
            {
                db.Ausfuehren(antwort == DialogAntwort.Primaer ? "COMMIT" : "ROLLBACK", CancellationToken.None, TimeSpan.FromSeconds(5));
                return 0;
            });
        }
        catch (Exception ex)
        {
            Status("Die Transaktion konnte nicht abgeschlossen werden: " + ex.Message, "Rot");
            return;
        }
        werkstattDarfSchliessen = true;
        Close();
    }

    void WerkstattBeenden() => werkstattJobs?.CompleteAdding();

    static Laufergebnis WerkstattLauf(SqlMotor.SqlLauf lauf, TimeSpan dauer, int? fehlerZeile = null) => new()
    {
        Ausgang = lauf.Ausgang,
        Ausgabe = lauf.Ausgabe,
        Kurz = lauf.Kurz,
        Tabelle = lauf.Tabelle,
        FehlerText = lauf.FehlerText,
        FehlerTyp = lauf.FehlerTyp,
        FehlerZeile = fehlerZeile ?? lauf.FehlerZeile,
        Tipp = lauf.Tipp,
        ProbeFehler = lauf.ProbeFehler,
        Meldungen = lauf.Meldungen,
        Dauer = dauer,
    };
}
