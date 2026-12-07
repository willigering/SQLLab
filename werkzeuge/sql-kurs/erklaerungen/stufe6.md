=== l25
## Lernziel
Du erkennst in einer Beschreibung Entitäten und Attribute und überträgst sie auf Tabellen.

## Das Problem
Bevor man Tabellen anlegt, muss klar sein, **worüber** gespeichert wird. Sonst landen Dinge in der falschen Tabelle.

## Begriffe
| Begriff | Bedeutung | Beispiel | in der Datenbank |
|---|---|---|---|
| **Entität** | ein Ding, über das gespeichert wird | die Schülerin Lena | eine Zeile |
| **Entitätstyp** | die Art solcher Dinge | Schüler | eine Tabelle |
| **Attribut** | eine Eigenschaft | Geburtstag | eine Spalte |
| **Wertebereich** | erlaubte Werte | ganze Zahlen von 0 bis 15 | Typ und Regel |
| **Schlüsselattribut** | kennzeichnet genau eine Entität | id | Primärschlüssel |

## In den Daten
```sql-run
SELECT * FROM schueler WHERE id IN (1, 7)
```
Lena und Noel sind zwei Entitäten des Typs Schüler. Bei Noel ist die Klasse unbekannt oder nicht vorhanden.

## Struktur nachsehen
```sql-run
SELECT name, type FROM pragma_table_info('schueler')
```

## Vom Satz zur Tabelle
„Zu jedem Raum speichern wir Nummer, Bezeichnung und Anzahl der Plätze."

| im Satz | Rolle |
|---|---|
| Raum | Entitätstyp |
| Nummer | Schlüssel |
| Bezeichnung, Plätze | Attribute |

## Abgeleitete Attribute
Was sich berechnen lässt, speichert man in der Regel nicht:
```sql-run
SELECT schueler_id, AVG(punkte) AS schnitt FROM note WHERE schueler_id = 1 GROUP BY schueler_id
```
Ein gespeicherter Schnitt wäre nach der nächsten Note falsch.

## Typische Fehler
Ein Attribut mit mehreren Werten in einer Spalte („Mathe, Sport"). Das ist ein Zeichen für einen eigenen Entitätstyp.

## Verstehst du es?
1. Was wird aus einem Entitätstyp?
2. Was ist ein Attribut?
3. Warum speichert man den Durchschnitt nicht?

Antworten: eine Tabelle. Eine Eigenschaft. Er lässt sich berechnen und würde veralten.

## Zusammenfassung und weiter
Entitätstypen werden Tabellen, Attribute Spalten. Als Nächstes folgen die Beziehungen.

=== l26
## Lernziel
Du bestimmst die Kardinalität einer Beziehung und weißt, wo der Verweis hingehört.

## Beziehung und Kardinalität
Eine **Beziehung** verbindet Entitäten. Die **Kardinalität** sagt, wie viele auf jeder Seite stehen können.

| Art | Beispiel | Umsetzung |
|---|---|---|
| 1 zu 1 | Mitarbeiter und Dienstausweis | Fremdschlüssel mit `UNIQUE` |
| 1 zu n | eine Klasse, viele Schüler | Fremdschlüssel auf der n-Seite |
| n zu m | Schüler und Fächer | eigene Zwischentabelle |

## 1 zu n
```sql-run
SELECT klasse_id, COUNT(*) AS schueler FROM schueler GROUP BY klasse_id
```
Der Verweis `klasse_id` steht beim Schüler. In `klasse` müsste man sonst eine Liste speichern.

## n zu m
```sql-run
SELECT s.vorname, f.name AS fach, n.punkte
FROM note AS n
JOIN schueler AS s ON s.id = n.schueler_id
JOIN fach AS f ON f.id = n.fach_id
WHERE s.id <= 2
ORDER BY s.id
```
`note` ist die Zwischentabelle. Sie hat zwei Verweise und ein eigenes Attribut `punkte`.

## Pflicht oder freiwillig
| Frage | in der Tabelle |
|---|---|
| Muss jeder Schüler eine Klasse haben? | `klasse_id` mit `NOT NULL` |
| Darf sie fehlen? | `NULL` erlaubt, wie bei Noel |

Man schreibt Minimum und Maximum oft zusammen, etwa „0..1" oder „1..n".

## So findest du die Art
Frage in **beide** Richtungen: Wie viele Klassen hat ein Schüler? Höchstens eine. Wie viele Schüler hat eine Klasse? Viele. Also 1 zu n.

## Typische Fehler
n zu m mit Spalten wie `fach1`, `fach2` lösen. Beim dritten Fach muss die Tabelle umgebaut werden.

## Verstehst du es?
1. Wo steht der Verweis bei 1 zu n?
2. Was braucht n zu m?
3. Wie erzwingt man 1 zu 1?

Antworten: auf der n-Seite. Eine Zwischentabelle. Mit `UNIQUE` auf dem Fremdschlüssel.

## Zusammenfassung und weiter
Die Kardinalität bestimmt den Aufbau. Als Nächstes die Schlüssel im Detail.

=== l27
## Lernziel
Du unterscheidest die Arten von Schlüsseln und legst Verweise an.

## Schlüsselarten
| Schlüssel | Bedeutung |
|---|---|
| **Schlüsselkandidat** | jede Spaltenkombination, die eindeutig ist und nichts Überflüssiges enthält |
| **Primärschlüssel** | der gewählte Kandidat |
| **natürlich** | steckt in den Daten (etwa eine ISBN) |
| **künstlich** | eigens vergebene Nummer |
| **zusammengesetzt** | mehrere Spalten gemeinsam |
| **Fremdschlüssel** | verweist auf einen Schlüssel einer anderen Tabelle |

Künstliche Nummern sind verbreitet, weil sich Namen ändern, die Nummer aber nicht.

## Zusammengesetzt
```sql-run
CREATE TABLE belegung (
  schueler_id INTEGER NOT NULL REFERENCES schueler(id),
  fach_id INTEGER NOT NULL REFERENCES fach(id),
  PRIMARY KEY (schueler_id, fach_id)
);
INSERT INTO belegung VALUES (1, 1), (1, 2), (2, 1);
SELECT * FROM belegung
```
Jede Spalte darf sich wiederholen, das **Paar** nicht:
```sql-fehler
CREATE TABLE belegung (schueler_id INTEGER, fach_id INTEGER, PRIMARY KEY (schueler_id, fach_id));
INSERT INTO belegung VALUES (1, 1);
INSERT INTO belegung VALUES (1, 1)
```

## Verweise ansehen
```sql-run
SELECT "from" AS spalte, "table" AS zeigt_auf, "to" AS ziel FROM pragma_foreign_key_list('note')
```

## Andere Datenbanken
MySQL und MariaDB nummerieren oft mit `AUTO_INCREMENT`, PostgreSQL mit `GENERATED ... AS IDENTITY`. In SQLite vergibt `INTEGER PRIMARY KEY` die Nummer selbst.

## Typische Fehler
Einen Namen als Schlüssel wählen. Zwei Menschen können gleich heißen.

## Verstehst du es?
1. Wie viele Primärschlüssel hat eine Tabelle?
2. Was ist ein künstlicher Schlüssel?
3. Worauf zeigt ein Fremdschlüssel?

Antworten: einen. Eine eigens vergebene Nummer. Auf einen eindeutigen Schlüssel der Zieltabelle.

## Zusammenfassung und weiter
Schlüssel kennzeichnen, Fremdschlüssel verbinden. Als Nächstes: was geschieht beim Ändern und Löschen.

=== l28
## Lernziel
Du weißt, welche Änderungen Verweise verletzen und wie die Datenbank reagiert.

## Die Regel
**Referentielle Integrität**: Jeder Fremdschlüssel zeigt auf eine vorhandene Zeile oder ist leer.

## Vier Situationen
| Aktion | Problem |
|---|---|
| Kind mit unbekannter Nummer einfügen | Verweis ins Leere |
| Elternzeile löschen | Kinder verlieren ihr Ziel |
| Schlüssel der Elternzeile ändern | dasselbe |
| Kindzeile löschen | keines |

```sql-fehler
INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (20, 99, 1, 10)
```
```sql-fehler
DELETE FROM klasse WHERE id = 1
```
```sql-run
DELETE FROM note WHERE id = 1;
SELECT COUNT(*) AS noten FROM note
```

## Richtige Reihenfolge
Beim Löschen: erst die Kinder, dann die Eltern. Beim Einfügen umgekehrt.

## Was beim Löschen passieren soll
| Angabe | Wirkung |
|---|---|
| ohne Angabe | Löschen wird abgelehnt |
| `ON DELETE CASCADE` | Kinder werden mitgelöscht |
| `ON DELETE SET NULL` | Verweis wird geleert |

```sql-run
CREATE TABLE team (id INTEGER PRIMARY KEY, name TEXT);
CREATE TABLE person (id INTEGER PRIMARY KEY, team_id INTEGER REFERENCES team(id) ON DELETE SET NULL);
INSERT INTO team VALUES (1, 'A');
INSERT INTO person VALUES (1, 1);
DELETE FROM team;
SELECT * FROM person
```
`CASCADE` ist bequem und gefährlich: Ein `DELETE` kann viele Zeilen mitreißen.

## SQLite
Die Prüfung muss mit `PRAGMA foreign_keys = ON` eingeschaltet sein. In SQLLab ist sie an.

## Typische Fehler
Die Prüfung abschalten, um eine Fehlermeldung loszuwerden. Dann bleiben tote Verweise zurück.

## Verstehst du es?
1. Darf man eine Kindzeile löschen?
2. Was macht `CASCADE`?
3. Was ist beim Einfügen zuerst da?

Antworten: ja. Löscht die Kinder mit. Die Elternzeile.

## Zusammenfassung und weiter
Die Datenbank verhindert Verweise ins Leere. Als Nächstes der Weg vom Entwurf zum Schema.

=== l29
## Lernziel
Du überführst ein ER-Modell in Tabellen.

## Zwei Ebenen
| Ebene | zeigt | Bausteine |
|---|---|---|
| **ER-Modell** (Entity-Relationship) | den fachlichen Entwurf | Entitätstypen, Attribute, Beziehungen |
| **Relationales Modell** | die Umsetzung | Tabellen, Spalten, Schlüssel |

In der klassischen Zeichnung (Chen-Notation) ist ein Rechteck ein Entitätstyp, eine Raute eine Beziehung und ein Oval ein Attribut.

## Regeln der Überführung
1. Jeder Entitätstyp wird eine Tabelle.
2. Jedes Attribut wird eine Spalte, der Schlüssel wird Primärschlüssel.
3. 1 zu n: Fremdschlüssel in die Tabelle der n-Seite.
4. n zu m: neue Tabelle mit beiden Fremdschlüsseln.
5. Attribute einer n-zu-m-Beziehung kommen in diese neue Tabelle.

## Beispiel
Entwurf: Ein Kunde gibt viele Bestellungen auf. Eine Bestellung enthält viele Artikel, ein Artikel steht in vielen Bestellungen, jeweils mit einer Menge.

| Entwurf | Tabelle |
|---|---|
| Kunde | kunde |
| Bestellung (1 zu n von Kunde) | bestellung mit kunde_id |
| Artikel | artikel |
| enthält (n zu m, Menge) | position mit bestellung_id, artikel_id, menge |

```sql-run shop
SELECT b.id AS bestellung, a.name AS artikel, p.menge
FROM position AS p
JOIN bestellung AS b ON b.id = p.bestellung_id
JOIN artikel AS a ON a.id = p.artikel_id
WHERE b.id = 1
```

## In SQLLab
Die Werkstatt zeichnet Linien nur für Verweise, die wirklich angelegt sind. Ein ähnlich benannter Spaltenname allein ist keine Beziehung.

## Typische Fehler
Die Menge beim Artikel speichern. Sie gehört zur Verbindung aus Bestellung und Artikel.

## Verstehst du es?
1. Was wird aus einer n-zu-m-Beziehung?
2. Wohin gehört ein Attribut dieser Beziehung?
3. Was zeigt das ER-Modell nicht?

Antworten: eine eigene Tabelle. In diese Tabelle. Die konkrete Speicherung, etwa Datentypen.

## Zusammenfassung und weiter
Der Entwurf legt den Aufbau fest. Als Nächstes prüfst du ihn mit Normalformen.

=== l30
## Lernziel
Du erkennst Redundanz und Anomalien und bringst eine Tabelle in die 3. Normalform.

## Eine schlechte Tabelle
```sql-run
CREATE TABLE alles (schueler_id INTEGER, name TEXT, klasse TEXT, raum TEXT, fach TEXT, punkte INTEGER);
INSERT INTO alles VALUES (1,'Lena','7a','R12','Mathe',12), (1,'Lena','7a','R12','Deutsch',11), (2,'Tim','7a','R12','Mathe',8);
SELECT * FROM alles
```
Raum und Klasse stehen mehrfach da. Das ist **Redundanz**.

## Anomalien
| Anomalie | Beispiel |
|---|---|
| Änderung | 7a zieht um: drei Zeilen ändern, eine wird vergessen |
| Einfügen | eine neue Klasse ohne Schüler lässt sich nicht eintragen |
| Löschen | mit Tims letzter Zeile verschwindet Tim ganz |

## Funktionale Abhängigkeit
„A bestimmt B": Zu jedem Wert von A gehört genau ein Wert von B. `schueler_id` bestimmt `name`. Die Klasse bestimmt den Raum. Der Schlüssel dieser Tabelle ist das Paar aus `schueler_id` und `fach`.

## Die drei Normalformen
| Form | Forderung | Verstoß hier |
|---|---|---|
| 1NF | in jeder Zelle ein Wert, keine Listen | keiner |
| 2NF | alles hängt vom **ganzen** Schlüssel ab | `name`, `klasse` hängen nur an `schueler_id` |
| 3NF | nichts hängt über eine andere Nichtschlüssel-Spalte ab | `raum` hängt an `klasse` |

## Zerlegt
| Tabelle | Spalten |
|---|---|
| klasse | id, name, raum |
| schueler | id, vorname, klasse_id |
| fach | id, name |
| note | schueler_id, fach_id, punkte |

```sql-run
SELECT s.vorname, k.name AS klasse, k.raum, f.name AS fach, n.punkte
FROM note n
JOIN schueler s ON s.id = n.schueler_id
JOIN klasse k ON k.id = s.klasse_id
JOIN fach f ON f.id = n.fach_id
WHERE s.id <= 2 AND f.id <= 2
```
Dieselbe Übersicht entsteht bei Bedarf durch `JOIN`, gespeichert ist jede Tatsache nur einmal.

## Grenzen
Für Auswertungen speichert man manchmal bewusst doppelt. Dann muss man selbst für Gleichstand sorgen. Die Datenbank erzwingt keine Normalform.

## Typische Fehler
Mehrere Telefonnummern durch Kommas in einer Zelle. Das verletzt die 1NF.

## Verstehst du es?
1. Was verletzt die 1NF?
2. Wann kann die 2NF verletzt sein?
3. Was ist eine Änderungsanomalie?

Antworten: Listen in einer Zelle. Bei zusammengesetztem Schlüssel. Dieselbe Tatsache muss an mehreren Stellen geändert werden.

## Zusammenfassung und weiter
Jede Tatsache an genau einer Stelle. Als Nächstes die Befehlsgruppen und Transaktionen.

=== l31
## Lernziel
Du ordnest SQL-Befehle ein und fasst Änderungen zu Transaktionen zusammen.

## Befehlsgruppen
| Kürzel | Zweck | Befehle |
|---|---|---|
| DDL | Aufbau | `CREATE`, `ALTER`, `DROP` |
| DML | Daten ändern | `INSERT`, `UPDATE`, `DELETE` |
| DQL | lesen | `SELECT` |
| DCL | Rechte | `GRANT`, `REVOKE` |
| TCL | Transaktionen | `BEGIN`, `COMMIT`, `ROLLBACK` |

Manche Bücher zählen `SELECT` zur DML.

## Das Problem
Beim Überweisen wird erst abgebucht, dann gutgeschrieben. Bricht dazwischen etwas ab, ist Geld verschwunden.

## Transaktion
```sql-run
CREATE TABLE konto (id INTEGER PRIMARY KEY, stand INTEGER CHECK (stand >= 0));
INSERT INTO konto VALUES (1, 100), (2, 20);
BEGIN;
UPDATE konto SET stand = stand - 30 WHERE id = 1;
UPDATE konto SET stand = stand + 30 WHERE id = 2;
COMMIT;
SELECT * FROM konto
```
```sql-run
CREATE TABLE konto (id INTEGER PRIMARY KEY, stand INTEGER);
INSERT INTO konto VALUES (1, 100), (2, 20);
BEGIN;
UPDATE konto SET stand = stand - 30 WHERE id = 1;
ROLLBACK;
SELECT * FROM konto
```
Wichtig: Eine Fehlermeldung allein macht in SQLite meist nur die **eine** Anweisung rückgängig. Das Programm muss dann selbst `ROLLBACK` ausführen.

## ACID
| Buchstabe | Anspruch |
|---|---|
| Atomarität | alles oder nichts |
| Konsistenz | danach gelten alle Regeln |
| Isolation | andere sehen keinen halben Zwischenstand |
| Dauerhaftigkeit | nach `COMMIT` übersteht die Änderung einen Absturz |

Die Übungsdatenbank liegt nur im Speicher. Dauerhaftigkeit zeigt sich erst mit einer Datei, etwa in der Werkstatt.

## Rechte
In MySQL, MariaDB und PostgreSQL:
```muster
GRANT SELECT ON tabelle TO benutzer
REVOKE SELECT ON tabelle FROM benutzer
```
SQLite hat **keine** Benutzerverwaltung, deshalb lässt sich das hier nicht ausführen.

## Typische Fehler
`COMMIT` vergessen: Die Änderung ist noch nicht dauerhaft und kann andere blockieren.

## Verstehst du es?
1. Zu welcher Gruppe gehört `ALTER`?
2. Was macht `ROLLBACK`?
3. Wofür steht das A in ACID?

Antworten: DDL. Verwirft die Änderungen der Transaktion. Atomarität.

## Zusammenfassung und weiter
Zusammengehörige Änderungen gehören in eine Transaktion. Zum Schluss Sichten und Indizes.

=== l32
## Lernziel
Du speicherst Abfragen als Sicht, beschleunigst Suchen mit einem Index und kennst Dialektunterschiede.

## Sicht
```sql-run
CREATE VIEW klassenliste AS
SELECT s.vorname, k.name AS klasse
FROM schueler s JOIN klasse k ON k.id = s.klasse_id;
SELECT * FROM klassenliste WHERE klasse = '7a'
```
Eine **Sicht** (View) ist eine gespeicherte Abfrage. Sie enthält **keine eigene Kopie** der Daten: Ändert sich die Tabelle, ändert sich das Ergebnis.

## Index
Ein **Index** ist eine Suchhilfe, ähnlich dem Stichwortverzeichnis eines Buchs.
```sql-run
CREATE INDEX idx_note_schueler ON note(schueler_id);
SELECT name, tbl_name FROM sqlite_master WHERE name = 'idx_note_schueler'
```
| Vorteil | Preis |
|---|---|
| Suchen und Verbinden werden schneller | braucht Speicher |
| Sortieren kann entfallen | Einfügen und Ändern werden etwas langsamer |

Das Ergebnis einer Abfrage ändert ein Index nie. Bei kleinen Tabellen merkt man keinen Unterschied.

## Nachsehen, ob er genutzt wird
```sql-run
CREATE INDEX idx_note_schueler ON note(schueler_id);
EXPLAIN QUERY PLAN SELECT * FROM note WHERE schueler_id = 1
```
In der Spalte `detail` steht `SEARCH ... USING INDEX`. `SCAN` hieße: die ganze Tabelle wird gelesen.

## UNIQUE-Index
```sql-fehler
CREATE UNIQUE INDEX idx_name ON klasse(name);
INSERT INTO klasse (name) VALUES ('7a')
```

## Dialekte
| Zweck | SQLite | MySQL, MariaDB | SQL Server |
|---|---|---|---|
| erste 5 Zeilen | `LIMIT 5` | `LIMIT 5` | `TOP 5` |
| laufende Nummer | `INTEGER PRIMARY KEY` | `AUTO_INCREMENT` | `IDENTITY` |
| Texte verbinden | `\|\|` | `CONCAT` | `+` oder `CONCAT` |

SQLLab führt **SQLite** aus. Auf Arbeit begegnen dir auch die anderen, prüfe dort die Dokumentation.

## Typische Fehler
Auf jede Spalte einen Index legen. Das kostet beim Schreiben und hilft beim Lesen meist nicht.

## Verstehst du es?
1. Speichert eine Sicht Daten doppelt?
2. Ändert ein Index das Ergebnis?
3. Wie prüfst du in SQLite die Nutzung?

Antworten: nein. Nein. Mit `EXPLAIN QUERY PLAN`.

## Zusammenfassung
Du kannst lesen, filtern, zusammenfassen, verbinden, ändern, Tabellen entwerfen und absichern. Übe nun mit den freien Aufgaben und baue in der Werkstatt eine eigene Datenbank.
