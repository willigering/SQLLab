# Stufe 4 – Ändern (l17–l20)
from baukasten import c, Q, A, T, lektion, begriff

LESSONS = []
GLOSSARY = []

LESSONS.append(lektion(
    "l17", "Neue Zeilen", 4,
    "Du schreibst neue Zeilen in Tabellen, die es schon gibt. Die alten Zeilen bleiben.",
    """
## Vier Arten
Daten ändern geht auf vier Wegen.

- **Einfügen** schreibt neue Zeilen in eine vorhandene Tabelle.
- **Ändern** ersetzt Werte in Zeilen, die schon da sind.
- **Löschen** nimmt einzelne Zeilen weg.
- **Anlegen** baut eine neue Tabelle oder hängt eine neue Spalte an.

Diese Lektion ist das Einfügen. Die anderen drei kommen direkt danach.

## Eine Zeile schreiben
`INSERT INTO` nennt die Tabelle und in Klammern die Spalten. Hinter `VALUES` stehen die Werte, in derselben Reihenfolge.

```
INSERT INTO klasse (id, name, raum)
VALUES (4, '9b', 'R30');
```

Texte stehen in einfachen Anführungszeichen: `'9b'`. Zahlen stehen ohne Anführungszeichen: `4`. Ein Datum ist in diesen Tabellen Text, also ebenfalls in Anführungszeichen: `'2012-02-02'`.

Jede genannte Spalte bekommt genau einen Wert. Ein Komma zu viel oder zu wenig ist ein Fehler, keine halbe Zeile.

## Die Reihenfolge bestimmst du
Die Spalten müssen nicht in der Reihenfolge der Tabelle stehen. Die Werte müssen nur zur Klammer davor passen.

```
INSERT INTO klasse (raum, name, id)
VALUES ('R30', '9b', 4);
```

Das ist dieselbe Zeile wie oben. Lässt du eine Spalte weg, bleibt sie leer. Ist sie ein Pflichtfeld oder ein Verweis auf eine fehlende Zeile, lehnt die Datenbank die neue Zeile ab.

## Mehrere Zeilen
Zwei Klammern hinter `VALUES`, getrennt durch ein Komma, schreiben zwei Zeilen in einer Anweisung. Zwei Anweisungen hintereinander, getrennt durch ein Semikolon, tun dasselbe. Im Text selbst steht kein Semikolon.

```
INSERT INTO fach (id, name)
VALUES (4, 'Kunst'), (5, 'Musik');
```

## Was schiefgeht
Die `id` ist der Schlüssel. Dieselbe Nummer ein zweites Mal lehnt SQLite ab, die alte Zeile bleibt stehen. Eine Klassennummer, eine Schülernummer oder eine Kundennummer, die es nicht gibt, lehnt die Zeile ebenfalls ab, weil ein Verweis ins Leere zeigt. Ein unbekannter Spaltenname ist ein Fehler und legt nicht nebenbei eine neue Spalte an.

## Was du in den Aufgaben schreibst
Du schreibst nur das Einfügen. Die Prüfung liest die Tabelle danach selbst, sortiert nach `id`, und vergleicht die Zeilen. Eine reine Lese-Abfrage ändert nichts, deshalb besteht sie die Aufgabe nicht.
""",
    c("""
    INSERT INTO klasse (id, name, raum)
    VALUES (4, '9b', 'R30');

    SELECT id, name, raum
    FROM klasse
    WHERE id = 4;
    """),
    "In MySQL und MariaDB fügt man genauso ein; eine fehlende id vergibt dort oft AUTO_INCREMENT.",
    [
        Q("Welche Anweisung schreibt eine neue Zeile?", [
            "INSERT INTO klasse (id, name) VALUES (4, '9b');",
            "SELECT id, name FROM klasse;",
            "UPDATE klasse SET name = '9b' WHERE id = 4;",
            "DELETE FROM klasse WHERE id = 4;",
        ], 0, "INSERT INTO … VALUES hängt eine Zeile an, die es vorher nicht gab."),
        Q("Was muss bei INSERT zusammenpassen?", [
            "Die Werte stehen alphabetisch, egal wie die Spalten heißen.",
            "Die Werte folgen der Reihenfolge der genannten Spalten.",
            "Es zählt nur der erste Wert.",
            "Texte müssen vor den Zahlen stehen.",
        ], 1, "Die erste Spalte in der Klammer bekommt den ersten Wert, die zweite den zweiten."),
        Q("Wie kommen zwei Fächer in einem Schritt in die Tabelle?", [
            "Mit UPDATE und zwei Namen.",
            "Gar nicht, jede Zeile braucht eine eigene Datenbank.",
            "Mit mehreren VALUES-Klammern, getrennt durch ein Komma.",
            "Mit SELECT INTO.",
        ], 2, "VALUES (4, 'Kunst'), (5, 'Musik') schreibt zwei Zeilen auf einmal."),
        Q("Die id 1 gibt es schon. Du fügst wieder id 1 ein. Was passiert?", [
            "Die neue Zeile ersetzt die alte ohne Meldung.",
            "Beide Zeilen bleiben nebeneinander.",
            "Die ganze Tabelle wird geleert.",
            "SQLite lehnt die zweite Zeile ab.",
        ], 3, "Der Schlüssel darf nur einmal vorkommen. Die vorhandene Zeile bleibt unverändert."),
    ],
    [
        A(
            "Klasse 9b",
            "In der Tabelle klasse soll eine neue Zeile stehen: Nummer 4, Name 9b, Raum R30.",
            c("""
            INSERT INTO klasse (id, name, raum)
            VALUES (4, '9b', 'R30');
            """),
            "Nummer, Name und Raum gehören in diese eine neue Zeile. Die Nummer 4 ist noch frei.",
            "schule",
            probe=c("""
            SELECT id, name, raum
            FROM klasse
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO klasse (raum, name, id)
            VALUES ('R30', '9b', 4);
            """),),
            falsch=(c("""
            INSERT INTO klasse (id, name, raum)
            VALUES (4, '9c', 'R30');
            """),),
        ),
        A(
            "Kim Otto",
            "In der Tabelle schueler soll die Nummer 8 stehen: Vorname Kim, Nachname Otto, Klasse 1, Geburtstag 2012-02-02.",
            c("""
            INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
            VALUES (8, 'Kim', 'Otto', 1, '2012-02-02');
            """),
            "Alle fünf Angaben gehören in die neue Zeile. Die Nummer 8 ist noch frei.",
            "schule",
            probe=c("""
            SELECT id, vorname, nachname
            FROM schueler
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO schueler (geburt, klasse_id, nachname, vorname, id)
            VALUES ('2012-02-02', 1, 'Otto', 'Kim', 8);
            """),),
            falsch=(c("""
            INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
            VALUES (8, 'Kim', 'Ohm', 1, '2012-02-02');
            """),),
        ),
        A(
            "Artikel Block",
            "In der Tabelle artikel soll eine neue Zeile stehen: Nummer 5, Name Block, Preis 3 Euro, Lager 20 Stück.",
            c("""
            INSERT INTO artikel (id, name, preis, lager)
            VALUES (5, 'Block', 3, 20);
            """),
            "Nummer, Name, Preis und Lager gehören zusammen in diese Artikelliste.",
            "shop",
            probe=c("""
            SELECT id, name, preis
            FROM artikel
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO artikel (lager, preis, name, id)
            VALUES (20, 3, 'Block', 5);
            """),),
            falsch=(c("""
            INSERT INTO artikel (id, name, preis, lager)
            VALUES (5, 'Block', 4, 20);
            """),),
        ),
        A(
            "Autorin Pia Lind",
            "In der Tabelle autor soll eine neue Zeile stehen: Nummer 4, Name Pia Lind.",
            c("""
            INSERT INTO autor (id, name)
            VALUES (4, 'Pia Lind');
            """),
            "Nummer und Name reichen. Die Nummer 4 ist noch frei.",
            "bibliothek",
            probe=c("""
            SELECT id, name
            FROM autor
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO autor (name, id)
            VALUES ('Pia Lind', 4);
            """),),
            falsch=(c("""
            INSERT INTO autor (id, name)
            VALUES (4, 'Pia Holm');
            """),),
        ),
        A(
            "Eine neue Note",
            "In der Tabelle note soll eine neue Zeile stehen: Nummer 11, Schüler 4, Fach 2 und 9 Punkte.",
            c("""
            INSERT INTO note (id, schueler_id, fach_id, punkte)
            VALUES (11, 4, 2, 9);
            """),
            "Vier Zahlen in einer Zeile: die neue Nummer, die Schülernummer, die Fachnummer und die Punkte.",
            "schule",
            probe=c("""
            SELECT id, schueler_id, fach_id, punkte
            FROM note
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO note (punkte, fach_id, schueler_id, id)
            VALUES (9, 2, 4, 11);
            """),),
            falsch=(c("""
            INSERT INTO note (id, schueler_id, fach_id, punkte)
            VALUES (11, 4, 2, 8);
            """),),
        ),
        A(
            "Verein SV Detmold",
            "In der Tabelle verein soll eine neue Zeile stehen: Nummer 4, Name SV Detmold, Stadt Detmold.",
            c("""
            INSERT INTO verein (id, name, stadt)
            VALUES (4, 'SV Detmold', 'Detmold');
            """),
            "Nummer, Name und Stadt gehören in die Vereinsliste. Die Nummer 4 ist frei.",
            "fussball",
            probe=c("""
            SELECT id, name, stadt
            FROM verein
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO verein (stadt, name, id)
            VALUES ('Detmold', 'SV Detmold', 4);
            """),),
            falsch=(c("""
            INSERT INTO verein (id, name, stadt)
            VALUES (4, 'SV Detmold', 'Herford');
            """),),
        ),
        A(
            "Kunst und Musik",
            "In der Tabelle fach sollen zwei neue Zeilen stehen: Nummer 4 heißt Kunst, Nummer 5 heißt Musik. Beides darf in einem Schritt oder nacheinander passieren.",
            c("""
            INSERT INTO fach (id, name)
            VALUES (4, 'Kunst'), (5, 'Musik');
            """),
            "Beide Namen müssen ankommen. Ein Schritt mit zwei Zeilen ist genauso richtig wie zwei Schritte.",
            "schule",
            probe=c("""
            SELECT id, name
            FROM fach
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO fach (name, id)
            VALUES ('Kunst', 4);
            INSERT INTO fach (name, id)
            VALUES ('Musik', 5);
            """),),
            falsch=(c("""
            INSERT INTO fach (id, name)
            VALUES (4, 'Malen'), (5, 'Musik');
            """),),
        ),
        A(
            "Bestellung von Jonas",
            "In der Tabelle bestellung soll die Nummer 5 für Kunde 4 (Jonas) am 2024-12-01 stehen.",
            c("""
            INSERT INTO bestellung (id, kunde_id, datum)
            VALUES (5, 4, '2024-12-01');
            """),
            "Nummer, Kundennummer und Datum gehören in die Bestellliste. Kunde 4 gibt es schon.",
            "shop",
            probe=c("""
            SELECT id, kunde_id, datum
            FROM bestellung
            ORDER BY id;
            """),
            alt=(c("""
            INSERT INTO bestellung (datum, kunde_id, id)
            VALUES ('2024-12-01', 4, 5);
            """),),
            falsch=(c("""
            INSERT INTO bestellung (id, kunde_id, datum)
            VALUES (5, 4, '2024-12-02');
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Einfügen",
    "INSERT schreibt eine oder mehrere neue Zeilen in eine vorhandene Tabelle. Die Werte folgen der Reihenfolge der genannten Spalten.",
    "INSERT INTO klasse (id, name, raum) VALUES (4, '9b', 'R30');",
))

LESSONS.append(lektion(
    "l18", "Ändern und Löschen", 4,
    "Du änderst Werte in vorhandenen Zeilen oder nimmst einzelne Zeilen ganz heraus.",
    """
## Werte ändern
`UPDATE` nennt die Tabelle. `SET` setzt die neuen Werte. `WHERE` sagt, welche Zeilen gemeint sind.

```
UPDATE artikel
SET preis = 3
WHERE name = 'Heft';
```

Mehrere Spalten auf einmal trennt ein Komma im `SET`: `SET heim_tore = 2, gast_tore = 2`. Nur die Zeilen, auf die `WHERE` zutrifft, ändern sich. Die anderen bleiben, wie sie sind.

`WHERE id = 7` trifft eine Zeile, wenn die Nummer eindeutig ist. `WHERE name = 'Heft'` trifft jede Zeile mit diesem Namen. In diesen Übungsdaten ist der Name eindeutig, in einer großen Tabelle wäre er es oft nicht. Die Nummer ist der sichere Griff.

## Ohne WHERE wird es ernst
Ohne `WHERE` trifft `UPDATE` **jede** Zeile der Tabelle. Aus „das Heft kostet 3 Euro“ wird dann ein neuer Preis für den ganzen Laden. Formuliere die Bedingung zuerst: welche Nummer, welcher Name. Danach erst den neuen Wert.

Eine Bedingung, die keine Zeile trifft, ändert nichts und meldet auch keinen Fehler. Die Tabelle sieht danach genauso aus wie vorher. Wenn die Aufgabe eine andere Zahl erwartet, ist „keine Zeile getroffen“ deshalb falsch.

## Zeilen löschen
`DELETE FROM` entfernt ganze Zeilen, nicht einzelne Felder. Den Preis auf leer setzen wäre `UPDATE`. Die Ausleihe aus der Liste nehmen ist `DELETE`.

```
DELETE FROM ausleihe
WHERE id = 1;
```

Ohne `WHERE` sind danach alle Zeilen weg. Die Tabelle selbst bleibt bestehen, sie ist nur leer. Eine Nummer, die es nicht gibt, löscht nichts: keine andere Zeile rückt nach, und es gibt keine Fehlermeldung.

## Ändern oder löschen
Ändern lässt die Zeile stehen und tauscht Werte aus. Löschen nimmt die Zeile weg. Beides wirkt nur auf die Zeilen aus dem `WHERE`. Einfügen aus der vorigen Lektion legt dagegen eine neue Zeile an. Anlegen, in der nächsten Lektion, baut die Tabelle selbst.

## Was du in den Aufgaben schreibst
Du schreibst nur die Änderung oder das Löschen. Die Prüfung liest danach die genannten Spalten aller noch vorhandenen Zeilen, sortiert nach `id`. Eine Lese-Abfrage lässt den alten Zustand stehen und besteht nicht.
""",
    c("""
    UPDATE schueler
    SET klasse_id = 1
    WHERE id = 7;

    SELECT id, vorname, klasse_id
    FROM schueler
    WHERE id = 7;
    """),
    "UPDATE und DELETE schreibt man in MySQL und MariaDB genauso.",
    [
        Q("Was tut UPDATE artikel SET preis = 3; ohne WHERE?", [
            "Es ändert nur die erste Zeile.",
            "Es ändert den Preis in jeder Zeile.",
            "Es ändert nichts, weil die Bedingung fehlt.",
            "Es löscht die Tabelle artikel.",
        ], 1, "Ohne WHERE trifft UPDATE jede Zeile der Tabelle."),
        Q("Was entfernt DELETE FROM note WHERE id = 7;?", [
            "Nur die Zeile mit dieser Nummer.",
            "Nur die Punkte, die Zeile bleibt mit leerem Feld.",
            "Immer die ganze Tabelle samt Aufbau.",
            "Den Vornamen des Schülers.",
        ], 0, "DELETE nimmt die ganze Zeile weg, UPDATE würde nur Werte tauschen."),
        Q("Worin unterscheiden sich UPDATE und DELETE?", [
            "Beide leeren immer die ganze Datenbank.",
            "DELETE ändert eine Spalte, UPDATE entfernt die Tabelle.",
            "UPDATE ersetzt Werte, DELETE entfernt Zeilen.",
            "UPDATE funktioniert nur bei leeren Tabellen.",
        ], 2, "Die Zeile bleibt beim UPDATE stehen. DELETE löscht sie."),
        Q("Du löschst die id 99. Die gibt es nicht. Was passiert?", [
            "Die letzte Zeile verschwindet ersatzweise.",
            "SQLite löscht die Tabelle.",
            "Die Datenbankdatei wird beschädigt.",
            "Es passiert nichts, alle Zeilen bleiben.",
        ], 3, "Eine Bedingung ohne Treffer ändert keine Zeile und ist trotzdem kein Fehler."),
    ],
    [
        A(
            "Heft kostet 3 Euro",
            "In der Tabelle artikel kostet das Heft danach 3 Euro. Die anderen Artikel bleiben, wie sie sind.",
            c("""
            UPDATE artikel
            SET preis = 3
            WHERE id = 1;
            """),
            "Nur die Zeile Heft bekommt den neuen Preis.",
            "shop",
            probe=c("""
            SELECT id, name, preis
            FROM artikel
            ORDER BY id;
            """),
            alt=(c("""
            UPDATE artikel
            SET preis = 3
            WHERE name = 'Heft';
            """),),
            falsch=(c("""
            UPDATE artikel
            SET preis = 4
            WHERE id = 1;
            """),),
        ),
        A(
            "Noel in Klasse 1",
            "Noel (Nummer 7) hat danach in der Spalte klasse_id den Wert 1. Die anderen Schüler bleiben.",
            c("""
            UPDATE schueler
            SET klasse_id = 1
            WHERE id = 7;
            """),
            "Nur bei der Nummer 7 ändert sich die Klasse.",
            "schule",
            probe=c("""
            SELECT id, vorname, klasse_id
            FROM schueler
            ORDER BY id;
            """),
            alt=(c("""
            UPDATE schueler
            SET klasse_id = 1
            WHERE vorname = 'Noel' AND nachname = 'Schwarz';
            """),),
            falsch=(c("""
            UPDATE schueler
            SET klasse_id = 2
            WHERE id = 7;
            """),),
        ),
        A(
            "Ausleihe von Mira weg",
            "Die Ausleihe Nummer 1 (Mira, das Buch ist schon zurück) soll verschwinden. Die anderen Ausleihen bleiben.",
            c("""
            DELETE FROM ausleihe
            WHERE id = 1;
            """),
            "Nur diese eine Nummer wird entfernt. Eine Nummer, die es nicht gibt, lässt alles beim Alten.",
            "bibliothek",
            probe=c("""
            SELECT id, leser, buch_id
            FROM ausleihe
            ORDER BY id;
            """),
            alt=(c("""
            DELETE FROM ausleihe
            WHERE id = 1 AND leser = 'Mira';
            """),),
            falsch=(c("""
            DELETE FROM ausleihe
            WHERE id = 9;
            """),),
        ),
        A(
            "Stift: 80 auf Lager",
            "In der Tabelle artikel hat der Stift danach in der Spalte lager den Wert 80. Die anderen Artikel bleiben.",
            c("""
            UPDATE artikel
            SET lager = 80
            WHERE id = 2;
            """),
            "Nur die Zeile Stift bekommt die neue Menge.",
            "shop",
            probe=c("""
            SELECT id, name, lager
            FROM artikel
            ORDER BY id;
            """),
            alt=(c("""
            UPDATE artikel
            SET lager = 80
            WHERE name = 'Stift';
            """),),
            falsch=(c("""
            UPDATE artikel
            SET lager = 8
            WHERE id = 2;
            """),),
        ),
        A(
            "Omar gibt zurück",
            "Die noch offene Ausleihe von Omar (Nummer 2) hat danach in der Spalte bis das Datum 2024-03-20. Die anderen Ausleihen bleiben.",
            c("""
            UPDATE ausleihe
            SET bis = '2024-03-20'
            WHERE id = 2;
            """),
            "Nur bei der Nummer 2 wird das Rückgabedatum gesetzt.",
            "bibliothek",
            probe=c("""
            SELECT id, leser, bis
            FROM ausleihe
            ORDER BY id;
            """),
            alt=(c("""
            UPDATE ausleihe
            SET bis = '2024-03-20'
            WHERE leser = 'Omar' AND bis IS NULL;
            """),),
            falsch=(c("""
            UPDATE ausleihe
            SET bis = '2024-03-21'
            WHERE id = 2;
            """),),
        ),
        A(
            "Tim spielt in Detmold",
            "Tim Kraft (Spieler Nummer 6) hat danach in der Spalte verein_id den Wert 1. Die anderen Spieler bleiben.",
            c("""
            UPDATE spieler
            SET verein_id = 1
            WHERE id = 6;
            """),
            "Nur bei der Nummer 6 wird der Verein eingetragen.",
            "fussball",
            probe=c("""
            SELECT id, name, verein_id
            FROM spieler
            ORDER BY id;
            """),
            alt=(c("""
            UPDATE spieler
            SET verein_id = 1
            WHERE name = 'Tim Kraft';
            """),),
            falsch=(c("""
            UPDATE spieler
            SET verein_id = 2
            WHERE id = 6;
            """),),
        ),
        A(
            "Spiel endet 2:2",
            "In der Tabelle spiel hat das Spiel Nummer 4 danach heim_tore 2 und gast_tore 2, nicht mehr 1:4. Die anderen Spiele bleiben.",
            c("""
            UPDATE spiel
            SET heim_tore = 2, gast_tore = 2
            WHERE id = 4;
            """),
            "Beide Torzahlen dieser einen Zeile werden 2.",
            "fussball",
            probe=c("""
            SELECT id, heim_tore, gast_tore
            FROM spiel
            ORDER BY id;
            """),
            alt=(c("""
            UPDATE spiel
            SET gast_tore = 2, heim_tore = 2
            WHERE datum = '2024-09-01';
            """),),
            falsch=(c("""
            UPDATE spiel
            SET heim_tore = 2
            WHERE id = 4;
            """),),
        ),
        A(
            "Note von Jonas weg",
            "Die Note Nummer 7 (Jonas, Mathe, 6 Punkte) soll verschwinden. Die anderen Noten bleiben.",
            c("""
            DELETE FROM note
            WHERE id = 7;
            """),
            "Nur diese eine Nummer wird entfernt.",
            "schule",
            probe=c("""
            SELECT id, schueler_id, punkte
            FROM note
            ORDER BY id;
            """),
            alt=(c("""
            DELETE FROM note
            WHERE id = 7 AND schueler_id = 4 AND punkte = 6;
            """),),
            falsch=(c("""
            DELETE FROM note
            WHERE id = 8;
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Ändern",
    "UPDATE setzt in vorhandenen Zeilen neue Werte. Ohne WHERE trifft es jede Zeile.",
    "UPDATE artikel SET preis = 3 WHERE name = 'Heft';",
))
GLOSSARY.append(begriff(
    "Löschen",
    "DELETE entfernt ganze Zeilen. Ohne WHERE ist die Tabelle danach leer, der Aufbau bleibt.",
    "DELETE FROM ausleihe WHERE id = 1;",
))

LESSONS.append(lektion(
    "l19", "Tabellen anlegen", 4,
    "Du legst neue Tabellen an und hängst einer vorhandenen Tabelle eine Spalte an.",
    """
## Eine Tabelle bauen
`CREATE TABLE` legt eine neue Tabelle an. In den Klammern stehen die Spalten: Name, Art und Regeln. Danach ist die Tabelle da, aber noch ohne Zeilen.

```
CREATE TABLE raum (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL
);
```

`INTEGER` ist eine ganze Zahl. `TEXT` ist Text. `PRIMARY KEY` hinter `id` ist der Schlüssel: er unterscheidet die Zeilen, und dieselbe Nummer gibt es nur einmal. In SQLite ist `INTEGER PRIMARY KEY` genau diese laufende Nummer der Zeile. `NOT NULL` ist ein Pflichtfeld. Eine Zeile ohne diesen Wert wird abgelehnt.

Die Art `INTEGER` muss genau so heißen, wenn der Schlüssel die Zeilennummer sein soll. `INT` sieht ähnlich aus und ist es nicht.

## Weitere Regeln, direkt beim Anlegen
`UNIQUE` heißt: dieser Wert darf nur einmal vorkommen, auch wenn es nicht der Schlüssel ist.

```
CREATE TABLE preisgruppe (
  id INTEGER PRIMARY KEY,
  name TEXT UNIQUE
);
```

Dieselbe Regel geht auch als eigene Zeile: `UNIQUE (name)`.

`DEFAULT` ist der Startwert, wenn die Spalte beim Einfügen gar nicht genannt wird.

```
CREATE TABLE mannschaft (
  id INTEGER PRIMARY KEY,
  name TEXT,
  punkte INTEGER DEFAULT 0
);
```

`INSERT INTO mannschaft (id, name) VALUES (1, 'Reserve')` schreibt bei `punkte` eine 0. Ohne `DEFAULT` stünde dort ein leeres Feld.

Ein Verweis verlangt, dass der Wert in einer anderen Tabelle schon existiert. Die andere Tabelle muss vorher da sein.

```
CREATE TABLE sitz (
  id INTEGER PRIMARY KEY,
  schueler_id INTEGER REFERENCES schueler (id)
);
```

Dieselbe Regel als eigene Zeile: `FOREIGN KEY (schueler_id) REFERENCES schueler (id)`. Die Nummer 1 ist Lena und kommt an. Eine erfundene Nummer kommt nicht an. Dafür müssen Verweise eingeschaltet sein. In dieser Umgebung sind sie es.

## Eine Spalte anhängen
Eine bestehende Tabelle erweiterst du, ohne die Zeilen neu einzutippen.

```
ALTER TABLE klasse ADD COLUMN leitung TEXT;
```

Die alten Zeilen bleiben. In der neuen Spalte sind sie zuerst leer, solange du keinen Startwert angibst. `ADD` ohne das Wort `COLUMN` meint dasselbe: `ALTER TABLE klasse ADD leitung TEXT`.

`ALTER TABLE` kann auch einen Tabellennamen oder einen Spaltennamen umbenennen. Eine Prüfregel an eine bestehende Tabelle hängen geht in dieser SQLite-Version nicht. Dafür baust du eine neue Tabelle und schreibst die Regel gleich in das `CREATE TABLE`.

## Was du in den Aufgaben schreibst
Du legst nur die Tabelle oder die Spalte an. Die Ergebnistabelle in der Aufgabe ist die Zeile, die **die Prüfung** danach selbst einträgt und wieder liest. Sie beweist, dass deine Spaltennamen stimmen. Diese Zeile gehört nicht in deine Lösung. Tragst du dieselbe Nummer schon selbst ein, scheitert die Prüfung an der doppelten Nummer.
""",
    c("""
    CREATE TABLE raum (
      id INTEGER PRIMARY KEY,
      name TEXT NOT NULL
    );

    INSERT INTO raum (id, name)
    VALUES (1, 'Aula');

    SELECT id, name
    FROM raum;
    """),
    "MySQL nimmt für kurze Texte oft VARCHAR statt TEXT und zählt Schlüssel mit AUTO_INCREMENT; wir bleiben bei TEXT und INTEGER.",
    [
        Q("Was legt CREATE TABLE raum (id INTEGER PRIMARY KEY, name TEXT); an?", [
            "Eine neue Tabelle ohne Zeilen.",
            "Sofort eine Zeile mit einem Namen.",
            "Eine Kopie der Tabelle klasse.",
            "Nur eine Lese-Abfrage.",
        ], 0, "CREATE TABLE baut den Aufbau. Zeilen kommen erst mit INSERT."),
        Q("Was bedeutet id INTEGER PRIMARY KEY?", [
            "Text, der mehrfach vorkommen darf.",
            "Ganze Zahl und Schlüssel der Zeile.",
            "Immer der Wert 0.",
            "Ein Verweis auf eine andere Datenbankdatei.",
        ], 1, "INTEGER ist die ganze Zahl, PRIMARY KEY die eindeutige Nummer der Zeile."),
        Q("punkte INTEGER DEFAULT 0, und das INSERT nennt punkte nicht. Was steht dann dort?", [
            "Die Zeile wird abgelehnt.",
            "Ein leeres Feld.",
            "Die Zahl 0.",
            "Die Zahl 1.",
        ], 2, "DEFAULT füllt die Spalte, wenn sie beim Einfügen fehlt."),
        Q("Was tut ALTER TABLE klasse ADD COLUMN leitung TEXT;?", [
            "Es löscht die Tabelle klasse.",
            "Es legt eine zweite Tabelle leitung an.",
            "Es ändert den Namen jeder Klasse.",
            "Es hängt eine Spalte an. Die alten Zeilen bleiben.",
        ], 3, "ADD COLUMN erweitert den Aufbau. Vorhandene Zeilen bekommen in der neuen Spalte zuerst ein leeres Feld."),
    ],
    [
        A(
            "Tabelle raum",
            "Leg die Tabelle raum an, noch ohne eigene Zeile. id ist eine ganze Zahl und der Schlüssel. name ist Text und Pflicht.",
            c("""
            CREATE TABLE raum (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL
            );
            """),
            "Ohne Namen darf keine Zeile ankommen. id unterscheidet die Zeilen.",
            "schule",
            probe=c("""
            INSERT INTO raum (id, name) VALUES (1, 'Aula');
            SELECT id, name FROM raum;
            """),
            alt=(c("""
            CREATE TABLE raum (
              id INTEGER,
              name TEXT NOT NULL,
              PRIMARY KEY (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE raum (
              id INTEGER PRIMARY KEY,
              titel TEXT NOT NULL
            );
            """),),
        ),
        A(
            "Tabelle fachraum",
            "Leg die Tabelle fachraum an, noch ohne eigene Zeile. id ist der Schlüssel. fach_id ist eine ganze Zahl und darf nicht leer sein. raum ist Text.",
            c("""
            CREATE TABLE fachraum (
              id INTEGER PRIMARY KEY,
              fach_id INTEGER NOT NULL,
              raum TEXT
            );
            """),
            "fach_id muss bei jeder Zeile gefüllt sein. raum darf auch leer bleiben.",
            "schule",
            probe=c("""
            INSERT INTO fachraum (id, fach_id, raum) VALUES (1, 1, 'R12');
            SELECT fach_id, raum FROM fachraum;
            """),
            alt=(c("""
            CREATE TABLE fachraum (
              id INTEGER,
              fach_id INTEGER NOT NULL,
              raum TEXT,
              PRIMARY KEY (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE fachraum (
              id INTEGER PRIMARY KEY,
              raum TEXT
            );
            """),),
        ),
        A(
            "Tabelle sitz",
            "Leg die Tabelle sitz an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id verweist auf die Spalte id der Tabelle schueler.",
            c("""
            CREATE TABLE sitz (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
            """),
            "Nur eine Schülernummer, die es schon gibt, darf in schueler_id stehen.",
            "schule",
            probe=c("""
            INSERT INTO sitz (id, schueler_id) VALUES (1, 1);
            SELECT schueler_id FROM sitz;
            """),
            alt=(c("""
            CREATE TABLE sitz (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER REFERENCES schueler (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE sitz (
              id INTEGER PRIMARY KEY
            );
            """),),
        ),
        A(
            "Tabelle preisgruppe",
            "Leg die Tabelle preisgruppe an, noch ohne eigene Zeile. id ist der Schlüssel. name ist Text, und derselbe Name darf nur einmal vorkommen.",
            c("""
            CREATE TABLE preisgruppe (
              id INTEGER PRIMARY KEY,
              name TEXT UNIQUE
            );
            """),
            "Zwei Zeilen mit demselben Namen soll die Tabelle ablehnen.",
            "schule",
            probe=c("""
            INSERT INTO preisgruppe (id, name) VALUES (1, 'Grund');
            SELECT id, name FROM preisgruppe;
            """),
            alt=(c("""
            CREATE TABLE preisgruppe (
              id INTEGER PRIMARY KEY,
              name TEXT,
              UNIQUE (name)
            );
            """),),
            falsch=(c("""
            CREATE TABLE preisgruppe (
              id INTEGER PRIMARY KEY
            );
            """),),
        ),
        A(
            "Tabelle mannschaft",
            "Leg die Tabelle mannschaft an, noch ohne eigene Zeile. id ist der Schlüssel, name ist Text, punkte ist eine ganze Zahl. Fehlen die Punkte beim Eintragen, steht dort 0.",
            c("""
            CREATE TABLE mannschaft (
              id INTEGER PRIMARY KEY,
              name TEXT,
              punkte INTEGER DEFAULT 0
            );
            """),
            "Ohne Punkte soll eine 0 dastehen, nicht ein leeres Feld.",
            "schule",
            probe=c("""
            INSERT INTO mannschaft (id, name) VALUES (1, 'Reserve');
            SELECT id, name, punkte FROM mannschaft;
            """),
            alt=(c("""
            CREATE TABLE mannschaft (
              id INTEGER PRIMARY KEY,
              name TEXT,
              punkte INTEGER NOT NULL DEFAULT 0
            );
            """),),
            falsch=(c("""
            CREATE TABLE mannschaft (
              id INTEGER PRIMARY KEY,
              name TEXT,
              punkte INTEGER
            );
            """),),
        ),
        A(
            "Tabelle telefon",
            "Leg die Tabelle telefon an, noch ohne eigene Zeile. id ist der Schlüssel. nummer ist Text und Pflicht.",
            c("""
            CREATE TABLE telefon (
              id INTEGER PRIMARY KEY,
              nummer TEXT NOT NULL
            );
            """),
            "Ohne Nummer darf keine Zeile ankommen.",
            "schule",
            probe=c("""
            INSERT INTO telefon (id, nummer) VALUES (1, '05232100');
            SELECT id, nummer FROM telefon;
            """),
            alt=(c("""
            CREATE TABLE telefon (
              id INTEGER,
              nummer TEXT NOT NULL,
              PRIMARY KEY (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE telefon (
              id INTEGER PRIMARY KEY,
              rufnummer TEXT NOT NULL
            );
            """),),
        ),
        A(
            "Spalte leitung",
            "Die Tabelle klasse bekommt eine neue Spalte leitung. Der Inhalt ist Text. Alte Spalten und Zeilen bleiben. Trag selbst noch keinen Wert ein.",
            c("""
            ALTER TABLE klasse ADD COLUMN leitung TEXT;
            """),
            "Häng nur die Spalte an. Die bisherigen Klassen bleiben alle erhalten.",
            "schule",
            probe=c("""
            UPDATE klasse SET leitung = 'Berg' WHERE id = 1;
            SELECT id, name, leitung FROM klasse ORDER BY id;
            """),
            alt=(c("""
            ALTER TABLE klasse ADD leitung TEXT;
            """),),
            falsch=(c("""
            ALTER TABLE klasse ADD COLUMN leiter TEXT;
            """),),
        ),
        A(
            "Tabelle spieltag",
            "Leg die Tabelle spieltag an, noch ohne eigene Zeile. id ist der Schlüssel, datum ist Text, ort ist Text.",
            c("""
            CREATE TABLE spieltag (
              id INTEGER PRIMARY KEY,
              datum TEXT,
              ort TEXT
            );
            """),
            "Die drei Spalten heißen id, datum und ort.",
            "schule",
            probe=c("""
            INSERT INTO spieltag (id, datum, ort) VALUES (1, '2024-09-08', 'Detmold');
            SELECT id, datum, ort FROM spieltag;
            """),
            alt=(c("""
            CREATE TABLE spieltag (
              id INTEGER,
              datum TEXT,
              ort TEXT,
              PRIMARY KEY (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE spieltag (
              id INTEGER PRIMARY KEY,
              datum TEXT,
              platz TEXT
            );
            """),),
        ),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Anlegen",
    "CREATE TABLE baut eine neue Tabelle. ALTER TABLE … ADD COLUMN hängt einer bestehenden Tabelle eine Spalte an.",
    "CREATE TABLE raum (id INTEGER PRIMARY KEY, name TEXT NOT NULL);",
))

LESSONS.append(lektion(
    "l20", "Regeln", 4,
    "Regeln in der Tabelle lehnen unmögliche Zeilen ab, bevor sie gespeichert werden.",
    """
## Wozu eine Regel
Einfügen, Ändern, Löschen und Anlegen verändern Daten. Eine Regel entscheidet, welche Werte dabei überhaupt ankommen dürfen. Sie steht in der Tabelle, nicht nur im Programm davor. Wer später eine Zeile schreibt, ob per Hand oder aus einer App, kommt an der Regel nicht vorbei.

Vier Regeln reichen für den Anfang.

- **Pflichtfeld** (`NOT NULL`): die Spalte darf nicht leer sein.
- **Eindeutig** (`UNIQUE`): derselbe Wert kein zweites Mal.
- **Prüfung** (`CHECK`): eine Bedingung, zum Beispiel eine Zahl nur von 0 bis 15.
- **Verweis** (`FOREIGN KEY` oder `REFERENCES`): nur ein Wert, den es in der anderen Tabelle gibt.

Der Schlüssel `PRIMARY KEY` ist dabei die strenge Form von „diese Nummer gibt es nur einmal“.

## Pflicht und eindeutig
```
CREATE TABLE kind (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL
);
```

`INSERT INTO kind (id) VALUES (1)` scheitert, weil der Name fehlt. Zwei Kinder dürfen denselben Namen tragen, solange kein `UNIQUE` darauf liegt. Soll der Name zusätzlich einmalig sein, kommt `UNIQUE` dazu: `name TEXT NOT NULL UNIQUE`.

`INSERT INTO spitzname (id, name) VALUES (1, 'Leo')` und danach noch einmal `'Leo'` mit einer anderen Nummer scheitert an `UNIQUE`. Dieselbe `id` ein zweites Mal scheitert schon am Schlüssel. Das ist eine andere Regel. Prüf diejenige, die du meinst, mit zwei verschiedenen Nummern.

## Eine Prüfung der Zahl
`CHECK` lässt die Zeile nur durch, wenn die Bedingung wahr ist.

```
CREATE TABLE wertung (
  id INTEGER PRIMARY KEY,
  punkte INTEGER CHECK (punkte BETWEEN 0 AND 15)
);
```

`BETWEEN 0 AND 15` heißt von 0 bis 15, beide Enden zählen mit. 0 und 15 kommen an, 16 und −1 nicht. Dasselbe schreibt man `punkte >= 0 AND punkte <= 15`.

Ein leeres Feld besteht `CHECK` in SQLite oft trotzdem, weil „leer“ die Bedingung weder wahr noch falsch macht. Soll die Zahl zusätzlich da sein, brauchst du `NOT NULL` dazu:

```
punkte INTEGER NOT NULL CHECK (punkte BETWEEN 0 AND 15)
```

## Verweis
```
CREATE TABLE patente (
  id INTEGER PRIMARY KEY,
  schueler_id INTEGER,
  FOREIGN KEY (schueler_id) REFERENCES schueler (id)
);
```

Die Schülernummer 1 gibt es, die Zeile kommt an. Die Nummer 99 gibt es nicht, die Zeile wird abgelehnt. Ein leeres `schueler_id` ist ohne `NOT NULL` erlaubt: „kein Schüler“ ist etwas anderes als „ein Schüler, den es nicht gibt“.

## Neue Tabelle für eine neue Regel
Diese SQLite-Version kann einer bestehenden Tabelle keine `CHECK`-Regel nachträglich anhängen. Die Regel gehört in das `CREATE TABLE` einer neuen Tabelle. `ALTER TABLE` bleibt hier beim Anhängen einer Spalte oder beim Umbenennen.

MySQL kennt dieselben Regeln. Kurze Texte schreibt man dort oft als `VARCHAR`, einen selbstzählenden Schlüssel als `AUTO_INCREMENT`. Unsere Lösungen bleiben bei dem, was beide können: `INTEGER`, `TEXT`, Schlüssel, Pflicht, eindeutig, Prüfung, Verweis.

## Was du in den Aufgaben schreibst
Du legst die Tabelle samt Regel an und trägst selbst keine Zeile ein. Die Prüfung schreibt zuerst eine erlaubte Zeile und liest sie zurück. Ein zweiter Versuch schreibt eine verbotene Zeile und muss scheitern. Scheitert schon deine eigene Anweisung, gilt die Regel nicht als bestanden. Die verbotene Zeile muss an der Regel scheitern, nicht am Aufbau.
""",
    c("""
    CREATE TABLE wertung (
      id INTEGER PRIMARY KEY,
      punkte INTEGER CHECK (punkte BETWEEN 0 AND 15)
    );

    INSERT INTO wertung (id, punkte)
    VALUES (1, 12);

    SELECT id, punkte
    FROM wertung;
    """),
    "CHECK, NOT NULL, UNIQUE und FOREIGN KEY gibt es in MySQL und MariaDB genauso.",
    [
        Q("Was erzwingt NOT NULL?", [
            "Leere Werte in dieser Spalte werden abgelehnt.",
            "Der Wert muss leer sein.",
            "Der Wert muss eindeutig sein.",
            "Die Spalte wird ein Verweis.",
        ], 0, "NOT NULL ist das Pflichtfeld: ohne Wert kommt die Zeile nicht an."),
        Q("Was erzwingt UNIQUE?", [
            "Nur Zahlen von 0 bis 15.",
            "Derselbe Wert darf kein zweites Mal hinein.",
            "Leere Werte sind verboten, doppelte sind erlaubt.",
            "Die Zeile wird nach dem Einfügen sofort gelöscht.",
        ], 1, "UNIQUE lehnt einen Wert ab, der in der Spalte schon steht."),
        Q("CHECK (punkte BETWEEN 0 AND 15). Welche Zahl kommt an?", [
            "16",
            "99",
            "15",
            "−1",
        ], 2, "BETWEEN schließt die beiden Enden ein. 15 ist erlaubt, 16 nicht."),
        Q("Was lehnt FOREIGN KEY (schueler_id) REFERENCES schueler(id) ab?", [
            "Jede Zahl, auch die id 1.",
            "Nur Texte in anderen Spalten.",
            "Den Schlüssel der neuen Tabelle.",
            "Eine Schülernummer, die es in schueler nicht gibt.",
        ], 3, "Ein Verweis darf nur auf eine vorhandene Zeile zeigen."),
    ],
    [
        A(
            "Punkte von 0 bis 15",
            "Leg die Tabelle wertung an, noch ohne eigene Zeile. id ist der Schlüssel. punkte ist eine ganze Zahl und nur von 0 bis 15 erlaubt. 10 ist in Ordnung, 99 nicht.",
            c("""
            CREATE TABLE wertung (
              id INTEGER PRIMARY KEY,
              punkte INTEGER CHECK (punkte >= 0 AND punkte <= 15)
            );
            """),
            "Unter 0 oder über 15 soll die Tabelle die Zeile ablehnen.",
            "schule",
            probe=c("""
            INSERT INTO wertung (id, punkte) VALUES (1, 10);
            SELECT id, punkte FROM wertung;
            """),
            alt=(c("""
            CREATE TABLE wertung (
              id INTEGER PRIMARY KEY,
              punkte INTEGER CHECK (punkte BETWEEN 0 AND 15)
            );
            """),),
            falsch=(c("""
            CREATE TABLE wertung (
              id INTEGER PRIMARY KEY,
              punkte INTEGER CHECK (punkte <= 0)
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO wertung (id, punkte) VALUES (1, 99);
            """), error=True),),
        ),
        A(
            "Name ist Pflicht",
            "Leg die Tabelle kind an, noch ohne eigene Zeile. id ist der Schlüssel. name ist Text, und der Name darf nicht fehlen.",
            c("""
            CREATE TABLE kind (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL
            );
            """),
            "Eine Zeile nur mit der Nummer und ohne Namen soll scheitern.",
            "schule",
            probe=c("""
            INSERT INTO kind (id, name) VALUES (1, 'Nora');
            SELECT id, name FROM kind;
            """),
            alt=(c("""
            CREATE TABLE kind (
              id INTEGER,
              name TEXT NOT NULL,
              PRIMARY KEY (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE kind (
              id INTEGER PRIMARY KEY,
              titel TEXT NOT NULL
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO kind (id) VALUES (1);
            """), error=True),),
        ),
        A(
            "Name nur einmal",
            "Leg die Tabelle spitzname an, noch ohne eigene Zeile. id ist der Schlüssel. name ist Text, und derselbe Name darf kein zweites Mal vorkommen.",
            c("""
            CREATE TABLE spitzname (
              id INTEGER PRIMARY KEY,
              name TEXT UNIQUE
            );
            """),
            "Der erste Name kommt an. Derselbe Name noch einmal soll scheitern.",
            "schule",
            probe=c("""
            INSERT INTO spitzname (id, name) VALUES (1, 'Leo');
            SELECT id, name FROM spitzname;
            """),
            alt=(c("""
            CREATE TABLE spitzname (
              id INTEGER PRIMARY KEY,
              name TEXT,
              UNIQUE (name)
            );
            """),),
            falsch=(c("""
            CREATE TABLE spitzname (
              id INTEGER PRIMARY KEY,
              spitz TEXT UNIQUE
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO spitzname (id, name) VALUES (1, 'Leo');
            INSERT INTO spitzname (id, name) VALUES (2, 'Leo');
            """), error=True),),
        ),
        A(
            "Nur echte Schüler",
            "Leg die Tabelle patente an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id darf nur eine Schülernummer sein, die es in schueler schon gibt.",
            c("""
            CREATE TABLE patente (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
            """),
            "Die Nummer 1 gibt es. Eine erfundene Nummer wie 99 soll scheitern.",
            "schule",
            probe=c("""
            INSERT INTO patente (id, schueler_id) VALUES (1, 1);
            SELECT id, schueler_id FROM patente;
            """),
            alt=(c("""
            CREATE TABLE patente (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER REFERENCES schueler (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE patente (
              id INTEGER PRIMARY KEY,
              nummer INTEGER,
              FOREIGN KEY (nummer) REFERENCES schueler (id)
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO patente (id, schueler_id) VALUES (1, 99);
            """), error=True),),
        ),
        A(
            "Kein Minus",
            "Leg die Tabelle betrag an, noch ohne eigene Zeile. id ist der Schlüssel. cent ist eine ganze Zahl und darf nicht negativ sein. 100 ist in Ordnung, eine Zahl unter 0 nicht.",
            c("""
            CREATE TABLE betrag (
              id INTEGER PRIMARY KEY,
              cent INTEGER CHECK (cent >= 0)
            );
            """),
            "0 ist noch erlaubt. Eine Zahl unter 0 soll die Tabelle ablehnen.",
            "schule",
            probe=c("""
            INSERT INTO betrag (id, cent) VALUES (1, 100);
            SELECT id, cent FROM betrag;
            """),
            alt=(c("""
            CREATE TABLE betrag (
              id INTEGER PRIMARY KEY,
              cent INTEGER CHECK (0 <= cent)
            );
            """),),
            falsch=(c("""
            CREATE TABLE betrag (
              id INTEGER PRIMARY KEY,
              cent INTEGER CHECK (cent >= 1000)
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO betrag (id, cent) VALUES (1, -5);
            """), error=True),),
        ),
        A(
            "Code nur einmal",
            "Die Tabelle klasse bleibt. Leg zusätzlich die Tabelle raumcode an, noch ohne eigene Zeile. id ist der Schlüssel. code ist Text, Pflicht, und derselbe Code darf kein zweites Mal vorkommen.",
            c("""
            CREATE TABLE raumcode (
              id INTEGER PRIMARY KEY,
              code TEXT NOT NULL UNIQUE
            );
            """),
            "Ein Code kommt an. Derselbe Code noch einmal soll scheitern, ein leerer Code auch.",
            "schule",
            probe=c("""
            INSERT INTO raumcode (id, code) VALUES (1, 'R30');
            SELECT id, code FROM raumcode;
            """),
            alt=(c("""
            CREATE TABLE raumcode (
              id INTEGER PRIMARY KEY,
              code TEXT NOT NULL,
              UNIQUE (code)
            );
            """),),
            falsch=(c("""
            CREATE TABLE raumcode (
              id INTEGER PRIMARY KEY,
              kuerzel TEXT NOT NULL UNIQUE
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO raumcode (id, code) VALUES (1, 'R30');
            INSERT INTO raumcode (id, code) VALUES (2, 'R30');
            """), error=True),),
        ),
        A(
            "Note bis 15",
            "Leg die Tabelle note_neu an, noch ohne eigene Zeile. id ist der Schlüssel. punkte ist eine ganze Zahl, darf nicht fehlen und nur von 0 bis 15 gehen. 15 ist noch erlaubt, 16 nicht.",
            c("""
            CREATE TABLE note_neu (
              id INTEGER PRIMARY KEY,
              punkte INTEGER NOT NULL CHECK (punkte >= 0 AND punkte <= 15)
            );
            """),
            "15 muss ankommen. 16 und ein leeres Feld sollen scheitern.",
            "schule",
            probe=c("""
            INSERT INTO note_neu (id, punkte) VALUES (1, 15);
            SELECT id, punkte FROM note_neu;
            """),
            alt=(c("""
            CREATE TABLE note_neu (
              id INTEGER PRIMARY KEY,
              punkte INTEGER NOT NULL,
              CHECK (punkte BETWEEN 0 AND 15)
            );
            """),),
            falsch=(c("""
            CREATE TABLE note_neu (
              id INTEGER PRIMARY KEY,
              punkte INTEGER NOT NULL CHECK (punkte <= 14)
            );
            """),),
            extra=(T("schule", probe=c("""
            INSERT INTO note_neu (id, punkte) VALUES (1, 16);
            """), error=True),),
        ),
        A(
            "Nur echte Vereine",
            "Leg die Tabelle mitglied an, noch ohne eigene Zeile. id ist der Schlüssel. verein_id darf nur eine Vereinsnummer sein, die es in verein schon gibt.",
            c("""
            CREATE TABLE mitglied (
              id INTEGER PRIMARY KEY,
              verein_id INTEGER,
              FOREIGN KEY (verein_id) REFERENCES verein (id)
            );
            """),
            "Die Nummer 1 gibt es. Die Nummer 9 gibt es nicht und soll scheitern.",
            "fussball",
            probe=c("""
            INSERT INTO mitglied (id, verein_id) VALUES (1, 1);
            SELECT id, verein_id FROM mitglied;
            """),
            alt=(c("""
            CREATE TABLE mitglied (
              id INTEGER PRIMARY KEY,
              verein_id INTEGER REFERENCES verein (id)
            );
            """),),
            falsch=(c("""
            CREATE TABLE mitglied (
              id INTEGER PRIMARY KEY,
              verein INTEGER,
              FOREIGN KEY (verein) REFERENCES verein (id)
            );
            """),),
            extra=(T("fussball", probe=c("""
            INSERT INTO mitglied (id, verein_id) VALUES (1, 9);
            """), error=True),),
        ),
    ],
    "schule",
))

GLOSSARY += [
    begriff(
        "Pflichtfeld",
        "NOT NULL verbietet ein leeres Feld. Fehlt der Wert oder ist er leer, wird die Zeile abgelehnt.",
        "name TEXT NOT NULL",
    ),
    begriff(
        "Eindeutig",
        "UNIQUE lässt denselben Wert in der Spalte nur einmal zu.",
        "name TEXT UNIQUE",
    ),
    begriff(
        "Prüfung",
        "CHECK lässt eine Zeile nur zu, wenn die Bedingung wahr ist. Beide Enden von BETWEEN zählen mit.",
        "CHECK (punkte BETWEEN 0 AND 15)",
    ),
    begriff(
        "Verweis",
        "FOREIGN KEY verlangt, dass der Wert in einer anderen Tabelle vorkommt. Ein leeres Feld ist davon allein noch nicht verboten.",
        "FOREIGN KEY (schueler_id) REFERENCES schueler (id)",
    ),
]
