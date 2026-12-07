=== l17
## Lernziel
Du trägst neue Zeilen in eine Tabelle ein und prüfst das Ergebnis.

## Lesen und Ändern
| Aufgabe | Befehl | ändert Daten? |
|---|---|---|
| lesen | `SELECT` | nein |
| einfügen | `INSERT` | ja |
| ändern | `UPDATE` | ja |
| löschen | `DELETE` | ja |

## INSERT
```muster
INSERT INTO tabelle (spalte1, spalte2)
VALUES (wert1, wert2)
```
```sql-run
INSERT INTO klasse (id, name, raum)
VALUES (4, '9b', 'R30');
SELECT * FROM klasse
```
Die erste Anweisung fügt ein, die zweite zeigt, was danach in der Tabelle steht. Die Werte stehen in derselben Reihenfolge wie die Spalten.

## Mehrere Zeilen
```sql-run
INSERT INTO fach (id, name) VALUES (4, 'Kunst'), (5, 'Musik');
SELECT * FROM fach
```

## Spalten weglassen
```sql-run
INSERT INTO klasse (name) VALUES ('10a');
SELECT * FROM klasse WHERE name = '10a'
```
Ein `INTEGER PRIMARY KEY` vergibt SQLite selbst. Andere weggelassene Spalten bekommen ihren Standardwert, ohne Standard `NULL`.

## Aus einer Abfrage einfügen
```sql-run
CREATE TABLE gute (schueler_id INTEGER, punkte INTEGER);
INSERT INTO gute SELECT schueler_id, punkte FROM note WHERE punkte >= 14;
SELECT * FROM gute
```

## Typische Fehler
```sql-fehler
INSERT INTO klasse (id, name) VALUES (1, 'neu')
```
Die Nummer 1 ist vergeben. Schlüssel sind eindeutig.
```sql-fehler
INSERT INTO klasse (id, name) VALUES (7)
```
Zu jeder genannten Spalte gehört ein Wert.
```sql-fehler
INSERT INTO schueler (id, vorname) VALUES (9, 'Ida')
```
`nachname` ist ein Pflichtfeld.

## Gut zu wissen
In den Übungen arbeitet jede Prüfung auf einer frischen Kopie. Bei echten Datenbanken sind Änderungen dauerhaft.

## Verstehst du es?
1. Was ändert `SELECT`?
2. Was passiert mit weggelassenen Spalten?
3. Warum nennt man die Spalten ausdrücklich?

Antworten: nichts. Standardwert oder `NULL`. Damit die Anweisung auch bei geänderter Tabelle eindeutig bleibt.

## Zusammenfassung und weiter
`INSERT` fügt Zeilen hinzu. Als Nächstes änderst und löschst du.

=== l18
## Lernziel
Du änderst und löschst gezielt einzelne Zeilen, ohne versehentlich alle zu treffen.

## UPDATE
```muster
UPDATE tabelle
SET spalte = wert
WHERE bedingung
```
```sql-run shop
UPDATE artikel SET preis = 3 WHERE id = 1;
SELECT * FROM artikel
```
Mehrere Spalten trennt ein Komma: `SET preis = 3, lager = 10`.

## Mit Rechnung
```sql-run shop
UPDATE artikel SET lager = lager + 10 WHERE lager < 10;
SELECT name, lager FROM artikel
```

## DELETE
```sql-run
DELETE FROM note WHERE id = 7;
SELECT id, schueler_id, punkte FROM note WHERE id >= 5
```
`DELETE` entfernt **ganze Zeilen**. Einen einzelnen Wert leerst du mit `UPDATE ... SET spalte = NULL`.

## Die größte Gefahr
```sql-run shop
UPDATE artikel SET preis = 0;
SELECT name, preis FROM artikel
```
Ohne `WHERE` trifft die Anweisung **jede** Zeile, ohne Rückfrage.

## Sicher arbeiten
1. Erst mit `SELECT` und derselben Bedingung ansehen, was getroffen wird.
2. Dann ändern.
3. Bei wichtigen Daten in einer Transaktion:
```sql-run
BEGIN;
DELETE FROM note;
ROLLBACK;
SELECT COUNT(*) AS noten FROM note
```
`ROLLBACK` nimmt alles seit `BEGIN` zurück. Mit `COMMIT` wird es dauerhaft.

## Verweise schützen
```sql-fehler
DELETE FROM klasse WHERE id = 1
```
Auf die Klasse zeigen noch Schüler.

## Typische Fehler
Die Bedingung auf einen Namen statt auf den Schlüssel stützen: Zwei Personen können gleich heißen.

## Verstehst du es?
1. Was passiert ohne `WHERE`?
2. Womit prüfst du vorher?
3. Was macht `ROLLBACK`?

Antworten: alle Zeilen werden getroffen. Mit `SELECT`. Es verwirft die Änderungen seit `BEGIN`.

## Zusammenfassung und weiter
Immer an `WHERE` denken. Als Nächstes legst du eigene Tabellen an.

=== l19
## Lernziel
Du legst Tabellen mit Spalten und Typen an und ergänzt Spalten.

## CREATE TABLE
```sql-run
CREATE TABLE raum (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  plaetze INTEGER DEFAULT 30
);
INSERT INTO raum (name) VALUES ('R40');
SELECT * FROM raum
```
| Teil | Bedeutung |
|---|---|
| `raum` | Name der Tabelle, frei wählbar |
| `id`, `name` | Spaltennamen |
| `INTEGER`, `TEXT` | Datentyp |
| `PRIMARY KEY` | eindeutiger Schlüssel |
| `NOT NULL` | Pflichtfeld |
| `DEFAULT 30` | Wert, wenn nichts angegeben wird |

Nach `CREATE TABLE` ist die Tabelle leer.

## Typen wählen
| Inhalt | Typ |
|---|---|
| Anzahl, Nummer | `INTEGER` |
| Messwert mit Nachkommastellen | `REAL` |
| Name, Datum, Telefonnummer | `TEXT` |

Telefonnummern und Postleitzahlen sind Text: Führende Nullen sollen bleiben. Geldbeträge speichert man oft als ganze Cent.

## Spalte ergänzen
```sql-run
ALTER TABLE klasse ADD COLUMN leitung TEXT;
SELECT * FROM klasse
```
Vorhandene Zeilen bekommen `NULL`.

## Entfernen
```sql-run
CREATE TABLE test (x INTEGER);
DROP TABLE test;
SELECT name FROM sqlite_master WHERE type = 'table' AND name = 'test'
```
`DROP TABLE` löscht Tabelle **und** Inhalt. `DELETE` leert nur Zeilen.

## Nur wenn nötig
```sql-run
CREATE TABLE IF NOT EXISTS klasse (x INTEGER);
SELECT COUNT(*) AS zeilen FROM klasse
```
Die vorhandene Tabelle bleibt unverändert.

## Typische Fehler
```sql-fehler
CREATE TABLE klasse (id INTEGER)
```
Die Tabelle gibt es schon.
```sql-fehler
CREATE TABLE x (
  a INTEGER,
  b TEXT,
)
```
Nach der letzten Spalte steht kein Komma.

## Verstehst du es?
1. Welcher Typ für eine Postleitzahl?
2. Unterschied zwischen `DROP` und `DELETE`?
3. Welchen Wert haben alte Zeilen in einer neuen Spalte?

Antworten: `TEXT`. `DROP` entfernt die Tabelle, `DELETE` Zeilen. `NULL` oder den Standardwert.

## Zusammenfassung und weiter
Tabellen haben Namen, Spalten und Typen. Als Nächstes sicherst du sie mit Regeln ab.

=== l20
## Lernziel
Du sorgst mit Regeln dafür, dass ungültige Daten gar nicht erst gespeichert werden.

## Das Problem
Ohne Regeln landen Noten von 99 Punkten oder Namen ohne Inhalt in der Datenbank. Regeln in der Tabelle gelten für **jedes** Programm, das schreibt.

## Die vier Regeln
| Regel | verlangt |
|---|---|
| `NOT NULL` | ein Wert muss da sein |
| `UNIQUE` | kein Wert doppelt |
| `CHECK (bedingung)` | die Bedingung darf nicht falsch sein |
| `REFERENCES tabelle(spalte)` | der Wert muss dort existieren |

`PRIMARY KEY` ist der eindeutige Schlüssel der Zeile.

## Eine Tabelle mit Regeln
```sql-run
CREATE TABLE wertung (
  id INTEGER PRIMARY KEY,
  schueler_id INTEGER NOT NULL REFERENCES schueler(id),
  punkte INTEGER NOT NULL CHECK (punkte BETWEEN 0 AND 15)
);
INSERT INTO wertung VALUES (1, 1, 15);
SELECT * FROM wertung
```

## Was abgelehnt wird
```sql-fehler
CREATE TABLE w (punkte INTEGER CHECK (punkte BETWEEN 0 AND 15));
INSERT INTO w VALUES (16)
```
```sql-fehler
CREATE TABLE n (name TEXT NOT NULL UNIQUE);
INSERT INTO n VALUES ('Leo');
INSERT INTO n VALUES ('Leo')
```
```sql-fehler
INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (20, 99, 1, 10)
```
Einen Schüler 99 gibt es nicht.

## CHECK und NULL
```sql-run
CREATE TABLE w (punkte INTEGER CHECK (punkte >= 0));
INSERT INTO w VALUES (NULL);
SELECT punkte FROM w
```
`NULL` ist weder wahr noch falsch und kommt durch. Für Pflichtwerte brauchst du zusätzlich `NOT NULL`.

## Andere Datenbanken
MySQL und PostgreSQL kennen dieselben Regeln. Nachträglich eine `CHECK`-Regel anhängen geht dort mit `ALTER TABLE`, in SQLite legt man die Tabelle neu an. SQLite prüft Verweise nur, wenn `PRAGMA foreign_keys` eingeschaltet ist, in SQLLab ist es eingeschaltet.

## Typische Fehler
Eine Regel nur im Programm prüfen. Ein anderes Programm oder eine Handeingabe umgeht sie.

## Verstehst du es?
1. Welche Regel verbietet doppelte Werte?
2. Kommt `NULL` durch ein `CHECK`?
3. Wogegen schützt `REFERENCES`?

Antworten: `UNIQUE`. Ja. Gegen Verweise auf nicht vorhandene Zeilen.

## Zusammenfassung und weiter
Regeln halten Daten sauber. Es folgen vier Projekte.
