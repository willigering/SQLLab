=== l21
## Lernziel
Du beantwortest zusammengesetzte Fragen zu einer Schuldatenbank und planst dabei Schritt für Schritt.

## Die Datenbank
```sql-run
SELECT * FROM klasse
```
```sql-run
SELECT id, vorname, klasse_id FROM schueler
```
| Tabelle | Spalten | Verweise |
|---|---|---|
| klasse | id, name, raum | |
| schueler | id, vorname, nachname, klasse_id, geburt | klasse_id zeigt auf klasse |
| fach | id, name | |
| note | id, schueler_id, fach_id, punkte | zeigt auf schueler und fach |

## Vorgehen
1. Frage in eigenen Worten sagen: Was soll **eine** Ergebniszeile sein?
2. Benötigte Spalten und ihre Tabellen suchen.
3. Tabellen verbinden und das Zwischenergebnis ansehen.
4. Filtern (`WHERE`), gruppieren (`GROUP BY`, `HAVING`), sortieren.

## Beispiel: Wie schneidet jede Klasse ab?
Zuerst verbinden:
```sql-run
SELECT k.name AS klasse, s.vorname, n.punkte
FROM note AS n
JOIN schueler AS s ON s.id = n.schueler_id
JOIN klasse AS k ON k.id = s.klasse_id
ORDER BY k.name, s.vorname
LIMIT 6
```
Dann zusammenfassen:
```sql-run
SELECT k.name AS klasse, COUNT(*) AS noten, round(AVG(n.punkte), 1) AS schnitt
FROM note AS n
JOIN schueler AS s ON s.id = n.schueler_id
JOIN klasse AS k ON k.id = s.klasse_id
GROUP BY k.id
ORDER BY schnitt DESC
```

## Welches Mittel wofür?
| Frage klingt nach | Mittel |
|---|---|
| „je Klasse", „je Fach" | `GROUP BY` |
| „nur Gruppen mit" | `HAVING` |
| „auch ohne" | `LEFT JOIN` |
| „der Beste je Gruppe" | `WITH` und Unterabfrage oder Fensterfunktion |

## Typische Fehler
Noel hat keine Klasse und keine Note. Bei „alle Schüler" braucht es `LEFT JOIN`.

## Verstehst du es?
1. Womit beginnt man bei einer neuen Frage?
2. Warum fehlt Noel im Ergebnis oben?
3. Wann `HAVING`?

Antworten: klären, was eine Ergebniszeile ist. Er hat weder Klasse noch Noten. Beim Filtern von Gruppen.

## Zusammenfassung und weiter
Verbinden, prüfen, dann zusammenfassen. Als Nächstes die Bibliothek.

=== l22
## Lernziel
Du arbeitest sicher mit leeren Feldern: fehlender Autor, offene Rückgabe.

## Die Datenbank
```sql-run
SELECT id, titel, autor_id, jahr FROM buch
```
```sql-run
SELECT * FROM ausleihe
```
| Leeres Feld | bedeutet |
|---|---|
| `buch.autor_id` | Autor unbekannt |
| `ausleihe.bis` | noch nicht zurückgegeben |

## Beispiel: Welche Bücher sind gerade weg?
```sql-run
SELECT b.titel, a.leser, a.von
FROM ausleihe AS a
JOIN buch AS b ON b.id = a.buch_id
WHERE a.bis IS NULL
```

## Beispiel: Ausleihen je Buch, auch null
```sql-run
SELECT b.titel, COUNT(a.id) AS ausleihen
FROM buch AS b
LEFT JOIN ausleihe AS a ON a.buch_id = b.id
GROUP BY b.id
ORDER BY ausleihen DESC, b.titel
```
`LEFT JOIN` behält Bücher, die niemand ausgeliehen hat, `COUNT(a.id)` zählt dort 0.

## Eine Ausleihe zurückbuchen
```sql-run
UPDATE ausleihe SET bis = '2024-06-01' WHERE id = 2;
SELECT id, leser, bis FROM ausleihe WHERE id = 2
```

## Typische Fehler
`WHERE bis = NULL` findet nichts. Und ein `JOIN` mit `autor` verliert das Buch ohne Autor.

## Verstehst du es?
1. Wie findest du offene Ausleihen?
2. Warum `COUNT(a.id)`?
3. Welcher Join behält Bücher ohne Autor?

Antworten: `bis IS NULL`. `COUNT(*)` zählte auch die leere Zeile. `LEFT JOIN`.

## Zusammenfassung und weiter
Leere Felder tragen Bedeutung. Als Nächstes wird gerechnet: der Shop.

=== l23
## Lernziel
Du berechnest Umsätze über mehrere Tabellen und fasst sie auf verschiedenen Ebenen zusammen.

## Die Datenbank
| Tabelle | eine Zeile ist |
|---|---|
| kunde | ein Kunde |
| artikel | ein Artikel mit Preis und Lagerbestand |
| bestellung | ein Einkauf eines Kunden |
| position | ein Artikel mit Menge innerhalb eines Einkaufs |

```sql-run
SELECT * FROM position
```

## Der Betrag einer Zeile
```sql-run
SELECT p.bestellung_id, a.name, p.menge, a.preis, p.menge * a.preis AS betrag
FROM position AS p
JOIN artikel AS a ON a.id = p.artikel_id
```

## Eine Ebene höher
```sql-run
SELECT b.datum, SUM(p.menge * a.preis) AS umsatz
FROM bestellung AS b
JOIN position AS p ON p.bestellung_id = b.id
JOIN artikel AS a ON a.id = p.artikel_id
GROUP BY b.datum
ORDER BY b.datum
```
Die Gruppierung bestimmt die Ebene: je Bestellung, je Tag, je Kunde, je Stadt.

## Nie verkauft
```sql-run
SELECT a.name, COALESCE(SUM(p.menge), 0) AS verkauft
FROM artikel AS a
LEFT JOIN position AS p ON p.artikel_id = a.id
GROUP BY a.id
ORDER BY verkauft
```
`COALESCE` macht aus der leeren Summe eine 0.

## Typische Fehler
Erst summieren und dann mit dem Preis malnehmen: `SUM(menge) * preis` stimmt nur, wenn alle Zeilen denselben Preis haben.

## Verstehst du es?
1. Was legt fest, ob je Kunde oder je Stadt summiert wird?
2. Wozu `COALESCE` hier?
3. Welche Tabelle enthält die Mengen?

Antworten: die Gruppenspalte. Für Artikel ohne Verkauf. `position`.

## Zusammenfassung und weiter
Je Zeile rechnen, dann je Gruppe summieren. Zum Schluss eine Liga.

=== l24
## Lernziel
Du berechnest aus Spielergebnissen Punkte und eine Tabelle.

## Die Daten
```sql-run
SELECT * FROM spiel
```
Jedes Spiel steht **einmal** da, aber beide Vereine bekommen Punkte.

## Schritt 1: zwei Sichtweisen untereinander
```sql-run
SELECT heim_id AS verein_id, heim_tore AS eigene, gast_tore AS gegner FROM spiel
UNION ALL
SELECT gast_id, gast_tore, heim_tore FROM spiel
```
`UNION ALL`, damit gleiche Ergebnisse nicht verschwinden.

## Schritt 2: Punkte je Zeile
Sieg 3, Unentschieden 1, Niederlage 0. Dafür ist `CASE` da:
```sql-run
SELECT heim_id, heim_tore, gast_tore,
       CASE WHEN heim_tore > gast_tore THEN 3
            WHEN heim_tore = gast_tore THEN 1
            ELSE 0 END AS heimpunkte
FROM spiel
```

## Schritt 3: alles zusammen
```sql-run
WITH einzel AS (
    SELECT heim_id AS verein_id, heim_tore AS eigene, gast_tore AS gegner FROM spiel
    UNION ALL
    SELECT gast_id, gast_tore, heim_tore FROM spiel
)
SELECT v.name,
       SUM(CASE WHEN eigene > gegner THEN 3 WHEN eigene = gegner THEN 1 ELSE 0 END) AS punkte,
       SUM(eigene) - SUM(gegner) AS differenz
FROM einzel
JOIN verein AS v ON v.id = einzel.verein_id
GROUP BY v.id
ORDER BY punkte DESC, differenz DESC, v.name
```

## Typische Fehler
Nur die Heimspiele auszuwerten. Und `UNION` statt `UNION ALL` verschluckt zwei gleiche Ergebnisse desselben Vereins.

## Verstehst du es?
1. Warum zwei Abfragen untereinander?
2. Was liefert `CASE` ohne passenden Zweig und ohne `ELSE`?
3. Warum drei Sortierspalten?

Antworten: jedes Spiel zählt für zwei Vereine. `NULL`. Damit bei Gleichstand eine feste Reihenfolge entsteht.

## Zusammenfassung und weiter
Komplexe Berichte entstehen in Schritten. Nun folgt die Theorie des Datenbankentwurfs.
