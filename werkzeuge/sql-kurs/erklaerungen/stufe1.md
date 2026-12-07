=== l01
## Lernziel
Du weißt, wie eine Datenbank aufgebaut ist, und liest gezielt Spalten aus einer Tabelle.

## Das Problem
Eine Schule hat Schüler, Klassen, Fächer und Noten. Alles in einer einzigen Liste wäre unübersichtlich und voller Wiederholungen.

## Tabellen, Zeilen, Spalten
Eine **Datenbank** besteht aus **Tabellen**. Jede **Zeile** beschreibt ein Ding, jede **Spalte** eine Eigenschaft. So sieht die Tabelle `klasse` aus:
```sql-run
SELECT * FROM klasse
```
Die Spalte `id` ist eine eindeutige Nummer je Zeile. Man nennt sie **Schlüssel**.

Mit **SQL** (Structured Query Language) stellst du Fragen an die Datenbank. Eine Frage heißt **Abfrage**.

## Die erste Abfrage
```sql-run
SELECT vorname
FROM schueler
```
| Teil | Bedeutung | Fest oder frei? |
|---|---|---|
| `SELECT` | welche Spalten du sehen willst | fest |
| `vorname` | Name einer Spalte | kommt aus der Tabelle |
| `FROM` | aus welcher Tabelle | fest |
| `schueler` | Name der Tabelle | kommt aus der Datenbank |

Das Ergebnis ist selbst wieder eine Tabelle. Die gespeicherten Daten ändern sich dabei nicht.

## Mehrere Spalten
```sql-run
SELECT nachname, vorname
FROM schueler
```
Kommas trennen die Spalten. Die Reihenfolge im `SELECT` ist die Reihenfolge im Ergebnis.

## Alle Spalten
`*` bedeutet: alle Spalten.
```sql-run
SELECT * FROM fach
```
Zum Erkunden ist das praktisch. In fertigen Abfragen nennst du die Spalten besser einzeln, damit klar bleibt, was herauskommt.

## Schreibweise
SQL-Wörter dürfen groß oder klein geschrieben werden. Üblich ist: Befehle groß, Namen klein. Zeilenumbrüche sind frei. Ein `;` trennt mehrere Anweisungen.

## Typische Fehler
```sql-fehler
SELECT vornamen FROM schueler
```
Die Spalte gibt es nicht. Lies den Namen in der Meldung.
```sql-fehler
SELECT vorname schueler
FROM
```
Nach `FROM` fehlt der Tabellenname.
```sql-run
SELECT vorname nachname FROM schueler WHERE id = 1
```
Ohne Komma ist `nachname` nur ein neuer Name für die Spalte `vorname`. Es gibt keine Fehlermeldung, aber das falsche Ergebnis.

## Verstehst du es?
1. Was ist eine Zeile?
2. Was bewirkt `*`?
3. Ändert `SELECT` Daten?

Antworten: ein einzelner Datensatz. Alle Spalten. Nein.

## Zusammenfassung und weiter
`SELECT` Spalten `FROM` Tabelle. Als Nächstes wählst du **Zeilen** aus.

=== l02
## Lernziel
Du lässt nur Zeilen im Ergebnis, die eine Bedingung erfüllen.

## Das Problem
Von sieben Schülern interessieren dich nur die einer Klasse.

## Die Ausgangsdaten
```sql-run
SELECT vorname, klasse_id FROM schueler
```
`NULL` bedeutet: Hier ist nichts eingetragen.

## WHERE
```sql-run
SELECT vorname
FROM schueler
WHERE klasse_id = 1
```
`WHERE` prüft jede Zeile einzeln. Nur wo die Bedingung wahr ist, kommt die Zeile ins Ergebnis. Die Spalte in der Bedingung muss nicht im `SELECT` stehen.

| Zeichen | Bedeutung |
|---|---|
| `=` | gleich |
| `<>` oder `!=` | ungleich |
| `<` `>` | kleiner, größer |
| `<=` `>=` | höchstens, mindestens |

## Texte und Datum
```sql-run
SELECT vorname, geburt
FROM schueler
WHERE geburt < '2012-01-01'
```
Texte stehen in **einfachen** Anführungszeichen. Datumswerte sind hier Texte in der Form Jahr-Monat-Tag, deshalb lassen sie sich richtig vergleichen.

## Verknüpfen
```sql-run
SELECT schueler_id, fach_id, punkte
FROM note
WHERE punkte >= 12 AND fach_id = 1
```
| A | B | `A AND B` | `A OR B` |
|---|---|---|---|
| wahr | wahr | wahr | wahr |
| wahr | falsch | falsch | wahr |
| falsch | falsch | falsch | falsch |

`AND` bindet stärker als `OR`:
```sql-run
SELECT vorname FROM schueler
WHERE klasse_id = 1 OR klasse_id = 2 AND geburt < '2012-01-01'
```
```sql-run
SELECT vorname FROM schueler
WHERE (klasse_id = 1 OR klasse_id = 2) AND geburt < '2012-01-01'
```
Setze bei Mischungen immer Klammern. `NOT` dreht eine Bedingung um.

## Typische Fehler
```sql-fehler
SELECT vorname FROM schueler WHERE vorname = Lena
```
Ohne Anführungszeichen hält SQL `Lena` für einen Spaltennamen. Und `1 < x < 10` schreibst du als `x > 1 AND x < 10`.

## Verstehst du es?
1. Wo steht `WHERE`?
2. Welche Anführungszeichen hat Text?
3. Was bindet stärker, `AND` oder `OR`?

Antworten: nach `FROM`. Einfache. `AND`.

## Zusammenfassung und weiter
`WHERE` filtert Zeilen. Als Nächstes geht es um leere Felder, Muster und Bereiche.

=== l03
## Lernziel
Du findest leere Felder, suchst nach Textmustern und prüfst Bereiche und Listen.

## NULL
`NULL` ist **kein** Wert: nicht die Zahl 0 und kein leerer Text. Es heißt unbekannt oder nicht vorhanden.
```sql-run
SELECT titel, autor_id, jahr FROM buch
```
```sql-run
SELECT titel
FROM buch
WHERE autor_id IS NULL
```
Zum Prüfen gibt es nur `IS NULL` und `IS NOT NULL`.

## Warum = NULL nie trifft
```sql-run
SELECT titel
FROM buch
WHERE autor_id = NULL
```
Das Ergebnis ist leer, ohne Fehlermeldung. Jeder Vergleich mit `NULL` ergibt „unbekannt", und nur wahre Zeilen bleiben.

Deshalb fehlt auch hier das Buch ohne Autor:
```sql-run
SELECT titel FROM buch WHERE autor_id <> 1
```

## Ersatzwert
```sql-run
SELECT leser, COALESCE(bis, 'noch offen') AS rueckgabe
FROM ausleihe
```
`COALESCE` liefert den ersten Wert, der nicht `NULL` ist.

## Muster mit LIKE
| Zeichen | steht für |
|---|---|
| `%` | beliebig viele Zeichen, auch keines |
| `_` | genau ein Zeichen |

```sql-run
SELECT titel FROM buch WHERE titel LIKE '%z%'
```
```sql-run
SELECT titel FROM buch WHERE titel LIKE 'S___'
```
In SQLite unterscheidet `LIKE` bei den Buchstaben A bis Z nicht zwischen groß und klein.

## Bereich und Liste
```sql-run
SELECT titel, jahr FROM buch WHERE jahr BETWEEN 2018 AND 2020
```
`BETWEEN` schließt **beide** Grenzen ein.
```sql-run
SELECT titel, jahr FROM buch WHERE jahr IN (2015, 2021)
```
`IN` ersetzt mehrere Vergleiche mit `OR`.

## Typische Fehler
- `LIKE 'Salz'` ohne `%` findet nur genau diesen Text.
- `BETWEEN 2020 AND 2018` ist leer: Die kleinere Grenze steht zuerst.

## Verstehst du es?
1. Wie prüfst du auf leer?
2. Gehören die Grenzen bei `BETWEEN` dazu?
3. Was findet `'A%'`?

Antworten: mit `IS NULL`. Ja. Texte, die mit A beginnen.

## Zusammenfassung und weiter
`IS NULL`, `LIKE`, `BETWEEN`, `IN`. Als Nächstes sortierst du.

=== l04
## Lernziel
Du sortierst Ergebnisse nach einer oder mehreren Spalten und begrenzt die Zeilenzahl.

## Das Problem
Ohne Anweisung ist die Reihenfolge der Zeilen **nicht zugesichert**. Wer eine Reihenfolge braucht, muss sie verlangen.

## ORDER BY
```sql-run
SELECT vorname, geburt
FROM schueler
ORDER BY geburt
```
| Wort | Richtung |
|---|---|
| `ASC` | aufsteigend (gilt auch ohne Angabe) |
| `DESC` | absteigend |

```sql-run
SELECT schueler_id, punkte
FROM note
ORDER BY punkte DESC
```

## Zweite Sortierspalte
```sql-run
SELECT nachname, klasse_id
FROM schueler
ORDER BY klasse_id DESC, nachname
```
Die zweite Spalte entscheidet nur bei Gleichstand in der ersten. Jede Spalte hat ihre eigene Richtung. SQLite stellt `NULL` beim Aufsteigen an den Anfang, beim Absteigen ans Ende.

## LIMIT
```sql-run
SELECT vorname, geburt
FROM schueler
ORDER BY geburt
LIMIT 3
```
`LIMIT 3` behält die ersten drei Zeilen **nach** dem Sortieren. Ohne `ORDER BY` bekommst du irgendwelche drei.
```sql-run
SELECT vorname FROM schueler ORDER BY vorname LIMIT 2 OFFSET 2
```
`OFFSET` überspringt zuerst Zeilen, nützlich für Seiten.

## Reihenfolge der Teile
```muster
SELECT spalten
FROM tabelle
WHERE bedingung
ORDER BY spalte
LIMIT anzahl
```

## Typische Fehler
```sql-fehler
SELECT vorname FROM schueler ORDER BY vorname WHERE klasse_id = 1
```
`WHERE` muss vor `ORDER BY` stehen.

## Verstehst du es?
1. Was gilt ohne `ASC` oder `DESC`?
2. Wann zählt die zweite Sortierspalte?
3. Warum `LIMIT` nur mit `ORDER BY`?

Antworten: aufsteigend. Bei Gleichstand. Sonst ist unklar, welche Zeilen kommen.

## Zusammenfassung und weiter
Erst filtern, dann sortieren, dann kürzen. Als Nächstes rechnest du in Abfragen.

=== l05
## Lernziel
Du berechnest neue Spalten, verbindest Texte und gibst ihnen mit `AS` Namen.

## Rechnen
```sql-run shop
SELECT name, preis, lager, preis * lager AS wert
FROM artikel
```
Die Rechnung läuft für jede Zeile einzeln. `AS wert` benennt die neue Spalte. Gespeichert wird nichts.

| Zeichen | Bedeutung |
|---|---|
| `+` `-` `*` `/` `%` | plus, minus, mal, geteilt, Rest |
| `\|\|` | Texte aneinanderhängen |

## Ganzzahlige Teilung
```sql-run
SELECT 7 / 2 AS ganz, 7 / 2.0 AS komma, 7 % 2 AS rest
```
Sind beide Zahlen ganz, ist das Ergebnis in SQLite ganz. Schreibe `2.0`, wenn du Nachkommastellen brauchst. Mehr dazu in der nächsten Lektion.

## Texte verbinden
```sql-run
SELECT vorname || ' ' || nachname AS name
FROM schueler
WHERE klasse_id = 1
```

## Funktionen
| Funktion | liefert |
|---|---|
| `upper(t)` / `lower(t)` | groß, klein |
| `length(t)` | Anzahl Zeichen |
| `substr(t, ab, anzahl)` | Ausschnitt, Zählung ab 1 |
| `round(z, stellen)` | gerundete Zahl |
| `abs(z)` | Betrag |

```sql-run
SELECT upper(nachname) AS gross, length(nachname) AS laenge,
       substr(geburt, 1, 4) AS jahr
FROM schueler
WHERE id <= 3
```

## NULL steckt an
```sql-run
SELECT 5 + NULL AS summe, 'a' || NULL AS text
```
Jede Rechnung mit `NULL` ergibt `NULL`. Ersetze mit `COALESCE`.

## Typische Fehler
```sql-fehler shop
SELECT preis * 2 AS neuer preis FROM artikel
```
Ein Spaltenname mit Leerzeichen geht so nicht. Nimm `neuer_preis`.

Den neuen Namen darfst du in `ORDER BY` verwenden. Im `WHERE` wiederholst du besser die Rechnung, denn die meisten Datenbanken kennen den Namen dort noch nicht.

## Verstehst du es?
1. Was ergibt `9 / 4` in SQLite?
2. Wie verbindest du Texte?
3. Was ergibt `10 + NULL`?

Antworten: 2. Mit `||`. `NULL`.

## Zusammenfassung und weiter
Berechnete Spalten bekommen mit `AS` einen Namen. Als Nächstes lernst du die Datentypen und die Umwandlung.

=== l33
## Lernziel
Du kennst die Datentypen von SQLite und wandelst Werte gezielt um.

## Das Problem
Eine Zahl, die als Text gespeichert ist, sortiert und rechnet anders, als man erwartet.

## Die Typen
| Typ | Inhalt | Beispiel |
|---|---|---|
| `INTEGER` | ganze Zahl | `42` |
| `REAL` | Kommazahl | `3.5` |
| `TEXT` | Text, auch Datum | `'42'` |
| `NULL` | nichts | `NULL` |
| `BLOB` | Rohdaten | Bild |

```sql-run
SELECT typeof(42) AS a, typeof(3.5) AS b, typeof('42') AS c, typeof(NULL) AS d
```
`typeof` nennt den Typ eines Werts.

## Zahl als Text
```sql-run
SELECT '9' < '10' AS als_text, 9 < 10 AS als_zahl
```
Texte werden Zeichen für Zeichen verglichen: `'9'` kommt **nach** `'1'`. `1` heißt wahr, `0` falsch.

## CAST
```muster
CAST(wert AS typ)
```
```sql-run
SELECT CAST('42' AS INTEGER) + 1 AS zahl,
       CAST(7 AS REAL) / 2 AS genau,
       CAST(3.9 AS INTEGER) AS abgeschnitten,
       CAST(42 AS TEXT) || ' Stück' AS text
```
| Umwandlung | was passiert |
|---|---|
| `REAL` nach `INTEGER` | Nachkommastellen werden **abgeschnitten**, nicht gerundet |
| `INTEGER` nach `REAL` | Teilen liefert Nachkommastellen |
| Zahl nach `TEXT` | für Textverbindungen |

## Abschneiden oder runden
```sql-run
SELECT CAST(3.9 AS INTEGER) AS cast_wert, round(3.9) AS runden,
       CAST(-3.9 AS INTEGER) AS negativ, round(10.0 / 3, 2) AS zwei
```

## Ungültiger Text
```sql-run
SELECT CAST('12px' AS INTEGER) AS a, CAST('abc' AS INTEGER) AS b
```
Achtung: SQLite meldet **keinen Fehler**. Es liest die Ziffern am Anfang, sonst kommt 0 heraus. Wer prüfen will, ob ein Text nur aus Ziffern besteht, fragt so:
```sql-run
SELECT '12' NOT GLOB '*[^0-9]*' AS nur_ziffern, '12px' NOT GLOB '*[^0-9]*' AS auch
```

## Datum als Text
```sql-run
SELECT geburt,
       CAST(strftime('%Y', geburt) AS INTEGER) AS jahr,
       strftime('%d.%m.%Y', geburt) AS deutsch
FROM schueler
WHERE id <= 2
```
`strftime` schneidet Teile aus einem Datum in der Form `'2012-04-03'`. Das Ergebnis ist Text, für Rechnungen wandelst du um. Tage zwischen zwei Daten:
```sql-run
SELECT CAST(julianday('2025-03-10') - julianday('2025-03-06') AS INTEGER) AS tage
```

## Fallunterscheidung
```sql-run
SELECT schueler_id, punkte,
       CASE WHEN punkte >= 10 THEN 'gut' ELSE 'üben' END AS urteil
FROM note
WHERE fach_id = 1
```
`CASE` prüft der Reihe nach und liefert den ersten passenden Wert.

## Andere Datenbanken
MySQL, PostgreSQL und SQL Server kennen `CAST` ebenfalls, aber mit anderen Typnamen (etwa `SIGNED`, `DECIMAL`, `VARCHAR`) und melden ungültige Werte teils als Fehler. Datumsfunktionen unterscheiden sich deutlich.

## Typische Fehler
`CAST(7 / 2 AS REAL)` ergibt 3.0: Zuerst wird ganzzahlig geteilt, dann umgewandelt. Richtig ist `CAST(7 AS REAL) / 2`.

## Verstehst du es?
1. Was ergibt `CAST(-2.7 AS INTEGER)`?
2. Was ergibt `CAST('x' AS INTEGER)`?
3. Welche Funktion nennt den Typ?

Antworten: -2. 0. `typeof`.

## Zusammenfassung und weiter
Wandle ausdrücklich mit `CAST` um und verlass dich nicht auf Fehlermeldungen. Als Nächstes entfernst du Doppelte.

=== l06
## Lernziel
Du entfernst doppelte Zeilen aus einem Ergebnis.

## Das Problem
Wenn zwei Kunden in derselben Stadt wohnen, steht die Stadt zweimal da.
```sql-run
SELECT stadt FROM kunde
```

## DISTINCT
```sql-run
SELECT DISTINCT stadt FROM kunde
```
`DISTINCT` steht direkt hinter `SELECT` und fasst **gleiche Ergebniszeilen** zusammen. In der Tabelle wird nichts gelöscht.

## Mehrere Spalten
```sql-run
SELECT DISTINCT bestellung_id, menge FROM position WHERE bestellung_id <= 2
```
Es zählt die **ganze** Zeile des Ergebnisses. Zeilen sind nur doppelt, wenn alle gewählten Spalten gleich sind.

## Mit Filter und Sortierung
```sql-run
SELECT DISTINCT kunde_id
FROM bestellung
WHERE datum >= '2024-10-01'
ORDER BY kunde_id
```

## NULL
`DISTINCT` behandelt mehrere `NULL` als einen Wert.

## Wann etwas anderes?
| Frage | Mittel |
|---|---|
| Welche Werte gibt es? | `DISTINCT` |
| Wie oft kommt jeder vor? | `GROUP BY` mit `COUNT` (später) |

## Typische Fehler
```sql-fehler
SELECT stadt DISTINCT FROM kunde
```
Und: `DISTINCT` gehört nicht „zu einer Spalte", sondern zur ganzen Zeile.

## Verstehst du es?
1. Wo steht `DISTINCT`?
2. Wird in der Tabelle etwas gelöscht?
3. Wann gelten zwei Zeilen als gleich?

Antworten: nach `SELECT`. Nein. Wenn alle gewählten Spalten gleich sind.

## Zusammenfassung und weiter
Damit kennst du das Lesen einer Tabelle. Als Nächstes fasst du viele Zeilen zu Zahlen zusammen.
