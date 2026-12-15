# Stufe 3 – Verbinden (l12–l16)
from baukasten import c, Q, A, T, lektion, begriff

LESSONS = []
GLOSSARY = []


def _sql(text):
    return c(text)


LESSONS.append(lektion(
    "l12", "Zusammengehörige Zeilen", 3,
    "Was zusammengehört, steht oft in zwei Tabellen. Du legst die passenden Zeilen nebeneinander.",
    """
## Zwei Tabellen, eine Zeile
In `schueler` steht der Klassenname nicht. Dort steht nur `klasse_id`, eine Nummer. Der Name steht in `klasse`. Eine **innere Verbindung** legt Zeilen nebeneinander, die zusammengehören.

```sql
SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
FROM schueler
JOIN klasse ON schueler.klasse_id = klasse.id
```

- `FROM schueler` ist die erste Tabelle.
- `JOIN klasse` holt die zweite dazu.
- `ON` sagt, wann zwei Zeilen ein Paar sind. Hier ist `klasse_id` dieselbe Nummer wie `klasse.id`.
- `AS klassenname` setzt nur die Überschrift. Der Inhalt bleibt der Name aus `klasse`.

`JOIN` und `INNER JOIN` sind dasselbe. Ohne das Wort `INNER` ist die Verbindung trotzdem inner.

## Nur Paare
Lena hat `klasse_id` 1. In `klasse` heißt die Zeile mit `id` 1 „7a“. Daraus wird eine Ergebniszeile: Lena, Berg, 7a.

Noel hat in `klasse_id` kein Feld gefüllt. Es gibt keine Klasse, die dazu passt. Die innere Verbindung wirft Noel weg. Es bleiben sechs Schüler.

Dieselbe Regel gilt überall: das Buch ohne Autor fällt weg, der Spieler ohne Verein fällt weg. Eine Zeile ohne Partner auf der anderen Seite kommt nicht ins Ergebnis.

## Eigene Spaltennamen
Oft heißen zwei Spalten gleich, zum Beispiel `schueler` hat keinen `name`, aber `spieler.name` und `verein.name` schon. Schreib den Tabellennamen davor: `verein.name`. In der Ausgabe brauchst du eine eigene Überschrift, sonst heißen beide Spalten `name`.

```sql
SELECT spieler.name AS spielername, verein.name AS vereinsname
FROM spieler
JOIN verein ON spieler.verein_id = verein.id
```

## Kurznamen
`FROM schueler AS s` gibt der Tabelle in dieser Abfrage den Kurznamen `s`. Danach schreibst du `s.vorname`. Das Ergebnis bleibt gleich, wenn die Überschriften gleich bleiben. `AS` vor dem Kurznamen darfst du weglassen. `FROM schueler s` ist dasselbe.

## Was oft schiefgeht
- Nur eine Tabelle lesen. Dann fehlt der Name aus der anderen Tabelle, oder du zeigst die nackte Nummer.
- Die Bedingung verdrehen, zum Beispiel das Spiel an den Gastverein hängen und den Namen trotzdem Heimname nennen.
- `LEFT JOIN` nehmen. Dann bleibt Noel mit einem leeren Klassennamen dabei. Das will diese Lektion nicht.
""",
    c("""
    SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
    FROM schueler
    JOIN klasse ON schueler.klasse_id = klasse.id
    """),
    "In MySQL und MariaDB schreibt man diese innere Verbindung genauso mit JOIN und ON.",
    [
        Q("Was liefert eine innere Verbindung?", [
            "nur Zeilen mit Partner auf beiden Seiten",
            "alle Zeilen der linken Tabelle, Lücken rechts",
            "alle Zeilen beider Tabellen untereinander",
            "immer genau eine Zeile",
        ], 0, "Ohne Partner fällt die Zeile weg."),
        Q("Noel hat keine Klasse. Was zeigt JOIN von Schüler und Klasse?", [
            "Noel mit leerem Klassennamen",
            "Noel nicht",
            "nur Noel",
            "einen Fehler, weil das Feld leer ist",
        ], 1, "Eine innere Verbindung behält nur Paare, Noel hat keinen Partner."),
        Q("Wozu steht AS klassenname hinter klasse.name?", [
            "Die Klasse wird in der Tabelle umbenannt",
            "Die Ausgabespalte bekommt diese Überschrift",
            "Sonst kommt keine Zeile",
            "Damit Noel mitkommt",
        ], 1, "AS ändert nur die Überschrift der Ausgabe, nicht den gespeicherten Namen."),
        Q("Was ist ein Tabellenalias?", [
            "ein Kurzname für eine Tabelle in dieser Abfrage",
            "eine zweite Datei auf der Festplatte",
            "ein leeres Feld",
            "die Summe einer Spalte",
        ], 0, "FROM schueler AS s lässt dich danach s.vorname schreiben."),
    ],
    [
        A(
            "Schüler und Klasse",
            "Zeige Vorname, Nachname und Klassenname, zusammen mit der passenden Klasse. Nur Zeilen, die auf beiden Seiten einen Partner haben. Noel hat keine Klasse und fällt weg. Sechs Zeilen. Die Spalten heißen vorname, nachname und klassenname.",
            _sql("""
            SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
            FROM schueler
            JOIN klasse ON schueler.klasse_id = klasse.id
            """),
            "Nur Schüler mit Klasse. Der Klassenname steht neben Vorname und Nachname.",
            "schule",
            alt=(_sql("""
            SELECT s.vorname, s.nachname, k.name AS klassenname
            FROM schueler AS s
            INNER JOIN klasse AS k ON s.klasse_id = k.id
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
            FROM schueler
            LEFT JOIN klasse ON schueler.klasse_id = klasse.id
            """),),
        ),
        A(
            "Buch und Autor",
            "Zeige Titel und Autorname, zusammen mit dem passenden Autor. Das Buch ohne Autor fällt weg. Die Spalten heißen titel und autorname.",
            _sql("""
            SELECT buch.titel, autor.name AS autorname
            FROM buch
            JOIN autor ON buch.autor_id = autor.id
            """),
            "Nur Bücher, zu denen es einen Autor gibt. Der Name steht neben dem Titel.",
            "bibliothek",
            alt=(_sql("""
            SELECT b.titel, a.name AS autorname
            FROM buch AS b
            INNER JOIN autor AS a ON b.autor_id = a.id
            """),),
            falsch=(_sql("""
            SELECT buch.titel, autor.name AS autorname
            FROM buch
            LEFT JOIN autor ON buch.autor_id = autor.id
            """),),
        ),
        A(
            "Position und Artikel",
            "Zeige zu jeder Bestellposition die Bestellung, den Artikelnamen und die Menge, zusammen mit dem passenden Artikel. Die Spalten heißen bestellung_id, artikelname und menge.",
            _sql("""
            SELECT position.bestellung_id, artikel.name AS artikelname, position.menge
            FROM position
            JOIN artikel ON position.artikel_id = artikel.id
            """),
            "Neben der Menge steht der Name des Artikels, nicht die nackte Nummer.",
            "shop",
            alt=(_sql("""
            SELECT p.bestellung_id, a.name AS artikelname, p.menge
            FROM position AS p
            INNER JOIN artikel AS a ON p.artikel_id = a.id
            """),),
            falsch=(_sql("""
            SELECT bestellung_id, artikel_id AS artikelname, menge
            FROM position
            """),),
        ),
        A(
            "Bestellung und Kunde",
            "Zeige Datum und Kundenname, zusammen mit dem passenden Kunden. Die Spalten heißen datum und kundenname.",
            _sql("""
            SELECT bestellung.datum, kunde.name AS kundenname
            FROM bestellung
            JOIN kunde ON bestellung.kunde_id = kunde.id
            """),
            "Neben dem Datum steht der Name des Kunden, nicht die Kundennummer.",
            "shop",
            alt=(_sql("""
            SELECT b.datum, k.name AS kundenname
            FROM bestellung AS b
            INNER JOIN kunde AS k ON b.kunde_id = k.id
            """),),
            falsch=(_sql("""
            SELECT datum, kunde_id AS kundenname
            FROM bestellung
            """),),
        ),
        A(
            "Spieler und Verein",
            "Zeige Spielername und Vereinsname, zusammen mit dem passenden Verein. Tim hat keinen Verein und fällt weg. Die Spalten heißen spielername und vereinsname.",
            _sql("""
            SELECT spieler.name AS spielername, verein.name AS vereinsname
            FROM spieler
            JOIN verein ON spieler.verein_id = verein.id
            """),
            "Nur Spieler mit Verein. Beide Namen brauchen eine eigene Überschrift.",
            "fussball",
            alt=(_sql("""
            SELECT s.name AS spielername, v.name AS vereinsname
            FROM spieler AS s
            INNER JOIN verein AS v ON s.verein_id = v.id
            """),),
            falsch=(_sql("""
            SELECT spieler.name AS spielername, verein.name AS vereinsname
            FROM spieler
            LEFT JOIN verein ON spieler.verein_id = verein.id
            """),),
        ),
        A(
            "Spiel und Heimverein",
            "Zeige Datum, den Namen des Heimvereins, die Heimtore und die Gasttore, zusammen mit dem passenden Heimverein. Die Spalten heißen datum, heimname, heim_tore und gast_tore.",
            _sql("""
            SELECT spiel.datum, verein.name AS heimname, spiel.heim_tore, spiel.gast_tore
            FROM spiel
            JOIN verein ON spiel.heim_id = verein.id
            """),
            "Der Name gehört zum Heimverein, nicht zum Gast.",
            "fussball",
            alt=(_sql("""
            SELECT s.datum, v.name AS heimname, s.heim_tore, s.gast_tore
            FROM spiel AS s
            INNER JOIN verein AS v ON s.heim_id = v.id
            """),),
            falsch=(_sql("""
            SELECT datum, gast_id AS heimname, heim_tore, gast_tore
            FROM spiel
            """),),
        ),
        A(
            "Note und Fach",
            "Zeige die Schüler-Nummer, den Fachnamen und die Punkte, zusammen mit dem passenden Fach. Die Spalten heißen schueler_id, fachname und punkte.",
            _sql("""
            SELECT note.schueler_id, fach.name AS fachname, note.punkte
            FROM note
            JOIN fach ON note.fach_id = fach.id
            """),
            "Neben den Punkten steht der Name des Fachs, nicht die Fachnummer.",
            "schule",
            alt=(_sql("""
            SELECT n.schueler_id, f.name AS fachname, n.punkte
            FROM note AS n
            INNER JOIN fach AS f ON n.fach_id = f.id
            """),),
            falsch=(_sql("""
            SELECT schueler_id, fach_id AS fachname, punkte
            FROM note
            """),),
        ),
        A(
            "Note und Vorname",
            "Zeige den Vornamen und die Punkte, zusammen mit dem passenden Schüler. Nur Noten. Wer keine Note hat, kommt nicht vor. Die Spalten heißen vorname und punkte.",
            _sql("""
            SELECT schueler.vorname, note.punkte
            FROM note
            JOIN schueler ON note.schueler_id = schueler.id
            """),
            "Jede Note bringt den Vornamen ihres Schülers mit. Schüler ohne Note bleiben draußen.",
            "schule",
            alt=(_sql("""
            SELECT s.vorname, n.punkte
            FROM note AS n
            INNER JOIN schueler AS s ON n.schueler_id = s.id
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, note.punkte
            FROM schueler
            LEFT JOIN note ON note.schueler_id = schueler.id
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Innere Verbindung",
    "Verbindung, die nur Zeilen behält, die auf beiden Seiten einen Partner haben. JOIN und INNER JOIN meinen dasselbe.",
    "SELECT vorname, klasse.name AS klassenname\nFROM schueler\nJOIN klasse ON schueler.klasse_id = klasse.id",
))


LESSONS.append(lektion(
    "l13", "Auch ohne Gegenstück", 3,
    "Manchmal hat eine Zeile keinen Partner. Sie soll trotzdem bleiben, mit einem leeren Feld an der freien Stelle.",
    """
## Die linke Seite bleibt
Eine **linke Verbindung** behält jede Zeile der linken Tabelle. Die linke Tabelle ist die, die vor `LEFT JOIN` steht. Fehlt rechts ein Partner, bleiben die rechten Spalten leer.

```sql
SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
FROM schueler
LEFT JOIN klasse ON schueler.klasse_id = klasse.id
```

Noel hat keine Klasse. Er kommt trotzdem vor. `klassenname` ist bei ihm leer. Es sind sieben Zeilen, nicht sechs.

Das leere Feld ist in SQL `NULL`. Es ist nicht das Wort NULL aus vier Buchstaben und nicht die Zahl 0. Ein Vergleich `= NULL` trifft es nicht. `IS NULL` trifft es. In dieser Lektion sollst du die leeren Felder nur anzeigen, nicht wegfiltern.

## Eine Zeile wird mehrere
Lena hat zwei Bestellungen. `kunde LEFT JOIN bestellung` ergibt für Lena zwei Zeilen, eine je Bestellung. Jonas hat keine Bestellung. Er bleibt als eine Zeile stehen, die Bestellnummer ist leer.

Die Richtung zählt. `bestellung LEFT JOIN kunde` würde alle Bestellungen behalten, nicht alle Kunden. Jonas stünde dann gar nicht im Ergebnis, weil er links fehlen würde.

## Wann beide Verbindungen gleich aussehen
Wenn jede linke Zeile einen Partner hat, ist am Ergebnis kein Unterschied zu `JOIN`. In den Shop-Daten ist jeder Artikel bestellt. `artikel LEFT JOIN position` und die innere Verbindung liefern dieselben Zeilen. Sobald eine Zeile ohne Partner dazukommt, ändert sich das Ergebnis. Genau diese Fälle übst du hier: Noel, das Buch ohne Autor, Tim, Jonas, Bücher ohne Ausleihe.

## Eigene Spalten bleiben gefüllt
Nur die Spalten der fehlenden Seite sind leer. Noels Geburtsdatum steht in `schueler` und bleibt sichtbar. Leer ist nur der Klassenname, der aus `klasse` käme.

## Mehr als eine Stufe
Kunden und Artikelnamen brauchen den Weg Kunde, Bestellung, Position, Artikel. Jede Stufe ist eine linke Verbindung. Jonas hat schon keine Bestellung. Die weiteren Stufen finden nichts und lassen den Artikelnamen leer. Eine innere Verbindung auf demselben Weg würde Jonas streichen.
""",
    c("""
    SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
    FROM schueler
    LEFT JOIN klasse ON schueler.klasse_id = klasse.id
    """),
    "LEFT JOIN schreibt man in MySQL und MariaDB genauso, und ein fehlender Partner ist dort auch NULL.",
    [
        Q("Was bleibt bei LEFT JOIN erhalten?", [
            "nur die Paare",
            "alle Zeilen der Tabelle vor LEFT JOIN",
            "nur die rechte Tabelle",
            "nur die leeren Felder",
        ], 1, "Die linke Tabelle bleibt vollständig, fehlende Partner werden NULL."),
        Q("Wie sieht ein fehlender Partner in der Ausgabe aus?", [
            "als Zahl 0",
            "als das Wort NULL aus Buchstaben",
            "als echtes leeres Feld (NULL)",
            "die ganze Zeile fällt weg",
        ], 2, "NULL ist leer, nicht der Text NULL und nicht 0."),
        Q("Lena hat zwei Bestellungen, Jonas keine. Was macht kunde LEFT JOIN bestellung?", [
            "Jonas fehlt, Lena kommt einmal",
            "Lena kommt zweimal, Jonas einmal mit leerem Feld",
            "beide kommen genau einmal",
            "Jonas kommt zweimal",
        ], 1, "Jede Bestellung ergibt eine Zeile. Ohne Bestellung bleibt eine Zeile mit NULL."),
        Q("Wann sehen innere und linke Verbindung gleich aus?", [
            "wenn jede linke Zeile einen Partner hat",
            "immer",
            "nie",
            "nur bei einer leeren Tabelle",
        ], 0, "Ohne Zeile ohne Partner gibt es nichts, was nur die linke Verbindung retten würde."),
    ],
    [
        A(
            "Alle Schüler",
            "Zeige Vorname, Nachname und Klassenname. Alle Schüler bleiben, auch ohne Gegenstück. Bei Noel ist der Klassenname ein leeres Feld. Sieben Zeilen. Die Spalten heißen vorname, nachname und klassenname.",
            _sql("""
            SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
            FROM schueler
            LEFT JOIN klasse ON schueler.klasse_id = klasse.id
            """),
            "Alle Schüler bleiben. Fehlt die Klasse, ist der Klassenname ein leeres Feld.",
            "schule",
            alt=(_sql("""
            SELECT s.vorname, s.nachname, k.name AS klassenname
            FROM schueler AS s
            LEFT JOIN klasse AS k ON s.klasse_id = k.id
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, schueler.nachname, klasse.name AS klassenname
            FROM schueler
            JOIN klasse ON schueler.klasse_id = klasse.id
            """),),
        ),
        A(
            "Alle Bücher",
            "Zeige Titel und Autorname. Alle Bücher bleiben, auch ohne Gegenstück. Beim Buch ohne Autor ist der Autorname ein leeres Feld. Die Spalten heißen titel und autorname.",
            _sql("""
            SELECT buch.titel, autor.name AS autorname
            FROM buch
            LEFT JOIN autor ON buch.autor_id = autor.id
            """),
            "Alle Bücher bleiben. Fehlt der Autor, ist der Name ein leeres Feld.",
            "bibliothek",
            alt=(_sql("""
            SELECT b.titel, a.name AS autorname
            FROM buch AS b
            LEFT JOIN autor AS a ON b.autor_id = a.id
            """),),
            falsch=(_sql("""
            SELECT buch.titel, autor.name AS autorname
            FROM buch
            JOIN autor ON buch.autor_id = autor.id
            """),),
        ),
        A(
            "Alle Kunden",
            "Zeige den Kundennamen und die Bestellnummer. Alle Kunden bleiben, auch ohne Gegenstück. Jonas hat keine Bestellung, bei ihm ist die Nummer ein leeres Feld. Lena hat zwei Bestellungen und kommt zweimal vor. Die Spalten heißen kundenname und bestellnummer.",
            _sql("""
            SELECT kunde.name AS kundenname, bestellung.id AS bestellnummer
            FROM kunde
            LEFT JOIN bestellung ON bestellung.kunde_id = kunde.id
            """),
            "Alle Kunden bleiben. Wer nichts bestellt hat, kommt einmal mit leerem Feld vor.",
            "shop",
            alt=(_sql("""
            SELECT k.name AS kundenname, b.id AS bestellnummer
            FROM kunde AS k
            LEFT JOIN bestellung AS b ON b.kunde_id = k.id
            """),),
            falsch=(_sql("""
            SELECT kunde.name AS kundenname, bestellung.id AS bestellnummer
            FROM kunde
            JOIN bestellung ON bestellung.kunde_id = kunde.id
            """),),
        ),
        A(
            "Alle Spieler",
            "Zeige Spielername und Vereinsname. Alle Spieler bleiben, auch ohne Gegenstück. Bei Tim ist der Vereinsname ein leeres Feld. Die Spalten heißen spielername und vereinsname.",
            _sql("""
            SELECT spieler.name AS spielername, verein.name AS vereinsname
            FROM spieler
            LEFT JOIN verein ON spieler.verein_id = verein.id
            """),
            "Alle Spieler bleiben. Fehlt der Verein, ist der Name ein leeres Feld.",
            "fussball",
            alt=(_sql("""
            SELECT s.name AS spielername, v.name AS vereinsname
            FROM spieler AS s
            LEFT JOIN verein AS v ON s.verein_id = v.id
            """),),
            falsch=(_sql("""
            SELECT spieler.name AS spielername, verein.name AS vereinsname
            FROM spieler
            JOIN verein ON spieler.verein_id = verein.id
            """),),
        ),
        A(
            "Geburtstag und Klasse",
            "Zeige Vorname, Geburtsdatum und Klassenname. Alle Schüler bleiben, auch ohne Gegenstück. Bei Noel ist nur der Klassenname ein leeres Feld, das Geburtsdatum bleibt stehen. Die Spalten heißen vorname, geburt und klassenname.",
            _sql("""
            SELECT schueler.vorname, schueler.geburt, klasse.name AS klassenname
            FROM schueler
            LEFT JOIN klasse ON schueler.klasse_id = klasse.id
            """),
            "Alle Schüler bleiben. Das eigene Geburtsdatum bleibt gefüllt. Leer ist nur der Klassenname.",
            "schule",
            alt=(_sql("""
            SELECT s.vorname, s.geburt, k.name AS klassenname
            FROM schueler AS s
            LEFT JOIN klasse AS k ON s.klasse_id = k.id
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, schueler.geburt, klasse.name AS klassenname
            FROM schueler
            JOIN klasse ON schueler.klasse_id = klasse.id
            """),),
        ),
        A(
            "Spieler und Stadt",
            "Zeige Spielername und die Stadt des Vereins. Alle Spieler bleiben, auch ohne Gegenstück. Bei Tim ist die Stadt ein leeres Feld. Die Spalten heißen spielername und stadt.",
            _sql("""
            SELECT spieler.name AS spielername, verein.stadt
            FROM spieler
            LEFT JOIN verein ON spieler.verein_id = verein.id
            """),
            "Alle Spieler bleiben. Fehlt der Verein, ist die Stadt ein leeres Feld.",
            "fussball",
            alt=(_sql("""
            SELECT s.name AS spielername, v.stadt
            FROM spieler AS s
            LEFT JOIN verein AS v ON s.verein_id = v.id
            """),),
            falsch=(_sql("""
            SELECT spieler.name AS spielername, verein.stadt
            FROM spieler
            JOIN verein ON spieler.verein_id = verein.id
            """),),
        ),
        A(
            "Buch und Leser",
            "Zeige Titel und Leser. Alle Bücher bleiben, auch ohne Gegenstück. Salz und das Buch ohne Autor sind nicht ausgeliehen, der Leser ist dort ein leeres Feld. Der Fluss ist zweimal ausgeliehen und kommt zweimal vor. Die Spalten heißen titel und leser.",
            _sql("""
            SELECT buch.titel, ausleihe.leser
            FROM buch
            LEFT JOIN ausleihe ON ausleihe.buch_id = buch.id
            """),
            "Alle Bücher bleiben. Ohne Ausleihe ist der Leser leer. Zwei Ausleihen ergeben zwei Zeilen.",
            "bibliothek",
            alt=(_sql("""
            SELECT b.titel, l.leser
            FROM buch AS b
            LEFT JOIN ausleihe AS l ON l.buch_id = b.id
            """),),
            falsch=(_sql("""
            SELECT buch.titel, ausleihe.leser
            FROM buch
            JOIN ausleihe ON ausleihe.buch_id = buch.id
            """),),
        ),
        A(
            "Kunde und Artikel",
            "Zeige den Kundennamen und den Artikelnamen seiner Bestellungen. Alle Kunden bleiben, auch ohne Gegenstück. Bei Jonas ist der Artikelname ein leeres Feld. Lena bestellt mehrere Artikel und kommt mehrmals vor. Die Spalten heißen kundenname und artikelname.",
            _sql("""
            SELECT kunde.name AS kundenname, artikel.name AS artikelname
            FROM kunde
            LEFT JOIN bestellung ON bestellung.kunde_id = kunde.id
            LEFT JOIN position ON position.bestellung_id = bestellung.id
            LEFT JOIN artikel ON artikel.id = position.artikel_id
            """),
            "Alle Kunden bleiben. Wer nichts bestellt hat, behält einen leeren Artikelnamen.",
            "shop",
            alt=(_sql("""
            SELECT k.name AS kundenname, a.name AS artikelname
            FROM kunde AS k
            LEFT JOIN bestellung AS b ON b.kunde_id = k.id
            LEFT JOIN position AS p ON p.bestellung_id = b.id
            LEFT JOIN artikel AS a ON a.id = p.artikel_id
            """),),
            falsch=(_sql("""
            SELECT kunde.name AS kundenname, artikel.name AS artikelname
            FROM kunde
            JOIN bestellung ON bestellung.kunde_id = kunde.id
            JOIN position ON position.bestellung_id = bestellung.id
            JOIN artikel ON artikel.id = position.artikel_id
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Linke Verbindung",
    "Alle Zeilen der linken Tabelle bleiben. Fehlt rechts ein Partner, steht dort NULL. Die linke Tabelle steht vor LEFT JOIN.",
    "SELECT vorname, klasse.name AS klassenname\nFROM schueler\nLEFT JOIN klasse ON schueler.klasse_id = klasse.id",
))


LESSONS.append(lektion(
    "l14", "Drei Tabellen", 3,
    "Oft reicht ein Paar nicht. Du hängst eine dritte Tabelle an, und manchmal kommt dieselbe Tabelle zweimal vor.",
    """
## Eine Stufe nach der anderen
Eine Note kennt den Schüler nur als Nummer und das Fach nur als Nummer. Vorname und Fachname stehen woanders. Du verbindest zweimal.

```sql
SELECT schueler.vorname, fach.name AS fachname, note.punkte
FROM note
JOIN schueler ON note.schueler_id = schueler.id
JOIN fach ON note.fach_id = fach.id
```

Jede Stufe hat ihr eigenes `ON`. Zuerst hängt der Schüler an der Note, dann das Fach an derselben Note. Die innere Verbindung verlangt auf jeder Stufe einen Partner. Fehlt einer, fällt die ganze Zeile weg.

In diesen Schuldaten hat jede Note einen Schüler und ein Fach. Noel hat keine Note, darum fehlt er hier. Jeder Schüler mit einer Note hat auch eine Klasse. Wer Klasse und Note zugleich verlangt, sieht dieselben zehn Noten. Noel hat weder Klasse noch Note.

## Dieselbe Tabelle zweimal
Ein Spiel hat einen Heimverein und einen Gastverein. Beide Nummern zeigen auf `verein`. Ohne zwei Kurznamen wüsste SQLite nicht, welches `name` du meinst.

Der folgende Block gehört zu den Fußball-Daten, nicht zur Schul-Datenbank. In der passenden Übung ist die Datenbank schon umgestellt.

```sql
SELECT heim.name AS heimname, gast.name AS gastname,
       spiel.heim_tore, spiel.gast_tore
FROM spiel
JOIN verein AS heim ON spiel.heim_id = heim.id
JOIN verein AS gast ON spiel.gast_id = gast.id
```

`heim` und `gast` sind zwei Rollen derselben Tabelle. Vertauschst du die Bedingungen, stehen die Namen seitenverkehrt.

## Drei Tabellen und eine Summe
Menge steht in `position`, Preis in `artikel`, die Bestellung gruppiert beides. `menge * preis` ist der Betrag einer Position. `SUM(...) AS summe` zählt diese Beträge zusammen. `GROUP BY bestellung.id` macht daraus eine Zeile je Bestellung.

```sql
SELECT bestellung.id AS bestellung_id,
       SUM(position.menge * artikel.preis) AS summe
FROM bestellung
JOIN position ON position.bestellung_id = bestellung.id
JOIN artikel ON artikel.id = position.artikel_id
GROUP BY bestellung.id
```

Diese Summen-Abfrage läuft auf den Shop-Daten. In der Schul-Datenbank gibt es die Tabellen nicht.

## Ausleihe, Buch, Autor
Leser, Titel und Autorname brauchen drei Tabellen. Eine innere Verbindung zum Autor wirft ein Buch ohne Autor weg. In diesen Bibliotheksdaten ist das namenlose Buch aber nicht verliehen. Jede vorhandene Ausleihe hat ein Buch mit Autor. Darum zeigt die innere Verbindung hier alle fünf Ausleihen. Wäre das namenlose Buch verliehen, fehlte diese Zeile.
""",
    c("""
    SELECT schueler.vorname, fach.name AS fachname, note.punkte
    FROM note
    JOIN schueler ON note.schueler_id = schueler.id
    JOIN fach ON note.fach_id = fach.id
    """),
    "Mehrere JOIN und dieselbe Tabelle mit zwei Aliasen schreibt man in MySQL und MariaDB genauso.",
    [
        Q("Wie verbindest du drei Tabellen?", [
            "mit zwei JOIN, jeder mit eigenem ON",
            "mit einem JOIN ohne zweite Bedingung",
            "drei Tabellen gehen nicht",
            "nur über eine Summe",
        ], 0, "Jede weitere Tabelle kommt mit einem eigenen JOIN und einer eigenen ON-Bedingung dazu."),
        Q("Heim und Gast stehen beide in verein. Was brauchst du?", [
            "die Tabelle zweimal, mit zwei verschiedenen Kurznamen",
            "RIGHT JOIN",
            "eine Kopie der Datei",
            "nur den Heimverein, der Gast steht automatisch daneben",
        ], 0, "Zwei Aliase wie heim und gast machen aus einer Tabelle zwei Rollen."),
        Q("Was passiert, wenn auf der dritten Tabelle der Partner fehlt und du JOIN schreibst?", [
            "die Zeile fällt weg",
            "die Zeile bleibt mit leerem Feld",
            "die ganze Abfrage bricht immer ab",
            "es kommt eine zusätzliche Zeile",
        ], 0, "Eine innere Verbindung verlangt auf jeder Stufe einen Partner."),
        Q("Was steht in der Spalte summe je Bestellung?", [
            "Menge mal Preis, über die Positionen der Bestellung zusammengezählt",
            "nur die größte Menge",
            "die Anzahl der Kunden",
            "der Lagerbestand",
        ], 0, "Jede Position trägt Menge mal Preis bei. GROUP BY macht eine Zeile je Bestellung."),
    ],
    [
        A(
            "Note, Schüler, Fach",
            "Zeige Vorname, Fachname und Punkte aus Note, Schüler und Fach. Nur Zeilen mit Partner auf jeder Seite. Die Spalten heißen vorname, fachname und punkte.",
            _sql("""
            SELECT schueler.vorname, fach.name AS fachname, note.punkte
            FROM note
            JOIN schueler ON note.schueler_id = schueler.id
            JOIN fach ON note.fach_id = fach.id
            """),
            "Vorname, Fachname und Punkte stammen aus drei Tabellen, nur mit Partner auf jeder Seite.",
            "schule",
            alt=(_sql("""
            SELECT s.vorname, f.name AS fachname, n.punkte
            FROM note AS n
            JOIN schueler AS s ON n.schueler_id = s.id
            JOIN fach AS f ON n.fach_id = f.id
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, note.fach_id AS fachname, note.punkte
            FROM note
            JOIN schueler ON note.schueler_id = schueler.id
            """),),
        ),
        A(
            "Note, Schüler, Klasse",
            "Zeige Vorname, Klassenname und Punkte aus Note, Schüler und Klasse. Nur wer eine Klasse und eine Note hat. Die Spalten heißen vorname, klassenname und punkte.",
            _sql("""
            SELECT schueler.vorname, klasse.name AS klassenname, note.punkte
            FROM note
            JOIN schueler ON note.schueler_id = schueler.id
            JOIN klasse ON schueler.klasse_id = klasse.id
            """),
            "Nur Zeilen, die eine Note und eine Klasse haben. Wer eines von beiden nicht hat, fällt weg.",
            "schule",
            alt=(_sql("""
            SELECT s.vorname, k.name AS klassenname, n.punkte
            FROM note AS n
            JOIN schueler AS s ON n.schueler_id = s.id
            JOIN klasse AS k ON s.klasse_id = k.id
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, klasse.name AS klassenname, note.punkte
            FROM schueler
            LEFT JOIN klasse ON schueler.klasse_id = klasse.id
            LEFT JOIN note ON note.schueler_id = schueler.id
            """),),
        ),
        A(
            "Position, Bestellung, Kunde",
            "Zeige Kundenname, Datum und Menge aus Position, Bestellung und Kunde. Die Spalten heißen kundenname, datum und menge.",
            _sql("""
            SELECT kunde.name AS kundenname, bestellung.datum, position.menge
            FROM position
            JOIN bestellung ON position.bestellung_id = bestellung.id
            JOIN kunde ON bestellung.kunde_id = kunde.id
            """),
            "Der Name gehört zum Kunden der Bestellung, das Datum zur Bestellung, die Menge zur Position.",
            "shop",
            alt=(_sql("""
            SELECT k.name AS kundenname, b.datum, p.menge
            FROM position AS p
            JOIN bestellung AS b ON p.bestellung_id = b.id
            JOIN kunde AS k ON b.kunde_id = k.id
            """),),
            falsch=(_sql("""
            SELECT bestellung.kunde_id AS kundenname, bestellung.datum, position.menge
            FROM position
            JOIN bestellung ON position.bestellung_id = bestellung.id
            """),),
        ),
        A(
            "Position, Artikel, Bestellung",
            "Zeige Artikelname, Preis, Menge und Datum aus Position, Artikel und Bestellung. Die Spalten heißen artikelname, preis, menge und datum.",
            _sql("""
            SELECT artikel.name AS artikelname, artikel.preis, position.menge, bestellung.datum
            FROM position
            JOIN artikel ON position.artikel_id = artikel.id
            JOIN bestellung ON position.bestellung_id = bestellung.id
            """),
            "Name und Preis kommen vom Artikel, das Datum von der Bestellung, die Menge von der Position.",
            "shop",
            alt=(_sql("""
            SELECT a.name AS artikelname, a.preis, p.menge, b.datum
            FROM position AS p
            JOIN artikel AS a ON p.artikel_id = a.id
            JOIN bestellung AS b ON p.bestellung_id = b.id
            """),),
            falsch=(_sql("""
            SELECT artikel.name AS artikelname, position.menge AS preis, position.menge, bestellung.datum
            FROM position
            JOIN artikel ON position.artikel_id = artikel.id
            JOIN bestellung ON position.bestellung_id = bestellung.id
            """),),
        ),
        A(
            "Heim und Gast",
            "Zeige Heimname, Gastname, Heimtore und Gasttore. Heim und Gast stehen beide in der Vereinstabelle. Die Spalten heißen heimname, gastname, heim_tore und gast_tore.",
            _sql("""
            SELECT heim.name AS heimname, gast.name AS gastname, spiel.heim_tore, spiel.gast_tore
            FROM spiel
            JOIN verein AS heim ON spiel.heim_id = heim.id
            JOIN verein AS gast ON spiel.gast_id = gast.id
            """),
            "Dieselbe Vereinstabelle brauchst du zweimal, einmal für den Heimnamen und einmal für den Gastnamen.",
            "fussball",
            alt=(_sql("""
            SELECT h.name AS heimname, g.name AS gastname, s.heim_tore, s.gast_tore
            FROM spiel AS s
            JOIN verein AS h ON s.heim_id = h.id
            JOIN verein AS g ON s.gast_id = g.id
            """),),
            falsch=(_sql("""
            SELECT verein.name AS heimname, verein.name AS gastname, spiel.heim_tore, spiel.gast_tore
            FROM spiel
            JOIN verein ON spiel.heim_id = verein.id
            """),),
        ),
        A(
            "Ausleihe, Buch, Autor",
            "Zeige Leser, Titel und Autorname aus Ausleihe, Buch und Autor. Nur Zeilen mit Partner auf jeder Seite. In diesen Daten hat jede Ausleihe ein Buch mit Autor, darum kommen alle Ausleihen vor. Das Buch ohne Autor ist nicht verliehen. Die Spalten heißen leser, titel und autorname.",
            _sql("""
            SELECT ausleihe.leser, buch.titel, autor.name AS autorname
            FROM ausleihe
            JOIN buch ON ausleihe.buch_id = buch.id
            JOIN autor ON buch.autor_id = autor.id
            """),
            "Leser, Titel und Autorname. Ohne Partner auf einer Seite fällt die Zeile weg.",
            "bibliothek",
            alt=(_sql("""
            SELECT l.leser, b.titel, a.name AS autorname
            FROM ausleihe AS l
            JOIN buch AS b ON l.buch_id = b.id
            JOIN autor AS a ON b.autor_id = a.id
            """),),
            falsch=(_sql("""
            SELECT ausleihe.leser, buch.titel, buch.autor_id AS autorname
            FROM ausleihe
            JOIN buch ON ausleihe.buch_id = buch.id
            """),),
        ),
        A(
            "Nur aus Detmold",
            "Zeige Name und Tore nur für Spieler, deren Verein in der Stadt Detmold liegt. Die Spalten heißen name und tore.",
            _sql("""
            SELECT spieler.name, spieler.tore
            FROM spieler
            JOIN verein ON spieler.verein_id = verein.id
            WHERE verein.stadt = 'Detmold'
            """),
            "Nur Spieler, deren Verein in der Stadt Detmold ist.",
            "fussball",
            alt=(_sql("""
            SELECT s.name, s.tore
            FROM spieler AS s
            JOIN verein AS v ON s.verein_id = v.id
            WHERE v.stadt = 'Detmold'
            """),),
            falsch=(_sql("""
            SELECT spieler.name, spieler.tore
            FROM spieler
            JOIN verein ON spieler.verein_id = verein.id
            """),),
        ),
        A(
            "Umsatz je Bestellung",
            "Zeige je Bestellung die Nummer als bestellung_id und die Summe aus Menge mal Preis als summe. Eine Zeile je Bestellung.",
            _sql("""
            SELECT bestellung.id AS bestellung_id,
                   SUM(position.menge * artikel.preis) AS summe
            FROM bestellung
            JOIN position ON position.bestellung_id = bestellung.id
            JOIN artikel ON artikel.id = position.artikel_id
            GROUP BY bestellung.id
            """),
            "Eine Zeile je Bestellung. Die Spalte summe ist Menge mal Preis, über die Positionen dieser Bestellung zusammengezählt.",
            "shop",
            alt=(_sql("""
            SELECT b.id AS bestellung_id, SUM(p.menge * a.preis) AS summe
            FROM bestellung AS b
            JOIN position AS p ON p.bestellung_id = b.id
            JOIN artikel AS a ON a.id = p.artikel_id
            GROUP BY b.id
            """),),
            falsch=(_sql("""
            SELECT bestellung.id AS bestellung_id, SUM(position.menge) AS summe
            FROM bestellung
            JOIN position ON position.bestellung_id = bestellung.id
            JOIN artikel ON artikel.id = position.artikel_id
            GROUP BY bestellung.id
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Mehrere Tabellen",
    "Mehr als zwei Tabellen verbindest du Schritt für Schritt, jede mit eigenem ON. Dieselbe Tabelle kann zweimal vorkommen, dann braucht sie zwei Aliase.",
    "SELECT heim.name AS heimname, gast.name AS gastname\nFROM spiel\nJOIN verein AS heim ON spiel.heim_id = heim.id\nJOIN verein AS gast ON spiel.gast_id = gast.id",
))


LESSONS.append(lektion(
    "l15", "Zwischenergebnis", 3,
    "Eine große Abfrage darfst du in zwei Schritte teilen: erst das Zwischenergebnis benennen, danach nur den Teil behalten, den du wirklich willst.",
    """
## Ein Name für das Zwischenergebnis
`WITH` legt eine **gemeinsame Abfrage** an. Der Name gilt nur für diese eine Anweisung. Danach fragst du ihn ab wie eine Tabelle.

```sql
WITH mit_klasse AS (
    SELECT schueler.vorname, klasse.name AS klassenname
    FROM schueler
    JOIN klasse ON schueler.klasse_id = klasse.id
)
SELECT vorname
FROM mit_klasse
WHERE klassenname = '8a'
```

Innen stehen alle Schüler, die eine Klasse haben, mit dem Klassennamen. Außen bleiben nur die Vornamen der 8a, also Mara und Eli. Lässt du die äußere Bedingung weg, kommen alle Klassen zurück. Genau das ist der typische Fehler: das Zwischenergebnis ohne die anschließende Einschränkung.

Die Aufgaben sagen nicht, ob du `WITH` oder eine andere Schreibweise nimmst. Beides ist richtig, wenn dieselben Spalten und Werte herauskommen.

## Dieselbe Idee ohne WITH
Eine Unterabfrage in Klammern leistet dasselbe. Der Kurzname hinter der Klammer ist Pflicht.

```sql
SELECT vorname
FROM (
    SELECT schueler.vorname, klasse.name AS klassenname
    FROM schueler
    JOIN klasse ON schueler.klasse_id = klasse.id
) AS mit_klasse
WHERE klassenname = '8a'
```

Lies sie von innen nach außen. Die innere Abfrage baut die Zwischentabelle. Die äußere filtert.

## Leere Felder prüfen
Ein leeres Feld triffst du mit `IS NULL`, nicht mit `= NULL`. Der Vergleich `= NULL` ist nie wahr, auch nicht bei einem leeren Feld.

```sql
SELECT vorname
FROM schueler
WHERE klasse_id IS NULL
```

Das ist Noel. In der Bibliothek ist eine Ausleihe noch nicht zurück, wenn `bis` leer ist: `WHERE bis IS NULL`.

## Zählen und dann einschränken
Spieler je Verein zählst du mit `COUNT(*) AS anzahl` und `GROUP BY`. Die Bedingung „mindestens zwei“ darf nicht in `WHERE` vor dem Zählen stehen, weil `WHERE` einzelne Zeilen filtert, bevor gezählt wird. Du zählst zuerst, im Zwischenergebnis oder mit `HAVING`, und behältst danach nur die Vereine mit `anzahl >= 2`.

Kunden ohne Bestellung zählst du mit `COUNT(bestellung.id)` nach einem `LEFT JOIN`. `COUNT(*)` würde die leere Zusatzzeile mitzählen und aus 0 eine 1 machen. `COUNT(bestellung.id)` überspringt leere Felder und bleibt bei 0.
""",
    c("""
    WITH mit_klasse AS (
        SELECT schueler.vorname, klasse.name AS klassenname
        FROM schueler
        JOIN klasse ON schueler.klasse_id = klasse.id
    )
    SELECT vorname
    FROM mit_klasse
    WHERE klassenname = '8a'
    """),
    "WITH gibt es in MySQL ab Version 8 und in MariaDB ab 10.2, eine Unterabfrage in Klammern auch schon früher.",
    [
        Q("Was macht WITH?", [
            "Es gibt einem Zwischenergebnis einen Namen",
            "Es löscht die Tabelle",
            "Es ist nur ein Kommentar",
            "Es verbindet immer genau drei Tabellen",
        ], 0, "Den Namen fragst du danach ab, oft mit einer weiteren Bedingung."),
        Q("Was liefert oft dieselben Zeilen wie WITH?", [
            "eine Unterabfrage in Klammern im FROM",
            "ein leeres Feld",
            "nur die erste Zeile",
            "eine zweite Datei",
        ], 0, "SELECT … FROM (SELECT …) AS name WHERE … ist dieselbe Idee ohne WITH."),
        Q("Die gemeinsame Abfrage enthält alle Schüler mit Klasse, außen soll nur die 8a bleiben. Was ist falsch?", [
            "die äußere Einschränkung wegzulassen",
            "nur die Vornamen der 8a zu zeigen",
            "den Klassennamen zum Filtern zu benutzen",
            "Mara und Eli zu erwarten",
        ], 0, "Ohne die zweite Bedingung bleiben alle Klassen im Ergebnis."),
        Q("Wie prüfst du ein leeres Feld?", [
            "mit IS NULL",
            "mit = NULL",
            "mit = 0",
            "mit = '' immer, auch bei Zahlen",
        ], 0, "= NULL ist nie wahr. IS NULL trifft das leere Feld."),
    ],
    [
        A(
            "Vornamen der 8a",
            "Zeige die Vornamen der Klasse 8a. Die Spalte heißt vorname.",
            _sql("""
            WITH schueler_klasse AS (
                SELECT schueler.vorname, klasse.name AS klassenname
                FROM schueler
                JOIN klasse ON schueler.klasse_id = klasse.id
            )
            SELECT vorname
            FROM schueler_klasse
            WHERE klassenname = '8a'
            """),
            "Nur die Vornamen aus der Klasse 8a.",
            "schule",
            alt=(_sql("""
            SELECT vorname
            FROM (
                SELECT schueler.vorname, klasse.name AS klassenname
                FROM schueler
                JOIN klasse ON schueler.klasse_id = klasse.id
            ) AS schueler_klasse
            WHERE klassenname = '8a'
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname
            FROM schueler
            JOIN klasse ON schueler.klasse_id = klasse.id
            """),),
        ),
        A(
            "Artikel ab 10 Euro",
            "Zeige die Namen der Artikel, deren Preis mindestens 10 Euro ist. Die Spalte heißt name.",
            _sql("""
            WITH teuer AS (
                SELECT name, preis
                FROM artikel
            )
            SELECT name
            FROM teuer
            WHERE preis >= 10
            """),
            "Nur Artikelnamen, deren Preis mindestens 10 Euro ist.",
            "shop",
            alt=(_sql("""
            SELECT name
            FROM (
                SELECT name, preis
                FROM artikel
            ) AS teuer
            WHERE preis >= 10
            """),),
            falsch=(_sql("""
            SELECT name
            FROM artikel
            """),),
        ),
        A(
            "Noch nicht zurück",
            "Zeige die Titel der Bücher, die noch nicht zurückgegeben sind. Die Spalte heißt titel.",
            _sql("""
            WITH verliehen AS (
                SELECT buch.titel, ausleihe.bis
                FROM ausleihe
                JOIN buch ON ausleihe.buch_id = buch.id
            )
            SELECT titel
            FROM verliehen
            WHERE bis IS NULL
            """),
            "Nur Titel, bei denen das Ende der Ausleihe ein leeres Feld ist.",
            "bibliothek",
            alt=(_sql("""
            SELECT titel
            FROM (
                SELECT buch.titel, ausleihe.bis
                FROM ausleihe
                JOIN buch ON ausleihe.buch_id = buch.id
            ) AS verliehen
            WHERE bis IS NULL
            """),),
            falsch=(_sql("""
            SELECT buch.titel
            FROM ausleihe
            JOIN buch ON ausleihe.buch_id = buch.id
            """),),
        ),
        A(
            "Vereine mit mindestens zwei Spielern",
            "Zeige die Vereine und ihre Spielerzahl. Die Spielerzahl heißt anzahl. Nur Vereine mit mindestens zwei Spielern. Die Vereinsspalte heißt name.",
            _sql("""
            WITH zaehlen AS (
                SELECT verein.name, COUNT(*) AS anzahl
                FROM verein
                JOIN spieler ON spieler.verein_id = verein.id
                GROUP BY verein.id, verein.name
            )
            SELECT name, anzahl
            FROM zaehlen
            WHERE anzahl >= 2
            """),
            "Die Spielerzahl heißt anzahl. Vereine mit weniger als zwei Spielern bleiben draußen.",
            "fussball",
            alt=(_sql("""
            SELECT name, anzahl
            FROM (
                SELECT verein.name, COUNT(*) AS anzahl
                FROM verein
                JOIN spieler ON spieler.verein_id = verein.id
                GROUP BY verein.id, verein.name
            ) AS zaehlen
            WHERE anzahl >= 2
            """),),
            falsch=(_sql("""
            SELECT verein.name, COUNT(*) AS anzahl
            FROM verein
            JOIN spieler ON spieler.verein_id = verein.id
            GROUP BY verein.id, verein.name
            """),),
        ),
        A(
            "Mathe in der 7a",
            "Zeige die Schüler der Klasse 7a und ihre Punkte in Mathe. Die Spalten heißen vorname und punkte.",
            _sql("""
            WITH noten AS (
                SELECT schueler.vorname, klasse.name AS klassenname,
                       fach.name AS fachname, note.punkte
                FROM note
                JOIN schueler ON note.schueler_id = schueler.id
                JOIN klasse ON schueler.klasse_id = klasse.id
                JOIN fach ON note.fach_id = fach.id
            )
            SELECT vorname, punkte
            FROM noten
            WHERE klassenname = '7a' AND fachname = 'Mathe'
            """),
            "Nur Schüler der 7a und nur ihre Punkte in Mathe.",
            "schule",
            alt=(_sql("""
            SELECT vorname, punkte
            FROM (
                SELECT schueler.vorname, klasse.name AS klassenname,
                       fach.name AS fachname, note.punkte
                FROM note
                JOIN schueler ON note.schueler_id = schueler.id
                JOIN klasse ON schueler.klasse_id = klasse.id
                JOIN fach ON note.fach_id = fach.id
            ) AS noten
            WHERE klassenname = '7a' AND fachname = 'Mathe'
            """),),
            falsch=(_sql("""
            SELECT schueler.vorname, note.punkte
            FROM note
            JOIN schueler ON note.schueler_id = schueler.id
            JOIN klasse ON schueler.klasse_id = klasse.id
            JOIN fach ON note.fach_id = fach.id
            """),),
        ),
        A(
            "Kunden aus Detmold",
            "Zeige die Kunden aus Detmold und die Anzahl ihrer Bestellungen. Die Anzahl heißt anzahl. Die Namensspalte heißt name.",
            _sql("""
            WITH je_kunde AS (
                SELECT kunde.name, kunde.stadt, COUNT(bestellung.id) AS anzahl
                FROM kunde
                LEFT JOIN bestellung ON bestellung.kunde_id = kunde.id
                GROUP BY kunde.id, kunde.name, kunde.stadt
            )
            SELECT name, anzahl
            FROM je_kunde
            WHERE stadt = 'Detmold'
            """),
            "Nur Kunden aus Detmold. Die Anzahl der Bestellungen heißt anzahl.",
            "shop",
            alt=(_sql("""
            SELECT name, anzahl
            FROM (
                SELECT kunde.name, kunde.stadt, COUNT(bestellung.id) AS anzahl
                FROM kunde
                LEFT JOIN bestellung ON bestellung.kunde_id = kunde.id
                GROUP BY kunde.id, kunde.name, kunde.stadt
            ) AS je_kunde
            WHERE stadt = 'Detmold'
            """),),
            falsch=(_sql("""
            SELECT kunde.name, COUNT(bestellung.id) AS anzahl
            FROM kunde
            LEFT JOIN bestellung ON bestellung.kunde_id = kunde.id
            GROUP BY kunde.id, kunde.name
            """),),
        ),
        A(
            "Bücher von Anna Frei",
            "Zeige Titel und Jahr der Bücher von Anna Frei. Die Spalten heißen titel und jahr.",
            _sql("""
            WITH mit_autor AS (
                SELECT buch.titel, buch.jahr, autor.name AS autorname
                FROM buch
                JOIN autor ON buch.autor_id = autor.id
            )
            SELECT titel, jahr
            FROM mit_autor
            WHERE autorname = 'Anna Frei'
            """),
            "Nur Bücher von Anna Frei, mit Titel und Jahr.",
            "bibliothek",
            alt=(_sql("""
            SELECT titel, jahr
            FROM (
                SELECT buch.titel, buch.jahr, autor.name AS autorname
                FROM buch
                JOIN autor ON buch.autor_id = autor.id
            ) AS mit_autor
            WHERE autorname = 'Anna Frei'
            """),),
            falsch=(_sql("""
            SELECT buch.titel, buch.jahr
            FROM buch
            JOIN autor ON buch.autor_id = autor.id
            """),),
        ),
        A(
            "Mindestens vier Tore",
            "Zeige Name und Tore der Spieler mit mindestens 4 Toren. Die Spalten heißen name und tore.",
            _sql("""
            WITH alle AS (
                SELECT name, tore
                FROM spieler
            )
            SELECT name, tore
            FROM alle
            WHERE tore >= 4
            """),
            "Nur Spieler mit mindestens 4 Toren.",
            "fussball",
            alt=(_sql("""
            SELECT name, tore
            FROM (
                SELECT name, tore
                FROM spieler
            ) AS alle
            WHERE tore >= 4
            """),),
            falsch=(_sql("""
            SELECT name, tore
            FROM spieler
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Gemeinsame Abfrage",
    "WITH gibt einem Zwischenergebnis einen Namen. Danach fragst du diesen Namen ab, oft mit einer weiteren Einschränkung. Eine Unterabfrage in Klammern leistet dasselbe.",
    "WITH acht AS (SELECT vorname FROM schueler)\nSELECT vorname FROM acht",
))


LESSONS.append(lektion(
    "l16", "Fenster", 3,
    "Ein Fenster rechnet je Zeile und schaut dabei auf die Nachbarzeilen: Platz, laufende Summe, Summe je Verein. Die einzelnen Zeilen bleiben stehen.",
    """
## Nicht zusammenfalten
`GROUP BY` macht aus vielen Zeilen eine. Ein **Fenster** lässt jede Zeile stehen und schreibt eine Zusatzrechnung daneben. Die Rechnung steht in `OVER (...)`. Die neue Spalte braucht einen Namen mit `AS`.

```sql
SELECT name, tore,
       ROW_NUMBER() OVER (ORDER BY tore DESC) AS platz
FROM spieler
ORDER BY tore DESC
```

`ROW_NUMBER` ist eine **Zeilennummer**. Die meisten Tore bekommen Platz 1, danach 2, 3 und so weiter. Jede Zeile bekommt eine eigene Nummer, auch wenn zwei Spieler gleich viele Tore hätten. Die Tore in diesen Daten sind alle verschieden, darum sieht ein Rang hier zufällig gleich aus. Sobald Werte gleich sind, unterscheiden sich die Funktionen.

Dieselbe Sortierung steht noch einmal ganz außen. `OVER (ORDER BY …)` legt nur das Fenster fest. Die äußere `ORDER BY` legt fest, in welcher Reihenfolge die Ergebniszeilen kommen. Ohne sie ist die Reihenfolge nicht verlässlich.

## Gleichstand: drei verschiedene Plätze
In den Schulnoten gibt es zweimal 10 Punkte, bei Ayla und bei Mara. Sortierst du nur nach den Punkten, sind diese beiden Zeilen ein Gleichstand.

- **Zeilennummer** zählt weiter: 6 und 7. Danach kommt 8.
- **Rang** (`RANK`) gibt beiden Platz 6. Der nächste Platz lässt eine Lücke: die 9 Punkte bekommen Platz 8, nicht 7.
- **Dichter Rang** (`DENSE_RANK`) gibt beiden ebenfalls Platz 6. Der nächste Platz folgt ohne Lücke: die 9 Punkte bekommen Platz 7.

Der Gleichstand gilt nur, solange die Sortierung im Fenster keinen Unterschied sieht. `RANK() OVER (ORDER BY punkte DESC)` sieht nur die Punkte. Schreibst du dahinter noch die Schüler-Nummer, sind die beiden 10er nicht mehr gleich, die Lücke verschwindet, und Rang und Zeilennummer fallen zusammen. Die Schüler-Nummer darfst du in die äußere Sortierung schreiben, damit die beiden Zeilen eine feste Reihenfolge haben. Ins Fenster gehört sie bei einem Gleichstands-Platz nicht.

## Aufteilung
`PARTITION BY` teilt das Fenster in Gruppen. Die Rechnung beginnt in jeder Gruppe neu.

```sql
SELECT name, verein_id, tore,
       SUM(tore) OVER (PARTITION BY verein_id) AS summe
FROM spieler
```

Mara und Eli spielen beide für Verein 1. In jeder ihrer Zeilen steht die Summe 9, also 7 plus 2. Die Zeilen bleiben zwei. `SUM(tore) OVER ()` ohne Aufteilung wäre die Summe aller Spieler, hier 19. Das ist etwas anderes.

Tim hat keinen Verein. Leere Felder bilden eine eigene Gruppe. In der Gruppe ist nur er, darum ist seine Summe 1, seine eigenen Tore.

## Laufende Summe
`SUM(...) OVER (ORDER BY datum)` addiert von der ersten Zeile bis zur aktuellen, diese eingeschlossen.

```sql
SELECT datum,
       heim_tore + gast_tore AS tore,
       SUM(heim_tore + gast_tore) OVER (ORDER BY datum) AS laufend
FROM spiel
ORDER BY datum
```

Das erste Spiel hat 3 Tore, laufend 3. Das zweite hat 0, laufend bleibt 3. Das dritte hat 5, laufend 8. Das vierte hat 5, laufend 13. Ohne das Fenster stünde in `laufend` nur die Tore dieses einen Spiels: 3, 0, 5 und 5.
""",
    c("""
    SELECT name, tore,
           ROW_NUMBER() OVER (ORDER BY tore DESC) AS platz
    FROM spieler
    ORDER BY tore DESC
    """),
    "Fensterfunktionen gibt es in MySQL ab Version 8 und in MariaDB ab 10.2, die Schreibweise mit OVER ist dieselbe.",
    [
        Q("Was unterscheidet ein Fenster von GROUP BY?", [
            "Das Fenster lässt die einzelnen Zeilen stehen",
            "Das Fenster macht aus allem immer eine Zeile",
            "GROUP BY kann keine Summe bilden",
            "Es gibt keinen Unterschied",
        ], 0, "SUM() OVER schreibt die Summe in jede passende Zeile, GROUP BY faltet die Gruppe zusammen."),
        Q("Zwei Noten haben 10 Punkte. Was macht ROW_NUMBER?", [
            "beide bekommen verschiedene Nummern",
            "beide bekommen denselben Platz, danach eine Lücke",
            "beide bekommen denselben Platz, danach keine Lücke",
            "die zweite Zeile fällt weg",
        ], 0, "ROW_NUMBER zählt jede Zeile einzeln weiter, auch bei gleichen Punkten."),
        Q("Dieselben zwei Noten mit 10 Punkten. Was macht RANK?", [
            "beide Platz 6, die nächste Note lässt einen Platz aus",
            "beide verschiedene Nummern",
            "beide Platz 6, die nächste Note Platz 7",
            "nur die höhere Note bleibt",
        ], 0, "RANK vergibt bei Gleichstand denselben Platz und lässt danach eine Lücke."),
        Q("Was macht DENSE_RANK nach einem doppelten Platz?", [
            "der nächste Platz folgt ohne Lücke",
            "der nächste Platz lässt eine Lücke",
            "jede Zeile bekommt eine neue Nummer, auch bei Gleichstand",
            "es kommt ein Fehler",
        ], 0, "Nach zweimal Platz 6 kommt bei DENSE_RANK Platz 7, nicht 8."),
        Q("Was macht PARTITION BY verein_id bei der Tor-Summe?", [
            "jeder Verein bekommt seine eigene Summe, die Zeilen bleiben",
            "alle Spieler bekommen die Summe aller Tore",
            "es bleibt nur ein Verein übrig",
            "die Tore werden gelöscht",
        ], 0, "Die Aufteilung rechnet je Verein neu. Spieler desselben Vereins sehen dieselbe Summe."),
    ],
    [
        A(
            "Platz nach Toren",
            "Zeige name, tore und den Platz als platz. Die meisten Tore stehen oben. Der Platz ist eine fortlaufende Nummer ab 1. Sechs Zeilen.",
            _sql("""
            SELECT name, tore,
                   ROW_NUMBER() OVER (ORDER BY tore DESC) AS platz
            FROM spieler
            ORDER BY tore DESC, id
            """),
            "Die meisten Tore bekommen Platz 1. Jede Zeile zählt einzeln weiter.",
            "fussball",
            alt=(_sql("""
            SELECT s.name, s.tore,
                   ROW_NUMBER() OVER (ORDER BY tore DESC) AS platz
            FROM spieler AS s
            ORDER BY tore DESC, id
            """),),
            falsch=(_sql("""
            SELECT name, tore,
                   ROW_NUMBER() OVER (ORDER BY tore ASC) AS platz
            FROM spieler
            ORDER BY tore ASC, id
            """),),
        ),
        A(
            "Platz mit Lücke",
            "Zeige schueler_id, fach_id, punkte und den Platz als platz. Die höchsten Punkte stehen oben. Bei gleichen Punkten steht die kleinere Schüler-Nummer zuerst. Gleiche Punkte teilen sich den Platz. Der nächste Platz lässt eine Lücke.",
            _sql("""
            SELECT schueler_id, fach_id, punkte,
                   RANK() OVER (ORDER BY punkte DESC) AS platz
            FROM note
            ORDER BY punkte DESC, schueler_id
            """),
            "Gleiche Punkte, gleicher Platz. Danach fehlt eine Nummer, bevor es weitergeht.",
            "schule",
            alt=(_sql("""
            SELECT n.schueler_id, n.fach_id, n.punkte,
                   RANK() OVER (ORDER BY punkte DESC) AS platz
            FROM note AS n
            ORDER BY punkte DESC, schueler_id
            """),),
            falsch=(_sql("""
            SELECT schueler_id, fach_id, punkte,
                   ROW_NUMBER() OVER (ORDER BY punkte DESC) AS platz
            FROM note
            ORDER BY punkte DESC, schueler_id
            """),),
        ),
        A(
            "Punkte je Schüler",
            "Zeige schueler_id, fach_id, punkte und die Summe der Punkte dieses Schülers als summe. Dieselbe Summe steht in jeder Zeile dieses Schülers. Nicht die Summe aller Schüler zusammen.",
            _sql("""
            SELECT schueler_id, fach_id, punkte,
                   SUM(punkte) OVER (PARTITION BY schueler_id) AS summe
            FROM note
            """),
            "Die Spalte summe wiederholt die Punkte-Summe dieses einen Schülers.",
            "schule",
            alt=(_sql("""
            SELECT n.schueler_id, n.fach_id, n.punkte,
                   SUM(punkte) OVER (PARTITION BY schueler_id) AS summe
            FROM note AS n
            """),),
            falsch=(_sql("""
            SELECT schueler_id, fach_id, punkte,
                   SUM(punkte) OVER () AS summe
            FROM note
            """),),
        ),
        A(
            "Platz ohne Lücke",
            "Zeige schueler_id, fach_id, punkte und den Platz als platz. Die höchsten Punkte stehen oben. Bei gleichen Punkten steht die kleinere Schüler-Nummer zuerst. Gleiche Punkte teilen sich den Platz. Der nächste Platz folgt direkt, ohne Lücke.",
            _sql("""
            SELECT schueler_id, fach_id, punkte,
                   DENSE_RANK() OVER (ORDER BY punkte DESC) AS platz
            FROM note
            ORDER BY punkte DESC, schueler_id
            """),
            "Gleicher Punktestand, gleicher Platz. Die nächste Punktzahl bekommt den direkt folgenden Platz.",
            "schule",
            alt=(_sql("""
            SELECT n.schueler_id, n.fach_id, n.punkte,
                   DENSE_RANK() OVER (ORDER BY punkte DESC) AS platz
            FROM note AS n
            ORDER BY punkte DESC, schueler_id
            """),),
            falsch=(_sql("""
            SELECT schueler_id, fach_id, punkte,
                   RANK() OVER (ORDER BY punkte DESC) AS platz
            FROM note
            ORDER BY punkte DESC, schueler_id
            """),),
        ),
        A(
            "Platz nach Seiten",
            "Zeige titel, seiten und die Nummer als nr. Die meisten Seiten stehen oben. Die Nummer zählt ab 1 ohne Lücke, jede Zeile bekommt eine eigene Nummer.",
            _sql("""
            SELECT titel, seiten,
                   ROW_NUMBER() OVER (ORDER BY seiten DESC) AS nr
            FROM buch
            ORDER BY seiten DESC, id
            """),
            "Das Buch mit den meisten Seiten bekommt die Nummer 1. Danach geht es abwärts.",
            "bibliothek",
            alt=(_sql("""
            SELECT b.titel, b.seiten,
                   ROW_NUMBER() OVER (ORDER BY seiten DESC) AS nr
            FROM buch AS b
            ORDER BY seiten DESC, id
            """),),
            falsch=(_sql("""
            SELECT titel, seiten,
                   ROW_NUMBER() OVER (ORDER BY seiten ASC) AS nr
            FROM buch
            ORDER BY seiten ASC, id
            """),),
        ),
        A(
            "Tore je Verein",
            "Zeige name, verein_id, tore und die Summe der Tore dieses Vereins als summe. Dieselbe Summe steht in jeder Zeile des Vereins. Ein Spieler ohne Verein hat nur seine eigenen Tore als Summe.",
            _sql("""
            SELECT name, verein_id, tore,
                   SUM(tore) OVER (PARTITION BY verein_id) AS summe
            FROM spieler
            """),
            "Die Spalte summe ist die Tor-Summe des Vereins und steht in jeder Zeile dieses Vereins. Ohne Verein zählt nur die eigene Zeile.",
            "fussball",
            alt=(_sql("""
            SELECT s.name, s.verein_id, s.tore,
                   SUM(tore) OVER (PARTITION BY verein_id) AS summe
            FROM spieler AS s
            """),),
            falsch=(_sql("""
            SELECT name, verein_id, tore,
                   SUM(tore) OVER () AS summe
            FROM spieler
            """),),
        ),
        A(
            "Nummer je Kunde",
            "Zeige kunde_id, id, datum und die Nummer als nr. Die Nummer zählt je Kunde bei 1 los, die ältere Bestellung zuerst. Bei gleichem Datum kommt die kleinere id zuerst. Die Zeilen stehen nach Kunde, dann nach Datum.",
            _sql("""
            SELECT kunde_id, id, datum,
                   ROW_NUMBER() OVER (PARTITION BY kunde_id ORDER BY datum, id) AS nr
            FROM bestellung
            ORDER BY kunde_id, datum, id
            """),
            "Jeder Kunde hat eine eigene Zählung. Seine älteste Bestellung hat die Nummer 1.",
            "shop",
            alt=(_sql("""
            SELECT b.kunde_id, b.id, b.datum,
                   ROW_NUMBER() OVER (PARTITION BY kunde_id ORDER BY datum, id) AS nr
            FROM bestellung AS b
            ORDER BY kunde_id, datum, id
            """),),
            falsch=(_sql("""
            SELECT kunde_id, id, datum,
                   ROW_NUMBER() OVER (ORDER BY datum, id) AS nr
            FROM bestellung
            ORDER BY kunde_id, datum, id
            """),),
        ),
        A(
            "Laufende Tore",
            "Zeige datum, heim_id, gast_id, die Tore des Spiels als tore und die laufende Summe als laufend. tore ist die Summe der beiden Seiten dieses Spiels. laufend zählt diese Tore vom ältesten Spiel bis zu diesem Datum mit. Das älteste Spiel steht oben.",
            _sql("""
            SELECT datum, heim_id, gast_id,
                   heim_tore + gast_tore AS tore,
                   SUM(heim_tore + gast_tore) OVER (ORDER BY datum) AS laufend
            FROM spiel
            ORDER BY datum
            """),
            "laufend wächst von Spiel zu Spiel. Es sind nicht nur die Tore dieses einen Spiels.",
            "fussball",
            alt=(_sql("""
            SELECT s.datum, s.heim_id, s.gast_id,
                   s.heim_tore + s.gast_tore AS tore,
                   SUM(heim_tore + gast_tore) OVER (ORDER BY datum) AS laufend
            FROM spiel AS s
            ORDER BY datum
            """),),
            falsch=(_sql("""
            SELECT datum, heim_id, gast_id,
                   heim_tore + gast_tore AS tore,
                   heim_tore + gast_tore AS laufend
            FROM spiel
            ORDER BY datum
            """),),
        ),
    ],
    "fussball",
))

GLOSSARY.append(begriff(
    "Fenster",
    "Eine Fensterfunktion rechnet über verwandte Zeilen, ohne sie zu einer Zeile zusammenzufalten. OVER legt das Fenster fest. Die neue Spalte braucht AS.",
    "SELECT name, tore, ROW_NUMBER() OVER (ORDER BY tore DESC) AS platz\nFROM spieler\nORDER BY tore DESC",
))
GLOSSARY.append(begriff(
    "Zeilennummer",
    "ROW_NUMBER zählt die Zeilen im Fenster. Jede Zeile bekommt eine eigene Nummer, auch bei Gleichstand.",
    "ROW_NUMBER() OVER (ORDER BY tore DESC) AS platz",
))
GLOSSARY.append(begriff(
    "Rang",
    "RANK gibt gleichen Werten denselben Platz. Der nächste Platz lässt eine Lücke.",
    "RANK() OVER (ORDER BY punkte DESC) AS platz",
))
GLOSSARY.append(begriff(
    "Dichter Rang",
    "DENSE_RANK gibt gleichen Werten denselben Platz. Der nächste Platz folgt ohne Lücke.",
    "DENSE_RANK() OVER (ORDER BY punkte DESC) AS platz",
))
GLOSSARY.append(begriff(
    "Aufteilung",
    "PARTITION BY teilt das Fenster in Gruppen. Die Rechnung beginnt in jeder Gruppe neu, die Zeilen bleiben stehen.",
    "SUM(tore) OVER (PARTITION BY verein_id) AS summe",
))
GLOSSARY.append(begriff(
    "Laufende Summe",
    "SUM(...) OVER (ORDER BY ...) addiert von der ersten Zeile des Fensters bis zur aktuellen Zeile, diese eingeschlossen.",
    "SUM(heim_tore + gast_tore) OVER (ORDER BY datum) AS laufend",
))
