using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using GeringDigital.Chiquita;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>Cheatcode „chiquita“ in der Konsole: verbindet den Code-Chat mit Editor und Ausgabe.</summary>
public partial class MainWindow
{
    void ChiquitaEinrichten() => ChiquitaChat.Anbinden(AusgabeFlaeche, ChiquitaLesen, ChiquitaUebernehmen);

    ChiquitaKontext ChiquitaLesen()
    {
        AusgabeFlush();
        var konsole = new StringBuilder(AusgabeBox.Text);
        var fehler = new StringBuilder();
        ChiquitaTexte(FehlerListe, fehler);
        if (fehler.Length > 0) konsole.Append("\n--- Fehlerliste ---\n").Append(fehler);
        if (ErgebnisGitter.Visibility == Visibility.Visible && letzteTabelle is { HatSpalten: true } tabelle)
        {
            konsole.Append("\n--- Ergebnistabelle (").Append(tabelle.Zeilen.Count).Append(" Zeilen) ---\n");
            konsole.AppendLine(string.Join(" | ", tabelle.Spalten));
            // Nur die ersten Zeilen, sonst verdrängt eine große Tabelle alles andere.
            foreach (var zeile in tabelle.Zeilen.Take(40)) konsole.AppendLine(string.Join(" | ", zeile.Select(w => w ?? "NULL")));
        }
        var aufgabe = aktuelleAufgabe?.Id == editorSchluessel ? aktuelleAufgabe
            : freieAufgabe?.Id == editorSchluessel ? freieAufgabe : null;
        string zusatz = "Editor: " + EditorKontext.Text;
        if (aufgabe != null) zusatz += "\nAufgabe: " + aufgabe.Aufgabentext;
        var schema = SqlKontext.Schema.Select(t => t.Sql ?? t.Name);
        zusatz += "\nDialekt: SQLite\nTabellen:\n" + string.Join("\n", schema);
        return new ChiquitaKontext("SQLLab", Editor.Text, konsole.ToString(), zusatz);
    }

    static void ChiquitaTexte(DependencyObject o, StringBuilder ziel)
    {
        if (o is TextBlock t)
        {
            string text = new System.Windows.Documents.TextRange(t.ContentStart, t.ContentEnd).Text;
            if (!string.IsNullOrWhiteSpace(text)) ziel.AppendLine(text);
        }
        else if (o is TextBox b) ziel.AppendLine(b.Text);
        else
            foreach (var kind in LogicalTreeHelper.GetChildren(o).OfType<DependencyObject>()) ChiquitaTexte(kind, ziel);
    }

    /// <summary>Ersetzt den Editorinhalt so, dass Strg+Z ihn zurückholt.</summary>
    void ChiquitaUebernehmen(string code) => Editor.Document.Text = code.Replace("\n", Environment.NewLine);
}
