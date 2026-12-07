# Lektion l33 – Datentypen und Umwandlung (steht im Lernpfad nach l05, ID bleibt fest).
from baukasten import c, Q, A, T, lektion, begriff

GLOSSARY = [
    begriff("CAST", "Wandelt einen Wert in einen anderen Datentyp um.", "CAST('42' AS INTEGER)"),
    begriff("typeof", "Nennt den Datentyp eines Werts in SQLite.", "typeof(3.5)"),
    begriff("CASE", "Fallunterscheidung innerhalb einer Abfrage.", "CASE WHEN x > 0 THEN 'ja' ELSE 'nein' END"),
]

LESSONS = [
    lektion(
        "l33",
        "Datentypen und Umwandlung",
        1,
        "Zahlen, Texte und Daten verhalten sich verschieden. Du wandelst sie gezielt um.",
        "",
        c("""
            SELECT vorname, CAST(strftime('%Y', geburt) AS INTEGER) AS jahr
            FROM schueler
        """),
        "SQLite meldet bei unpassendem Text keinen Fehler, sondern rechnet mit 0. Prüfe deine Daten.",
        [
            Q("Was ergibt CAST(3.9 AS INTEGER)?", ["4", "3", "3.9", "einen Fehler"], 1, "CAST schneidet die Nachkommastellen ab."),
            Q("Was ergibt 7 / 2 in SQLite?", ["3.5", "3", "4", "NULL"], 1, "Zwei ganze Zahlen ergeben eine ganze Zahl."),
            Q("Was ergibt CAST('abc' AS INTEGER) in SQLite?", ["NULL", "einen Fehler", "0", "'abc'"], 2, "Ohne Ziffern am Anfang entsteht 0."),
        ],
        [
            A("Genauer Anteil", "Zeige zu jedem Artikel den Namen und den halben Preis mit Nachkommastellen in der Spalte halb.",
              "SELECT name, preis / 2.0 AS halb FROM artikel",
              "Zwei ganze Zahlen liefern wieder eine ganze Zahl. Eine Seite muss eine Kommazahl sein.", "shop",
              alt=["SELECT name, CAST(preis AS REAL) / 2 AS halb FROM artikel"],
              falsch=["SELECT name, preis / 2 AS halb FROM artikel", "SELECT name, CAST(preis / 2 AS REAL) AS halb FROM artikel"]),
            A("Etikett", "Zeige je Artikel in der Spalte etikett den Namen, einen Doppelpunkt mit Leerzeichen, den Preis und danach „ Euro“.",
              "SELECT name || ': ' || preis || ' Euro' AS etikett FROM artikel",
              "Verbinde die Teile zu einem einzigen Text.", "shop",
              alt=["SELECT name || ': ' || CAST(preis AS TEXT) || ' Euro' AS etikett FROM artikel"],
              falsch=["SELECT name || preis || ' Euro' AS etikett FROM artikel"]),
            A("Geburtsjahr als Zahl", "Zeige Vorname und Geburtsjahr (Spalte jahr) als ganze Zahl.",
              "SELECT vorname, CAST(strftime('%Y', geburt) AS INTEGER) AS jahr FROM schueler",
              "Das Datum steht als Text da. Schneide das Jahr heraus und mach daraus eine Zahl.", "schule",
              alt=["SELECT vorname, CAST(substr(geburt, 1, 4) AS INTEGER) AS jahr FROM schueler"],
              falsch=["SELECT vorname, geburt AS jahr FROM schueler"]),
            A("Deutsches Datum", "Zeige zu jeder Bestellung die Nummer und das Datum in der Form Tag.Monat.Jahr (Spalte tag).",
              "SELECT id, strftime('%d.%m.%Y', datum) AS tag FROM bestellung",
              "Es gibt eine Funktion, die ein Datum nach einer Vorlage neu zusammensetzt.", "shop",
              alt=["SELECT id, substr(datum, 9, 2) || '.' || substr(datum, 6, 2) || '.' || substr(datum, 1, 4) AS tag FROM bestellung"],
              falsch=["SELECT id, datum AS tag FROM bestellung"]),
            A("Gerundeter Wert", "Zeige je Artikel den Namen und ein Drittel des Preises, auf zwei Nachkommastellen gerundet (Spalte drittel).",
              "SELECT name, round(preis / 3.0, 2) AS drittel FROM artikel",
              "Erst mit Nachkommastellen teilen, danach runden.", "shop",
              alt=["SELECT name, round(CAST(preis AS REAL) / 3, 2) AS drittel FROM artikel"],
              falsch=["SELECT name, round(preis / 3, 2) AS drittel FROM artikel"]),
            A("Urteil", "Zeige schueler_id, punkte und in der Spalte urteil den Text „bestanden“ ab 10 Punkten, sonst „offen“.",
              "SELECT schueler_id, punkte, CASE WHEN punkte >= 10 THEN 'bestanden' ELSE 'offen' END AS urteil FROM note",
              "Eine Fallunterscheidung liefert je Zeile einen von zwei Texten.", "schule",
              alt=["SELECT schueler_id, punkte, iif(punkte >= 10, 'bestanden', 'offen') AS urteil FROM note"],
              falsch=["SELECT schueler_id, punkte, CASE WHEN punkte > 10 THEN 'bestanden' ELSE 'offen' END AS urteil FROM note"]),
            A("Fehlende Angabe", "Zeige jeden Titel und das Jahr der Rückgabe in der Spalte rueckgabe. Noch offene Ausleihen zeigen den Text „offen“.",
              "SELECT buch.titel, COALESCE(strftime('%Y', ausleihe.bis), 'offen') AS rueckgabe FROM ausleihe JOIN buch ON buch.id = ausleihe.buch_id",
              "Verbinde Ausleihe und Buch. Für leere Felder gibt es einen Ersatzwert.", "bibliothek",
              alt=["SELECT b.titel, CASE WHEN a.bis IS NULL THEN 'offen' ELSE substr(a.bis, 1, 4) END AS rueckgabe FROM ausleihe a, buch b WHERE b.id = a.buch_id"],
              falsch=["SELECT buch.titel, strftime('%Y', ausleihe.bis) AS rueckgabe FROM ausleihe JOIN buch ON buch.id = ausleihe.buch_id"]),
            A("Zahlen richtig ordnen", "In der Tabelle raum_text steht die Nummer als Text. Zeige die Nummern so geordnet, wie man Zahlen ordnet.",
              "SELECT nummer FROM raum_text ORDER BY CAST(nummer AS INTEGER)",
              "Als Text kommt 10 vor 9. Sortiere nach dem Zahlenwert.",
              "CREATE TABLE raum_text (nummer TEXT);\nINSERT INTO raum_text VALUES ('9'), ('10'), ('2'), ('21');",
              alt=["SELECT nummer FROM raum_text ORDER BY nummer + 0"],
              falsch=["SELECT nummer FROM raum_text ORDER BY nummer"]),
        ],
        "schule",
    )
]
