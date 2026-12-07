=== l12
## Lernziel
Du verbindest zwei Tabellen über ihre Schlüssel.

## Das Problem
Der Klassenname steht nicht bei den Schülern, nur eine Nummer.
```sql-run
SELECT vorname, klasse_id FROM schueler WHERE id <= 3
```
```sql-run
SELECT id, name FROM klasse
```

## Schlüssel und Verweis
| Begriff | Bedeutung | hier |
|---|---|---|
| **Primärschlüssel** | kennzeichnet jede Zeile eindeutig | `klasse.id` |
| **Fremdschlüssel** | verweist auf einen Primärschlüssel | `schueler.klasse_id` |

Jeden Namen nur einmal zu speichern hat einen Vorteil: Wird die Klasse umbenannt, ändert sich **eine** Zeile.

## JOIN
```sql-run
SELECT schueler.vorname, klasse.name AS klassenname
FROM schueler
JOIN klasse ON schueler.klasse_id = klasse.id
```
| Teil | Bedeutung |
|---|---|
| `JOIN klasse` | nimm diese Tabelle dazu |
| `ON ... = ...` | welche Zeilen zusammengehören |
| `schueler.vorname` | Tabelle, Punkt, Spalte |

Noel fehlt: Ohne Klasse hat er keinen Partner. Wie du ihn behältst, zeigt die nächste Lektion.

## Kurze Namen
```sql-run
SELECT s.vorname, k.name AS klassenname, k.raum
FROM schueler AS s
JOIN klasse AS k ON s.klasse_id = k.id
WHERE k.name = '7a'
ORDER BY s.vorname
```
`AS s` gibt der Tabelle für diese Abfrage einen kurzen **Alias**.

## Was ohne ON passiert
```sql-run
SELECT s.vorname, k.name
FROM schueler AS s, klasse AS k
WHERE s.id <= 2
```
Jede Zeile wird mit **jeder** kombiniert. Das heißt Kreuzprodukt und ist fast nie gewollt.

## JOIN oder Unterabfrage?
Brauchst du Spalten aus **beiden** Tabellen, nimm `JOIN`. Brauchst du die zweite nur zum Filtern, reicht oft eine Unterabfrage.

## Typische Fehler
```sql-fehler
SELECT name FROM klasse JOIN fach ON klasse.id = fach.id
```
Beide haben eine Spalte `name`. Schreib die Tabelle davor.

## Verstehst du es?
1. Was ist ein Fremdschlüssel?
2. Wozu dient `ON`?
3. Erscheinen Zeilen ohne Partner?

Antworten: ein Verweis auf einen Primärschlüssel. Es legt fest, was zusammengehört. Bei `JOIN` nicht.

## Zusammenfassung und weiter
`JOIN` legt passende Zeilen nebeneinander. Als Nächstes behältst du auch Zeilen ohne Partner.

=== l13
## Lernziel
Du behältst mit `LEFT JOIN` alle Zeilen der ersten Tabelle und findest fehlende Partner.

## Das Problem
Eine Liste **aller** Kunden mit Bestellungen. Wer nie bestellt hat, soll trotzdem erscheinen.
```sql-run shop
SELECT id, name FROM kunde
```
```sql-run shop
SELECT id, kunde_id FROM bestellung
```

## Vergleich
```sql-run shop
SELECT k.name, b.id AS bestellung
FROM kunde AS k
JOIN bestellung AS b ON b.kunde_id = k.id
```
```sql-run shop
SELECT k.name, b.id AS bestellung
FROM kunde AS k
LEFT JOIN bestellung AS b ON b.kunde_id = k.id
```
| Art | Zeilen ohne Partner |
|---|---|
| `JOIN` | fallen weg |
| `LEFT JOIN` | die linke Zeile bleibt, rechts steht `NULL` |

**Links** ist die Tabelle vor `LEFT JOIN`.

## Fehlende finden
```sql-run shop
SELECT k.name
FROM kunde AS k
LEFT JOIN bestellung AS b ON b.kunde_id = k.id
WHERE b.id IS NULL
```

## Zählen mit LEFT JOIN
```sql-run shop
SELECT k.name, COUNT(b.id) AS anzahl, COUNT(*) AS zeilen
FROM kunde AS k
LEFT JOIN bestellung AS b ON b.kunde_id = k.id
GROUP BY k.id
```
Für Jonas ist `COUNT(b.id)` richtig 0. `COUNT(*)` zählt die leere Zeile mit.

## Bedingung: ON oder WHERE?
```sql-run shop
SELECT k.name, b.datum
FROM kunde AS k
LEFT JOIN bestellung AS b ON b.kunde_id = k.id AND b.datum >= '2024-10-01'
```
```sql-run shop
SELECT k.name, b.datum
FROM kunde AS k
LEFT JOIN bestellung AS b ON b.kunde_id = k.id
WHERE b.datum >= '2024-10-01'
```
Im `ON` bleiben alle Kunden. Im `WHERE` verschwinden die mit `NULL`, aus dem `LEFT JOIN` wird praktisch ein `JOIN`.

## Typische Fehler
Die Tabellen vertauschen: Die Tabelle, die vollständig bleiben soll, steht links.

## Verstehst du es?
1. Was steht rechts, wenn der Partner fehlt?
2. Wie findest du Zeilen ohne Partner?
3. Warum `COUNT(b.id)`?

Antworten: `NULL`. `LEFT JOIN` und `IS NULL`. Damit fehlende Partner nicht mitzählen.

## Zusammenfassung und weiter
`LEFT JOIN` behält die linke Seite. Als Nächstes verbindest du mehr als zwei Tabellen.

=== l14
## Lernziel
Du verbindest drei und mehr Tabellen und verwendest eine Tabelle zweimal.

## Das Problem
`note` kennt Schüler und Fach nur als Nummern.
```sql-run
SELECT * FROM note WHERE id <= 3
```

## Schritt für Schritt
```sql-run
SELECT s.vorname, f.name AS fach, n.punkte
FROM note AS n
JOIN schueler AS s ON n.schueler_id = s.id
JOIN fach AS f ON n.fach_id = f.id
WHERE n.punkte >= 12
ORDER BY n.punkte DESC
```
Jeder `JOIN` bringt eine weitere Tabelle mit **eigener** `ON`-Bedingung. Beginne bei der Tabelle, die die Verweise enthält.

## Viele zu viele
Ein Schüler hat mehrere Fächer, ein Fach mehrere Schüler. Die Tabelle `note` steht dazwischen.

| schueler | note | fach |
|---|---|---|
| id | schueler_id, fach_id, punkte | id |

## Dieselbe Tabelle zweimal
```sql-run fussball
SELECT h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore
FROM spiel AS s
JOIN verein AS h ON s.heim_id = h.id
JOIN verein AS g ON s.gast_id = g.id
```
`verein` erscheint als `h` und als `g`. Ohne Aliasse wäre unklar, welcher Verein gemeint ist.

## Mit Gruppen
```sql-run shop
SELECT k.name, SUM(p.menge * a.preis) AS umsatz
FROM kunde AS k
JOIN bestellung AS b ON b.kunde_id = k.id
JOIN position AS p ON p.bestellung_id = b.id
JOIN artikel AS a ON a.id = p.artikel_id
GROUP BY k.id
ORDER BY umsatz DESC
```

## Arbeitsweise
1. Welche Spalten willst du sehen?
2. In welchen Tabellen stehen sie?
3. Über welche Verweise hängen diese zusammen?
4. Erst verbinden und ansehen, dann filtern und gruppieren.

## Typische Fehler
```sql-fehler
SELECT s.vorname FROM note AS n
JOIN schueler AS s ON n.schueler_id = s.id
JOIN fach AS f ON n.fach_id = fach.id
```
Hat eine Tabelle einen Alias, gilt nur noch der Alias.

## Verstehst du es?
1. Wie viele `ON` brauchen drei Tabellen?
2. Wann braucht man zwei Aliasse für eine Tabelle?
3. Welche Tabelle verbindet Schüler und Fach?

Antworten: zwei. Wenn sie zweimal vorkommt. `note`.

## Zusammenfassung und weiter
Ein `JOIN` je zusätzlicher Tabelle. Als Nächstes gibst du Zwischenergebnissen Namen.

=== l15
## Lernziel
Du teilst eine große Abfrage mit `WITH` in lesbare Schritte.

## Das Problem
Erst den Schnitt je Schüler berechnen, dann nur die guten behalten und deren Namen zeigen. In einem Stück wird das unübersichtlich.

## WITH
```sql-run
WITH schnitt AS (
    SELECT schueler_id, AVG(punkte) AS wert
    FROM note
    GROUP BY schueler_id
)
SELECT s.vorname, round(schnitt.wert, 1) AS schnitt
FROM schnitt
JOIN schueler AS s ON s.id = schnitt.schueler_id
WHERE schnitt.wert >= 11
ORDER BY schnitt.wert DESC
```
```muster
WITH name AS (
    abfrage
)
SELECT ... FROM name
```
Das benannte Zwischenergebnis heißt **CTE** (Common Table Expression). Es gilt nur für diese eine Anweisung und wird nicht gespeichert.

## Mehrere Schritte
```sql-run shop
WITH zeilen AS (
    SELECT p.bestellung_id, p.menge * a.preis AS betrag
    FROM position AS p JOIN artikel AS a ON a.id = p.artikel_id
),
summen AS (
    SELECT bestellung_id, SUM(betrag) AS summe
    FROM zeilen
    GROUP BY bestellung_id
)
SELECT bestellung_id, summe FROM summen WHERE summe > 10
```
Mehrere Namen trennt ein Komma, `WITH` steht nur einmal.

## Zum Prüfen
Du kannst jeden Schritt einzeln ansehen, indem du unten `SELECT * FROM zeilen` schreibst.

## Vergleich
| Mittel | Wann |
|---|---|
| Unterabfrage | ein einzelner Wert oder eine kurze Liste |
| `WITH` | mehrere Schritte, besser lesbar |
| Sicht (View) | dieselbe Abfrage soll dauerhaft wiederverwendbar sein |

## Typische Fehler
```sql-fehler
WITH a AS (SELECT name FROM fach)
SELECT * FROM a;
SELECT * FROM a
```
In der zweiten Anweisung gibt es `a` nicht mehr.

## Verstehst du es?
1. Wie lange gilt der Name?
2. Wie trennst du zwei Zwischenergebnisse?
3. Werden Daten gespeichert?

Antworten: nur für diese Anweisung. Mit Komma. Nein.

## Zusammenfassung und weiter
`WITH` macht Abfragen lesbar. Als Nächstes rechnest du, **ohne** Zeilen zusammenzufassen.

=== l16
## Lernziel
Du berechnest Plätze, Gruppensummen und laufende Summen, während jede Zeile erhalten bleibt.

## Das Problem
`GROUP BY` macht aus mehreren Zeilen eine. Du willst aber jeden Spieler sehen **und** daneben die Summe seines Vereins.
```sql-run
SELECT name, verein_id, tore FROM spieler
```

## OVER
```sql-run
SELECT name, verein_id, tore,
       SUM(tore) OVER (PARTITION BY verein_id) AS vereinssumme
FROM spieler
ORDER BY verein_id, name
```
Eine Funktion mit `OVER` heißt **Fensterfunktion**.

| Teil | Bedeutung |
|---|---|
| `OVER ( )` | rechne über ein Fenster von Zeilen |
| `PARTITION BY` | je Gruppe neu beginnen |
| `ORDER BY` innen | Reihenfolge innerhalb des Fensters |

## Plätze
```sql-run
SELECT name, tore,
       ROW_NUMBER() OVER (ORDER BY tore DESC) AS nummer
FROM spieler
ORDER BY tore DESC
```

## Gleichstand
In den Schulnoten kommen Punktzahlen doppelt vor:
```sql-run schule
SELECT punkte,
       ROW_NUMBER() OVER (ORDER BY punkte DESC) AS nummer,
       RANK() OVER (ORDER BY punkte DESC) AS rang,
       DENSE_RANK() OVER (ORDER BY punkte DESC) AS dicht
FROM note
ORDER BY punkte DESC
```
| Funktion | bei Gleichstand | danach |
|---|---|---|
| `ROW_NUMBER` | verschiedene Nummern | fortlaufend |
| `RANK` | gleicher Platz | Lücke |
| `DENSE_RANK` | gleicher Platz | ohne Lücke |

## Laufende Summe
```sql-run
SELECT datum, heim_tore + gast_tore AS tore,
       SUM(heim_tore + gast_tore) OVER (ORDER BY datum) AS laufend
FROM spiel
ORDER BY datum
```
Mit `ORDER BY` im Fenster wird bis zur aktuellen Zeile addiert.

## Zwei verschiedene ORDER BY
Das `ORDER BY` in `OVER` steuert die Rechnung. Das `ORDER BY` am Ende steuert die Anzeige.

## Typische Fehler
```sql-fehler
SELECT name FROM spieler
WHERE ROW_NUMBER() OVER (ORDER BY tore) = 1
```
Fensterfunktionen sind im `WHERE` nicht erlaubt. Berechne sie in einem `WITH` und filtere danach.

## Verstehst du es?
1. Wird die Zeilenzahl durch `OVER` kleiner?
2. Was bewirkt `PARTITION BY`?
3. Welche Funktion lässt Lücken?

Antworten: nein. Die Rechnung beginnt je Gruppe neu. `RANK`.

## Zusammenfassung und weiter
Fensterfunktionen rechnen neben den Zeilen. Als Nächstes änderst du Daten.
