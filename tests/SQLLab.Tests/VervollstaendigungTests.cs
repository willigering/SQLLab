using SQLLab.Engine;
using Xunit;

namespace SQLLab.Tests;

/// <summary>Vorschläge aus SQL-Wörtern, dem geladenen Schema und den Kürzeln. Kein externer Sprachdienst.</summary>
public class VervollstaendigungTests
{
    public VervollstaendigungTests() => SqlKontext.Setzen("schule");

    [Fact]
    public async Task Woerter_Tabellen_und_Spalten()
    {
        var liste = await Vervollstaendigung.Standard.VorschlaegeAsync("SE", 2);
        Assert.NotNull(liste);
        var namen = liste!.Filtern("SE").Sichtbar.Select(v => v.FilterText).ToList();
        Assert.Contains("SELECT", namen);
        Assert.Contains("schueler", liste.Vorschlaege.Select(v => v.FilterText));
        Assert.Contains("vorname", liste.Vorschlaege.Select(v => v.FilterText));
    }

    [Fact]
    public async Task Nichts_im_Kommentar_oder_in_einem_Text()
    {
        Assert.Null(await Vervollstaendigung.Standard.VorschlaegeAsync("-- SE", 5));
        Assert.Null(await Vervollstaendigung.Standard.VorschlaegeAsync("SELECT 'SE", 10));
    }

    [Fact]
    public void Ausschnitt_sel_baut_eine_Abfrage()
    {
        var ausschnitt = Codeausschnitte.Finde("sel");
        Assert.NotNull(ausschnitt);
        var (text, _, _) = ausschnitt!.Erweitere();
        Assert.Contains("SELECT", text);
        Assert.Contains("FROM", text);
        Assert.Null(Codeausschnitte.Finde("cl"));
    }

    [Fact]
    public async Task Beschreibung_nennt_die_Tabelle()
    {
        var liste = await Vervollstaendigung.Standard.VorschlaegeAsync("", 0);
        var v = liste!.Vorschlaege.Single(x => x.FilterText == "schueler");
        var text = await v.BeschreibungAsync();
        Assert.Contains("Tabelle", text);
        Assert.Contains("schueler", text);
    }
}
