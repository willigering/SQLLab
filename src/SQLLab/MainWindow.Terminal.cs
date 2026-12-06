using System.Windows;
using SQLLab.Engine;

namespace SQLLab;

public partial class MainWindow
{
    void TerminalAuswahl_Click(object sender, RoutedEventArgs e)
    {
        // SQL läuft in der App. Der Schalter bleibt nur, damit alte gespeicherte Einstellungen nicht stören.
        TerminalAuswahl.IsChecked = false;
        fortschritt.ExternesTerminal = false;
        fortschritt.Speichern();
    }

    Task ImTerminalAusfuehren(string code)
    {
        Status("SQL läuft direkt in SQLLab. Das Ergebnis erscheint unten als Tabelle.", "TextMittel");
        return Task.CompletedTask;
    }
}
