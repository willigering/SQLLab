# Freie Aufgaben. Erwartete Zeilen erzeugt kurs.py aus den Musterlösungen.
from baukasten import A, T, c
import freie_szenarien as szenarien

LEICHT = [
    A(
        "Vornamen",
        "Zeige die Vornamen aller Schülerinnen und Schüler.",
        c("""
        SELECT vorname
        FROM schueler
        """),
        "Nur die Vornamen, die Nachnamen bleiben draußen.",
        "schule",
        alt=(c("""
        SELECT s.vorname
        FROM schueler AS s
        """),),
        falsch=(c("""
        SELECT nachname
        FROM schueler
        """),),
        thema="Lesen",
    ),
    A(
        "Kunden aus Bielefeld",
        "Zeige die Namen aller Kunden aus Bielefeld.",
        c("""
        SELECT name
        FROM kunde
        WHERE stadt = 'Bielefeld'
        """),
        "Es zählt nur die Stadt Bielefeld.",
        "shop",
        alt=(c("""
        SELECT name
        FROM kunde
        WHERE stadt IN ('Bielefeld')
        """),),
        falsch=(c("""
        SELECT name
        FROM kunde
        WHERE stadt = 'Detmold'
        """),),
        thema="Filtern",
        extra=(T("shop\nINSERT INTO kunde (id, name, stadt) VALUES (5, 'Mia Kurz', 'Bielefeld');"),),
    ),
    A(
        "Leeres Lager",
        "Zeige Name und Preis aller Artikel mit Lagerbestand 0.",
        c("""
        SELECT name, preis
        FROM artikel
        WHERE lager = 0
        """),
        "Bestand 0 heißt: kein Stück mehr da.",
        "shop",
        alt=(c("""
        SELECT a.name, a.preis
        FROM artikel AS a
        WHERE a.lager = 0
        """),),
        falsch=(c("""
        SELECT name, preis
        FROM artikel
        WHERE lager > 0
        """),),
        thema="Filtern",
        extra=(T("shop\nINSERT INTO artikel (id, name, preis, lager) VALUES (5, 'Mappe', 4, 0);"),),
    ),
    A(
        "Viele Tore",
        "Zeige Name und Tore aller Spieler mit mehr als 3 Toren.",
        c("""
        SELECT name, tore
        FROM spieler
        WHERE tore > 3
        """),
        "Genau 3 Tore reichen nicht, es müssen mehr sein.",
        "fussball",
        alt=(c("""
        SELECT s.name, s.tore
        FROM spieler AS s
        WHERE s.tore >= 4
        """),),
        falsch=(c("""
        SELECT name, tore
        FROM spieler
        WHERE tore > 4
        """),),
        thema="Filtern",
    ),
    A(
        "Ältere Bücher",
        "Zeige Titel und Jahr aller Bücher, die vor 2018 erschienen sind.",
        c("""
        SELECT titel, jahr
        FROM buch
        WHERE jahr < 2018
        """),
        "Das Jahr 2018 selbst gehört nicht mehr dazu.",
        "bibliothek",
        alt=(c("""
        SELECT titel, jahr
        FROM buch
        WHERE jahr <= 2017
        """),),
        falsch=(c("""
        SELECT titel, jahr
        FROM buch
        WHERE jahr <= 2018
        """),),
        thema="Filtern",
    ),
    A(
        "Klassenräume",
        "Zeige Name und Raum aller Klassen.",
        c("""
        SELECT name, raum
        FROM klasse
        """),
        "Zu jeder Klasse gehören Name und Raum.",
        "schule",
        alt=(c("""
        SELECT k.name, k.raum
        FROM klasse AS k
        """),),
        falsch=(c("""
        SELECT name, id AS raum
        FROM klasse
        """),),
        thema="Lesen",
    ),
    A(
        "Schwache Noten",
        "Zeige die Schülernummer und die Punkte aller Noten unter 10.",
        c("""
        SELECT schueler_id, punkte
        FROM note
        WHERE punkte < 10
        """),
        "10 Punkte gehören nicht dazu, nur weniger.",
        "schule",
        alt=(c("""
        SELECT n.schueler_id, n.punkte
        FROM note AS n
        WHERE n.punkte <= 9
        """),),
        falsch=(c("""
        SELECT schueler_id, punkte
        FROM note
        WHERE punkte <= 10
        """),),
        thema="Filtern",
    ),
    A(
        "Vereine aus Herford",
        "Zeige die Namen aller Vereine aus Herford.",
        c("""
        SELECT name
        FROM verein
        WHERE stadt = 'Herford'
        """),
        "Es zählt nur die Stadt Herford.",
        "fussball",
        alt=(c("""
        SELECT v.name
        FROM verein AS v
        WHERE v.stadt = 'Herford'
        """),),
        falsch=(c("""
        SELECT name
        FROM verein
        WHERE stadt = 'Detmold'
        """),),
        thema="Filtern",
        extra=(T("fussball\nINSERT INTO verein (id, name, stadt) VALUES (4, 'SV Enger', 'Herford');"),),
    ),
    A(
        "Offene Ausleihen",
        "Zeige den Lesernamen und die Buchnummer aller Ausleihen, die noch nicht zurück sind.",
        c("""
        SELECT leser, buch_id
        FROM ausleihe
        WHERE bis IS NULL
        """),
        "Noch nicht zurück: das Rückgabedatum ist ein leeres Feld.",
        "bibliothek",
        alt=(c("""
        SELECT a.leser, a.buch_id
        FROM ausleihe AS a
        WHERE a.bis IS NULL
        """),),
        falsch=(c("""
        SELECT leser, buch_id
        FROM ausleihe
        WHERE bis IS NOT NULL
        """),),
        thema="Filtern",
    ),
    A(
        "Die drei kürzesten Bücher",
        "Zeige Titel und Seitenzahl der drei kürzesten Bücher. Das kürzeste Buch steht zuerst.",
        c("""
        SELECT titel, seiten
        FROM buch
        ORDER BY seiten, titel
        LIMIT 3
        """),
        "Die kleinste Seitenzahl steht in der ersten Zeile, und es bleiben genau drei Bücher.",
        "bibliothek",
        alt=(c("""
        SELECT titel, seiten
        FROM buch
        ORDER BY seiten ASC, id ASC
        LIMIT 3
        """),),
        falsch=(c("""
        SELECT titel, seiten
        FROM buch
        LIMIT 3
        """),),
        thema="Sortieren",
    ),
    A(
        "Fächer",
        "Zeige die Namen aller Fächer.",
        c("""
        SELECT name
        FROM fach
        """),
        "Es genügt der Name, die Nummer bleibt draußen.",
        "schule",
        alt=(c("""
        SELECT f.name
        FROM fach AS f
        """),),
        falsch=(c("""
        SELECT name
        FROM klasse
        """),),
        thema="Lesen",
    ),
    A(
        "Schüler der 8a",
        "Zeige Vorname und Nachname aller Schülerinnen und Schüler der Klasse 8a.",
        c("""
        SELECT vorname, nachname
        FROM schueler
        WHERE klasse_id = 3
        """),
        "Die Klasse 8a hat die Nummer 3.",
        "schule",
        alt=(c("""
        SELECT vorname, nachname
        FROM schueler
        WHERE klasse_id = (SELECT id FROM klasse WHERE name = '8a')
        """),),
        falsch=(c("""
        SELECT vorname, nachname
        FROM schueler
        WHERE klasse_id = 1
        """),),
        thema="Filtern",
    ),
    A(
        "Preise absteigend",
        "Zeige Name und Preis aller Artikel. Der teuerste Artikel steht zuerst.",
        c("""
        SELECT name, preis
        FROM artikel
        ORDER BY preis DESC, name
        """),
        "Der höchste Preis steht in der ersten Zeile, der kleinste in der letzten.",
        "shop",
        alt=(c("""
        SELECT name, preis
        FROM artikel
        ORDER BY preis DESC, id
        """),),
        falsch=(c("""
        SELECT name, preis
        FROM artikel
        """),),
        thema="Sortieren",
    ),
    A(
        "Leser alphabetisch",
        "Zeige alle Leserinnen und Leser alphabetisch. Jeder Name kommt nur einmal vor.",
        c("""
        SELECT DISTINCT leser
        FROM ausleihe
        ORDER BY leser
        """),
        "Wiederholte Namen werden zu einer Zeile, und A steht oben.",
        "bibliothek",
        alt=(c("""
        SELECT leser
        FROM ausleihe
        GROUP BY leser
        ORDER BY leser
        """),),
        falsch=(c("""
        SELECT DISTINCT leser
        FROM ausleihe
        """),),
        thema="Sortieren",
    ),
]

MITTEL = [
    A(
        "Schüler je Klasse",
        "Zeige zu jeder Klasse den Namen und die Anzahl der Schülerinnen und Schüler.",
        c("""
        SELECT k.name AS klasse, COUNT(*) AS anzahl
        FROM klasse AS k
        JOIN schueler AS s ON s.klasse_id = k.id
        GROUP BY k.id
        """),
        "Jede der drei Klassen kommt einmal vor. Wer keine Klasse hat, zählt hier nicht mit.",
        "schule",
        alt=(c("""
        SELECT k.name AS klasse, COUNT(s.id) AS anzahl
        FROM klasse AS k
        JOIN schueler AS s ON s.klasse_id = k.id
        GROUP BY k.name
        """),),
        falsch=(c("""
        SELECT k.name AS klasse, COUNT(*) AS anzahl
        FROM schueler AS s
        LEFT JOIN klasse AS k ON k.id = s.klasse_id
        GROUP BY k.id
        """),),
        thema="Gruppen",
    ),
    A(
        "Bücher je Autor",
        "Zeige zu jedem Autor den Namen und die Anzahl seiner Bücher.",
        c("""
        SELECT a.name AS autor, COUNT(b.id) AS anzahl
        FROM autor AS a
        JOIN buch AS b ON b.autor_id = a.id
        GROUP BY a.id
        """),
        "Jeder Autor hat mindestens ein Buch. Das Buch ohne Autor gehört in keine Autorzeile.",
        "bibliothek",
        alt=(c("""
        SELECT a.name AS autor, COUNT(*) AS anzahl
        FROM autor AS a
        JOIN buch AS b ON b.autor_id = a.id
        GROUP BY a.name
        """),),
        falsch=(c("""
        SELECT a.name AS autor, COUNT(b.id) AS anzahl
        FROM buch AS b
        LEFT JOIN autor AS a ON a.id = b.autor_id
        GROUP BY a.id
        """),),
        thema="Gruppen",
    ),
    A(
        "Umsatz je Bestellung",
        "Zeige zu jeder Bestellung die Nummer und den Umsatz. Der Umsatz ist die Summe aus Menge mal Preis aller Positionen dieser Bestellung.",
        c("""
        SELECT p.bestellung_id AS bestellung, SUM(p.menge * a.preis) AS umsatz
        FROM position AS p
        JOIN artikel AS a ON a.id = p.artikel_id
        GROUP BY p.bestellung_id
        """),
        "Vier Bestellungen ergeben vier Zeilen. Menge und Preis werden malgenommen und je Bestellung zusammengezählt.",
        "shop",
        alt=(c("""
        SELECT bestellung_id AS bestellung, SUM(menge * preis) AS umsatz
        FROM position
        JOIN artikel ON artikel.id = position.artikel_id
        GROUP BY bestellung
        """),),
        falsch=(c("""
        SELECT p.bestellung_id AS bestellung, SUM(p.menge) AS umsatz
        FROM position AS p
        JOIN artikel AS a ON a.id = p.artikel_id
        GROUP BY p.bestellung_id
        """),),
        thema="Gruppen",
    ),
    A(
        "Kunden ohne Bestellung",
        "Zeige die Namen aller Kunden, die noch nichts bestellt haben.",
        c("""
        SELECT name
        FROM kunde
        WHERE id NOT IN (SELECT kunde_id FROM bestellung)
        """),
        "Gesucht sind die Kunden, zu denen keine Bestellung gehört.",
        "shop",
        alt=(
            c("""
            SELECT k.name
            FROM kunde AS k
            LEFT JOIN bestellung AS b ON b.kunde_id = k.id
            WHERE b.id IS NULL
            """),
            c("""
            SELECT name
            FROM kunde
            WHERE NOT EXISTS (
              SELECT 1
              FROM bestellung
              WHERE bestellung.kunde_id = kunde.id
            )
            """),
        ),
        falsch=(c("""
        SELECT k.name
        FROM kunde AS k
        JOIN bestellung AS b ON b.kunde_id = k.id
        WHERE b.id IS NULL
        """),),
        thema="Unterabfrage",
        extra=(T("shop\nINSERT INTO kunde (id, name, stadt) VALUES (5, 'Mia Kurz', 'Detmold');"),),
    ),
    A(
        "Spiele des FC Detmold",
        "Zeige Datum, Heimverein, Gastverein, Heimtore und Gasttore aller Spiele, in denen der FC Detmold mitspielt, als Heim oder als Gast.",
        c("""
        SELECT s.datum, h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore
        FROM spiel AS s
        JOIN verein AS h ON h.id = s.heim_id
        JOIN verein AS g ON g.id = s.gast_id
        WHERE s.heim_id = 1 OR s.gast_id = 1
        """),
        "Der FC Detmold spielt dreimal mit, einmal nur als Gast. Beide Vereinsnamen gehören in die Zeile.",
        "fussball",
        alt=(c("""
        SELECT s.datum, h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore
        FROM spiel AS s
        JOIN verein AS h ON h.id = s.heim_id
        JOIN verein AS g ON g.id = s.gast_id
        WHERE h.name = 'FC Detmold'
        UNION
        SELECT s.datum, h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore
        FROM spiel AS s
        JOIN verein AS h ON h.id = s.heim_id
        JOIN verein AS g ON g.id = s.gast_id
        WHERE g.name = 'FC Detmold'
        """),),
        falsch=(c("""
        SELECT s.datum, h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore
        FROM spiel AS s
        JOIN verein AS h ON h.id = s.heim_id
        JOIN verein AS g ON g.id = s.gast_id
        WHERE s.heim_id = 1
        """),),
        thema="Verbinden",
    ),
    A(
        "Buch und Autor",
        "Zeige zu jedem Buch den Titel und den Autorennamen. Fehlt der Autor, bleibt der Name ein leeres Feld.",
        c("""
        SELECT b.titel, a.name AS autor
        FROM buch AS b
        LEFT JOIN autor AS a ON a.id = b.autor_id
        """),
        "Ein Buch hat keinen Autor. Diese Zeile darf nicht verschwinden.",
        "bibliothek",
        alt=(c("""
        SELECT buch.titel, autor.name AS autor
        FROM buch
        LEFT JOIN autor ON autor.id = buch.autor_id
        """),),
        falsch=(c("""
        SELECT b.titel, a.name AS autor
        FROM buch AS b
        JOIN autor AS a ON a.id = b.autor_id
        """),),
        thema="Verbinden",
    ),
    A(
        "Spieler und Verein",
        "Zeige zu jedem Spieler den Namen und den Vereinsnamen. Fehlt der Verein, bleibt der Name ein leeres Feld.",
        c("""
        SELECT s.name AS spieler, v.name AS verein
        FROM spieler AS s
        LEFT JOIN verein AS v ON v.id = s.verein_id
        """),
        "Ein Spieler hat keinen Verein. Seine Zeile bleibt, das Vereinsfeld ist leer.",
        "fussball",
        alt=(c("""
        SELECT spieler.name AS spieler, verein.name AS verein
        FROM spieler
        LEFT JOIN verein ON verein.id = spieler.verein_id
        """),),
        falsch=(c("""
        SELECT s.name AS spieler, v.name AS verein
        FROM spieler AS s
        JOIN verein AS v ON v.id = s.verein_id
        """),),
        thema="Verbinden",
    ),
    A(
        "Nie ausgeliehen",
        "Zeige die Titel aller Bücher, die noch nie ausgeliehen wurden.",
        c("""
        SELECT titel
        FROM buch
        WHERE id NOT IN (SELECT buch_id FROM ausleihe)
        """),
        "Es sind die Bücher, die in keiner Ausleihe vorkommen.",
        "bibliothek",
        alt=(c("""
        SELECT b.titel
        FROM buch AS b
        LEFT JOIN ausleihe AS a ON a.buch_id = b.id
        WHERE a.id IS NULL
        """),),
        falsch=(c("""
        SELECT titel
        FROM buch
        WHERE id IN (SELECT buch_id FROM ausleihe)
        """),),
        thema="Unterabfrage",
    ),
    A(
        "Noten mit Namen",
        "Zeige Vorname, Nachname, Fach und Punkte aller Noten unter 10.",
        c("""
        SELECT s.vorname, s.nachname, f.name AS fach, n.punkte
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN fach AS f ON f.id = n.fach_id
        WHERE n.punkte < 10
        """),
        "Die 10 selbst bleibt draußen. Drei Noten sind schwächer.",
        "schule",
        alt=(c("""
        SELECT schueler.vorname, schueler.nachname, fach.name AS fach, note.punkte
        FROM schueler
        JOIN note ON note.schueler_id = schueler.id
        JOIN fach ON fach.id = note.fach_id
        WHERE note.punkte < 10
        """),),
        falsch=(c("""
        SELECT s.vorname, s.nachname, f.name AS fach, n.punkte
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN fach AS f ON f.id = n.fach_id
        WHERE n.punkte <= 10
        """),),
        thema="Verbinden",
    ),
    A(
        "Ausleihen je Buch",
        "Zeige zu jedem Buch den Titel und die Anzahl der Ausleihen. Bücher ohne Ausleihe stehen mit der Anzahl 0 in der Liste.",
        c("""
        SELECT b.titel, COUNT(a.id) AS anzahl
        FROM buch AS b
        LEFT JOIN ausleihe AS a ON a.buch_id = b.id
        GROUP BY b.id
        """),
        "Zwei Bücher wurden nie verliehen. Bei ihnen ist die Anzahl 0, die Zeile bleibt trotzdem.",
        "bibliothek",
        alt=(c("""
        SELECT b.titel, COUNT(a.buch_id) AS anzahl
        FROM buch AS b
        LEFT JOIN ausleihe AS a ON a.buch_id = b.id
        GROUP BY b.titel
        """),),
        falsch=(c("""
        SELECT b.titel, COUNT(a.id) AS anzahl
        FROM buch AS b
        JOIN ausleihe AS a ON a.buch_id = b.id
        GROUP BY b.id
        """),),
        thema="Gruppen",
    ),
    A(
        "Tore je Verein",
        "Zeige zu jedem Verein den Namen und die Summe der Tore seiner Spieler.",
        c("""
        SELECT v.name AS verein, SUM(s.tore) AS tore
        FROM verein AS v
        JOIN spieler AS s ON s.verein_id = v.id
        GROUP BY v.id
        """),
        "Tore von Spielern ohne Verein zählen nicht mit. Es geht um die Summe der Tore, nicht um die Anzahl der Spieler.",
        "fussball",
        alt=(c("""
        SELECT v.name AS verein, SUM(s.tore) AS tore
        FROM spieler AS s
        JOIN verein AS v ON v.id = s.verein_id
        GROUP BY v.name
        """),),
        falsch=(c("""
        SELECT v.name AS verein, COUNT(*) AS tore
        FROM verein AS v
        JOIN spieler AS s ON s.verein_id = v.id
        GROUP BY v.id
        """),),
        thema="Gruppen",
    ),
    A(
        "Noten je Fach",
        "Zeige zu jedem Fach den Namen und die Anzahl der Noten.",
        c("""
        SELECT f.name AS fach, COUNT(n.id) AS anzahl
        FROM fach AS f
        JOIN note AS n ON n.fach_id = f.id
        GROUP BY f.id
        """),
        "Mathe, Deutsch und Sport haben nicht gleich viele Noten.",
        "schule",
        alt=(c("""
        SELECT f.name AS fach, COUNT(*) AS anzahl
        FROM note AS n
        JOIN fach AS f ON f.id = n.fach_id
        GROUP BY f.name
        """),),
        falsch=(c("""
        SELECT f.name AS fach, SUM(n.punkte) AS anzahl
        FROM fach AS f
        JOIN note AS n ON n.fach_id = f.id
        GROUP BY f.id
        """),),
        thema="Gruppen",
    ),
    A(
        "Lange Bücher",
        "Zeige Titel und Seitenzahl aller Bücher, die mehr Seiten haben als der Durchschnitt aller Bücher.",
        c("""
        SELECT titel, seiten
        FROM buch
        WHERE seiten > (SELECT AVG(seiten) FROM buch)
        """),
        "Der Durchschnitt gilt für alle sechs Bücher. Ein Buch mit genau diesem Schnitt käme nicht vor.",
        "bibliothek",
        alt=(c("""
        SELECT titel, seiten
        FROM buch
        WHERE seiten > (SELECT SUM(seiten) * 1.0 / COUNT(*) FROM buch)
        """),),
        falsch=(c("""
        SELECT titel, seiten
        FROM buch
        WHERE seiten < (SELECT AVG(seiten) FROM buch)
        """),),
        thema="Unterabfrage",
    ),
    A(
        "Umsatz je Kunde",
        "Zeige zu jedem Kunden mit Bestellung den Namen und den Umsatz. Der Umsatz ist Menge mal Preis über alle seine Positionen.",
        c("""
        SELECT k.name AS kunde, SUM(p.menge * a.preis) AS umsatz
        FROM kunde AS k
        JOIN bestellung AS b ON b.kunde_id = k.id
        JOIN position AS p ON p.bestellung_id = b.id
        JOIN artikel AS a ON a.id = p.artikel_id
        GROUP BY k.id
        """),
        "Wer nichts bestellt hat, kommt nicht vor. Zwei Bestellungen derselben Person zählen zusammen.",
        "shop",
        alt=(c("""
        SELECT k.name AS kunde, SUM(p.menge * a.preis) AS umsatz
        FROM position AS p
        JOIN artikel AS a ON a.id = p.artikel_id
        JOIN bestellung AS b ON b.id = p.bestellung_id
        JOIN kunde AS k ON k.id = b.kunde_id
        GROUP BY k.name
        """),),
        falsch=(c("""
        SELECT k.name AS kunde, SUM(p.menge) AS umsatz
        FROM kunde AS k
        JOIN bestellung AS b ON b.kunde_id = k.id
        JOIN position AS p ON p.bestellung_id = b.id
        JOIN artikel AS a ON a.id = p.artikel_id
        GROUP BY k.id
        """),),
        thema="Gruppen",
    ),
]

SCHWER = [
    A(
        "Neuer Schüler",
        "Trage einen neuen Schüler ein: Nummer 8, Vorname Max, Nachname Brandt, Klasse 8a, Geburtstag 2011-03-03.",
        c("""
        INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
        VALUES (8, 'Max', 'Brandt', 3, '2011-03-03')
        """),
        "Die Klasse 8a hat die Nummer 3. Die Nummer 8 ist noch frei.",
        "schule",
        probe="SELECT vorname, nachname, klasse_id, geburt FROM schueler WHERE id = 8",
        alt=(c("""
        INSERT INTO schueler (vorname, nachname, klasse_id, geburt, id)
        VALUES ('Max', 'Brandt', 3, '2011-03-03', 8)
        """),),
        falsch=(c("""
        INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
        VALUES (8, 'Max', 'Brandt', 1, '2011-03-03')
        """),),
        thema="Ändern",
    ),
    A(
        "Lampe wieder da",
        "Im Lager der Lampe liegen jetzt 15 Stück. Ändere nur diesen Bestand.",
        c("""
        UPDATE artikel
        SET lager = 15
        WHERE name = 'Lampe'
        """),
        "Nur die Lampe, und nur die Lagermenge. Preis und die anderen Artikel bleiben gleich.",
        "shop",
        probe="SELECT name, lager FROM artikel ORDER BY id",
        alt=(c("""
        UPDATE artikel
        SET lager = 15
        WHERE id = 4
        """),),
        falsch=(c("""
        UPDATE artikel
        SET lager = 15
        """),),
        thema="Ändern",
    ),
    A(
        "Ausleihe entfernen",
        "Entferne die Ausleihe, bei der Omar sein Buch noch nicht zurückgegeben hat. Seine bereits zurückgegebene Ausleihe bleibt bestehen.",
        c("""
        DELETE FROM ausleihe
        WHERE leser = 'Omar' AND bis IS NULL
        """),
        "Omar hat zwei Ausleihen. Nur die mit leerem Rückgabedatum fällt weg.",
        "bibliothek",
        probe="SELECT id, leser, buch_id FROM ausleihe ORDER BY id",
        alt=(c("""
        DELETE FROM ausleihe
        WHERE id = 2
        """),),
        falsch=(c("""
        DELETE FROM ausleihe
        WHERE leser = 'Omar'
        """),),
        thema="Ändern",
    ),
    A(
        "Tabelle Fahrt",
        "Lege eine neue Tabelle fahrt an. Sie braucht eine eindeutige Nummer id, ein Pflichtfeld ziel für den Text und eine Pflichtzahl plaetze. Trage die Fahrt 1 nach Bielefeld mit 20 Plätzen ein.",
        c("""
        CREATE TABLE fahrt (
          id INTEGER PRIMARY KEY,
          ziel TEXT NOT NULL,
          plaetze INTEGER NOT NULL
        );
        INSERT INTO fahrt (id, ziel, plaetze) VALUES (1, 'Bielefeld', 20)
        """),
        "Ohne Ziel oder ohne Plätze darf keine Zeile entstehen. Die Nummer gibt es nur einmal.",
        "schule",
        probe="SELECT id, ziel, plaetze FROM fahrt",
        alt=(c("""
        CREATE TABLE fahrt (
          id INTEGER NOT NULL,
          ziel TEXT NOT NULL,
          plaetze INTEGER NOT NULL,
          PRIMARY KEY (id)
        );
        INSERT INTO fahrt (id, ziel, plaetze) VALUES (1, 'Bielefeld', 20)
        """),),
        falsch=(c("""
        CREATE TABLE fahrt (
          id INTEGER PRIMARY KEY,
          ziel TEXT NOT NULL,
          plaetze INTEGER NOT NULL
        );
        INSERT INTO fahrt (id, ziel, plaetze) VALUES (1, 'Herford', 20)
        """),),
        thema="Ändern",
    ),
    A(
        "Regel für Punkte",
        "Lege eine neue Tabelle hausaufgabe an. Sie braucht eine eindeutige Nummer id, ein Pflichtfeld titel für den Text und eine Pflichtzahl punkte. Punkte dürfen nur von 0 bis 15 liegen. Trage die Nummer 1 mit dem Titel Bruchrechnung und 12 Punkten ein.",
        c("""
        CREATE TABLE hausaufgabe (
          id INTEGER PRIMARY KEY,
          titel TEXT NOT NULL,
          punkte INTEGER NOT NULL CHECK (punkte >= 0 AND punkte <= 15)
        );
        INSERT INTO hausaufgabe (id, titel, punkte) VALUES (1, 'Bruchrechnung', 12)
        """),
        "12 ist erlaubt. Mehr als 15 oder weniger als 0 darf die Tabelle nicht annehmen.",
        "schule",
        probe="SELECT id, titel, punkte FROM hausaufgabe",
        alt=(c("""
        CREATE TABLE hausaufgabe (
          id INTEGER PRIMARY KEY,
          titel TEXT NOT NULL,
          punkte INTEGER NOT NULL CHECK (punkte BETWEEN 0 AND 15)
        );
        INSERT INTO hausaufgabe (id, titel, punkte) VALUES (1, 'Bruchrechnung', 12)
        """),),
        falsch=(c("""
        CREATE TABLE hausaufgabe (
          id INTEGER PRIMARY KEY,
          titel TEXT NOT NULL,
          punkte INTEGER NOT NULL CHECK (punkte >= 0 AND punkte <= 15)
        );
        INSERT INTO hausaufgabe (id, titel, punkte) VALUES (1, 'Bruchrechnung', 10)
        """),),
        thema="Regeln",
        extra=(T(
            "schule",
            probe="INSERT INTO hausaufgabe (id, titel, punkte) VALUES (2, 'Zu viel', 16)",
            error=True,
        ),),
    ),
    A(
        "Regel für Briefe",
        "Lege eine neue Tabelle brief an. Sie braucht eine eindeutige Nummer id, eine Pflicht-Schülernummer schueler_id, die zu einem vorhandenen Schüler gehören muss, und ein Pflichtfeld inhalt für den Text. Trage den Brief 1 für Schüler 1 mit dem Inhalt Hallo ein.",
        c("""
        CREATE TABLE brief (
          id INTEGER PRIMARY KEY,
          schueler_id INTEGER NOT NULL,
          inhalt TEXT NOT NULL,
          FOREIGN KEY (schueler_id) REFERENCES schueler(id)
        );
        INSERT INTO brief (id, schueler_id, inhalt) VALUES (1, 1, 'Hallo')
        """),
        "Die Schüler-Nummer muss es wirklich geben. Eine erfundene Nummer darf nicht hinein.",
        "schule",
        probe="SELECT id, schueler_id, inhalt FROM brief",
        alt=(c("""
        CREATE TABLE brief (
          id INTEGER PRIMARY KEY,
          schueler_id INTEGER NOT NULL REFERENCES schueler(id),
          inhalt TEXT NOT NULL
        );
        INSERT INTO brief (id, schueler_id, inhalt) VALUES (1, 1, 'Hallo')
        """),),
        falsch=(c("""
        CREATE TABLE brief (
          id INTEGER PRIMARY KEY,
          schueler_id INTEGER NOT NULL,
          inhalt TEXT NOT NULL,
          FOREIGN KEY (schueler_id) REFERENCES schueler(id)
        );
        INSERT INTO brief (id, schueler_id, inhalt) VALUES (1, 1, 'Hi')
        """),),
        thema="Regeln",
        extra=(T(
            "schule",
            probe="INSERT INTO brief (id, schueler_id, inhalt) VALUES (2, 99, 'Hallo')",
            error=True,
        ),),
    ),
    A(
        "Nummer der Bücher",
        "Nummeriere alle Bücher vom kürzesten zum längsten. Das kürzeste bekommt die Nummer 1. Zeige Titel, Seitenzahl und diese Nummer. Die kleinste Nummer steht zuerst.",
        c("""
        SELECT titel, seiten, ROW_NUMBER() OVER (ORDER BY seiten, id) AS nr
        FROM buch
        ORDER BY seiten, id
        """),
        "Das kürzeste Buch bekommt die Nummer 1, das längste die letzte Nummer.",
        "bibliothek",
        alt=(c("""
        SELECT titel, seiten, ROW_NUMBER() OVER (ORDER BY seiten ASC, id ASC) AS nr
        FROM buch
        ORDER BY nr
        """),),
        falsch=(c("""
        SELECT titel, seiten, ROW_NUMBER() OVER (ORDER BY seiten DESC, id) AS nr
        FROM buch
        ORDER BY seiten, id
        """),),
        thema="Fenster",
    ),
    A(
        "Rang der Noten",
        "Die höchste Punktzahl bekommt den Rang 1. Gleiche Punkte teilen sich denselben Rang, und der nächste Rang lässt eine Lücke. Zeige Vorname, Fach, Punkte und Rang. Die höchste Punktzahl steht in der ersten Zeile. Zwei Noten haben 10 Punkte.",
        c("""
        SELECT s.vorname, f.name AS fach, n.punkte,
               RANK() OVER (ORDER BY n.punkte DESC) AS rang
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN fach AS f ON f.id = n.fach_id
        ORDER BY n.punkte DESC, s.vorname, f.name
        """),
        "Die beiden Noten mit 10 Punkten haben denselben Rang. Die Note direkt dahinter liegt um zwei Schritte weiter, nicht um einen.",
        "schule",
        alt=(c("""
        SELECT schueler.vorname, fach.name AS fach, note.punkte,
               RANK() OVER (ORDER BY note.punkte DESC) AS rang
        FROM schueler
        JOIN note ON note.schueler_id = schueler.id
        JOIN fach ON fach.id = note.fach_id
        ORDER BY note.punkte DESC, schueler.vorname, fach.name
        """),),
        falsch=(c("""
        SELECT s.vorname, f.name AS fach, n.punkte,
               DENSE_RANK() OVER (ORDER BY n.punkte DESC) AS rang
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN fach AS f ON f.id = n.fach_id
        ORDER BY n.punkte DESC, s.vorname, f.name
        """),),
        thema="Fenster",
    ),
    A(
        "Punktsumme je Schüler",
        "Zeige zu jeder Note den Vornamen, das Fach, die Punkte und die Punktsumme dieser Schülerin oder dieses Schülers. Die Summe ist in allen Zeilen derselben Person gleich.",
        c("""
        SELECT s.vorname, f.name AS fach, n.punkte,
               SUM(n.punkte) OVER (PARTITION BY s.id) AS summe
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN fach AS f ON f.id = n.fach_id
        """),
        "Zwei Noten derselben Person tragen dieselbe Summe, nämlich beide Punktzahlen zusammen.",
        "schule",
        alt=(c("""
        SELECT schueler.vorname, fach.name AS fach, note.punkte,
               SUM(note.punkte) OVER (PARTITION BY note.schueler_id) AS summe
        FROM note
        JOIN schueler ON schueler.id = note.schueler_id
        JOIN fach ON fach.id = note.fach_id
        """),),
        falsch=(c("""
        SELECT s.vorname, f.name AS fach, n.punkte,
               SUM(n.punkte) OVER () AS summe
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN fach AS f ON f.id = n.fach_id
        """),),
        thema="Fenster",
    ),
    A(
        "Klassenliste",
        "Zeige Vorname, Nachname und Klassenname aller Schülerinnen und Schüler. Wer keine Klasse hat, bleibt in der Liste, und beim Klassennamen steht ein leeres Feld. Sortiere nach dem Nachnamen und bei gleichem Nachnamen nach dem Vornamen.",
        c("""
        SELECT s.vorname, s.nachname, k.name AS klasse
        FROM schueler AS s
        LEFT JOIN klasse AS k ON k.id = s.klasse_id
        ORDER BY s.nachname, s.vorname
        """),
        "Wer keine Klasse hat, bleibt in der Liste. Der Nachname bestimmt die Reihenfolge.",
        "schule",
        alt=(c("""
        SELECT vorname, nachname, klasse.name AS klasse
        FROM schueler
        LEFT JOIN klasse ON klasse.id = schueler.klasse_id
        ORDER BY nachname, vorname
        """),),
        falsch=(c("""
        SELECT s.vorname, s.nachname, k.name AS klasse
        FROM schueler AS s
        LEFT JOIN klasse AS k ON k.id = s.klasse_id
        """),),
        thema="Bericht",
    ),
    A(
        "Offene Bücher",
        "Zeige für jede noch nicht zurückgegebene Ausleihe den Lesernamen, den Buchtitel und den Namen des Autors.",
        c("""
        SELECT a.leser, b.titel, au.name AS autor
        FROM ausleihe AS a
        JOIN buch AS b ON b.id = a.buch_id
        JOIN autor AS au ON au.id = b.autor_id
        WHERE a.bis IS NULL
        """),
        "Noch nicht zurück heißt: das Rückgabedatum ist ein leeres Feld.",
        "bibliothek",
        alt=(c("""
        SELECT ausleihe.leser, buch.titel, autor.name AS autor
        FROM ausleihe
        JOIN buch ON buch.id = ausleihe.buch_id
        LEFT JOIN autor ON autor.id = buch.autor_id
        WHERE ausleihe.bis IS NULL
        """),),
        falsch=(c("""
        SELECT a.leser, b.titel, au.name AS autor
        FROM ausleihe AS a
        JOIN buch AS b ON b.id = a.buch_id
        JOIN autor AS au ON au.id = b.autor_id
        WHERE a.bis IS NOT NULL
        """),),
        thema="Bericht",
    ),
    A(
        "Positionen mit Umsatz",
        "Zeige zu jeder Position die Bestellnummer, das Datum, den Artikelnamen und den Umsatz. Der Umsatz ist Menge mal Preis dieser einen Position.",
        c("""
        SELECT b.id AS bestellung, b.datum, a.name AS artikel, p.menge * a.preis AS umsatz
        FROM position AS p
        JOIN bestellung AS b ON b.id = p.bestellung_id
        JOIN artikel AS a ON a.id = p.artikel_id
        """),
        "Jede Position bleibt eine eigene Zeile. Der Umsatz gehört nur zu dieser Zeile.",
        "shop",
        alt=(c("""
        SELECT bestellung.id AS bestellung, bestellung.datum, artikel.name AS artikel,
               position.menge * artikel.preis AS umsatz
        FROM bestellung
        JOIN position ON position.bestellung_id = bestellung.id
        JOIN artikel ON artikel.id = position.artikel_id
        """),),
        falsch=(c("""
        SELECT b.id AS bestellung, b.datum, a.name AS artikel, a.preis AS umsatz
        FROM position AS p
        JOIN bestellung AS b ON b.id = p.bestellung_id
        JOIN artikel AS a ON a.id = p.artikel_id
        """),),
        thema="Bericht",
    ),
    A(
        "Spielbericht",
        "Zeige zu jedem Spiel den Heimnamen, den Gastnamen, die Heimtore, die Gasttore und die Differenz aus Heimtore minus Gasttore.",
        c("""
        SELECT h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore,
               s.heim_tore - s.gast_tore AS differenz
        FROM spiel AS s
        JOIN verein AS h ON h.id = s.heim_id
        JOIN verein AS g ON g.id = s.gast_id
        """),
        "Jedes Spiel hat zwei Vereine. Die Differenz darf auch unter 0 liegen.",
        "fussball",
        alt=(c("""
        SELECT heim.name AS heim, gast.name AS gast, spiel.heim_tore, spiel.gast_tore,
               spiel.heim_tore - spiel.gast_tore AS differenz
        FROM verein AS heim
        JOIN spiel ON spiel.heim_id = heim.id
        JOIN verein AS gast ON gast.id = spiel.gast_id
        """),),
        falsch=(c("""
        SELECT h.name AS heim, g.name AS gast, s.heim_tore, s.gast_tore,
               s.gast_tore - s.heim_tore AS differenz
        FROM spiel AS s
        JOIN verein AS h ON h.id = s.heim_id
        JOIN verein AS g ON g.id = s.gast_id
        """),),
        thema="Bericht",
    ),
    A(
        "Punkte je Klasse",
        "Zeige zu jeder Klasse den Namen, die Summe der Punkte und die Anzahl der Noten.",
        c("""
        SELECT k.name AS klasse, SUM(n.punkte) AS punkte, COUNT(n.id) AS anzahl
        FROM klasse AS k
        JOIN schueler AS s ON s.klasse_id = k.id
        JOIN note AS n ON n.schueler_id = s.id
        GROUP BY k.id
        """),
        "Jede Note zählt einzeln mit, auch wenn eine Person mehrere Noten hat.",
        "schule",
        alt=(c("""
        SELECT k.name AS klasse, SUM(n.punkte) AS punkte, COUNT(*) AS anzahl
        FROM note AS n
        JOIN schueler AS s ON s.id = n.schueler_id
        JOIN klasse AS k ON k.id = s.klasse_id
        GROUP BY k.name
        """),),
        falsch=(c("""
        SELECT k.name AS klasse, SUM(n.punkte) AS punkte, COUNT(DISTINCT s.id) AS anzahl
        FROM klasse AS k
        JOIN schueler AS s ON s.klasse_id = k.id
        JOIN note AS n ON n.schueler_id = s.id
        GROUP BY k.id
        """),),
        thema="Bericht",
    ),
]

LEVELS = [
    {"id": "leicht", "title": "Leicht", "description": "Lesen, filtern, sortieren und zählen.", "exercises": LEICHT + szenarien.LEICHT},
    {"id": "mittel", "title": "Mittel", "description": "Gruppen, Verbindungen und Unterabfragen.", "exercises": MITTEL + szenarien.MITTEL},
    {"id": "schwer", "title": "Schwer", "description": "Fenster, Änderungen und Regeln.", "exercises": SCHWER + szenarien.SCHWER},
]
