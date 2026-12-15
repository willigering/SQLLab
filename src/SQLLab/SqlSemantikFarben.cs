using System.Windows.Media;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Rendering;
using SQLLab.Engine;

namespace SQLLab;

/// <summary>
/// Färbt im SQL-Editor Tabellen, Aliase und Spalten wie die semantische Hervorhebung in DBeaver (dunkles Thema).
/// Die Namen kommen aus dem Schema der gewählten Datenbank; die Suche selbst steht in <see cref="SqlFaerbung"/>.
/// </summary>
sealed class SqlSemantikFarben : DocumentColorizingTransformer
{
    const int MaxZeichen = 200_000;
    readonly TextEditor editor;
    readonly Brush tabelle = Pinsel(SqlSyntax.Dunkel.Tabelle);
    readonly Brush spalte = Pinsel(SqlSyntax.Dunkel.Spalte);
    IReadOnlyList<SqlTreffer> treffer = Array.Empty<SqlTreffer>();
    IReadOnlyList<SqlTabelleInfo> schema;
    ITextSourceVersion version;

    public SqlSemantikFarben(TextEditor editor)
    {
        this.editor = editor;
        editor.TextArea.TextView.LineTransformers.Add(this);
    }

    static Brush Pinsel(string hex)
    {
        var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        b.Freeze();
        return b;
    }

    /// <summary>Beim Wechsel der Datenbank: alles neu berechnen und zeichnen.</summary>
    public void Neuzeichnen()
    {
        schema = null;
        editor.TextArea.TextView.Redraw();
    }

    protected override void ColorizeLine(DocumentLine line)
    {
        var doc = CurrentContext.Document;
        if (doc.TextLength > MaxZeichen) return;
        var aktuell = SqlKontext.Schema;
        var v = doc.Version;
        if (!ReferenceEquals(schema, aktuell) || version == null || v == null
            || !version.BelongsToSameDocumentAs(v) || version.CompareAge(v) != 0)
        {
            treffer = SqlFaerbung.Analysieren(doc.Text, aktuell);
            schema = aktuell;
            version = v;
        }
        int von = line.Offset, bis = line.EndOffset;
        foreach (var t in treffer)
        {
            if (t.Start >= bis) break;
            if (t.Start + t.Laenge <= von) continue;
            var pinsel = t.Art is SqlBezeichnerArt.Tabelle or SqlBezeichnerArt.Alias ? tabelle : spalte;
            ChangeLinePart(Math.Max(t.Start, von), Math.Min(t.Start + t.Laenge, bis),
                e => e.TextRunProperties.SetForegroundBrush(pinsel));
        }
    }
}
