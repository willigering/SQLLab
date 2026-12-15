# Stufe 6 – Fachinformatik, Systemintegration (l25–l32).
# Aufgaben- und Hinweistexte ohne SQL-Schlüsselwörter. Lösungen und Erklärungen dürfen sie.
from baukasten import c, Q, A, T, lektion, begriff

LESSONS = []
GLOSSARY = []


def extra(sql):
    return T("schule\n" + sql.strip())


LESSONS.append(lektion(
    "l25",
    "Entitäten und Attribute",
    6,
    "Dinge und ihre Eigenschaften werden zu Tabellen und Spalten.",
    c("""
        Eine Entität ist ein Ding, über das die Schule etwas speichern will: eine Klasse, ein Schüler, ein Fach, eine Note. Ein Attribut ist eine Eigenschaft dieses Dings. Die Klasse hat einen Namen und einen Raum. Der Schüler hat Vornamen, Nachnamen und einen Geburtstag. Die Note hat Punkte.

        Im relationalen Modell wird aus der Entität eine Tabelle und aus dem Attribut eine Spalte. Die Zeile ist ein konkretes Exemplar: Lena Berg ist ein Schüler, 7a ist eine Klasse. Mehrere Exemplare derselben Art stehen in derselben Tabelle.

        Der Wertebereich ist die Menge der erlaubten Werte. Punkte sind ganze Zahlen. Ein Name ist Text. Ein leeres Feld bedeutet: der Wert ist unbekannt oder es gibt ihn nicht. Das ist etwas anderes als der Text 0 oder ein leerer Text. Bei Noel ist die Klasse leer, der Geburtstag ist eingetragen.

        Ein Schlüsselattribut kennzeichnet genau ein Exemplar. Die Nummer der Klasse unterscheidet 7a und 7b, auch wenn zwei Klassen später denselben Raum hätten. Attribute, die sich aus anderen ableiten lassen, speichert man oft nicht noch einmal. Den Notenschnitt kann man aus den Punkten rechnen.

        SQLite, MySQL und MariaDB speichern Entitäten gleich: als Tabellen. Die Typnamen weichen ab. Hier ist Text `TEXT` und eine ganze Zahl `INTEGER`. MySQL und MariaDB schreiben für kurze Texte oft `VARCHAR`.
    """),
    c("""
        SELECT id, name, raum
        FROM klasse
    """),
    "Entität und Attribut sind die Fachwörter. In SQLite werden daraus Tabelle und Spalte. MySQL und MariaDB nutzen oft VARCHAR statt TEXT.",
    [
        Q("Was wird aus einer Entität im relationalen Modell?",
          ["Eine einzelne Zelle", "Eine Tabelle", "Ein Index auf einer Festplatte", "Ein Benutzerkonto"],
          1, "Die Entität wird zur Tabelle, ihre Exemplare werden zu Zeilen."),
        Q("Was ist ein Attribut?",
          ["Eine Eigenschaft, die zur Spalte wird", "Immer ein Verweis auf eine andere Datenbankdatei", "Nur der Name der Datenbank", "Eine Sicherungskopie"],
          0, "Vorname, Raum oder Punkte sind Attribute."),
        Q("Was bedeutet ein leeres Feld bei Noels Klasse?",
          ["Er heißt Noel nicht", "Die Klasse ist unbekannt oder er hat keine", "Sein Geburtstag fehlt", "Die Tabelle klasse ist gelöscht"],
          1, "Leer heißt: kein Wert. Noel ist keiner Klasse zugeordnet."),
        Q("Welcher Typname ist in dieser App richtig für Text?",
          ["VARCHAR, weil das MySQL ist", "TEXT", "AUTO_INCREMENT", "GRANT"],
          1, "SQLLab spricht SQLite. TEXT ist der Texttyp. VARCHAR ist die MySQL- und MariaDB-Variante."),
    ],
    [
        A("Klassen als Entität",
          "Nummer und Name jeder Klasse. Spalten: id, name.",
          c("""
            SELECT id, name
            FROM klasse
          """),
          "Jedes Exemplar der Klasse einmal, mit Nummer und Name.",
          "schule",
          alt=(c("""
            SELECT klasse.id, klasse.name
            FROM klasse
          """),),
          falsch=(c("""
            SELECT id, raum
            FROM klasse
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Schüler als Entität",
          "Vorname und Nachname jedes Schülers. Spalten: vorname, nachname.",
          c("""
            SELECT vorname, nachname
            FROM schueler
          """),
          "Jeder Schüler ist ein Exemplar. Beide Namen gehören dazu.",
          "schule",
          alt=(c("""
            SELECT schueler.vorname, schueler.nachname
            FROM schueler
          """),),
          falsch=(c("""
            SELECT vorname, klasse_id
            FROM schueler
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Geburtstag ist eingetragen",
          "Alle Schüler, deren Geburtstag eingetragen ist. Spalten: id, vorname.",
          c("""
            SELECT id, vorname
            FROM schueler
            WHERE geburt IS NOT NULL
          """),
          "Nur Zeilen, in denen der Geburtstag kein leeres Feld ist.",
          "schule",
          falsch=(c("""
            SELECT id, vorname
            FROM schueler
            WHERE geburt IS NULL
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Das Attribut Punkte",
          "Zu jeder Note die Fachnummer und die Punkte. Spalten: fach_id, punkte.",
          c("""
            SELECT fach_id, punkte
            FROM note
          """),
          "Die Punkte sind die Eigenschaft der Note. Die Fachnummer zeigt, welches Fach gemeint ist.",
          "schule",
          falsch=(c("""
            SELECT schueler_id, fach_id
            FROM note
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Entwurf einer Klasse",
          "Leg die Tabelle entwurf_klasse an, noch ohne eigene Zeile. id ist eine ganze Zahl und der Schlüssel. name ist Text und Pflicht.",
          c("""
            CREATE TABLE entwurf_klasse (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL
            );
          """),
          "Die Entität Klasse als eigene Tabelle: Nummer als Schlüssel, Name als Pflicht.",
          "schule",
          probe=c("""
            INSERT INTO entwurf_klasse (id, name) VALUES (1, '9c');
            SELECT id, name FROM entwurf_klasse;
          """),
          alt=(c("""
            CREATE TABLE entwurf_klasse (
              id INTEGER,
              name TEXT NOT NULL,
              PRIMARY KEY (id)
            );
          """),),
          falsch=(c("""
            CREATE TABLE entwurf_klasse (
              id INTEGER PRIMARY KEY,
              titel TEXT NOT NULL
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO entwurf_klasse (id, name) VALUES (2, '9d');
            SELECT id, name FROM entwurf_klasse;
          """)),)),
        A("Räume der Klassen",
          "Nummer und Raum jeder Klasse. Spalten: id, raum.",
          c("""
            SELECT id, raum
            FROM klasse
          """),
          "Der Raum ist ein Attribut der Klasse.",
          "schule",
          falsch=(c("""
            SELECT id, name
            FROM klasse
          """),),
          extra=(extra("UPDATE klasse SET raum = 'Z99' WHERE id = 1;"),)),
        A("Nur die Nachnamen",
          "Der Nachname jedes Schülers. Spalte: nachname.",
          c("""
            SELECT nachname
            FROM schueler
          """),
          "Nur diese eine Eigenschaft, jeder Schüler einmal.",
          "schule",
          falsch=(c("""
            SELECT vorname
            FROM schueler
          """),),
          extra=(extra("UPDATE schueler SET nachname = 'Bergmann' WHERE id = 1;"),)),
        A("Tabelle merkmal",
          "Leg die Tabelle merkmal an, noch ohne eigene Zeile. id ist der Schlüssel. name ist Text und Pflicht. wert ist Text und darf leer bleiben.",
          c("""
            CREATE TABLE merkmal (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL,
              wert TEXT
            );
          """),
          "name muss gefüllt sein. wert darf ein leeres Feld sein.",
          "schule",
          probe=c("""
            INSERT INTO merkmal (id, name, wert) VALUES (1, 'lieblingsfach', 'Sport');
            SELECT name, wert FROM merkmal;
          """),
          falsch=(c("""
            CREATE TABLE merkmal (
              id INTEGER PRIMARY KEY,
              name TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO merkmal (id, name, wert) VALUES (1, 'lieblingsfach', 'Musik');
            SELECT name, wert FROM merkmal;
          """)),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Entität",
    "Ein Ding der Aufgabe, über das Daten gespeichert werden. Aus der Entität wird eine Tabelle, aus jedem Exemplar eine Zeile.",
    "Klasse, Schüler, Fach und Note sind Entitäten der Schuldatenbank.",
))
GLOSSARY.append(begriff(
    "Attribut",
    "Eine Eigenschaft einer Entität. Aus dem Attribut wird eine Spalte.",
    "raum ist ein Attribut der Klasse, punkte ein Attribut der Note.",
))

LESSONS.append(lektion(
    "l26",
    "Beziehungen und Kardinalitäten",
    6,
    "Wie viele Exemplare auf beiden Seiten zusammengehören.",
    c("""
        Eine Beziehung verbindet Entitäten. Eine Klasse hat Schüler. Ein Schüler hat Noten. Ein Fach hat Noten. Die Kardinalität sagt, wie viele Exemplare auf jeder Seite erlaubt sind.

        Eine Klasse hat mehrere Schüler. Ein Schüler gehört hier zu höchstens einer Klasse. Das ist eine Beziehung eins-zu-viele. Der Verweis sitzt auf der Seite der vielen, also in schueler als klasse_id. Noel zeigt: die Seite des Schülers ist optional. Eine Klasse ohne Schüler wäre auch denkbar, in den Beispieldaten hat jede Klasse aber Schüler.

        Zwischen Schüler und Fach steht eine Beziehung viele-zu-viele. Ein Schüler hat mehrere Fächer, ein Fach hat mehrere Schüler. Dafür reicht eine Spalte in schueler nicht. Die Note ist die eigene Verbindungstabelle: sie gehört zu genau einem Schüler und genau einem Fach und trägt zusätzlich die Punkte.

        Die Kardinalität ändert die Abfrage. Eine innere Verbindung liefert nur Paare, die auf beiden Seiten einen Partner haben. Noel fällt dann weg. Sollen Schüler ohne Klasse bleiben, muss die Klasse optional angehängt werden. Auf der Klassenseite steht dann ein leeres Feld.

        Dieselbe Kardinalität gilt in SQLite, MySQL und MariaDB. Nur die Schreibweise des Verweises unterscheidet sich in Kleinigkeiten. Die Entscheidung, wo der Verweis steht, ist in allen drei gleich.
    """),
    c("""
        SELECT s.vorname, k.name AS klasse
        FROM schueler s
        JOIN klasse k ON k.id = s.klasse_id
    """),
    "Eins-zu-viele: der Verweis steht bei den vielen. Viele-zu-viele: eine eigene Verbindungstabelle. Das gilt in SQLite, MySQL und MariaDB.",
    [
        Q("Wo steht der Verweis, wenn eine Klasse viele Schüler hat und ein Schüler höchstens eine Klasse?",
          ["In der Klasse, einmal je Schüler wiederholt", "Beim Schüler, auf der Seite der vielen", "In einer dritten Datei außerhalb der Datenbank", "Nur im ER-Bild, nie in einer Tabelle"],
          1, "Bei 1:n trägt die n-Seite den Verweis."),
        Q("Warum ist die Note eine eigene Tabelle und keine Spalte beim Schüler?",
          ["Weil ein Schüler mehrere Fächer haben kann und ein Fach mehrere Schüler", "Weil Punkte keine Zahlen sind", "Weil SQLite nur drei Tabellen erlaubt", "Weil ein Verweis in MySQL verboten ist"],
          0, "Viele-zu-viele braucht eine Verbindungstabelle. Die Note ist diese Tabelle."),
        Q("Was passiert mit Noel, wenn Schüler und Klasse nur als Paar mit Partner gelesen werden?",
          ["Er erscheint mit leerem Klassennamen", "Er fehlt, weil seine Klasse leer ist", "Er erscheint doppelt", "Die Abfrage wird abgelehnt"],
          1, "Ohne Partner auf der Klassenseite liefert die innere Verbindung keine Zeile."),
        Q("Welche Kardinalität hat Schüler zu Fach in dieser Schule?",
          ["Genau eins zu genau eins", "Viele zu viele, verbunden über die Note", "Eine Klasse zu einem Raum", "Kein Zusammenhang"],
          1, "Mehrere Noten verbinden mehrere Schüler mit mehreren Fächern."),
    ],
    [
        A("Schüler mit ihrer Klasse",
          "Vorname und Klassenname der Schüler, die eine Klasse haben. Spalten: vorname, klassenname.",
          c("""
            SELECT s.vorname, k.name AS klassenname
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
          """),
          "Nur Paare, bei denen die Klasse wirklich eingetragen ist.",
          "schule",
          alt=(c("""
            SELECT schueler.vorname, klasse.name AS klassenname
            FROM klasse
            JOIN schueler ON schueler.klasse_id = klasse.id
          """),),
          falsch=(c("""
            SELECT s.vorname, k.name AS klassenname
            FROM schueler s
            LEFT JOIN klasse k ON k.id = s.klasse_id
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Auch Schüler ohne Klasse",
          "Jeder Schüler, dazu der Klassenname. Wer keine Klasse hat, bleibt in der Liste. Der Klassenname ist dann ein leeres Feld. Spalten: vorname, klassenname.",
          c("""
            SELECT s.vorname, k.name AS klassenname
            FROM schueler s
            LEFT JOIN klasse k ON k.id = s.klasse_id
          """),
          "Alle Schüler bleiben. Die Klasse wird nur angehängt, wenn es sie gibt.",
          "schule",
          alt=(c("""
            SELECT schueler.vorname, klasse.name AS klassenname
            FROM schueler
            LEFT JOIN klasse ON klasse.id = schueler.klasse_id
          """),),
          falsch=(c("""
            SELECT s.vorname, k.name AS klassenname
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Schüler je Klasse",
          "Zahl der Schüler je Klassenname. Spalten: klasse, anzahl. Schüler ohne Klasse zählen nicht mit.",
          c("""
            SELECT k.name AS klasse, COUNT(s.id) AS anzahl
            FROM klasse k
            JOIN schueler s ON s.klasse_id = k.id
            GROUP BY k.id, k.name
          """),
          "Je Klasse die Schüler zählen, die auf diese Klasse zeigen.",
          "schule",
          alt=(c("""
            SELECT k.name AS klasse, COUNT(*) AS anzahl
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
            GROUP BY k.id, k.name
          """),),
          falsch=(c("""
            SELECT k.name AS klasse, COUNT(*) AS anzahl
            FROM klasse k
            GROUP BY k.id, k.name
          """),),
          extra=(extra("INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt) VALUES (8, 'Pia', 'Kurz', 1, '2012-02-02');"),)),
        A("Note als Verbindung",
          "Jede Note mit dem Vornamen und dem Fachnamen. Spalten: vorname, fach, punkte.",
          c("""
            SELECT s.vorname, f.name AS fach, n.punkte
            FROM note n
            JOIN schueler s ON s.id = n.schueler_id
            JOIN fach f ON f.id = n.fach_id
          """),
          "Die Note verbindet einen Schüler mit einem Fach und trägt die Punkte.",
          "schule",
          falsch=(c("""
            SELECT s.vorname, f.name AS fach, n.punkte
            FROM note n
            JOIN schueler s ON s.id = n.schueler_id
            JOIN fach f ON f.id = n.fach_id
            WHERE f.name = 'Sport'
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Schüler ohne Klasse",
          "Vorname der Schüler, die keiner Klasse zugeordnet sind. Spalte: vorname.",
          c("""
            SELECT vorname
            FROM schueler
            WHERE klasse_id IS NULL
          """),
          "Die Klassennummer ist ein leeres Feld.",
          "schule",
          alt=(c("""
            SELECT s.vorname
            FROM schueler s
            LEFT JOIN klasse k ON k.id = s.klasse_id
            WHERE k.id IS NULL
          """),),
          falsch=(c("""
            SELECT vorname
            FROM schueler
            WHERE klasse_id IS NOT NULL
          """),),
          extra=(extra("UPDATE schueler SET klasse_id = NULL WHERE id = 2;"),)),
        A("Verbindungstabelle zuordnung",
          "Leg die Tabelle zuordnung an, noch ohne eigene Zeile. schueler_id und fach_id sind ganze Zahlen und zusammen der Schlüssel. punkte ist eine ganze Zahl und Pflicht. schueler_id verweist auf schueler, fach_id auf fach.",
          c("""
            CREATE TABLE zuordnung (
              schueler_id INTEGER NOT NULL,
              fach_id INTEGER NOT NULL,
              punkte INTEGER NOT NULL,
              PRIMARY KEY (schueler_id, fach_id),
              FOREIGN KEY (schueler_id) REFERENCES schueler (id),
              FOREIGN KEY (fach_id) REFERENCES fach (id)
            );
          """),
          "Ein Schüler und ein Fach zusammen höchstens einmal. Beide Nummern müssen schon existieren.",
          "schule",
          probe=c("""
            INSERT INTO zuordnung (schueler_id, fach_id, punkte) VALUES (1, 1, 12);
            SELECT schueler_id, fach_id, punkte FROM zuordnung;
          """),
          falsch=(c("""
            CREATE TABLE zuordnung (
              schueler_id INTEGER PRIMARY KEY,
              punkte INTEGER NOT NULL
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO zuordnung (schueler_id, fach_id, punkte) VALUES (2, 2, 9);
            SELECT schueler_id, fach_id, punkte FROM zuordnung;
          """)),)),
        A("Noten je Schüler",
          "Zahl der Noten je Vorname, nur für Schüler mit mindestens einer Note. Spalten: vorname, anzahl.",
          c("""
            SELECT s.vorname, COUNT(n.id) AS anzahl
            FROM schueler s
            JOIN note n ON n.schueler_id = s.id
            GROUP BY s.id, s.vorname
          """),
          "Nur Schüler, zu denen wirklich eine Note gehört. Je Schüler die Noten zählen.",
          "schule",
          falsch=(c("""
            SELECT s.vorname, COUNT(n.id) AS anzahl
            FROM schueler s
            LEFT JOIN note n ON n.schueler_id = s.id
            GROUP BY s.id, s.vorname
          """),),
          extra=(extra("INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (11, 7, 1, 5);"),)),
        A("Welche Klasse welches Fach",
          "Leg die Tabelle klasse_fach an, noch ohne eigene Zeile. klasse_id und fach_id sind ganze Zahlen und zusammen der Schlüssel. klasse_id verweist auf klasse, fach_id auf fach.",
          c("""
            CREATE TABLE klasse_fach (
              klasse_id INTEGER NOT NULL,
              fach_id INTEGER NOT NULL,
              PRIMARY KEY (klasse_id, fach_id),
              FOREIGN KEY (klasse_id) REFERENCES klasse (id),
              FOREIGN KEY (fach_id) REFERENCES fach (id)
            );
          """),
          "Dieselbe Klasse und dasselbe Fach nur einmal. Beide Nummern müssen existieren.",
          "schule",
          probe=c("""
            INSERT INTO klasse_fach (klasse_id, fach_id) VALUES (1, 1);
            SELECT klasse_id, fach_id FROM klasse_fach;
          """),
          falsch=(c("""
            CREATE TABLE klasse_fach (
              klasse_id INTEGER PRIMARY KEY
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO klasse_fach (klasse_id, fach_id) VALUES (2, 3);
            SELECT klasse_id, fach_id FROM klasse_fach;
          """)),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Beziehung",
    "Ein Zusammenhang zwischen Entitäten, zum Beispiel Klasse und Schüler oder Schüler und Fach.",
    "Ein Schüler gehört zu höchstens einer Klasse. Die Note verbindet Schüler und Fach.",
))
GLOSSARY.append(begriff(
    "Kardinalität",
    "Wie viele Exemplare auf beiden Seiten einer Beziehung erlaubt sind: eins zu eins, eins zu viele oder viele zu viele.",
    "Eine Klasse hat viele Schüler. Schüler und Fach sind viele zu viele.",
))

LESSONS.append(lektion(
    "l27",
    "Schlüssel und Verweise",
    6,
    "Was eine Zeile eindeutig macht und worauf eine andere Zeile zeigen darf.",
    c("""
        Ein Primärschlüssel kennzeichnet jede Zeile genau einmal. In der Schule ist das die Spalte id. Zwei Klassen dürfen nicht dieselbe Nummer haben. In SQLite ist `INTEGER PRIMARY KEY` genau diese laufende Nummer der Zeile. MySQL und MariaDB nehmen dafür oft eine Zahl mit `AUTO_INCREMENT`. Der Gedanke ist derselbe: das System kann die nächste Nummer vergeben, man kann sie hier aber auch selbst eintragen.

        Ein natürlicher Schlüssel steckt in den Daten selbst, zum Beispiel ein eindeutiger Raumname. Ein künstlicher Schlüssel ist eine extra Nummer. Die Schuldatenbank nutzt künstliche Nummern, weil sich Namen ändern können, die Nummer aber nicht muss.

        Ein zusammengesetzter Schlüssel besteht aus mehreren Spalten zusammen. Die Kombination aus Schüler und Fach darf in einer Verbindungstabelle nur einmal vorkommen, jede Spalte für sich darf sich wiederholen: Lena hat mehrere Fächer, Mathe hat mehrere Schüler.

        Ein Fremdschlüssel ist ein Verweis. schueler.klasse_id zeigt auf klasse.id. note.schueler_id zeigt auf schueler.id, note.fach_id auf fach.id. Der Wert muss auf der anderen Seite existieren, oder das Feld darf leer sein, wenn die Spalte das erlaubt. Noels Klasse ist so ein erlaubtes leeres Feld. Eine Note ohne Schüler ist nicht erlaubt.

        In SQLite schreibt man den Verweis als `REFERENCES` direkt an die Spalte oder als eigene Zeile `FOREIGN KEY (...) REFERENCES ...`. MySQL und MariaDB kennen dieselbe Zeile. Zusätzlich nennen sie oft die Speicherengine InnoDB, weil ältere Engines Verweise ignoriert haben.
    """),
    c("""
        SELECT s.id, s.vorname, s.klasse_id
        FROM schueler s
    """),
    "SQLite: INTEGER PRIMARY KEY. MySQL und MariaDB: oft AUTO_INCREMENT. Zusammengesetzte Schlüssel und Verweise gibt es in allen drei.",
    [
        Q("Was leistet ein Primärschlüssel?",
          ["Er speichert den Raum als Text", "Er kennzeichnet jede Zeile genau einmal", "Er verbindet zwei Dateien auf der Festplatte", "Er ersetzt die Punkte"],
          1, "Dieselbe Schlüsselnummer gibt es in der Tabelle nur einmal."),
        Q("Was ist ein zusammengesetzter Schlüssel?",
          ["Eine Spalte vom Typ Text", "Mehrere Spalten, die nur gemeinsam eindeutig sind", "Ein Verweis auf eine andere Datenbank", "Ein Index, den man nicht anlegen muss"],
          1, "Schüler und Fach zusammen sind eindeutig, jede Spalte einzeln nicht."),
        Q("Wohin zeigt note.fach_id?",
          ["Auf klasse.id", "Auf fach.id", "Auf den Nachnamen", "Auf den Raum"],
          1, "Die Fachnummer der Note ist ein Verweis auf das Fach."),
        Q("Wie heißt die laufende Nummer in MySQL und MariaDB oft?",
          ["INTEGER PRIMARY KEY, genau wie hier zwingend", "AUTO_INCREMENT", "GRANT", "EXPLAIN"],
          1, "AUTO_INCREMENT ist die übliche Schreibweise dort. Hier bleibt es bei INTEGER PRIMARY KEY."),
    ],
    [
        A("Tabelle ausweis",
          "Leg die Tabelle ausweis an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id ist eine ganze Zahl und verweist auf schueler. nummer ist Text, und dieselbe Nummer darf nur einmal vorkommen.",
          c("""
            CREATE TABLE ausweis (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER,
              nummer TEXT UNIQUE,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
          """),
          "Die Nummer ist eindeutig, auch wenn sie nicht der Schlüssel ist. Die Schülernummer muss existieren, darf aber leer sein.",
          "schule",
          probe=c("""
            INSERT INTO ausweis (id, schueler_id, nummer) VALUES (1, 1, 'A-1');
            SELECT schueler_id, nummer FROM ausweis;
          """),
          alt=(c("""
            CREATE TABLE ausweis (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER REFERENCES schueler (id),
              nummer TEXT,
              UNIQUE (nummer)
            );
          """),),
          falsch=(c("""
            CREATE TABLE ausweis (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO ausweis (id, schueler_id, nummer) VALUES (1, 2, 'B-9');
            SELECT schueler_id, nummer FROM ausweis;
          """)),)),
        A("Belegung mit zwei Spalten als Schlüssel",
          "Leg die Tabelle belegung an, noch ohne eigene Zeile. schueler_id und fach_id sind ganze Zahlen, beide Pflicht, und zusammen der Schlüssel. punkte ist eine ganze Zahl und Pflicht. schueler_id verweist auf schueler, fach_id auf fach.",
          c("""
            CREATE TABLE belegung (
              schueler_id INTEGER NOT NULL,
              fach_id INTEGER NOT NULL,
              punkte INTEGER NOT NULL,
              PRIMARY KEY (schueler_id, fach_id),
              FOREIGN KEY (schueler_id) REFERENCES schueler (id),
              FOREIGN KEY (fach_id) REFERENCES fach (id)
            );
          """),
          "Erst beide Nummern zusammen sind eindeutig. Punkte gehören zu genau dieser Paarung.",
          "schule",
          probe=c("""
            INSERT INTO belegung (schueler_id, fach_id, punkte) VALUES (1, 1, 12);
            SELECT schueler_id, fach_id, punkte FROM belegung;
          """),
          alt=(c("""
            CREATE TABLE belegung (
              schueler_id INTEGER NOT NULL REFERENCES schueler (id),
              fach_id INTEGER NOT NULL REFERENCES fach (id),
              punkte INTEGER NOT NULL,
              PRIMARY KEY (fach_id, schueler_id)
            );
          """),),
          falsch=(c("""
            CREATE TABLE belegung (
              schueler_id INTEGER PRIMARY KEY,
              punkte INTEGER
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO belegung (schueler_id, fach_id, punkte) VALUES (2, 2, 9);
            SELECT schueler_id, fach_id, punkte FROM belegung;
          """)),)),
        A("Der Verweis beim Schüler",
          "Nummer, Vorname und Klassennummer jedes Schülers. Spalten: id, vorname, klasse_id. Ein leeres Feld bei der Klassennummer bleibt sichtbar.",
          c("""
            SELECT id, vorname, klasse_id
            FROM schueler
          """),
          "Die Klassennummer ist der Verweis. Bei Noel ist sie leer.",
          "schule",
          falsch=(c("""
            SELECT id, vorname
            FROM schueler
          """),),
          extra=(extra("UPDATE schueler SET klasse_id = 1 WHERE id = 7;"),)),
        A("Raumplan mit Namen als Schlüssel",
          "Leg die Tabelle raumplan an, noch ohne eigene Zeile. name ist Text und der Schlüssel. raum ist Text.",
          c("""
            CREATE TABLE raumplan (
              name TEXT PRIMARY KEY,
              raum TEXT
            );
          """),
          "Der Name selbst unterscheidet die Zeilen. Eine extra Nummer gibt es hier nicht.",
          "schule",
          probe=c("""
            INSERT INTO raumplan (name, raum) VALUES ('Aula', 'R12');
            SELECT name, raum FROM raumplan;
          """),
          falsch=(c("""
            CREATE TABLE raumplan (
              titel TEXT PRIMARY KEY,
              raum TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO raumplan (name, raum) VALUES ('Hof', 'R14');
            SELECT name, raum FROM raumplan;
          """)),)),
        A("Beide Verweise der Note",
          "Schülernummer, Fachnummer und Punkte jeder Note. Spalten: schueler_id, fach_id, punkte.",
          c("""
            SELECT schueler_id, fach_id, punkte
            FROM note
          """),
          "Eine Note zeigt auf einen Schüler und auf ein Fach.",
          "schule",
          falsch=(c("""
            SELECT id, punkte
            FROM note
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Tabelle elternteil",
          "Leg die Tabelle elternteil an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id ist eine ganze Zahl, Pflicht, und verweist auf schueler.",
          c("""
            CREATE TABLE elternteil (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER NOT NULL,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
          """),
          "Ohne eine vorhandene Schülernummer darf keine Zeile ankommen.",
          "schule",
          probe=c("""
            INSERT INTO elternteil (id, schueler_id) VALUES (1, 1);
            SELECT id, schueler_id FROM elternteil;
          """),
          alt=(c("""
            CREATE TABLE elternteil (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER NOT NULL REFERENCES schueler (id)
            );
          """),),
          falsch=(c("""
            CREATE TABLE elternteil (
              id INTEGER PRIMARY KEY,
              name TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO elternteil (id, schueler_id) VALUES (1, 2);
            SELECT id, schueler_id FROM elternteil;
          """)),)),
        A("Schlüssel der Klassen",
          "Nummer und Name jeder Klasse. Spalten: id, name.",
          c("""
            SELECT id, name
            FROM klasse
          """),
          "Die Nummer ist der Schlüssel. Der Name ist die dazu gespeicherte Eigenschaft.",
          "schule",
          falsch=(c("""
            SELECT name, raum
            FROM klasse
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Tabelle stunde",
          "Leg die Tabelle stunde an, noch ohne eigene Zeile. schueler_id, fach_id und wochentag sind zusammen der Schlüssel. schueler_id und fach_id sind ganze Zahlen und Pflicht, wochentag ist Text und Pflicht. schueler_id verweist auf schueler, fach_id auf fach.",
          c("""
            CREATE TABLE stunde (
              schueler_id INTEGER NOT NULL,
              fach_id INTEGER NOT NULL,
              wochentag TEXT NOT NULL,
              PRIMARY KEY (schueler_id, fach_id, wochentag),
              FOREIGN KEY (schueler_id) REFERENCES schueler (id),
              FOREIGN KEY (fach_id) REFERENCES fach (id)
            );
          """),
          "Dieselbe Kombination aus Schüler, Fach und Wochentag nur einmal.",
          "schule",
          probe=c("""
            INSERT INTO stunde (schueler_id, fach_id, wochentag) VALUES (1, 1, 'Montag');
            SELECT schueler_id, fach_id, wochentag FROM stunde;
          """),
          falsch=(c("""
            CREATE TABLE stunde (
              schueler_id INTEGER PRIMARY KEY,
              wochentag TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO stunde (schueler_id, fach_id, wochentag) VALUES (3, 3, 'Freitag');
            SELECT schueler_id, fach_id, wochentag FROM stunde;
          """)),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Zusammengesetzter Schlüssel",
    "Mehrere Spalten, die erst gemeinsam eine Zeile eindeutig kennzeichnen.",
    "PRIMARY KEY (schueler_id, fach_id) lässt Lena mehrere Fächer haben, aber nicht zweimal dasselbe Fach.",
))

LESSONS.append(lektion(
    "l28",
    "Referentielle Integrität",
    6,
    "Ein Verweis darf nur auf eine Zeile zeigen, die es wirklich gibt.",
    c("""
        Referentielle Integrität heißt: jeder Verweis passt. Gibt es keine Klasse 9, darf kein Schüler auf die Nummer 9 zeigen. Gibt es keinen Schüler 99, darf keine Note zu ihm gehören. Die Datenbank lehnt die Zeile ab, statt ein Loch zu speichern.

        In SQLLab sind Verweise eingeschaltet. Eine Note mit einer erfundenen Schülernummer kommt nicht an. Eine Note mit einer echten Nummer kommt an. Ein leeres Feld ist nur erlaubt, wo die Spalte nicht Pflicht ist. Noels Klasse darf leer sein. Die Schülernummer einer Note darf das nicht.

        Integrität gilt auch beim Entfernen und Ändern. Eine Kindzeile, die auf eine Elternzeile zeigt, sperrt das Entfernen der Elternzeile, solange die Kindzeile da ist. Die Note selbst darf weg, denn nichts zeigt auf die Note. Die Klasse 7a darf nicht weg, solange Lena und Tim auf sie zeigen.

        SQLite prüft das nur mit eingeschalteten Verweisen. Ältere SQLite-Dateien haben sie manchmal aus. MySQL mit InnoDB und MariaDB prüfen Verweise in der Regel von selbst. Die Fachregel ist überall dieselbe, die Voreinstellung nicht.

        Die Aufgaben tragen gültige Zeilen ein, ändern einen Raum oder entfernen eine Kindzeile. Eine ungültige Nummer ist keine Lösung. Sie soll abgelehnt werden, nicht umgangen.
    """),
    c("""
        INSERT INTO note (id, schueler_id, fach_id, punkte)
        VALUES (11, 1, 3, 4);

        SELECT id, schueler_id, fach_id, punkte
        FROM note
        WHERE id = 11;
    """),
    "SQLite prüft Verweise hier, weil sie eingeschaltet sind. MySQL (InnoDB) und MariaDB prüfen sie üblicherweise von selbst.",
    [
        Q("Was verlangt referentielle Integrität?",
          ["Jeder Verweis zeigt auf eine vorhandene Zeile oder ist ausdrücklich leer", "Jede Tabelle hat genau drei Spalten", "Nummern dürfen frei erfunden sein", "Elternzeilen lassen sich immer entfernen"],
          0, "Eine fehlende Zielzeile macht den Verweis ungültig."),
        Q("Warum lässt sich die Note 10 entfernen, die Klasse 7a aber nicht?",
          ["Noten sind kein Text", "Nichts zeigt auf die Note. Schüler zeigen auf die Klasse", "SQLite löscht nur die letzte Tabelle", "7a hat keinen Raum"],
          1, "Kindzeilen sperren das Entfernen der Elternzeile."),
        Q("Wann prüft SQLite Verweise?",
          ["Immer, auch wenn sie ausgeschaltet sind", "Nur wenn foreign_keys eingeschaltet ist", "Nur in MySQL", "Nie"],
          1, "In SQLLab sind sie an. Eine alte Datei kann sie aus haben."),
        Q("Darf eine Note auf Schüler 99 zeigen, wenn es den Schüler nicht gibt?",
          ["Ja, Integrität ist nur ein Hinweis", "Nein, die Zeile wird abgelehnt", "Ja, aber nur in MariaDB", "Nur wenn die Punkte 0 sind"],
          1, "Der Verweis muss ein echtes Ziel haben."),
    ],
    [
        A("Eine gültige neue Note",
          "Trag eine Note ein. Nummer 11, Schüler 1, Fach 3, 4 Punkte.",
          c("""
            INSERT INTO note (id, schueler_id, fach_id, punkte)
            VALUES (11, 1, 3, 4)
          """),
          "Schüler 1 und Fach 3 gibt es schon. Die Nummer 11 ist neu.",
          "schule",
          probe=c("""
            SELECT id, punkte FROM note WHERE id IN (1, 11) ORDER BY id
          """),
          alt=(c("""
            INSERT INTO note (punkte, fach_id, schueler_id, id)
            VALUES (4, 3, 1, 11)
          """),),
          falsch=(c("""
            INSERT INTO note (id, schueler_id, fach_id, punkte)
            VALUES (11, 1, 3, 5)
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Klasse und Schüler dazu",
          "Leg die Klasse mit der Nummer 4 an. Name 9c, Raum R30. Trag danach den Schüler mit der Nummer 8 ein: Pia Kurz, Klasse 4, Geburtstag 2012-02-02.",
          c("""
            INSERT INTO klasse (id, name, raum) VALUES (4, '9c', 'R30');
            INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
            VALUES (8, 'Pia', 'Kurz', 4, '2012-02-02');
          """),
          "Zuerst die Klasse, danach der Schüler, der auf diese Klasse zeigt.",
          "schule",
          probe=c("""
            SELECT id, name, raum FROM klasse ORDER BY id
          """),
          alt=(c("""
            INSERT INTO klasse (raum, name, id) VALUES ('R30', '9c', 4);
            INSERT INTO schueler (geburt, klasse_id, nachname, vorname, id)
            VALUES ('2012-02-02', 4, 'Kurz', 'Pia', 8);
          """),),
          falsch=(c("""
            INSERT INTO klasse (id, name, raum) VALUES (4, '9c', 'R31');
            INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt)
            VALUES (8, 'Pia', 'Kurz', 4, '2012-02-02');
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Nur Schüler mit vorhandener Klasse",
          "Vorname und Klassennummer der Schüler, deren Klasse es wirklich gibt. Spalten: vorname, klasse_id.",
          c("""
            SELECT s.vorname, s.klasse_id
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
          """),
          "Der Verweis muss ein Ziel in der Klassentabelle haben.",
          "schule",
          falsch=(c("""
            SELECT vorname, klasse_id
            FROM schueler
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Tabelle anmeldung",
          "Leg die Tabelle anmeldung an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id ist Pflicht und verweist auf schueler. fach_id ist Pflicht und verweist auf fach.",
          c("""
            CREATE TABLE anmeldung (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER NOT NULL,
              fach_id INTEGER NOT NULL,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id),
              FOREIGN KEY (fach_id) REFERENCES fach (id)
            );
          """),
          "Beide Nummern müssen schon existieren. Leer ist hier nicht erlaubt.",
          "schule",
          probe=c("""
            INSERT INTO anmeldung (id, schueler_id, fach_id) VALUES (1, 1, 1);
            SELECT schueler_id, fach_id FROM anmeldung;
          """),
          falsch=(c("""
            CREATE TABLE anmeldung (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO anmeldung (id, schueler_id, fach_id) VALUES (1, 4, 2);
            SELECT schueler_id, fach_id FROM anmeldung;
          """)),)),
        A("Raum der 8a ändern",
          "Der Raum der Klasse mit der Nummer 3 wird R99. Die anderen Räume bleiben.",
          c("""
            UPDATE klasse SET raum = 'R99' WHERE id = 3
          """),
          "Nur die eine Klasse. Am Verweis der Schüler ändert sich nichts.",
          "schule",
          probe=c("""
            SELECT id, raum FROM klasse ORDER BY id
          """),
          alt=(c("""
            UPDATE klasse SET raum = 'R99' WHERE name = '8a'
          """),),
          falsch=(c("""
            UPDATE klasse SET raum = 'R99'
          """),),
          extra=(extra("UPDATE klasse SET raum = 'Z1' WHERE id = 1;"),)),
        A("Zahl der Noten",
          "Wie viele Noten es gibt. Spalte: zahl.",
          c("""
            SELECT COUNT(*) AS zahl
            FROM note
          """),
          "Jede Notenzeile zählt, denn jede hängt an einem vorhandenen Schüler und Fach.",
          "schule",
          falsch=(c("""
            SELECT COUNT(*) AS zahl
            FROM schueler
          """),),
          extra=(extra("INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (11, 1, 3, 4);"),)),
        A("Tabelle sitzplatz",
          "Leg die Tabelle sitzplatz an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id verweist auf schueler und darf leer sein. klasse_id verweist auf klasse und darf leer sein.",
          c("""
            CREATE TABLE sitzplatz (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER,
              klasse_id INTEGER,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id),
              FOREIGN KEY (klasse_id) REFERENCES klasse (id)
            );
          """),
          "Wenn eine Nummer eingetragen ist, muss es die Zeile geben. Leer bleibt erlaubt.",
          "schule",
          probe=c("""
            INSERT INTO sitzplatz (id, schueler_id, klasse_id) VALUES (1, 1, 1);
            SELECT schueler_id, klasse_id FROM sitzplatz;
          """),
          falsch=(c("""
            CREATE TABLE sitzplatz (
              id INTEGER PRIMARY KEY,
              ort TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO sitzplatz (id, schueler_id, klasse_id) VALUES (1, 5, 3);
            SELECT schueler_id, klasse_id FROM sitzplatz;
          """)),)),
        A("Note 10 entfernen",
          "Entferne die Note mit der Nummer 10. Die anderen Noten bleiben.",
          c("""
            DELETE FROM note WHERE id = 10
          """),
          "Nur diese eine Kindzeile. Klassen und Schüler bleiben.",
          "schule",
          probe=c("""
            SELECT id FROM note ORDER BY id
          """),
          alt=(c("""
            DELETE FROM note WHERE id = 10 AND punkte = 10
          """),),
          falsch=(c("""
            DELETE FROM note WHERE id = 1
          """),),
          extra=(extra("DELETE FROM note WHERE id = 9;"),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Referentielle Integrität",
    "Jeder Verweis zeigt auf eine vorhandene Zeile, oder das Feld ist ausdrücklich leer. Eine erfundene Nummer wird abgelehnt.",
    "Eine Note auf Schüler 99 kommt nicht an, weil es diesen Schüler nicht gibt.",
))

LESSONS.append(lektion(
    "l29",
    "ER-Modell und relationales Modell",
    6,
    "Die Zeichnung beschreibt die Aufgabe. Die Tabellen speichern sie.",
    c("""
        Das ER-Modell ist die Zeichnung vor dem Anlegen. Entitäten werden zu Kästchen, Attribute zu Eigenschaften am Kästchen, Beziehungen zu Linien dazwischen. An der Linie steht die Kardinalität: eine Klasse, viele Schüler, oder viele Schüler zu vielen Fächern.

        Das relationale Modell ist das, was SQLite wirklich speichert: Tabellen, Spalten, Schlüssel und Verweise. Aus jedem Entitätskästchen wird eine Tabelle. Aus einer Eins-zu-viele-Linie wird ein Verweis auf der Seite der vielen. Aus einer Viele-zu-viele-Linie wird eine eigene Tabelle, weil eine einzelne Spalte die Paare nicht tragen kann.

        Die Zeichnung und die Tabellen beschreiben dieselbe Schule. Die Zeichnung zeigt Noel als optionalen Schüler ohne Klasse. In der Tabelle steht dafür ein leeres Feld in klasse_id. Die Zeichnung zeigt die Note als Beziehung mit dem Attribut Punkte. In den Tabellen ist die Note selbst eine Tabelle mit zwei Verweisen und der Spalte punkte.

        SQLite hat keine eigene ER-Zeichnung in der Datei. Die Werkstatt kann eine Zeichnung aus den vorhandenen Verweisen bauen. Eine Linie erscheint dort nur, wenn der Verweis wirklich angelegt wurde. Ein ähnlich benannter Spaltenname ohne Verweis ist keine Beziehung. MySQL und MariaDB speichern ebenfalls das relationale Modell. Werkzeuge wie MySQL Workbench zeichnen das ER-Bild daneben. Die Datei selbst bleibt relational.

        Wer zuerst die Zeichnung klärt, legt danach weniger Spalten an der falschen Tabelle an.
    """),
    c("""
        SELECT k.name AS klasse, s.vorname
        FROM klasse k
        JOIN schueler s ON s.klasse_id = k.id
    """),
    "Das ER-Modell ist die Zeichnung. SQLite, MySQL und MariaDB speichern das relationale Modell. Eine Linie gibt es nur, wo ein Verweis steht.",
    [
        Q("Was speichert die Datenbankdatei?",
          ["Die ER-Zeichnung mit Kästchen", "Tabellen, Spalten, Schlüssel und Verweise", "Nur die Kardinalitäten als Bild", "Die mündliche Aufgabe"],
          1, "Relational heißt: Tabellen. Die Zeichnung ist der Entwurf davor."),
        Q("Wohin wandert eine Viele-zu-viele-Beziehung beim Umsetzen?",
          ["In eine Spalte der ersten Tabelle", "In eine eigene Verbindungstabelle", "Sie fällt weg", "In den Dateinamen"],
          1, "Die Note ist die Verbindung zwischen Schüler und Fach."),
        Q("Wann zeichnet die Werkstatt eine Linie zwischen zwei Tabellen?",
          ["Wenn zwei Spalten ähnlich heißen", "Wenn ein echter Verweis von einer Tabelle auf die andere zeigt", "Immer zwischen allen Tabellen", "Nur bei genau drei Zeilen"],
          1, "Ohne Verweis gibt es keine Beziehung, auch wenn der Name danach aussieht."),
        Q("Was ist der Unterschied zu MySQL Workbench?",
          ["MySQL speichert die Kästchen in der Tabelle", "Das Bild liegt im Werkzeug, die Datei bleibt relational, genau wie hier", "MariaDB kann keine Tabellen", "SQLite speichert nur Zeichnungen"],
          1, "Das Bild ist eine Ansicht des Modells. Gespeichert werden Tabellen."),
    ],
    [
        A("Fach als Tabelle",
          "Nummer und Name jedes Fachs. Spalten: id, name.",
          c("""
            SELECT id, name
            FROM fach
          """),
          "Das Kästchen Fach ist schon eine Tabelle.",
          "schule",
          alt=(c("""
            SELECT fach.id, fach.name
            FROM fach
          """),),
          falsch=(c("""
            SELECT id, name
            FROM klasse
          """),),
          extra=(extra("UPDATE fach SET name = 'Kunst' WHERE id = 3;"),)),
        A("Eins zu viele als Zahlen",
          "Klassenname und Zahl der Schüler. Spalten: klasse, anzahl. Schüler ohne Klasse zählen nicht mit.",
          c("""
            SELECT k.name AS klasse, COUNT(s.id) AS anzahl
            FROM klasse k
            JOIN schueler s ON s.klasse_id = k.id
            GROUP BY k.id, k.name
          """),
          "Die Linie eins-zu-viele wird hier zur Zahl der Schüler je Klasse.",
          "schule",
          falsch=(c("""
            SELECT k.name AS klasse, k.id AS anzahl
            FROM klasse k
          """),),
          extra=(extra("INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt) VALUES (8, 'Pia', 'Kurz', 2, '2012-03-03');"),)),
        A("Viele zu viele als Tabelle",
          "Leg die Tabelle ersatz_note an, noch ohne eigene Zeile. schueler_id und fach_id sind ganze Zahlen, beide Pflicht, und zusammen der Schlüssel. punkte ist eine ganze Zahl und Pflicht. schueler_id verweist auf schueler, fach_id auf fach.",
          c("""
            CREATE TABLE ersatz_note (
              schueler_id INTEGER NOT NULL,
              fach_id INTEGER NOT NULL,
              punkte INTEGER NOT NULL,
              PRIMARY KEY (schueler_id, fach_id),
              FOREIGN KEY (schueler_id) REFERENCES schueler (id),
              FOREIGN KEY (fach_id) REFERENCES fach (id)
            );
          """),
          "Die Viele-zu-viele-Linie wird eine eigene Tabelle mit beiden Verweisen.",
          "schule",
          probe=c("""
            INSERT INTO ersatz_note (schueler_id, fach_id, punkte) VALUES (1, 3, 10);
            SELECT schueler_id, fach_id, punkte FROM ersatz_note;
          """),
          falsch=(c("""
            CREATE TABLE ersatz_note (
              punkte INTEGER PRIMARY KEY
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO ersatz_note (schueler_id, fach_id, punkte) VALUES (4, 1, 6);
            SELECT schueler_id, fach_id, punkte FROM ersatz_note;
          """)),)),
        A("Verweis auf der Seite der vielen",
          "Vorname und Klassennummer jedes Schülers. Spalten: vorname, klasse_id.",
          c("""
            SELECT vorname, klasse_id
            FROM schueler
          """),
          "Der Verweis steht beim Schüler, nicht als Liste in der Klasse.",
          "schule",
          falsch=(c("""
            SELECT name, raum
            FROM klasse
          """),),
          extra=(extra("UPDATE schueler SET klasse_id = 2 WHERE id = 1;"),)),
        A("Relatives Abbild der Klasse",
          "Leg die Tabelle klasse_bild an, noch ohne eigene Zeile. id ist der Schlüssel. name ist Text und Pflicht. raum ist Text und darf leer sein.",
          c("""
            CREATE TABLE klasse_bild (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL,
              raum TEXT
            );
          """),
          "Dasselbe Kästchen noch einmal als Tabelle: Nummer, Name, Raum.",
          "schule",
          probe=c("""
            INSERT INTO klasse_bild (id, name, raum) VALUES (1, '9c', 'R30');
            SELECT id, name, raum FROM klasse_bild;
          """),
          alt=(c("""
            CREATE TABLE klasse_bild (
              id INTEGER,
              name TEXT NOT NULL,
              raum TEXT,
              PRIMARY KEY (id)
            );
          """),),
          falsch=(c("""
            CREATE TABLE klasse_bild (
              id INTEGER PRIMARY KEY,
              name TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO klasse_bild (id, name, raum) VALUES (1, '9d', 'R31');
            SELECT id, name, raum FROM klasse_bild;
          """)),)),
        A("Attribute des Schülers",
          "Vorname, Nachname und Geburtstag jedes Schülers. Spalten: vorname, nachname, geburt.",
          c("""
            SELECT vorname, nachname, geburt
            FROM schueler
          """),
          "Die drei Eigenschaften am Kästchen Schüler.",
          "schule",
          falsch=(c("""
            SELECT vorname, nachname
            FROM schueler
          """),),
          extra=(extra("UPDATE schueler SET geburt = '2010-01-01' WHERE id = 1;"),)),
        A("Die Beziehung Note",
          "Schülernummer, Fachnummer und Punkte jeder Note. Spalten: schueler_id, fach_id, punkte.",
          c("""
            SELECT schueler_id, fach_id, punkte
            FROM note
          """),
          "Die Beziehung trägt zwei Verweise und das Attribut Punkte.",
          "schule",
          falsch=(c("""
            SELECT id, punkte
            FROM note
          """),),
          extra=(extra("UPDATE note SET punkte = 1 WHERE id = 2;"),)),
        A("Hobby als eins zu viele",
          "Leg die Tabelle hobby an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id ist eine ganze Zahl, Pflicht, und verweist auf schueler. name ist Text und Pflicht.",
          c("""
            CREATE TABLE hobby (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER NOT NULL,
              name TEXT NOT NULL,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
          """),
          "Viele Hobbys können auf denselben Schüler zeigen. Der Verweis steht beim Hobby.",
          "schule",
          probe=c("""
            INSERT INTO hobby (id, schueler_id, name) VALUES (1, 1, 'Schach');
            SELECT schueler_id, name FROM hobby;
          """),
          falsch=(c("""
            CREATE TABLE hobby (
              id INTEGER PRIMARY KEY,
              name TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO hobby (id, schueler_id, name) VALUES (1, 2, 'Chor');
            SELECT schueler_id, name FROM hobby;
          """)),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "ER-Modell",
    "Die Zeichnung der Aufgabe: Entitäten, Attribute und Beziehungen mit Kardinalitäten. Sie wird noch nicht so gespeichert.",
    "Ein Kästchen Schüler, ein Kästchen Klasse, eine Linie eins-zu-viele.",
))
GLOSSARY.append(begriff(
    "Relationenmodell",
    "Tabellen mit Spalten, Schlüsseln und Verweisen. Das ist die Form, die SQLite, MySQL und MariaDB speichern.",
    "Aus der Linie eins-zu-viele wird schueler.klasse_id.",
))

LESSONS.append(lektion(
    "l30",
    "Abhängigkeiten, Normalformen, Anomalien",
    6,
    "Jede Angabe steht einmal, an der Tabelle, zu der sie gehört.",
    c("""
        Eine funktionale Abhängigkeit liegt vor, wenn ein Wert einen anderen festlegt. Die Klassennummer legt den Klassennamen fest: zu id 1 gehört immer 7a. Die Notennummer legt die Punkte dieser Note fest. Der Vorname legt die Klasse nicht fest. Zwei Schüler könnten Lena heißen und in verschiedenen Klassen sitzen.

        Die erste Normalform verlangt atomare Werte. In einer Zelle steht ein Wert, keine Liste wie „Mathe, Deutsch“. Wiederholgruppen, also Fach1, Fach2, Fach3 als Spalten, vermeidet man. Kommt ein viertes Fach dazu, müsste sonst die Tabelle umgebaut werden.

        Die zweite Normalform betrifft zusammengesetzte Schlüssel. Jede andere Spalte muss vom ganzen Schlüssel abhängen, nicht nur von einem Teil. In einer Tabelle aus Schüler, Fach und Klassenname hinge der Klassenname nur am Schüler, nicht am Fach. Der Klassenname gehört deshalb nicht dorthin.

        Die dritte Normalform verbietet Abhängigkeiten über einen Umweg. Hinge an der Note neben der Klassennummer auch der Klassenname, dann liefe der Name über die Klasse. Ändert sich der Name, müsste man ihn in jeder Note nachziehen. Das ist eine Änderungsanomalie. Steht der Name nur in klasse, ändert man eine Zeile.

        Eine Einfügeanomalie entsteht, wenn man eine Klasse nicht anlegen kann, ohne gleichzeitig einen Schüler zu erfinden. Eine Löschanomalie entsteht, wenn mit dem letzten Schüler auch der Klassenname verschwindet. Die Schuldatenbank trennt klasse, schueler, fach und note und ist damit in der dritten Normalform. SQLite erzwingt das nicht. Man kann eine schlechte Tabelle trotzdem anlegen. MySQL und MariaDB erzwingen die Normalformen ebenfalls nicht. Sie sind eine Entwurfsregel, kein Schalter.
    """),
    c("""
        SELECT id, name
        FROM klasse
    """),
    "Normalformen sind eine Entwurfsregel für SQLite, MySQL und MariaDB. Keines der drei Produkte schaltet sie als Prüfregel ein.",
    [
        Q("Welche Abhängigkeit gilt in der Klassentabelle?",
          ["Der Raum legt den Nachnamen fest", "Die Klassennummer legt den Klassennamen fest", "Der Vorname legt die Punkte fest", "Die Fachnummer legt den Geburtstag fest"],
          1, "Zu einer id gehört genau ein name."),
        Q("Was verbietet die erste Normalform?",
          ["Mehrere Tabellen", "Listen und Wiederholgruppen in einer Zelle oder als Fach1, Fach2, Fach3", "Verweise", "Ganze Zahlen"],
          1, "Ein Wert je Zelle. Weitere Fächer werden weitere Zeilen."),
        Q("Was ist eine Änderungsanomalie?",
          ["Derselbe Klassenname steht in vielen Zeilen und muss überall nachgezogen werden", "Ein Schlüssel ist eine Zahl", "Eine Abfrage dauert eine Sekunde", "Eine Sicht heißt wie eine Tabelle"],
          0, "Steht der Name nur einmal, reicht eine Änderung."),
        Q("Erzwingt SQLite die dritte Normalform?",
          ["Ja, jede Tabelle wird automatisch zerlegt", "Nein. Man kann schlechte Tabellen anlegen. MySQL und MariaDB auch", "Nur bei genau acht Spalten", "Nur mit GRANT"],
          1, "Die Normalform ist eine Entwurfsregel, keine eingebaute Sperre."),
    ],
    [
        A("Nummer bestimmt den Namen",
          "Nummer und Name jeder Klasse. Spalten: id, name.",
          c("""
            SELECT id, name
            FROM klasse
          """),
          "Zu jeder Nummer gehört ein Name. Der Name steht hier einmal.",
          "schule",
          alt=(c("""
            SELECT klasse.id, klasse.name
            FROM klasse
          """),),
          falsch=(c("""
            SELECT id, raum
            FROM klasse
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Punkte hängen an der Note",
          "Nummer und Punkte jeder Note. Spalten: id, punkte.",
          c("""
            SELECT id, punkte
            FROM note
          """),
          "Die Notennummer bestimmt die Punkte dieser Zeile.",
          "schule",
          falsch=(c("""
            SELECT fach_id, punkte
            FROM note
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Klasse je Schüler einmal",
          "Vorname und Klassenname, jeder Schüler mit Klasse einmal. Spalten: vorname, klassenname. Schüler ohne Klasse fehlen.",
          c("""
            SELECT s.vorname, k.name AS klassenname
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
          """),
          "Der Klassenname kommt aus der Klasse, nicht aus einer wiederholten Notenzeile.",
          "schule",
          falsch=(c("""
            SELECT s.vorname, f.name AS klassenname
            FROM schueler s
            JOIN note n ON n.schueler_id = s.id
            JOIN fach f ON f.id = n.fach_id
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Ort getrennt von den Noten",
          "Leg die Tabelle ort an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id ist Pflicht, eindeutig und verweist auf schueler. name ist Text und Pflicht.",
          c("""
            CREATE TABLE ort (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER NOT NULL UNIQUE,
              name TEXT NOT NULL,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
          """),
          "Der Ort gehört zum Schüler und steht nicht in jeder Note noch einmal.",
          "schule",
          probe=c("""
            INSERT INTO ort (id, schueler_id, name) VALUES (1, 1, 'Detmold');
            SELECT schueler_id, name FROM ort;
          """),
          falsch=(c("""
            CREATE TABLE ort (
              id INTEGER PRIMARY KEY,
              name TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO ort (id, schueler_id, name) VALUES (1, 2, 'Oerlinghausen');
            SELECT schueler_id, name FROM ort;
          """)),)),
        A("Noten je Vorname",
          "Zahl der Noten je Vorname, nur Schüler mit mindestens einer Note. Spalten: vorname, anzahl.",
          c("""
            SELECT s.vorname, COUNT(n.id) AS anzahl
            FROM schueler s
            JOIN note n ON n.schueler_id = s.id
            GROUP BY s.id, s.vorname
          """),
          "Die Zahl lässt sich aus den Noten rechnen. Man speichert sie nicht als extra Spalte beim Schüler.",
          "schule",
          falsch=(c("""
            SELECT s.vorname, s.id AS anzahl
            FROM schueler s
          """),),
          extra=(extra("INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (11, 1, 3, 4);"),)),
        A("Fach als eigene Tabelle",
          "Leg die Tabelle fachgebiet an, noch ohne eigene Zeile. id ist der Schlüssel. name ist Text, Pflicht, und derselbe Name nur einmal.",
          c("""
            CREATE TABLE fachgebiet (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL UNIQUE
            );
          """),
          "Der Fachname steht einmal in dieser Tabelle, nicht in jeder Note als Text.",
          "schule",
          probe=c("""
            INSERT INTO fachgebiet (id, name) VALUES (1, 'Kunst');
            SELECT id, name FROM fachgebiet;
          """),
          alt=(c("""
            CREATE TABLE fachgebiet (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL,
              UNIQUE (name)
            );
          """),),
          falsch=(c("""
            CREATE TABLE fachgebiet (
              id INTEGER PRIMARY KEY,
              titel TEXT NOT NULL UNIQUE
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO fachgebiet (id, name) VALUES (1, 'Musik');
            SELECT id, name FROM fachgebiet;
          """)),)),
        A("Schüler je Klassenname",
          "Zahl der Schüler je Klassenname. Spalten: klasse, anzahl. Schüler ohne Klasse zählen nicht mit.",
          c("""
            SELECT k.name AS klasse, COUNT(s.id) AS anzahl
            FROM klasse k
            JOIN schueler s ON s.klasse_id = k.id
            GROUP BY k.id, k.name
          """),
          "Die Zahl gehört zur Klasse und wird gezählt, nicht in einer Schülerliste als Text gespeichert.",
          "schule",
          falsch=(c("""
            SELECT name AS klasse, id AS anzahl
            FROM klasse
          """),),
          extra=(extra("INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt) VALUES (8, 'Pia', 'Kurz', 3, '2012-05-05');"),)),
        A("Kontakt getrennt ablegen",
          "Leg die Tabelle kontakt an, noch ohne eigene Zeile. id ist der Schlüssel. schueler_id ist Pflicht und verweist auf schueler. art ist Text und Pflicht. wert ist Text und Pflicht.",
          c("""
            CREATE TABLE kontakt (
              id INTEGER PRIMARY KEY,
              schueler_id INTEGER NOT NULL,
              art TEXT NOT NULL,
              wert TEXT NOT NULL,
              FOREIGN KEY (schueler_id) REFERENCES schueler (id)
            );
          """),
          "Mehrere Kontaktwege werden mehrere Zeilen, nicht Kontakt1 und Kontakt2 als Spalten.",
          "schule",
          probe=c("""
            INSERT INTO kontakt (id, schueler_id, art, wert) VALUES (1, 1, 'Telefon', '05231');
            SELECT schueler_id, art, wert FROM kontakt;
          """),
          falsch=(c("""
            CREATE TABLE kontakt (
              id INTEGER PRIMARY KEY,
              wert TEXT
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO kontakt (id, schueler_id, art, wert) VALUES (1, 4, 'Brief', 'Post');
            SELECT schueler_id, art, wert FROM kontakt;
          """)),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Funktionale Abhängigkeit",
    "Ein Wert legt einen anderen fest. Die Klassennummer legt den Klassennamen fest. Der Vorname legt die Klasse nicht fest.",
    "klasse.id bestimmt klasse.name.",
))
GLOSSARY.append(begriff(
    "Normalform",
    "Eine Entwurfsregel. Erste Form: ein Wert je Zelle. Zweite: jede Spalte hängt am ganzen Schlüssel. Dritte: keine Abhängigkeit über einen Umweg.",
    "Der Klassenname steht in klasse, nicht noch einmal in jeder Note.",
))
GLOSSARY.append(begriff(
    "Anomalie",
    "Ein Änderungs-, Einfüge- oder Löschfehler, weil dieselbe Angabe mehrfach oder an der falschen Tabelle steht.",
    "Steht der Klassenname in jeder Note, muss eine Umbenennung jede Note treffen.",
))

LESSONS.append(lektion(
    "l31",
    "Sprachen der SQL-Befehle und Transaktionen",
    6,
    "Anlegen, ändern, lesen, Rechte und das Bündeln zu einer Einheit.",
    c("""
        SQL ist mehrere Sprachen in einer. DDL beschreibt den Aufbau: Tabellen anlegen, Spalten anhängen, Tabellen entfernen. DML ändert Zeilen: eintragen, ändern, löschen. DQL liest: die Abfrage, die eine Ergebnistabelle liefert. Die Aufgaben vorher waren zum großen Teil DQL und DML.

        DCL vergibt Rechte. In MySQL und MariaDB heißen die Befehle GRANT und REVOKE: wer lesen darf, wer ändern darf. SQLite hat keine Benutzerkonten und keine solche Rechteverwaltung. Ein GRANT ist hier kein gültiger Weg und wird in den Aufgaben nicht verlangt. Wer Rechte braucht, regelt sie außerhalb, zum Beispiel am Betriebssystem oder in der Anwendung.

        TCL bündelt Änderungen zu einer Transaktion. BEGIN startet sie, COMMIT behält alles, ROLLBACK wirft alles seit BEGIN wieder weg. Eine Überweisung oder das Umsetzen eines Schülers soll nicht halb stehen bleiben.

        ACID fasst die Ansprüche zusammen. Atomarität: alles oder nichts. Konsistenz: danach gelten die Regeln noch, auch die Verweise. Isolation: gleichzeitige Läufe sehen keinen halbfertigen Zwischenstand. Dauerhaftigkeit: nach COMMIT übersteht die Änderung einen Neustart. In dieser App liegt die Übungsdatenbank im Speicher. Ein COMMIT gilt für diesen Lauf. Die Werkstatt speichert in einer Datei, dort bleibt ein COMMIT auch nach dem Schließen.

        Dieselben Wörter BEGIN, COMMIT und ROLLBACK gibt es in SQLite, MySQL und MariaDB. GRANT bleibt der Unterschied: MySQL und MariaDB haben es, SQLite nicht.
    """),
    c("""
        BEGIN;
        UPDATE klasse SET raum = 'X' WHERE id = 1;
        ROLLBACK;
        SELECT id, name, raum
        FROM klasse
        WHERE id = 1;
    """),
    "DDL, DML und DQL gibt es überall. GRANT und REVOKE gibt es in MySQL und MariaDB, nicht in SQLite. BEGIN, COMMIT und ROLLBACK gibt es in allen drei.",
    [
        Q("Wozu gehört eine Abfrage, die nur liest?",
          ["DDL", "DML", "DQL", "DCL"],
          2, "Lesen ist DQL. Eintragen und Ändern sind DML. Aufbau ist DDL."),
        Q("Warum gibt es in SQLLab kein GRANT?",
          ["Der Befehl ist in MySQL verboten", "SQLite verwaltet keine Benutzerrechte. MySQL und MariaDB schon", "GRANT löscht Tabellen", "Rechte setzt man mit einer Sicht"],
          1, "DCL mit GRANT und REVOKE gehört zu MySQL und MariaDB."),
        Q("Was tut ROLLBACK?",
          ["Es behält alle Änderungen seit BEGIN", "Es verwirft alle Änderungen seit BEGIN", "Es legt eine Tabelle an", "Es vergibt ein Lese-Recht"],
          1, "Die Transaktion endet, der Stand von vor BEGIN ist wieder da."),
        Q("Welche ACID-Eigenschaft meint: alles oder nichts?",
          ["Dauerhaftigkeit", "Isolation", "Atomarität", "Ein Index"],
          2, "Atomarität heißt: keine halbe Änderung."),
    ],
    [
        A("Nur lesen",
          "Name und Raum jeder Klasse. Spalten: name, raum.",
          c("""
            SELECT name, raum
            FROM klasse
          """),
          "Das ist eine Leseabfrage. An den Zeilen ändert sich nichts.",
          "schule",
          alt=(c("""
            SELECT klasse.name, klasse.raum
            FROM klasse
          """),),
          falsch=(c("""
            SELECT name
            FROM klasse
          """),),
          extra=(extra("UPDATE klasse SET raum = 'Z99' WHERE id = 1;"),)),
        A("Klasse 9c eintragen",
          "Trag die Klasse mit der Nummer 4 ein. Name 9c, Raum R30.",
          c("""
            INSERT INTO klasse (id, name, raum) VALUES (4, '9c', 'R30')
          """),
          "Eine neue Zeile. Die vorhandenen Klassen bleiben.",
          "schule",
          probe=c("""
            SELECT id, name, raum FROM klasse ORDER BY id
          """),
          alt=(c("""
            INSERT INTO klasse (raum, name, id) VALUES ('R30', '9c', 4)
          """),),
          falsch=(c("""
            INSERT INTO klasse (id, name, raum) VALUES (4, '9c', 'R31')
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Raum von 7b",
          "Der Raum der Klasse mit der Nummer 2 wird R40. Die anderen Räume bleiben.",
          c("""
            UPDATE klasse SET raum = 'R40' WHERE id = 2
          """),
          "Nur diese eine Zeile ändern.",
          "schule",
          probe=c("""
            SELECT id, raum FROM klasse ORDER BY id
          """),
          alt=(c("""
            UPDATE klasse SET raum = 'R40' WHERE name = '7b'
          """),),
          falsch=(c("""
            UPDATE klasse SET raum = 'R40'
          """),),
          extra=(extra("UPDATE klasse SET raum = 'Z1' WHERE id = 1;"),)),
        A("Note 9 entfernen",
          "Entferne die Note mit der Nummer 9. Die anderen Noten bleiben.",
          c("""
            DELETE FROM note WHERE id = 9
          """),
          "Nur die eine Zeile.",
          "schule",
          probe=c("""
            SELECT id, punkte FROM note ORDER BY id
          """),
          alt=(c("""
            DELETE FROM note WHERE id = 9 AND fach_id = 3
          """),),
          falsch=(c("""
            DELETE FROM note
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Tabelle protokoll",
          "Leg die Tabelle protokoll an, noch ohne eigene Zeile. id ist der Schlüssel. text ist Text und Pflicht.",
          c("""
            CREATE TABLE protokoll (
              id INTEGER PRIMARY KEY,
              text TEXT NOT NULL
            );
          """),
          "Das ändert den Aufbau, noch ohne Zeile.",
          "schule",
          probe=c("""
            INSERT INTO protokoll (id, text) VALUES (1, 'Start');
            SELECT id, text FROM protokoll;
          """),
          alt=(c("""
            CREATE TABLE protokoll (
              id INTEGER,
              text TEXT NOT NULL,
              PRIMARY KEY (id)
            );
          """),),
          falsch=(c("""
            CREATE TABLE protokoll (
              id INTEGER PRIMARY KEY
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO protokoll (id, text) VALUES (1, 'Anfang');
            SELECT id, text FROM protokoll;
          """)),)),
        A("Änderung zurücknehmen",
          "Hänge an den Raum der Klasse 1 den Buchstaben x und nimm diese Änderung wieder zurück. Danach steht der ursprüngliche Raum.",
          c("""
            BEGIN;
            UPDATE klasse SET raum = raum || 'x' WHERE id = 1;
            ROLLBACK;
          """),
          "Starte eine Transaktion, hänge den Buchstaben an und verwirf die Transaktion.",
          "schule",
          probe=c("""
            SELECT raum FROM klasse WHERE id = 1
          """),
          alt=(c("""
            BEGIN TRANSACTION;
            UPDATE klasse SET raum = raum || 'x' WHERE id = 1;
            ROLLBACK TRANSACTION;
          """),),
          falsch=(c("""
            BEGIN;
            UPDATE klasse SET raum = raum || 'x' WHERE id = 1;
            COMMIT;
          """),),
          extra=(extra("UPDATE klasse SET raum = 'Z99' WHERE id = 1;"),)),
        A("Änderung behalten",
          "Hänge an den Raum der Klasse 1 den Buchstaben x und behalte diese Änderung.",
          c("""
            BEGIN;
            UPDATE klasse SET raum = raum || 'x' WHERE id = 1;
            COMMIT;
          """),
          "Starte eine Transaktion, hänge den Buchstaben an und schließe sie fest ab.",
          "schule",
          probe=c("""
            SELECT raum FROM klasse WHERE id = 1
          """),
          alt=(c("""
            BEGIN TRANSACTION;
            UPDATE klasse SET raum = raum || 'x' WHERE id = 1;
            COMMIT TRANSACTION;
          """),),
          falsch=(c("""
            BEGIN;
            UPDATE klasse SET raum = raum || 'x' WHERE id = 1;
            ROLLBACK;
          """),),
          extra=(extra("UPDATE klasse SET raum = 'Z99' WHERE id = 1;"),)),
        A("Spalte flur anhängen",
          "Hänge an die Tabelle klasse eine Spalte flur an. Der Typ ist Text. Die vorhandenen Zeilen bleiben.",
          c("""
            ALTER TABLE klasse ADD COLUMN flur TEXT
          """),
          "Nur den Aufbau erweitern. Die Klassen selbst bleiben stehen.",
          "schule",
          probe=c("""
            UPDATE klasse SET flur = 'EG' WHERE id = 1;
            SELECT name, flur FROM klasse WHERE id = 1;
          """),
          alt=(c("""
            ALTER TABLE klasse ADD flur TEXT
          """),),
          falsch=(c("""
            ALTER TABLE fach ADD COLUMN flur TEXT
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
    ],
    "schule",
))

GLOSSARY.append(begriff(
    "Transaktion",
    "Ein Bündel von Änderungen. BEGIN startet, COMMIT behält, ROLLBACK verwirft. Danach ist entweder alles da oder nichts davon.",
    "BEGIN; UPDATE klasse SET raum = raum || 'x' WHERE id = 1; ROLLBACK;",
))
GLOSSARY.append(begriff(
    "ACID",
    "Atomarität, Konsistenz, Isolation und Dauerhaftigkeit. Ansprüche an eine Transaktion: ganz oder gar nicht, Regeln gelten, keine halben Zwischenstände, nach dem Abschluss bleibt es.",
    "Ein COMMIT in der Werkstatt-Datei übersteht das Schließen. Ein ROLLBACK nimmt die Änderung zurück.",
))

LESSONS.append(lektion(
    "l32",
    "Sichten, Indizes und Dialekte",
    6,
    "Gespeicherte Abfragen, Suchhilfen und die Unterschiede zwischen den Produkten.",
    c("""
        Eine Sicht speichert eine Abfrage unter einem Namen. Danach liest man sie wie eine Tabelle. Die Zeilen liegen nicht ein zweites Mal. Ändert sich die Grundtabelle, ändert sich das Ergebnis der Sicht. Eine Sicht ist praktisch für einen Bericht, den man nicht jedes Mal neu aufschreiben will. In SQLite, MySQL und MariaDB heißt das `CREATE VIEW`.

        Ein Index ist eine Suchhilfe. Er ändert das Ergebnis einer Abfrage nicht, er kann sie schneller machen. Typisch legt man ihn auf Spalten, nach denen oft gesucht oder verbunden wird: die Fachnummer in der Note, die Klassennummer beim Schüler. Ein Index kostet Platz und macht Eintragen etwas teurer. In allen drei Produkten heißt das `CREATE INDEX`. Der Name des Index muss in den Aufgaben genau so heißen, wie er vorgegeben ist.

        Den Plan zeigt SQLite mit `EXPLAIN QUERY PLAN`. Dort steht, ob die Abfrage die ganze Tabelle liest oder einen Index nutzen kann. MySQL und MariaDB nehmen dafür `EXPLAIN`. Der Plan kann sich zwischen Versionen unterscheiden. Bewertet wird deshalb das richtige Ergebnis, nicht der Wortlaut eines Plans. Ein falscher Filter wird durch einen Index nicht richtig.

        Die Dialekte weichen an den Rändern ab. SQLite: `INTEGER PRIMARY KEY`, `TEXT`, Anführungszeichen für Texte, Verweise nur wenn sie eingeschaltet sind. MySQL und MariaDB: oft `AUTO_INCREMENT`, `VARCHAR`, Backticks um Namen, InnoDB für Verweise, `GRANT` für Rechte. `LIMIT` und die üblichen Leseabfragen verstehen alle drei. Diese App führt SQLite aus. Schreibweisen der anderen beiden stehen in der Erklärung, damit man sie erkennt und hier nicht einsetzt.
    """),
    c("""
        CREATE VIEW klasse_namen AS
        SELECT id, name
        FROM klasse;

        EXPLAIN QUERY PLAN
        SELECT name
        FROM klasse_namen
        WHERE id = 1;
    """),
    "Sichten und Indizes gibt es in SQLite, MySQL und MariaDB. Den Plan zeigt SQLite mit EXPLAIN QUERY PLAN, MySQL und MariaDB mit EXPLAIN. AUTO_INCREMENT, VARCHAR und GRANT gehören nicht zu SQLite.",
    [
        Q("Was speichert eine Sicht?",
          ["Eine Kopie aller Zeilen", "Eine Abfrage unter einem Namen", "Einen Benutzer", "Nur den Index"],
          1, "Die Zeilen bleiben in der Grundtabelle. Die Sicht liest sie neu."),
        Q("Was ändert ein Index am Ergebnis?",
          ["Er sortiert die Zeilen um", "Nichts. Er kann nur die Suche beschleunigen", "Er löscht doppelte Werte", "Er macht aus einer Tabelle eine Sicht"],
          1, "Dieselbe Abfrage, oft schneller. Falsche Bedingungen bleiben falsch."),
        Q("Wie zeigt SQLite den Plan einer Abfrage?",
          ["GRANT", "EXPLAIN QUERY PLAN", "AUTO_INCREMENT", "Nur mit einem Zeichnungsprogramm"],
          1, "MySQL und MariaDB nutzen EXPLAIN. SQLite nutzt EXPLAIN QUERY PLAN."),
        Q("Welche Schreibweise gehört zu MySQL und MariaDB, nicht in diese App?",
          ["INTEGER PRIMARY KEY und TEXT", "AUTO_INCREMENT und oft VARCHAR", "BEGIN und COMMIT", "Eine Sicht"],
          1, "Hier bleiben ganze Zahl und Text bei INTEGER und TEXT."),
    ],
    [
        A("Sicht auf die Klassen",
          "Speichere eine Sicht namens klasse_namen. Sie liefert Nummer und Name jeder Klasse. Spalten der Sicht: id, name.",
          c("""
            CREATE VIEW klasse_namen AS
            SELECT id, name
            FROM klasse
          """),
          "Die Sicht heißt genau klasse_namen und liest die Klassen.",
          "schule",
          probe=c("""
            SELECT name FROM klasse_namen ORDER BY id
          """),
          alt=(c("""
            CREATE VIEW klasse_namen AS
            SELECT klasse.id, klasse.name
            FROM klasse
          """),),
          falsch=(c("""
            CREATE VIEW klasse_namen AS
            SELECT id, raum AS name
            FROM klasse
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Index auf die Fachnummer",
          "Leg einen Index namens idx_note_fach auf die Spalte fach_id der Noten.",
          c("""
            CREATE INDEX idx_note_fach ON note (fach_id)
          """),
          "Der Name ist idx_note_fach, die Tabelle ist die Note, die Spalte die Fachnummer.",
          "schule",
          probe=c("""
            SELECT name, tbl_name, (SELECT COUNT(*) FROM note) AS zahl
            FROM sqlite_master
            WHERE type = 'index' AND name = 'idx_note_fach'
          """),
          alt=(c("""
            CREATE INDEX idx_note_fach ON note(fach_id)
          """),),
          falsch=(c("""
            CREATE INDEX idx_note_fach ON schueler (klasse_id)
          """),),
          extra=(extra("INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (11, 1, 3, 4);"),)),
        A("Sicht auf die Schülernamen",
          "Speichere eine Sicht namens schueler_kurz. Sie liefert Nummer, Vorname und Nachname. Spalten: id, vorname, nachname.",
          c("""
            CREATE VIEW schueler_kurz AS
            SELECT id, vorname, nachname
            FROM schueler
          """),
          "Die Sicht heißt schueler_kurz und enthält keine Klassennummer.",
          "schule",
          probe=c("""
            SELECT vorname, nachname FROM schueler_kurz WHERE id = 1
          """),
          falsch=(c("""
            CREATE VIEW schueler_kurz AS
            SELECT id, vorname
            FROM schueler
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Nur die 7a",
          "Vorname und Nachname der Schüler in der Klasse 7a. Spalten: vorname, nachname.",
          c("""
            SELECT s.vorname, s.nachname
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
            WHERE k.name = '7a'
          """),
          "Ein Index macht die Grenze nicht überflüssig. Die Klasse muss 7a sein.",
          "schule",
          alt=(c("""
            SELECT vorname, nachname
            FROM schueler
            WHERE klasse_id = 1
          """),),
          falsch=(c("""
            SELECT vorname, nachname
            FROM schueler
            WHERE klasse_id = 2
          """),),
          extra=(extra("UPDATE schueler SET vorname = 'Lea' WHERE id = 1;"),)),
        A("Index auf die Klassennummer",
          "Leg einen Index namens idx_schueler_klasse auf die Spalte klasse_id der Schüler.",
          c("""
            CREATE INDEX idx_schueler_klasse ON schueler (klasse_id)
          """),
          "Der Name ist idx_schueler_klasse, die Tabelle ist der Schüler.",
          "schule",
          probe=c("""
            SELECT name, tbl_name, (SELECT COUNT(*) FROM schueler) AS zahl
            FROM sqlite_master
            WHERE type = 'index' AND name = 'idx_schueler_klasse'
          """),
          falsch=(c("""
            CREATE INDEX idx_schueler_klasse ON note (fach_id)
          """),),
          extra=(extra("INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt) VALUES (8, 'Pia', 'Kurz', 1, '2012-02-02');"),)),
        A("Sicht auf die Punkte",
          "Speichere eine Sicht namens noten_punkte. Sie liefert Nummer und Punkte jeder Note. Spalten: id, punkte.",
          c("""
            CREATE VIEW noten_punkte AS
            SELECT id, punkte
            FROM note
          """),
          "Die Sicht heißt noten_punkte.",
          "schule",
          probe=c("""
            SELECT punkte FROM noten_punkte WHERE id = 1
          """),
          alt=(c("""
            CREATE VIEW noten_punkte AS
            SELECT note.id, note.punkte
            FROM note
          """),),
          falsch=(c("""
            CREATE VIEW noten_punkte AS
            SELECT id, fach_id AS punkte
            FROM note
          """),),
          extra=(extra("UPDATE note SET punkte = 3 WHERE id = 1;"),)),
        A("Klassen nach Namen",
          "Name und Raum jeder Klasse. Spalten: name, raum. Die Namen stehen von A nach Z.",
          c("""
            SELECT name, raum
            FROM klasse
            ORDER BY name
          """),
          "Zuerst der Name, der im Alphabet vorn liegt.",
          "schule",
          alt=(c("""
            SELECT name, raum
            FROM klasse
            ORDER BY name ASC
          """),),
          falsch=(c("""
            SELECT name, raum
            FROM klasse
            ORDER BY id DESC
          """),),
          extra=(extra("UPDATE klasse SET name = '9z' WHERE id = 1;"),)),
        A("Tabelle im SQLite-Dialekt",
          "Leg die Tabelle dialekt_art an, noch ohne eigene Zeile. id ist eine ganze Zahl und der Schlüssel. titel ist Text und Pflicht. Nimm die Schreibweise dieser App, keine laufende Nummer aus MySQL.",
          c("""
            CREATE TABLE dialekt_art (
              id INTEGER PRIMARY KEY,
              titel TEXT NOT NULL
            );
          """),
          "Ganze Zahl als Schlüssel, Text als Pflicht. So macht es SQLite in dieser App.",
          "schule",
          probe=c("""
            INSERT INTO dialekt_art (id, titel) VALUES (1, 'Einstieg');
            SELECT id, titel FROM dialekt_art;
          """),
          alt=(c("""
            CREATE TABLE dialekt_art (
              id INTEGER,
              titel TEXT NOT NULL,
              PRIMARY KEY (id)
            );
          """),),
          falsch=(c("""
            CREATE TABLE dialekt_art (
              id INTEGER PRIMARY KEY,
              name TEXT NOT NULL
            );
          """),),
          extra=(T("schule", c("""
            INSERT INTO dialekt_art (id, titel) VALUES (1, 'Vertiefung');
            SELECT id, titel FROM dialekt_art;
          """)),)),
    ],
    "schule",
))

GLOSSARY.extend([
    begriff(
        "Sicht",
        "Eine gespeicherte Abfrage. Man liest sie wie eine Tabelle. Die Zeilen bleiben in der Grundtabelle.",
        "CREATE VIEW klasse_namen AS SELECT id, name FROM klasse",
    ),
    begriff(
        "Index",
        "Eine Suchhilfe auf einer Spalte. Das Ergebnis bleibt gleich, die Suche kann schneller werden.",
        "CREATE INDEX idx_note_fach ON note (fach_id)",
    ),
    begriff(
        "Ausführungsplan",
        "Wie das System eine Abfrage ausführt. SQLite zeigt ihn mit EXPLAIN QUERY PLAN, MySQL und MariaDB mit EXPLAIN.",
        "EXPLAIN QUERY PLAN SELECT name FROM klasse WHERE id = 1",
    ),
    begriff(
        "Dialekt",
        "Dieselbe Sprache, andere Schreibweisen. Diese App spricht SQLite. AUTO_INCREMENT, VARCHAR und GRANT gehören zu MySQL und MariaDB.",
        "Hier: INTEGER PRIMARY KEY und TEXT. Dort oft: AUTO_INCREMENT und VARCHAR.",
    ),
])
