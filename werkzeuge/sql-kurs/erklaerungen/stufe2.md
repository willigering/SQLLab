=== l07
## Lernziel
Du fasst viele Zeilen zu einer Zahl zusammen: Anzahl, Summe, Durchschnitt, Minimum, Maximum.

## Das Problem
Du willst nicht alle Noten sehen, sondern wissen, wie viele es sind und wie hoch der Schnitt ist.
```sql-run
SELECT schueler_id, fach_id, punkte FROM note
```

## Zusammenfassungsfunktionen
| Funktion | liefert |
|---|---|
| `COUNT(*)` | Anzahl Zeilen |
| `COUNT(spalte)` | Anzahl der nicht leeren Werte |
| `SUM(spalte)` | Summe |
| `AVG(spalte)` | Durchschnitt |
| `MIN(spalte)` / `MAX(spalte)` | kleinster, größter Wert |

```sql-run
SELECT COUNT(*) AS anzahl, SUM(punkte) AS summe,
       AVG(punkte) AS schnitt, MIN(punkte) AS tief, MAX(punkte) AS hoch
FROM note
```
Aus zehn Zeilen wird **eine**. Gib jeder Spalte mit `AS` einen Namen.

## Erst filtern, dann rechnen
```sql-run
SELECT COUNT(*) AS anzahl, round(AVG(punkte), 1) AS schnitt
FROM note
WHERE fach_id = 1
```

## NULL wird übersprungen
```sql-run
SELECT COUNT(*) AS zeilen, COUNT(klasse_id) AS mit_klasse FROM schueler
```
Noel hat keine Klasse. `COUNT(*)` zählt ihn, `COUNT(klasse_id)` nicht.

## Leeres Ergebnis
```sql-run
SELECT COUNT(*) AS anzahl, SUM(punkte) AS summe FROM note WHERE punkte > 20
```
Ohne passende Zeilen ist die Anzahl 0, die Summe aber `NULL`.

## Verschiedene zählen
```sql-run
SELECT COUNT(DISTINCT schueler_id) AS schueler_mit_note FROM note
```

## Typische Fehler
```sql-fehler
SELECT punkte FROM note WHERE punkte = MAX(punkte)
```
Zusammenfassungen sind im `WHERE` nicht erlaubt. Dafür brauchst du eine Unterabfrage (Lektion „Unterabfragen").

## Verstehst du es?
1. Wie viele Zeilen liefert `SELECT COUNT(*) FROM note`?
2. Zählt `COUNT(spalte)` leere Felder?
3. Was ist die Summe über null Zeilen?

Antworten: eine. Nein. `NULL`.

## Zusammenfassung und weiter
Zusammenfassungen machen aus vielen Zeilen eine. Als Nächstes rechnest du **je Gruppe**.

=== l08
## Lernziel
Du berechnest Zusammenfassungen getrennt für jede Gruppe.

## Das Problem
Nicht „wie viele Schüler gibt es", sondern „wie viele **je Klasse**".
```sql-run
SELECT vorname, klasse_id FROM schueler
```

## GROUP BY
```sql-run
SELECT klasse_id, COUNT(*) AS anzahl
FROM schueler
GROUP BY klasse_id
```
| Schritt | was passiert |
|---|---|
| 1 | Alle Zeilen mit gleicher `klasse_id` bilden eine Gruppe |
| 2 | Je Gruppe wird gezählt |
| 3 | Jede Gruppe ergibt **eine** Ergebniszeile |

Die Zeile ohne Klasse bildet eine eigene Gruppe mit `NULL`.

## Mehrere Rechnungen
```sql-run
SELECT fach_id, COUNT(*) AS anzahl, MAX(punkte) AS bester,
       round(AVG(punkte), 1) AS schnitt
FROM note
GROUP BY fach_id
ORDER BY schnitt DESC
```

## Mehrere Gruppenspalten
```sql-run fussball
SELECT verein_id, position, COUNT(*) AS anzahl
FROM spieler
GROUP BY verein_id, position
ORDER BY verein_id, position
```
Jede **Kombination** ist eine Gruppe.

## Die Regel für SELECT
In der Spaltenliste stehen nur: Gruppenspalten und Zusammenfassungen.
```sql-run
SELECT klasse_id, vorname, COUNT(*) AS anzahl
FROM schueler
GROUP BY klasse_id
```
SQLite erlaubt das und nimmt **irgendeinen** Vornamen der Gruppe. Das Ergebnis ist wertlos. Andere Datenbanken lehnen die Abfrage ab.

## Reihenfolge
```muster
SELECT gruppe, COUNT(*) AS anzahl
FROM tabelle
WHERE bedingung
GROUP BY gruppe
ORDER BY anzahl
```

## DISTINCT oder GROUP BY?
Nur die vorkommenden Werte: `DISTINCT`. Etwas je Wert berechnen: `GROUP BY`.

## Typische Fehler
```sql-fehler
SELECT klasse_id FROM schueler ORDER BY klasse_id GROUP BY klasse_id
```
`GROUP BY` steht vor `ORDER BY`.

## Verstehst du es?
1. Wie viele Zeilen entstehen je Gruppe?
2. Was darf neben Zusammenfassungen im `SELECT` stehen?
3. Wo steht `WHERE`?

Antworten: eine. Die Gruppenspalten. Vor `GROUP BY`.

## Zusammenfassung und weiter
`GROUP BY` rechnet je Gruppe. Als Nächstes filterst du die Gruppen selbst.

=== l09
## Lernziel
Du behältst nur Gruppen, die eine Bedingung erfüllen, und unterscheidest `WHERE` von `HAVING`.

## Das Problem
Nur Klassen mit mindestens zwei Schülern. Ob eine Gruppe groß genug ist, sieht man erst **nach** dem Zählen.
```sql-run
SELECT klasse_id, COUNT(*) AS anzahl FROM schueler GROUP BY klasse_id
```

## HAVING
```sql-run
SELECT klasse_id, COUNT(*) AS anzahl
FROM schueler
GROUP BY klasse_id
HAVING COUNT(*) >= 2
```
`HAVING` steht hinter `GROUP BY` und prüft jede **Gruppe**.

## WHERE und HAVING zusammen
```sql-run
SELECT schueler_id, COUNT(*) AS gute
FROM note
WHERE punkte >= 10
GROUP BY schueler_id
HAVING COUNT(*) >= 2
```
| Reihenfolge | Teil | wirkt auf |
|---|---|---|
| 1 | `WHERE` | einzelne Zeilen |
| 2 | `GROUP BY` | bildet Gruppen |
| 3 | `HAVING` | ganze Gruppen |
| 4 | `ORDER BY` | das fertige Ergebnis |

## Unterschied am Beispiel
```sql-run
SELECT fach_id, round(AVG(punkte), 1) AS schnitt
FROM note
GROUP BY fach_id
HAVING AVG(punkte) > 10
```
Hier wird nach dem Schnitt **des Fachs** gefiltert. `WHERE punkte > 10` würde stattdessen schwache Noten vor dem Rechnen entfernen und den Schnitt verändern.

## Typische Fehler
```sql-fehler
SELECT klasse_id, COUNT(*) AS anzahl
FROM schueler
WHERE COUNT(*) >= 2
GROUP BY klasse_id
```
Im `WHERE` gibt es noch keine Gruppen.

## Verstehst du es?
1. Was filtert `HAVING`?
2. Was läuft zuerst, `WHERE` oder `HAVING`?
3. Wohin gehört `punkte > 5`?

Antworten: Gruppen. `WHERE`. In `WHERE`, es betrifft einzelne Zeilen.

## Zusammenfassung und weiter
`WHERE` für Zeilen, `HAVING` für Gruppen. Als Nächstes legst du Ergebnisse untereinander.

=== l10
## Lernziel
Du setzt die Ergebnisse zweier Abfragen untereinander.

## Das Problem
Klassennamen und Fächernamen stehen in verschiedenen Tabellen, sollen aber in **einer** Liste erscheinen.

## UNION
```sql-run
SELECT name FROM klasse
UNION
SELECT name FROM fach
```
Regeln:
- Beide Abfragen liefern **gleich viele** Spalten.
- Die Spaltennamen kommen von der ersten.
- Sortiert wird ganz am Ende, einmal für alles.

## UNION oder UNION ALL
```sql-run shop
SELECT stadt FROM kunde WHERE id <= 2
UNION ALL
SELECT stadt FROM kunde WHERE id = 3
```
```sql-run shop
SELECT stadt FROM kunde WHERE id <= 2
UNION
SELECT stadt FROM kunde WHERE id = 3
```
| | doppelte Zeilen |
|---|---|
| `UNION` | werden entfernt |
| `UNION ALL` | bleiben, schneller |

## Herkunft kennzeichnen
```sql-run
SELECT name, 'Klasse' AS art FROM klasse
UNION ALL
SELECT name, 'Fach' FROM fach
ORDER BY art, name
```

## Verwandte Operatoren
`INTERSECT` liefert Zeilen, die in beiden vorkommen. `EXCEPT` liefert Zeilen der ersten, die in der zweiten fehlen.
```sql-run shop
SELECT id FROM kunde
EXCEPT
SELECT kunde_id FROM bestellung
```

## UNION oder JOIN?
`UNION` macht die Liste **länger**, ein `JOIN` (später) macht die Zeilen **breiter**.

## Typische Fehler
```sql-fehler
SELECT id, name FROM klasse
UNION
SELECT name FROM fach
```
Die Spaltenzahl muss übereinstimmen.

## Verstehst du es?
1. Woher kommen die Spaltennamen?
2. Was behält `UNION ALL`?
3. Wo steht `ORDER BY`?

Antworten: aus der ersten Abfrage. Doppelte. Am Ende.

## Zusammenfassung und weiter
`UNION` stapelt Ergebnisse. Als Nächstes verschachtelst du Abfragen.

=== l11
## Lernziel
Du benutzt das Ergebnis einer Abfrage in einer anderen.

## Das Problem
Welche Schüler sind in der 8a? In `schueler` steht nur eine Nummer, den Namen kennt `klasse`.

## Zwei Schritte von Hand
```sql-run
SELECT id FROM klasse WHERE name = '8a'
```
```sql-run
SELECT vorname FROM schueler WHERE klasse_id = 3
```

## In einem Schritt
```sql-run
SELECT vorname
FROM schueler
WHERE klasse_id = (SELECT id FROM klasse WHERE name = '8a')
```
Die **Unterabfrage** in Klammern läuft für die äußere Abfrage. Ändert sich die Nummer, stimmt das Ergebnis weiterhin.

## Eine Liste mit IN
```sql-run
SELECT vorname
FROM schueler
WHERE id IN (SELECT schueler_id FROM note WHERE punkte >= 14)
```
| Unterabfrage liefert | Vergleich |
|---|---|
| genau einen Wert | `=` `<` `>` |
| eine Spalte mit vielen Werten | `IN`, `NOT IN` |

## Mit Zusammenfassung
```sql-run
SELECT schueler_id, punkte
FROM note
WHERE punkte > (SELECT AVG(punkte) FROM note)
```

## Die Falle bei NOT IN
Welcher Techniker hat kein Ticket? In der Ticket-Datenbank gibt es auch Tickets ohne Techniker.
```sql-run ticket
SELECT name FROM techniker
WHERE id NOT IN (SELECT techniker_id FROM ticket)
```
Das leere Ergebnis ist **falsch**. Die Liste enthält ein `NULL`, und damit ist „nicht enthalten" nie sicher wahr. Schließe `NULL` in der Unterabfrage aus:
```sql-run ticket
SELECT name FROM techniker
WHERE id NOT IN (SELECT techniker_id FROM ticket WHERE techniker_id IS NOT NULL)
```

## EXISTS
```sql-run shop
SELECT name FROM kunde
WHERE NOT EXISTS (SELECT 1 FROM bestellung WHERE bestellung.kunde_id = kunde.id)
```
`EXISTS` fragt nur, ob die Unterabfrage mindestens eine Zeile findet. `NULL` stört hier nicht.

## Typische Fehler
```sql-run
SELECT vorname FROM schueler WHERE klasse_id = (SELECT id FROM klasse)
```
Die Unterabfrage liefert drei Werte. SQLite nimmt stillschweigend den ersten, andere Datenbanken melden einen Fehler. Nimm `IN`.

## Verstehst du es?
1. Was steht um eine Unterabfrage?
2. Wann `IN` statt `=`?
3. Warum ist `NOT IN` mit `NULL` gefährlich?

Antworten: Klammern. Bei mehreren Werten. Das Ergebnis wird leer.

## Zusammenfassung und weiter
Unterabfragen liefern Werte für Bedingungen. Als Nächstes verbindest du Tabellen.
