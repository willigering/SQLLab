# Stufe 2 – Zusammenfassen (l07–l11)
import os

from baukasten import c, Q, A, T, lektion, begriff

HIER = os.path.dirname(os.path.abspath(__file__))
DATEN = os.path.normpath(os.path.join(HIER, "..", "..", "src", "SQLLab.Engine", "Daten"))


def skripte(*namen):
    # Erste Zeile ist CREATE, nicht „shop“: beide Dateien laufen als ein Setup.
    teile = []
    for name in namen:
        with open(os.path.join(DATEN, name + ".sql"), encoding="utf-8") as f:
            teile.append(f.read().strip())
    return "\n".join(teile) + "\n"


LESSONS = []
GLOSSARY = []

LESSONS.append(lektion(
    "l07", "Zählen", 2,
    "Aus vielen Zeilen wird eine Zahl: wie viele, wie viel zusammen, der Schnitt, der kleinste und der größte Wert.",
    """
## Eine Zahl aus vielen Zeilen

Bisher lieferte eine Abfrage eine Zeile je Schüler oder je Note. Oft brauchst du nur eine einzige Zahl für die ganze Tabelle.

- `COUNT(*)` zählt Zeilen
- `SUM(punkte)` addiert eine Spalte
- `AVG(punkte)` bildet den Durchschnitt
- `MIN(punkte)` sucht den kleinsten Wert
- `MAX(punkte)` sucht den größten Wert

Ohne Gruppe entsteht genau eine Ergebniszeile, egal wie viele Zeilen die Tabelle hat. `COUNT(*)` liefert 0, wenn keine Zeile passt. `SUM` über keine Zeile liefert ein leeres Feld.

## Die Spalte braucht einen Namen

Eine Zusammenfassung heißt von allein so wie der ganze Ausdruck. Mit `AS` gibst du ihr einen kurzen Namen:

```sql
SELECT COUNT(*) AS anzahl
FROM schueler
```

`COUNT(vorname)` zählt nur Zeilen, in denen der Vorname gefüllt ist. Bei den Schülern ist jeder Vorname gefüllt, darum kommt dieselbe Zahl heraus wie bei `COUNT(*)`.

## Der Durchschnitt als ganze Zahl

`AVG` liefert oft eine Kommazahl, zum Beispiel 10.8. `ROUND(AVG(punkte), 0)` rundet auf die Einerstelle, lässt aber in SQLite häufig 11.0 stehen. `CAST(... AS INTEGER)` macht daraus die ganze Zahl 11:

```sql
SELECT CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
FROM note
```

Eine 5 hinter dem Komma wird von der Null weg gerundet: 12.5 wird 13, 11.5 wird 12.
""",
    c("""
        SELECT COUNT(*) AS anzahl,
               SUM(punkte) AS summe,
               CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt,
               MIN(punkte) AS kleinste,
               MAX(punkte) AS groesste
        FROM note
    """),
    "Dieselben Funktionen gibt es in MySQL und MariaDB; der Durchschnitt hat dort oft Nachkommastellen, darum runden wir auf eine ganze Zahl.",
    [
        Q("Was zählt COUNT(*)?",
          ["nur gefüllte Zahlenfelder", "jede Zeile", "die Spalten", "die Tabellen"],
          1, "COUNT(*) zählt Zeilen, leere Felder eingeschlossen."),
        Q("Wozu steht AS hinter einer Zusammenfassung?",
          ["Es sortiert das Ergebnis", "Es benennt die Ergebnisspalte", "Es filtert Zeilen", "Es löscht Doppelte"],
          1, "AS gibt der Spalte den Namen, den die Aufgabe verlangt."),
        Q("Was macht MIN(punkte)?",
          ["den Durchschnitt", "die Summe", "den kleinsten Wert", "die Anzahl der Noten"],
          2, "MIN sucht den kleinsten Wert in der Spalte."),
        Q("Warum CAST(ROUND(AVG(punkte), 0) AS INTEGER)?",
          ["weil AVG sonst oft eine Kommazahl liefert", "weil COUNT keine Zeilen zählt", "weil SUM verboten ist", "weil die Tabelle sonst leer wird"],
          0, "AVG liefert zum Beispiel 10.8, ROUND und CAST machen daraus die ganze Zahl 11."),
    ],
    [
        A("Wie viele Schüler?",
          "Wie viele Schüler sind eingetragen? Die Spalte heißt anzahl.",
          c("""
            SELECT COUNT(*) AS anzahl
            FROM schueler
          """),
          "Jede Schülerzeile zählt einmal. Die Ergebnisspalte heißt anzahl.",
          "schule",
          alt=[c("""
            SELECT COUNT(id) AS anzahl
            FROM schueler
          """)],
          falsch=[c("""
            SELECT COUNT(*) AS anzahl
            FROM klasse
          """)],
          extra=[T(c("""
            schule
            INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
            VALUES (8, 'Pia', 'Kurz', 1, '2012-02-02')
          """))]),
        A("Wie viele Noten?",
          "Wie viele Noten sind eingetragen? Die Spalte heißt anzahl.",
          c("""
            SELECT COUNT(*) AS anzahl
            FROM note
          """),
          "Jede Notenzeile zählt einmal. Die Ergebnisspalte heißt anzahl.",
          "schule",
          alt=[c("""
            SELECT COUNT(id) AS anzahl
            FROM note
          """)],
          falsch=[c("""
            SELECT COUNT(*) AS anzahl
            FROM fach
          """)],
          extra=[T(c("""
            schule
            INSERT INTO note (id, schueler_id, fach_id, punkte)
            VALUES (11, 6, 1, 10)
          """))]),
        A("Punkte zusammen",
          "Wie groß ist die Summe aller Punkte? Die Spalte heißt summe.",
          c("""
            SELECT SUM(punkte) AS summe
            FROM note
          """),
          "Alle Punkte gehören zu einer einzigen Zahl. Die Spalte heißt summe.",
          "schule",
          alt=[c("""
            SELECT SUM(punkte) AS summe
            FROM note
            WHERE id IS NOT NULL
          """)],
          falsch=[c("""
            SELECT COUNT(*) AS summe
            FROM note
          """)],
          extra=[T(c("""
            schule
            UPDATE note SET punkte = 13 WHERE id = 1
          """))]),
        A("Durchschnitt der Punkte",
          "Wie hoch ist der Durchschnitt der Punkte, auf eine ganze Zahl gerundet? Die Spalte heißt schnitt.",
          c("""
            SELECT CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
            FROM note
          """),
          "Runde den Durchschnitt so, dass keine Nachkommastelle übrig bleibt. Die Spalte heißt schnitt.",
          "schule",
          alt=[c("""
            SELECT CAST(ROUND(SUM(punkte) * 1.0 / COUNT(*), 0) AS INTEGER) AS schnitt
            FROM note
          """)],
          falsch=[c("""
            SELECT AVG(punkte) AS schnitt
            FROM note
          """)],
          extra=[T(c("""
            schule
            UPDATE note SET punkte = 1 WHERE id = 7
          """))]),
        A("Kleinste Punktzahl",
          "Wie hoch ist die kleinste Punktzahl? Die Spalte heißt kleinste.",
          c("""
            SELECT MIN(punkte) AS kleinste
            FROM note
          """),
          "Gesucht ist der kleinste Punktewert, nicht die Summe. Die Spalte heißt kleinste.",
          "schule",
          alt=[c("""
            SELECT punkte AS kleinste
            FROM note
            ORDER BY punkte
            LIMIT 1
          """)],
          falsch=[c("""
            SELECT MAX(punkte) AS kleinste
            FROM note
          """)],
          extra=[T(c("""
            schule
            UPDATE note SET punkte = 9 WHERE id = 7
          """))]),
        A("Größte Punktzahl",
          "Wie hoch ist die größte Punktzahl? Die Spalte heißt groesste.",
          c("""
            SELECT MAX(punkte) AS groesste
            FROM note
          """),
          "Gesucht ist der größte Punktewert. Die Spalte heißt groesste.",
          "schule",
          alt=[c("""
            SELECT punkte AS groesste
            FROM note
            ORDER BY punkte DESC
            LIMIT 1
          """)],
          falsch=[c("""
            SELECT MIN(punkte) AS groesste
            FROM note
          """)],
          extra=[T(c("""
            schule
            UPDATE note SET punkte = 20 WHERE id = 5
          """))]),
        A("Wie viele Artikel?",
          "Wie viele Artikel gibt es im Laden? Die Spalte heißt anzahl.",
          c("""
            SELECT COUNT(*) AS anzahl
            FROM artikel
          """),
          "Jede Artikelzeile zählt einmal. Die Spalte heißt anzahl.",
          "shop",
          alt=[c("""
            SELECT COUNT(id) AS anzahl
            FROM artikel
          """)],
          falsch=[c("""
            SELECT COUNT(*) AS anzahl
            FROM position
          """)],
          extra=[T(c("""
            shop
            INSERT INTO artikel (id, name, preis, lager)
            VALUES (5, 'Block', 3, 20)
          """))]),
        A("Tore zusammen",
          "Wie viele Tore haben alle Spieler zusammen? Die Spalte heißt summe.",
          c("""
            SELECT SUM(tore) AS summe
            FROM spieler
          """),
          "Die Tore aller Spieler gehören zu einer Zahl, auch ohne Verein. Die Spalte heißt summe.",
          "fussball",
          alt=[c("""
            SELECT SUM(tore) AS summe
            FROM spieler
            WHERE id IS NOT NULL
          """)],
          falsch=[c("""
            SELECT COUNT(*) AS summe
            FROM spieler
          """)],
          extra=[T(c("""
            fussball
            UPDATE spieler SET tore = 2 WHERE id = 6
          """))]),
    ],
    "schule",
))

LESSONS.append(lektion(
    "l08", "Gruppen", 2,
    "GROUP BY fasst Zeilen mit demselben Wert zusammen, zum Beispiel alle Schüler einer Klasse.",
    """
## Viele Zeilen, eine je Gruppe

`GROUP BY` teilt die Tabelle in Gruppen. Alle Zeilen mit demselben Wert landen in einer Gruppe, und aus jeder Gruppe wird eine Ergebniszeile.

```sql
SELECT klasse_id, COUNT(*) AS anzahl
FROM schueler
GROUP BY klasse_id
```

Neben der Gruppenspalte stehen Zusammenfassungen: `COUNT(*)` zählt die Zeilen der Gruppe, `SUM` addiert nur in der Gruppe, `AVG`, `MIN` und `MAX` gelten ebenfalls je Gruppe.

Jede Spalte im Ergebnis muss entweder in der Gruppe stehen oder selbst eine Zusammenfassung sein. Sonst wäre unklar, welcher Wert aus der Gruppe gemeint ist.

## Leere Felder bleiben eine Gruppe

Ein leeres Feld ist ein eigener Wert. Alle Schüler ohne Klasse bilden zusammen eine Gruppe, nicht mehrere und auch nicht null Zeilen. Dasselbe gilt für einen Spieler ohne Verein oder ein Buch ohne Autor.

`COUNT(*)` zählt diese Zeile mit. `COUNT(klasse_id)` lässt sie weg, weil das Feld leer ist. Wenn die Zeile mitzählen soll, nimm `COUNT(*)` oder `COUNT(id)`.

## Durchschnitt je Gruppe

Auch je Schüler oder je Fach rundest du den Schnitt auf eine ganze Zahl:

```sql
SELECT schueler_id,
       CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
FROM note
GROUP BY schueler_id
```

Schüler ohne Note fehlen hier, weil es für sie keine Zeile in `note` gibt.

Vergiss `GROUP BY` nicht. SQLite rechnet sonst still eine einzige Gesamtzahl und zeigt daneben irgendeine Klasse. Das ist fast nie das, was du wolltest.
""",
    c("""
        SELECT klasse_id, COUNT(*) AS anzahl
        FROM schueler
        GROUP BY klasse_id
    """),
    "MySQL lässt mit ONLY_FULL_GROUP_BY nur Spalten zu, die in der Gruppe stehen oder selbst zusammengefasst sind.",
    [
        Q("Was bewirkt GROUP BY klasse_id?",
          ["Es löscht die Klasse", "Es macht je Klasse eine Zeile", "Es sortiert nur nach dem Namen", "Es verbindet zwei Dateien"],
          1, "Zeilen mit derselben klasse_id werden zu einer Gruppe."),
        Q("Was passiert mit einem leeren Feld in der Gruppenspalte?",
          ["Die Zeile fällt immer weg", "Alle leeren Felder bilden zusammen eine Gruppe", "Die Abfrage ist ungültig", "Das Feld wird zu 0"],
          1, "SQLite fasst die leeren Felder zu einer eigenen Gruppe zusammen."),
        Q("Was verlangt MySQL im Modus ONLY_FULL_GROUP_BY?",
          ["jede freie Spalte muss in der Gruppe stehen oder selbst zusammengefasst sein", "gar keine Spalte im Ergebnis", "immer eine Sortierung", "höchstens eine Zeile in der Tabelle"],
          0, "Neben der Gruppe dürfen nur Zusammenfassungen wie COUNT oder SUM stehen."),
    ],
    [
        A("Schüler je Klasse",
          "Wie viele Schüler hat jede Klasse? Schüler ohne Klasse bleiben eine eigene Zeile. Die Spalten heißen klasse_id und anzahl.",
          c("""
            SELECT klasse_id, COUNT(*) AS anzahl
            FROM schueler
            GROUP BY klasse_id
          """),
          "Fasse gleiche Klassen zusammen. Ein leeres Feld bei der Klasse bleibt eine eigene Zeile.",
          "schule",
          alt=[c("""
            SELECT klasse_id, COUNT(id) AS anzahl
            FROM schueler
            GROUP BY klasse_id
          """)],
          falsch=[c("""
            SELECT klasse_id, COUNT(*) AS anzahl
            FROM schueler
          """)]),
        A("Noten je Fach",
          "Wie viele Noten gibt es in jedem Fach? Die Spalten heißen fach_id und anzahl.",
          c("""
            SELECT fach_id, COUNT(*) AS anzahl
            FROM note
            GROUP BY fach_id
          """),
          "Fasse die Noten je Fach zusammen. Die Spalten heißen fach_id und anzahl.",
          "schule",
          alt=[c("""
            SELECT fach_id, COUNT(id) AS anzahl
            FROM note
            GROUP BY fach_id
          """)],
          falsch=[c("""
            SELECT fach_id, COUNT(*) AS anzahl
            FROM note
          """)]),
        A("Kunden je Stadt",
          "Wie viele Kunden wohnen in jeder Stadt? Die Spalten heißen stadt und anzahl.",
          c("""
            SELECT stadt, COUNT(*) AS anzahl
            FROM kunde
            GROUP BY stadt
          """),
          "Fasse die Kunden je Stadt zusammen.",
          "shop",
          alt=[c("""
            SELECT stadt, COUNT(id) AS anzahl
            FROM kunde
            GROUP BY stadt
          """)],
          falsch=[c("""
            SELECT stadt, COUNT(*) AS anzahl
            FROM kunde
          """)]),
        A("Tore je Verein",
          "Wie viele Tore haben die Spieler je Verein zusammen? Ein Spieler ohne Verein bleibt eine eigene Zeile. Die Spalten heißen verein_id und summe.",
          c("""
            SELECT verein_id, SUM(tore) AS summe
            FROM spieler
            GROUP BY verein_id
          """),
          "Addiere die Tore je Verein. Ein leeres Feld beim Verein bleibt eine eigene Zeile.",
          "fussball",
          alt=[c("""
            SELECT verein_id, SUM(COALESCE(tore, 0)) AS summe
            FROM spieler
            GROUP BY verein_id
          """)],
          falsch=[c("""
            SELECT verein_id, SUM(tore) AS summe
            FROM spieler
          """)]),
        A("Menge je Bestellung",
          "Wie groß ist die bestellte Menge je Bestellung insgesamt? Die Spalten heißen bestellung_id und summe.",
          c("""
            SELECT bestellung_id, SUM(menge) AS summe
            FROM position
            GROUP BY bestellung_id
          """),
          "Addiere die Mengen, die zur selben Bestellung gehören.",
          "shop",
          alt=[c("""
            SELECT bestellung_id, SUM(COALESCE(menge, 0)) AS summe
            FROM position
            GROUP BY bestellung_id
          """)],
          falsch=[c("""
            SELECT bestellung_id, SUM(menge) AS summe
            FROM position
          """)]),
        A("Bücher je Autor",
          "Wie viele Bücher gehören zu jedem Autor? Ein Buch ohne Autor bleibt eine eigene Zeile. Die Spalten heißen autor_id und anzahl.",
          c("""
            SELECT autor_id, COUNT(*) AS anzahl
            FROM buch
            GROUP BY autor_id
          """),
          "Fasse die Bücher je Autor zusammen. Ein leeres Feld beim Autor bleibt eine eigene Zeile.",
          "bibliothek",
          alt=[c("""
            SELECT autor_id, COUNT(id) AS anzahl
            FROM buch
            GROUP BY autor_id
          """)],
          falsch=[c("""
            SELECT autor_id, COUNT(*) AS anzahl
            FROM buch
          """)]),
        A("Schnitt je Schüler",
          "Wie hoch ist der Punkteschnitt jedes Schülers, der Noten hat, auf eine ganze Zahl gerundet? Die Spalten heißen schueler_id und schnitt.",
          c("""
            SELECT schueler_id,
                   CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
            FROM note
            GROUP BY schueler_id
          """),
          "Bilde je Schüler den Durchschnitt und runde ihn auf eine ganze Zahl.",
          "schule",
          alt=[c("""
            SELECT schueler_id,
                   CAST(ROUND(SUM(punkte) * 1.0 / COUNT(*), 0) AS INTEGER) AS schnitt
            FROM note
            GROUP BY schueler_id
          """)],
          falsch=[c("""
            SELECT schueler_id,
                   CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
            FROM note
          """)]),
        A("Spieler je Position",
          "Wie viele Spieler gibt es auf jeder Position? Die Spalten heißen position und anzahl.",
          c("""
            SELECT position, COUNT(*) AS anzahl
            FROM spieler
            GROUP BY position
          """),
          "Fasse die Spieler je Position zusammen.",
          "fussball",
          alt=[c("""
            SELECT position, COUNT(id) AS anzahl
            FROM spieler
            GROUP BY position
          """)],
          falsch=[c("""
            SELECT position, COUNT(*) AS anzahl
            FROM spieler
          """)]),
    ],
    "schule",
))

LESSONS.append(lektion(
    "l09", "Gruppen filtern", 2,
    "HAVING wirft ganze Gruppen weg. WHERE gilt nur für einzelne Zeilen, bevor zusammengefasst wird.",
    """
## Erst gruppieren, dann filtern

`WHERE` entscheidet, welche Zeilen überhaupt in die Gruppen kommen. `HAVING` entscheidet danach, welche Gruppen im Ergebnis bleiben.

Eine Klasse mit zwei Schülern soll bleiben, eine mit einem Schüler soll weg. Das kannst du nicht an einer einzelnen Zeile sehen. Du zählst zuerst und filterst die Zahl:

```sql
SELECT klasse_id, COUNT(*) AS anzahl
FROM schueler
GROUP BY klasse_id
HAVING COUNT(*) > 1
```

Die Bedingung hinter `HAVING` darf `COUNT`, `SUM`, `AVG`, `MIN` und `MAX` benutzen. Dieselbe Bedingung in `WHERE` ist ein Fehler, weil die Gruppe dort noch nicht existiert.

## Schnitt und Summe

Beim Punkteschnitt rundest du wieder auf eine ganze Zahl und vergleichst diese ganze Zahl:

```sql
SELECT fach_id,
       CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
FROM note
GROUP BY fach_id
HAVING CAST(ROUND(AVG(punkte), 0) AS INTEGER) >= 12
```

`SUM(menge) >= 4` heißt: die Mengen der Gruppe zusammen, nicht eine einzelne Bestellzeile. Eine Zeile mit Menge 2 und eine mit Menge 2 ergeben 4 und bleiben. Eine einzelne Zeile mit Menge 3 fällt weg, wenn du mindestens 4 verlangst.

Ohne `HAVING` zeigt die Abfrage jede Gruppe, auch die zu kleinen. Das ist die häufigste Falle.
""",
    c("""
        SELECT klasse_id, COUNT(*) AS anzahl
        FROM schueler
        GROUP BY klasse_id
        HAVING COUNT(*) > 1
    """),
    "HAVING gibt es in MySQL genauso, und ONLY_FULL_GROUP_BY verlangt dort weiterhin gruppierte Spalten.",
    [
        Q("Was filtert HAVING?",
          ["einzelne Zeilen vor dem Zusammenfassen", "fertige Gruppen", "den Dateinamen", "nur leere Felder"],
          1, "HAVING entscheidet, welche Gruppen im Ergebnis bleiben."),
        Q("Wann gehört eine Bedingung in WHERE?",
          ["wenn sie einzelne Zeilen vor dem Zusammenfassen betrifft", "wenn sie die Anzahl der Gruppe meint", "wenn zwei Ergebnisse untereinander gelegt werden", "nie"],
          0, "WHERE filtert Zeilen, HAVING filtert Gruppen."),
        Q("Eine Gruppe hat einen Schüler. Was macht HAVING COUNT(*) > 1?",
          ["behält sie", "wirft sie weg", "verdoppelt sie", "macht daraus eine Summe"],
          1, "Die Gruppe erfüllt die Bedingung nicht und fällt weg."),
    ],
    [
        A("Große Klassen",
          "Welche Klassen haben mehr als einen Schüler? Eine Klasse mit nur einem Schüler fällt weg. Die Spalten heißen klasse_id und anzahl.",
          c("""
            SELECT klasse_id, COUNT(*) AS anzahl
            FROM schueler
            GROUP BY klasse_id
            HAVING COUNT(*) > 1
          """),
          "Erst zusammenfassen, dann nur die Klassen behalten, die mehr als einen Schüler haben.",
          "schule",
          alt=[c("""
            SELECT klasse_id, anzahl
            FROM (
              SELECT klasse_id, COUNT(*) AS anzahl
              FROM schueler
              GROUP BY klasse_id
            )
            WHERE anzahl > 1
          """)],
          falsch=[c("""
            SELECT klasse_id, COUNT(*) AS anzahl
            FROM schueler
            GROUP BY klasse_id
          """)]),
        A("Starke Fächer",
          "Bei welchen Fächern ist der Punkteschnitt, auf eine ganze Zahl gerundet, mindestens 12? Die Spalten heißen fach_id und schnitt.",
          c("""
            SELECT fach_id,
                   CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
            FROM note
            GROUP BY fach_id
            HAVING CAST(ROUND(AVG(punkte), 0) AS INTEGER) >= 12
          """),
          "Runde den Schnitt je Fach auf eine ganze Zahl und behalte nur Fächer ab 12.",
          "schule",
          alt=[c("""
            SELECT fach_id, schnitt
            FROM (
              SELECT fach_id,
                     CAST(ROUND(SUM(punkte) * 1.0 / COUNT(*), 0) AS INTEGER) AS schnitt
              FROM note
              GROUP BY fach_id
            )
            WHERE schnitt >= 12
          """)],
          falsch=[c("""
            SELECT fach_id,
                   CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt
            FROM note
            GROUP BY fach_id
          """)],
          extra=[T(c("""
            schule
            UPDATE note SET punkte = 15 WHERE id = 7
          """))]),
        A("Städte mit mehreren Kunden",
          "In welchen Städten wohnt mehr als ein Kunde? Die Spalten heißen stadt und anzahl.",
          c("""
            SELECT stadt, COUNT(*) AS anzahl
            FROM kunde
            GROUP BY stadt
            HAVING COUNT(*) > 1
          """),
          "Fasse je Stadt zusammen und behalte nur Städte mit mehr als einem Kunden.",
          "shop",
          alt=[c("""
            SELECT stadt, anzahl
            FROM (
              SELECT stadt, COUNT(*) AS anzahl
              FROM kunde
              GROUP BY stadt
            )
            WHERE anzahl > 1
          """)],
          falsch=[c("""
            SELECT stadt, COUNT(*) AS anzahl
            FROM kunde
            GROUP BY stadt
          """)],
          extra=[T(c("""
            shop
            INSERT INTO kunde (id, name, stadt)
            VALUES (5, 'Mara Hoff', 'Bielefeld')
          """))]),
        A("Vielausleiher",
          "Welche Leser haben mehr als eine Ausleihe? Die Spalten heißen leser und anzahl.",
          c("""
            SELECT leser, COUNT(*) AS anzahl
            FROM ausleihe
            GROUP BY leser
            HAVING COUNT(*) > 1
          """),
          "Fasse je Leser zusammen und behalte nur Leser mit mehr als einer Ausleihe.",
          "bibliothek",
          alt=[c("""
            SELECT leser, anzahl
            FROM (
              SELECT leser, COUNT(*) AS anzahl
              FROM ausleihe
              GROUP BY leser
            )
            WHERE anzahl > 1
          """)],
          falsch=[c("""
            SELECT leser, COUNT(*) AS anzahl
            FROM ausleihe
            GROUP BY leser
          """)]),
        A("Oft bestellt",
          "Welche Artikel wurden insgesamt in einer Menge von mindestens 4 bestellt? Die Spalten heißen artikel_id und summe.",
          c("""
            SELECT artikel_id, SUM(menge) AS summe
            FROM position
            GROUP BY artikel_id
            HAVING SUM(menge) >= 4
          """),
          "Addiere die Mengen je Artikel und behalte nur Summen ab 4.",
          "shop",
          alt=[c("""
            SELECT artikel_id, summe
            FROM (
              SELECT artikel_id, SUM(menge) AS summe
              FROM position
              GROUP BY artikel_id
            )
            WHERE summe >= 4
          """)],
          falsch=[c("""
            SELECT artikel_id, SUM(menge) AS summe
            FROM position
            GROUP BY artikel_id
          """)]),
        A("Treffsichere Vereine",
          "Welche Vereine kommen mit den Toren ihrer Spieler auf mindestens 5? Die Spalten heißen verein_id und summe.",
          c("""
            SELECT verein_id, SUM(tore) AS summe
            FROM spieler
            GROUP BY verein_id
            HAVING SUM(tore) >= 5
          """),
          "Addiere die Tore je Verein und behalte nur Vereine ab 5 Toren.",
          "fussball",
          alt=[c("""
            SELECT verein_id, summe
            FROM (
              SELECT verein_id, SUM(tore) AS summe
              FROM spieler
              GROUP BY verein_id
            )
            WHERE summe >= 5
          """)],
          falsch=[c("""
            SELECT verein_id, SUM(tore) AS summe
            FROM spieler
            GROUP BY verein_id
          """)]),
        A("Mehrere Noten",
          "Welche Schüler haben mehr als eine Note? Die Spalten heißen schueler_id und anzahl.",
          c("""
            SELECT schueler_id, COUNT(*) AS anzahl
            FROM note
            GROUP BY schueler_id
            HAVING COUNT(*) > 1
          """),
          "Fasse die Noten je Schüler zusammen und behalte nur Schüler mit mehr als einer Note.",
          "schule",
          alt=[c("""
            SELECT schueler_id, anzahl
            FROM (
              SELECT schueler_id, COUNT(*) AS anzahl
              FROM note
              GROUP BY schueler_id
            )
            WHERE anzahl > 1
          """)],
          falsch=[c("""
            SELECT schueler_id, COUNT(*) AS anzahl
            FROM note
            GROUP BY schueler_id
          """)]),
        A("Große Bestellungen",
          "Welche Bestellungen haben insgesamt eine Menge größer als 3? Die Spalten heißen bestellung_id und summe.",
          c("""
            SELECT bestellung_id, SUM(menge) AS summe
            FROM position
            GROUP BY bestellung_id
            HAVING SUM(menge) > 3
          """),
          "Addiere die Mengen je Bestellung und behalte nur Bestellungen über 3.",
          "shop",
          alt=[c("""
            SELECT bestellung_id, summe
            FROM (
              SELECT bestellung_id, SUM(menge) AS summe
              FROM position
              GROUP BY bestellung_id
            )
            WHERE summe > 3
          """)],
          falsch=[c("""
            SELECT bestellung_id, SUM(menge) AS summe
            FROM position
            GROUP BY bestellung_id
          """)]),
    ],
    "schule",
))

LESSONS.append(lektion(
    "l10", "Zusammenlegen", 2,
    "UNION legt zwei Ergebnisse untereinander und behält jede Zeile nur einmal.",
    """
## Zwei Listen, eine Spalte

`UNION` setzt das Ergebnis von zwei Abfragen untereinander. Beide Seiten brauchen dieselbe Anzahl Spalten. Die Spaltennamen kommen von der ersten Abfrage, die zweite muss nur von der Art her passen: Text unter Text, Zahl unter Zahl.

```sql
SELECT name FROM klasse
UNION
SELECT name FROM fach
```

Klassennamen und Fächernamen stehen danach in einer Spalte `name`.

## Jede Zeile nur einmal

`UNION` streicht doppelte Zeilen. Kommt derselbe Text auf beiden Seiten vor, bleibt er einmal stehen. Auch Wiederholungen innerhalb einer Seite fallen weg.

`UNION ALL` behält jede Zeile, auch die doppelten. Das ist richtig, wenn du Wiederholungen zählen willst. Wenn jeder Name nur einmal vorkommen soll, ist `UNION ALL` falsch.

Die beiden Seiten tauschst du nur, wenn die erste Seite der Ergebnisspalte denselben Namen gibt. Eine Sortierung verlangt diese Lektion nicht. Ohne `ORDER BY` ist die Reihenfolge egal.
""",
    c("""
        SELECT name FROM klasse
        UNION
        SELECT name FROM fach
    """),
    "UNION verlangt auch in MySQL auf beiden Seiten dieselbe Anzahl Spalten.",
    [
        Q("Was macht UNION mit zwei gleichen Zeilen?",
          ["lässt beide stehen", "behält nur eine", "wirft beide weg", "sortiert sie absteigend"],
          1, "UNION entfernt doppelte Zeilen."),
        Q("Was macht UNION ALL anders?",
          ["es löscht doppelte Zeilen", "es behält auch doppelte Zeilen", "es kann nur Zahlen lesen", "es verlangt eine Gruppe"],
          1, "ALL heißt: alle Zeilen bleiben, auch Wiederholungen."),
        Q("Was müssen beide Seiten einer Vereinigung gemeinsam haben?",
          ["dieselbe Anzahl Spalten", "denselben Tabellennamen", "ein leeres Feld", "eine Sortierung"],
          0, "Die Spaltenzahl muss übereinstimmen, die Spaltennamen dürfen sich unterscheiden."),
    ],
    [
        A("Klassen und Fächer",
          "Lege Klassennamen und Fächernamen untereinander in eine Spalte name. Jedes Wort nur einmal.",
          c("""
            SELECT name FROM klasse
            UNION
            SELECT name FROM fach
          """),
          "Beide Namenslisten gehören in eine Spalte. Dasselbe Wort soll nicht doppelt stehen.",
          "schule",
          alt=[c("""
            SELECT name FROM fach
            UNION
            SELECT name FROM klasse
          """)],
          falsch=[c("""
            SELECT name FROM klasse
            UNION
            SELECT raum FROM klasse
          """)]),
        A("Städte aus zwei Welten",
          "Lege die Städte der Kunden und die Städte der Vereine untereinander in eine Spalte stadt. Jede Stadt nur einmal.",
          c("""
            SELECT stadt FROM kunde
            UNION
            SELECT stadt FROM verein
          """),
          "Städte, die auf beiden Seiten vorkommen, bleiben nur einmal stehen.",
          skripte("shop", "fussball"),
          alt=[c("""
            SELECT stadt FROM verein
            UNION
            SELECT stadt FROM kunde
          """)],
          falsch=[c("""
            SELECT stadt FROM kunde
            UNION ALL
            SELECT stadt FROM verein
          """)]),
        A("Schüler und Leser",
          "Lege die Vornamen der Schüler und die Namen der Leser untereinander in eine Spalte name. Jeder Name nur einmal.",
          c("""
            SELECT vorname AS name
            FROM schueler
            UNION
            SELECT leser
            FROM ausleihe
          """),
          "Beide Namenslisten gehören in eine Spalte. Doppelte Namen bleiben nur einmal stehen.",
          skripte("schule", "bibliothek"),
          alt=[c("""
            SELECT leser AS name
            FROM ausleihe
            UNION
            SELECT vorname
            FROM schueler
          """)],
          falsch=[c("""
            SELECT vorname AS name
            FROM schueler
            UNION ALL
            SELECT leser
            FROM ausleihe
          """)]),
        A("Lange und neue Bücher",
          "Lege Buchtitel mit mehr als 200 Seiten und Buchtitel ab dem Jahr 2020 untereinander in eine Spalte titel. Jeder Titel nur einmal.",
          c("""
            SELECT titel
            FROM buch
            WHERE seiten > 200
            UNION
            SELECT titel
            FROM buch
            WHERE jahr >= 2020
          """),
          "Ein Titel, der in beiden Mengen liegt, bleibt nur einmal stehen.",
          "bibliothek",
          alt=[c("""
            SELECT titel
            FROM buch
            WHERE jahr >= 2020
            UNION
            SELECT titel
            FROM buch
            WHERE seiten > 200
          """)],
          falsch=[c("""
            SELECT titel
            FROM buch
            WHERE seiten > 200
            UNION ALL
            SELECT titel
            FROM buch
            WHERE jahr >= 2020
          """)]),
        A("Spieler und Kunden",
          "Lege die Namen der Spieler und die Namen der Kunden untereinander in eine Spalte name. Jeder Name nur einmal.",
          c("""
            SELECT name FROM spieler
            UNION
            SELECT name FROM kunde
          """),
          "Dieselben Namen aus beiden Listen bleiben nur einmal stehen.",
          skripte("fussball", "shop"),
          alt=[c("""
            SELECT name FROM kunde
            UNION
            SELECT name FROM spieler
          """)],
          falsch=[c("""
            SELECT name FROM spieler
            UNION ALL
            SELECT name FROM kunde
          """)]),
        A("Heim und Gast",
          "Lege die Nummern der Heimvereine und die Nummern der Gastvereine untereinander in eine Spalte nummer. Jede Nummer nur einmal.",
          c("""
            SELECT heim_id AS nummer
            FROM spiel
            UNION
            SELECT gast_id
            FROM spiel
          """),
          "Dieselbe Nummer bleibt nur einmal stehen, auch wenn sie mehrfach vorkommt.",
          "fussball",
          alt=[c("""
            SELECT gast_id AS nummer
            FROM spiel
            UNION
            SELECT heim_id
            FROM spiel
          """)],
          falsch=[c("""
            SELECT heim_id AS nummer
            FROM spiel
            UNION ALL
            SELECT gast_id
            FROM spiel
          """)]),
        A("Autoren und Leser",
          "Lege die Namen der Autoren und die Namen der Leser untereinander in eine Spalte name. Jeder Name nur einmal.",
          c("""
            SELECT name FROM autor
            UNION
            SELECT leser FROM ausleihe
          """),
          "Beide Listen gehören in eine Spalte. Doppelte Namen bleiben nur einmal stehen.",
          "bibliothek",
          alt=[c("""
            SELECT leser AS name
            FROM ausleihe
            UNION
            SELECT name
            FROM autor
          """)],
          falsch=[c("""
            SELECT name FROM autor
            UNION ALL
            SELECT leser FROM ausleihe
          """)]),
        A("Bestellt oder kein Lager",
          "Lege die Namen bestellter Artikel und die Namen von Artikeln mit Lager 0 untereinander in eine Spalte name. Jeder Name nur einmal.",
          c("""
            SELECT name
            FROM artikel
            WHERE id IN (SELECT artikel_id FROM position)
            UNION
            SELECT name
            FROM artikel
            WHERE lager = 0
          """),
          "Ein Artikel, der bestellt ist und zugleich Lager 0 hat, bleibt nur einmal stehen.",
          "shop",
          alt=[c("""
            SELECT a.name
            FROM position p
            JOIN artikel a ON a.id = p.artikel_id
            UNION
            SELECT name
            FROM artikel
            WHERE lager = 0
          """)],
          falsch=[c("""
            SELECT a.name
            FROM position p
            JOIN artikel a ON a.id = p.artikel_id
            UNION ALL
            SELECT name
            FROM artikel
            WHERE lager = 0
          """)]),
    ],
    "schule",
))

LESSONS.append(lektion(
    "l11", "Unterabfragen", 2,
    "Eine Unterabfrage ist eine Abfrage in der Abfrage. Damit filterst du nach einem Wert, den du erst nachschlagen musst.",
    """
## Eine Abfrage in Klammern

Die innere Abfrage steht in Klammern und läuft für die äußere. Sie kann einen einzelnen Wert liefern oder eine Liste aus einer Spalte.

Ein einzelner Wert passt zu `=`, `>` oder `<`:

```sql
SELECT vorname
FROM schueler
WHERE klasse_id = (SELECT id FROM klasse WHERE name = '8a')
```

Die innere Abfrage findet die id der Klasse 8a. Die äußere behält nur Schüler mit genau dieser id. Liefert die innere Abfrage mehr als einen Wert, bricht `=` ab. Dann brauchst du `IN`.

## Eine Liste mit IN

`IN` prüft, ob der Wert in der Liste vorkommt:

```sql
SELECT name
FROM kunde
WHERE id IN (SELECT kunde_id FROM bestellung)
```

Kunden ohne Bestellung fehlen. Dieselbe Idee trägt einen Verbund: die Tabellen an der passenden Nummer verbinden und doppelt genannte Namen mit `GROUP BY` oder `DISTINCT` auf eine Zeile bringen. Die Spalten müssen am Ende dieselben sein.

## Der kleinste Preis als Grenze

`MIN` in der inneren Abfrage liefert die Grenze, die äußere vergleicht jede Zeile damit:

```sql
SELECT vorname
FROM schueler
WHERE id IN (
  SELECT schueler_id FROM note WHERE punkte = (SELECT MAX(punkte) FROM note)
)
```

Eine fest eingetippte Zahl trifft nur die aktuellen Daten. Die innere Abfrage trifft auch dann noch, wenn sich der größte oder kleinste Wert ändert.

Ein leeres Rückgabefeld prüfst du mit `IS NULL`: das Buch ist noch nicht zurück.
""",
    c("""
        SELECT vorname
        FROM schueler
        WHERE klasse_id = (SELECT id FROM klasse WHERE name = '8a')
    """),
    "Unterabfragen schreibt man in MySQL genauso, und LIMIT gibt es dort auch.",
    [
        Q("Was ist eine Unterabfrage?",
          ["eine Abfrage in Klammern innerhalb einer anderen", "ein zweiter Dateiname", "ein anderer Name für GROUP BY", "ein Kommentar"],
          0, "Die innere Abfrage liefert einen Wert oder eine Liste für die äußere."),
        Q("Wann darf eine Unterabfrage mit = verglichen werden?",
          ["wenn sie genau einen Wert liefert", "wenn sie immer mehrere Spalten hat", "nur zusammen mit UNION ALL", "nie"],
          0, "Ein einzelner Vergleich braucht einen einzelnen Wert, zum Beispiel eine id."),
        Q("Womit entsteht oft dasselbe Ergebnis ohne Unterabfrage?",
          ["mit einem JOIN der passenden Tabellen", "nur mit einer fest eingetippten Zahl", "gar nicht", "nur mit UNION ALL"],
          0, "Ein JOIN kann dieselbe Einschränkung ausdrücken, wenn die Spalten gleich sind."),
    ],
    [
        A("Klasse 8a",
          "Welche Vornamen haben die Schüler der Klasse 8a?",
          c("""
            SELECT vorname
            FROM schueler
            WHERE klasse_id = (SELECT id FROM klasse WHERE name = '8a')
          """),
          "Nur die Schüler, deren Klasse 8a heißt.",
          "schule",
          alt=[c("""
            SELECT s.vorname
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
            WHERE k.name = '8a'
          """)],
          falsch=[c("""
            SELECT vorname
            FROM schueler
          """)]),
        A("Bücher von Kurt Holm",
          "Welche Titel haben die Bücher von Kurt Holm?",
          c("""
            SELECT titel
            FROM buch
            WHERE autor_id = (SELECT id FROM autor WHERE name = 'Kurt Holm')
          """),
          "Nur die Bücher dieses Autors.",
          "bibliothek",
          alt=[c("""
            SELECT b.titel
            FROM buch b
            JOIN autor a ON a.id = b.autor_id
            WHERE a.name = 'Kurt Holm'
          """)],
          falsch=[c("""
            SELECT titel
            FROM buch
          """)]),
        A("Teurer als der günstigste",
          "Welche Artikelnamen haben einen Preis über dem kleinsten Preis?",
          c("""
            SELECT name
            FROM artikel
            WHERE preis > (SELECT MIN(preis) FROM artikel)
          """),
          "Vergleiche jeden Preis mit dem kleinsten Preis, nicht mit einer fest eingetippten Zahl.",
          "shop",
          alt=[c("""
            SELECT a.name
            FROM artikel a
            JOIN artikel b ON b.preis < a.preis
            GROUP BY a.name
          """)],
          falsch=[c("""
            SELECT name
            FROM artikel
          """)]),
        A("Kunden mit Bestellung",
          "Welche Kundennamen haben mindestens eine Bestellung?",
          c("""
            SELECT name
            FROM kunde
            WHERE id IN (SELECT kunde_id FROM bestellung)
          """),
          "Kunden ohne Bestellung gehören nicht ins Ergebnis.",
          "shop",
          alt=[c("""
            SELECT k.name
            FROM kunde k
            JOIN bestellung b ON b.kunde_id = k.id
            GROUP BY k.name
          """)],
          falsch=[c("""
            SELECT name
            FROM kunde
          """)]),
        A("Note in Mathe",
          "Welche Vornamen haben Schüler mit einer Note in Mathe?",
          c("""
            SELECT vorname
            FROM schueler
            WHERE id IN (
              SELECT schueler_id
              FROM note
              WHERE fach_id = (SELECT id FROM fach WHERE name = 'Mathe')
            )
          """),
          "Nur Schüler, die in Mathe eine Note haben.",
          "schule",
          alt=[c("""
            SELECT s.vorname
            FROM schueler s
            JOIN note n ON n.schueler_id = s.id
            JOIN fach f ON f.id = n.fach_id
            WHERE f.name = 'Mathe'
          """)],
          falsch=[c("""
            SELECT vorname
            FROM schueler
          """)]),
        A("Spieler von FC Detmold",
          "Welche Spielernamen gehören zum Verein FC Detmold?",
          c("""
            SELECT name
            FROM spieler
            WHERE verein_id = (SELECT id FROM verein WHERE name = 'FC Detmold')
          """),
          "Nur die Spieler dieses Vereins.",
          "fussball",
          alt=[c("""
            SELECT s.name
            FROM spieler s
            JOIN verein v ON v.id = s.verein_id
            WHERE v.name = 'FC Detmold'
          """)],
          falsch=[c("""
            SELECT name
            FROM spieler
          """)]),
        A("Bestellungen mit Heft",
          "An welchem Datum liegen Bestellungen, die den Artikel Heft enthalten?",
          c("""
            SELECT datum
            FROM bestellung
            WHERE id IN (
              SELECT bestellung_id
              FROM position
              WHERE artikel_id = (SELECT id FROM artikel WHERE name = 'Heft')
            )
          """),
          "Nur Bestellungen, in denen Heft vorkommt.",
          "shop",
          alt=[c("""
            SELECT b.datum
            FROM bestellung b
            JOIN position p ON p.bestellung_id = b.id
            JOIN artikel a ON a.id = p.artikel_id
            WHERE a.name = 'Heft'
          """)],
          falsch=[c("""
            SELECT datum
            FROM bestellung
          """)]),
        A("Noch ausgeliehen",
          "Welche Buchtitel sind gerade ausgeliehen und noch nicht zurück?",
          c("""
            SELECT titel
            FROM buch
            WHERE id IN (SELECT buch_id FROM ausleihe WHERE bis IS NULL)
          """),
          "Nur Bücher, deren Rückgabefeld leer ist.",
          "bibliothek",
          alt=[c("""
            SELECT b.titel
            FROM buch b
            JOIN ausleihe a ON a.buch_id = b.id
            WHERE a.bis IS NULL
          """)],
          falsch=[c("""
            SELECT titel
            FROM buch
          """)]),
    ],
    "schule",
))

GLOSSARY.extend([
    begriff(
        "Anzahl",
        "COUNT zählt Zeilen. COUNT(*) zählt jede Zeile, COUNT(spalte) überspringt leere Felder. Die Spalte benennst du mit AS, zum Beispiel AS anzahl.",
        "SELECT COUNT(*) AS anzahl FROM schueler",
    ),
    begriff(
        "Summe",
        "SUM addiert die Werte einer Spalte. Leere Felder werden ausgelassen. Die Spalte heißt zum Beispiel summe.",
        "SELECT SUM(punkte) AS summe FROM note",
    ),
    begriff(
        "Mittelwert",
        "AVG bildet den Durchschnitt. Oft kommt eine Kommazahl heraus. CAST(ROUND(AVG(punkte), 0) AS INTEGER) macht eine ganze Zahl daraus. Die Spalte heißt schnitt.",
        "SELECT CAST(ROUND(AVG(punkte), 0) AS INTEGER) AS schnitt FROM note",
    ),
    begriff(
        "Gruppe",
        "GROUP BY fasst Zeilen mit demselben Wert zu einer Ergebniszeile zusammen. Leere Felder bilden dabei eine eigene Gruppe.",
        "SELECT klasse_id, COUNT(*) AS anzahl FROM schueler GROUP BY klasse_id",
    ),
    begriff(
        "Gruppenfilter",
        "HAVING wirft fertige Gruppen weg. WHERE kann das nicht, weil es einzelne Zeilen filtert, bevor die Gruppe existiert.",
        "SELECT klasse_id, COUNT(*) AS anzahl FROM schueler GROUP BY klasse_id HAVING COUNT(*) > 1",
    ),
    begriff(
        "Unterabfrage",
        "Eine Abfrage in Klammern innerhalb einer anderen. Sie liefert einen Wert für = oder eine Liste für IN.",
        "SELECT vorname FROM schueler WHERE klasse_id = (SELECT id FROM klasse WHERE name = '8a')",
    ),
    begriff(
        "Vereinigung",
        "UNION legt zwei Ergebnisse untereinander und behält jede Zeile nur einmal. Beide Seiten brauchen dieselbe Anzahl Spalten.",
        "SELECT name FROM klasse UNION SELECT name FROM fach",
    ),
    begriff(
        "Kleinster Wert",
        "MIN sucht den kleinsten Wert einer Spalte. Die Spalte heißt zum Beispiel kleinste.",
        "SELECT MIN(punkte) AS kleinste FROM note",
    ),
    begriff(
        "Größter Wert",
        "MAX sucht den größten Wert einer Spalte. Die Spalte heißt zum Beispiel groesste.",
        "SELECT MAX(punkte) AS groesste FROM note",
    ),
    begriff(
        "Alle Zeilen behalten",
        "UNION ALL legt zwei Ergebnisse untereinander und behält auch doppelte Zeilen. UNION würde dieselben Zeilen nur einmal lassen.",
        "SELECT name FROM klasse UNION ALL SELECT name FROM fach",
    ),
])
