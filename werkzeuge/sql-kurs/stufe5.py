# Stufe 5 – Projekte (l21–l24)
from baukasten import c, Q, A, T, lektion, begriff

LESSONS = []
GLOSSARY = []

LESSONS.append(lektion(
    "l21",
    "Projekt Schule",
    5,
    "Ein kurzer Bericht über Klassen, Schüler und Noten.",
    c("""
        Die Datenbank schule ist eine kleine Schule. klasse speichert Name und Raum. schueler speichert Vorname, Nachname, Geburtstag und die Klasse. Bei Noel ist die Klasse leer, er gehört zu keiner Klasse. fach speichert Mathe, Deutsch und Sport. note speichert die Punkte eines Schülers in einem Fach. Jede Note zeigt auf einen Schüler und ein Fach.

        Der Bericht beantwortet, wer in welcher Klasse sitzt, wie der Schnitt je Fach ausfällt, welche Noten die 7a hat, wer in Mathe vorn liegt, wie viele Noten jede Klasse hat und wo die beste Punktzahl eines Fachs liegt. Danach kommen zwei Änderungen: die Klasse 9c wird angelegt, und Noel wechselt in die 8a.

        Lesen, Filtern und Verbinden gehören zusammen. JOIN liefert nur Zeilen, die auf beiden Seiten einen Partner haben. Schüler mit Klasse verbunden heißt: Noel fehlt. LEFT JOIN behält die linke Tabelle. Auf der rechten Seite steht dann NULL, ein leeres Feld. WHERE grenzt ein, zum Beispiel auf den Klassennamen 7a.

        GROUP BY fasst Zeilen zusammen. AVG liefert den Durchschnitt als Kommazahl. Für eine ganze Zahl rundest du: ROUND macht aus 9,5 die 10, aus 10,2 die 10 und aus 12,666… die 13. CAST(ROUND(AVG(punkte)) AS INTEGER) speichert das als ganze Zahl. Gruppiere nach dem Fach, sonst landen alle Noten in einem Topf. COUNT(note.id) zählt nur echte Noten. COUNT(*) zählt auch eine leere Zeile mit. Noel hat keine Note und keine Klasse und kommt in der Klassenliste nicht vor.

        INSERT legt eine Zeile an. Die Nummer schreibst du selbst in id. UPDATE ändert bestehende Zeilen, aber nur dort, wo WHERE greift. Ohne diese Grenze würdest du jeden Schüler ändern. Die Prüfung liest danach die Tabelle mit einer eigenen Abfrage und vergleicht diese Liste. Dein INSERT oder UPDATE muss selbst keine Zeilen ausgeben.

        Das Beispiel listet die vorhandenen Noten der 8a: Vorname, Fach und Punkte. Dieselbe Form brauchst du für andere Klassen, nur der Name in WHERE wechselt.
    """),
    c("""
        SELECT s.vorname, f.name AS fach, n.punkte
        FROM schueler s
        JOIN klasse k ON k.id = s.klasse_id
        JOIN note n ON n.schueler_id = s.id
        JOIN fach f ON f.id = n.fach_id
        WHERE k.name = '8a'
        ORDER BY s.vorname, f.name
    """),
    "Neue Nummern schreibst du selbst in die id. In MySQL und MariaDB macht das oft AUTO_INCREMENT, das brauchst du hier nicht.",
    [
        Q("Warum fehlt Noel, wenn Schüler und Klasse innen verbunden werden?",
          ["Sein Nachname ist leer", "Seine Klasse ist leer, die innere Verbindung braucht auf beiden Seiten einen Partner", "Er hat zu viele Noten", "Die 8a ist voll"],
          1, "JOIN lässt Zeilen weg, deren Klasse leer ist."),
        Q("Was wird aus einem Schnitt von 9,5, wenn du auf eine ganze Zahl rundest?",
          ["9", "10", "9,5", "0"],
          1, "ROUND hebt 9,5 auf 10, Abschneiden würde bei 9 bleiben."),
        Q("Was zählt die Anzahl der Noten je Klasse richtig, wenn eine Zeile keine Note trägt?",
          ["jede Schülerzeile", "nur die echten Noten, die leere Zeile nicht", "die Räume", "die Fächer der ganzen Schule"],
          1, "COUNT auf die Note bleibt 0, wenn keine Note da ist. COUNT(*) würde die leere Zeile mitzählen."),
        Q("Was passiert bei einem UPDATE ohne eingrenzende Bedingung?",
          ["Es ändert nur die erste Zeile", "Es ändert jede Zeile der Tabelle", "Es legt eine Zeile an", "Es liest nur"],
          1, "Ohne WHERE trifft UPDATE alle Zeilen."),
    ],
    [
        A("Schüler mit Klasse",
          "Vorname und Klassenname aller Schüler, die eine Klasse haben. Spalten: vorname, klassenname.",
          c("""
            SELECT s.vorname, k.name AS klassenname
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
          """),
          "Nur Schüler mit eingetragener Klasse. Der Klassenname steht bei der Klasse.",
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
          """),)),
        A("Schnitt je Fach",
          "Durchschnitt der Punkte je Fachname, gerundet auf eine ganze Zahl. Spalten: fach, schnitt.",
          c("""
            SELECT f.name AS fach, CAST(ROUND(AVG(n.punkte)) AS INTEGER) AS schnitt
            FROM fach f
            JOIN note n ON n.fach_id = f.id
            GROUP BY f.id, f.name
          """),
          "Je Fach die Punkte mitteln und auf eine ganze Zahl runden.",
          "schule",
          alt=(c("""
            SELECT fach.name AS fach, ROUND(AVG(note.punkte)) AS schnitt
            FROM note
            JOIN fach ON fach.id = note.fach_id
            GROUP BY fach.id, fach.name
          """),),
          falsch=(c("""
            SELECT f.name AS fach, SUM(n.punkte) AS schnitt
            FROM fach f
            JOIN note n ON n.fach_id = f.id
            GROUP BY f.id, f.name
          """),)),
        A("Noten der 7a",
          "Schüler der Klasse 7a mit ihren Noten. Spalten: vorname, fachname, punkte. Nur Zeilen, in denen eine Note vorhanden ist.",
          c("""
            SELECT s.vorname, f.name AS fachname, n.punkte
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
            JOIN note n ON n.schueler_id = s.id
            JOIN fach f ON f.id = n.fach_id
            WHERE k.name = '7a'
          """),
          "Nur die Klasse 7a, und nur Zeilen, in denen wirklich eine Note steht.",
          "schule",
          alt=(c("""
            SELECT s.vorname, f.name AS fachname, n.punkte
            FROM note n
            JOIN schueler s ON s.id = n.schueler_id
            JOIN fach f ON f.id = n.fach_id
            JOIN klasse k ON k.id = s.klasse_id
            WHERE k.name = '7a'
          """),),
          falsch=(c("""
            SELECT s.vorname, f.name AS fachname, n.punkte
            FROM schueler s
            JOIN klasse k ON k.id = s.klasse_id
            JOIN note n ON n.schueler_id = s.id
            JOIN fach f ON f.id = n.fach_id
            WHERE k.name = '7b'
          """),)),
        A("Beste Mathe-Note",
          "Der Schüler mit den meisten Punkten in Mathe. Spalten: vorname, punkte. Wenn mehrere gleichauf sind, zeige alle.",
          c("""
            SELECT s.vorname, n.punkte
            FROM schueler s
            JOIN note n ON n.schueler_id = s.id
            JOIN fach f ON f.id = n.fach_id
            WHERE f.name = 'Mathe'
              AND n.punkte = (
                SELECT MAX(n2.punkte)
                FROM note n2
                JOIN fach f2 ON f2.id = n2.fach_id
                WHERE f2.name = 'Mathe'
              )
          """),
          "Vergleiche mit dem höchsten Punktwert in Mathe. Trag keinen festen Wert ein.",
          "schule",
          alt=(c("""
            SELECT s.vorname, n.punkte
            FROM note n
            JOIN schueler s ON s.id = n.schueler_id
            JOIN fach f ON f.id = n.fach_id
            JOIN (
                SELECT MAX(n2.punkte) AS spitze
                FROM note n2
                JOIN fach f2 ON f2.id = n2.fach_id
                WHERE f2.name = 'Mathe'
            ) m ON m.spitze = n.punkte
            WHERE f.name = 'Mathe'
          """),),
          falsch=(c("""
            SELECT s.vorname, n.punkte
            FROM schueler s
            JOIN note n ON n.schueler_id = s.id
            JOIN fach f ON f.id = n.fach_id
            WHERE f.name = 'Mathe'
              AND n.punkte = (
                SELECT MIN(n2.punkte)
                FROM note n2
                JOIN fach f2 ON f2.id = n2.fach_id
                WHERE f2.name = 'Mathe'
              )
          """),),
          extra=(T("schule\nINSERT INTO note (id, schueler_id, fach_id, punkte) VALUES (11, 7, 1, 18);"),)),
        A("Noten je Klasse",
          "Anzahl der Noten je Klassenname. Spalten: klasse, anzahl. Noel hat keine Klasse und keine Note, er kommt nicht vor.",
          c("""
            SELECT k.name AS klasse, COUNT(n.id) AS anzahl
            FROM klasse k
            JOIN schueler s ON s.klasse_id = k.id
            JOIN note n ON n.schueler_id = s.id
            GROUP BY k.id, k.name
          """),
          "Zähle die Noten der Schüler in der Klasse, nicht die Schüler selbst.",
          "schule",
          alt=(c("""
            SELECT k.name AS klasse, COUNT(*) AS anzahl
            FROM note n
            JOIN schueler s ON s.id = n.schueler_id
            JOIN klasse k ON k.id = s.klasse_id
            GROUP BY k.id, k.name
          """),),
          falsch=(c("""
            SELECT k.name AS klasse, COUNT(s.id) AS anzahl
            FROM klasse k
            JOIN schueler s ON s.klasse_id = k.id
            GROUP BY k.id, k.name
          """),)),
        A("Klasse 9c anlegen",
          "Lege die Klasse mit der Nummer 4 an. Name: 9c. Raum: R30.",
          c("""
            INSERT INTO klasse (id, name, raum) VALUES (4, '9c', 'R30')
          """),
          "Eine neue Klassenzeile mit Nummer 4, dem Namen 9c und dem Raum R30.",
          "schule",
          probe="SELECT id, name, raum FROM klasse ORDER BY id",
          alt=(c("""
            INSERT INTO klasse (raum, name, id) VALUES ('R30', '9c', 4)
          """),),
          falsch=(c("""
            INSERT INTO klasse (id, name, raum) VALUES (4, '9c', 'R31')
          """),)),
        A("Noel in die 8a",
          "Noel kommt in die 8a. Seine klasse_id wird 3.",
          c("""
            UPDATE schueler SET klasse_id = 3 WHERE vorname = 'Noel'
          """),
          "Nur bei Noel die Klassennummer auf 3 setzen.",
          "schule",
          probe="SELECT id, vorname, klasse_id FROM schueler ORDER BY id",
          alt=(c("""
            UPDATE schueler SET klasse_id = 3 WHERE id = 7
          """),),
          falsch=(c("""
            UPDATE schueler SET klasse_id = 3
          """),)),
        A("Beste Punktzahl je Fach",
          "Alle Fächer und die beste Punktzahl. Spalten: fach, beste.",
          c("""
            SELECT f.name AS fach, MAX(n.punkte) AS beste
            FROM fach f
            JOIN note n ON n.fach_id = f.id
            GROUP BY f.id, f.name
          """),
          "Je Fach die höchste Punktzahl, jedes Fach einmal.",
          "schule",
          alt=(c("""
            SELECT f.name AS fach, (
                SELECT MAX(n.punkte) FROM note n WHERE n.fach_id = f.id
            ) AS beste
            FROM fach f
          """),),
          falsch=(c("""
            SELECT f.name AS fach, MIN(n.punkte) AS beste
            FROM fach f
            JOIN note n ON n.fach_id = f.id
            GROUP BY f.id, f.name
          """),)),
    ],
    "schule",
))

LESSONS.append(lektion(
    "l22",
    "Projekt Bibliothek",
    5,
    "Ein Bericht über Bücher, Autoren und Ausleihen.",
    c("""
        Die Datenbank bibliothek speichert Autoren, Bücher und Ausleihen. Ein Buch hat Titel, Erscheinungsjahr, Seitenzahl und einen Autor. Beim Buch „Ohne Namen“ ist der Autor leer. Eine Ausleihe gehört zu einem Buch und einem Leser. von ist der Start, bis ist die Rückgabe. Ist bis leer, ist das Buch noch nicht zurück.

        Der Bericht beantwortet: Welche Bücher haben einen eingetragenen Autor, welche nicht, welche Ausleihen sind noch offen, wie oft wurde jedes Buch ausgeliehen, wie viele Bücher hat jeder Leser noch nicht zurückgegeben, und wie viele Seiten stehen bei jedem Autor? Danach trägst du eine neue Ausleihe ein und listest die Bücher ab 2018, die neuesten zuerst.

        JOIN von Buch und Autor wirft „Ohne Namen“ weg, weil kein Autor dazu passt. Bücher ohne Autor filterst du mit autor_id IS NULL. Offene Ausleihen filterst du über das leere Rückgabedatum: bis IS NULL. Wer schon zurückgegeben hat, hat in bis ein Datum stehen.

        Jedes Buch soll in der Ausleihzählung bleiben, auch wenn es nie verliehen wurde. Dafür steht das Buch links, die Ausleihe wird mit LEFT JOIN angehängt. COUNT(ausleihe.id) zählt nur Zeilen, in denen wirklich eine Ausleihe hängt. Salz und „Ohne Namen“ ergeben 0. COUNT(*) wäre falsch: die leere Zeile der linken Verbindung zählt dann als 1. Dieselbe Falle gibt es bei den Lesern. Mira hat nur abgeschlossene Ausleihen und soll mit 0 offen in der Liste bleiben. Filterst du die offenen Ausleihen vorher weg, fehlt Mira.

        Die Seitensumme je Autor ist SUM der Seiten, gruppiert nach dem Autor. Das Buch ohne Autor hat dort keinen Platz. Die Jahresliste filtert ab 2018, das Jahr 2018 gehört dazu, und sortiert absteigend. Die Reihenfolge der Antwort ist nicht die Reihenfolge, in der die Bücher eingetragen wurden. Ohne ORDER BY ist die Liste falsch, auch wenn dieselben Titel dastehen.

        Das Beispiel zeigt die offenen Ausleihen mit Leser und Titel. Zurückgegebene Bücher kommen darin nicht vor.
    """),
    c("""
        SELECT ausleihe.leser, buch.titel
        FROM ausleihe
        JOIN buch ON buch.id = ausleihe.buch_id
        WHERE ausleihe.bis IS NULL
    """),
    "IS NULL für ein leeres Feld schreibst du in MySQL genauso. Texte verbindest du dort mit CONCAT, in SQLite mit ||.",
    [
        Q("Warum fehlt „Ohne Namen“, wenn das Buch innen mit dem Autor verbunden wird?",
          ["Der Titel ist zu kurz", "Es ist kein Autor eingetragen, die innere Verbindung braucht einen Partner", "Das Buch ist zu alt", "Die Seitenzahl fehlt"],
          1, "JOIN lässt das Buch weg, dessen Autor leer ist."),
        Q("Salz wurde nie ausgeliehen. Welche Anzahl ist in der vollständigen Bücherliste richtig?",
          ["1, weil das Buch eine Zeile hat", "0, weil keine Ausleihe dazu gehört", "die Seitenzahl", "das Erscheinungsjahr"],
          1, "Gezählt werden die echten Ausleihen. Eine leere Partnerzeile ist keine Ausleihe."),
        Q("Wann ist eine Ausleihe offen?",
          ["Wenn das Rückgabedatum leer ist", "Wenn der Titel ein Leerzeichen hat", "Wenn das Buch vor 2018 erschien", "Wenn der Leser schon einmal ausgeliehen hat"],
          0, "bis bleibt leer, solange das Buch nicht zurück ist."),
        Q("Was verlangt die Liste der Bücher ab 2018 zusätzlich zu den richtigen Zeilen?",
          ["eine feste Anzahl", "die neuesten Jahre oben", "nur Autoren mit drei Büchern", "die gelöschten Bücher"],
          1, "Die Reihenfolge zählt. Oben steht das größte Jahr."),
    ],
    [
        A("Bücher mit Autor",
          "Titel, Autorname und Seitenzahl der Bücher, deren Autor eingetragen ist. Spalten: titel, autor, seiten.",
          c("""
            SELECT b.titel, a.name AS autor, b.seiten
            FROM buch b
            JOIN autor a ON a.id = b.autor_id
          """),
          "Nur Bücher, deren Autor eingetragen ist. Das Buch ohne Autor fällt weg.",
          "bibliothek",
          alt=(c("""
            SELECT buch.titel, autor.name AS autor, buch.seiten
            FROM autor
            JOIN buch ON buch.autor_id = autor.id
          """),),
          falsch=(c("""
            SELECT b.titel, a.name AS autor, b.seiten
            FROM buch b
            LEFT JOIN autor a ON a.id = b.autor_id
          """),)),
        A("Bücher ohne Autor",
          "Bücher, bei denen kein Autor eingetragen ist. Spalte: titel.",
          c("""
            SELECT titel
            FROM buch
            WHERE autor_id IS NULL
          """),
          "Nur Bücher, bei denen der Autor leer ist.",
          "bibliothek",
          alt=(c("""
            SELECT b.titel
            FROM buch b
            LEFT JOIN autor a ON a.id = b.autor_id
            WHERE a.id IS NULL
          """),),
          falsch=(c("""
            SELECT titel
            FROM buch
            WHERE autor_id IS NOT NULL
          """),),
          extra=(T("bibliothek\nINSERT INTO buch (id, titel, autor_id, jahr, seiten) VALUES (7, 'Nebel', NULL, 2022, 80);"),)),
        A("Offene Ausleihen",
          "Offene Ausleihen: Leser und Titel der Bücher, die noch nicht zurückgegeben wurden. Spalten: leser, titel.",
          c("""
            SELECT a.leser, b.titel
            FROM ausleihe a
            JOIN buch b ON b.id = a.buch_id
            WHERE a.bis IS NULL
          """),
          "Eine Ausleihe ist offen, wenn das Rückgabedatum leer ist.",
          "bibliothek",
          alt=(c("""
            SELECT ausleihe.leser, buch.titel
            FROM buch
            JOIN ausleihe ON ausleihe.buch_id = buch.id AND ausleihe.bis IS NULL
          """),),
          falsch=(c("""
            SELECT a.leser, b.titel
            FROM ausleihe a
            JOIN buch b ON b.id = a.buch_id
            WHERE a.bis IS NOT NULL
          """),)),
        A("Ausleihen je Buch",
          "Wie oft jedes Buch ausgeliehen wurde. Spalten: titel, anzahl. Auch Bücher ohne Ausleihe gehören dazu, ihre Anzahl ist 0.",
          c("""
            SELECT b.titel, COUNT(a.id) AS anzahl
            FROM buch b
            LEFT JOIN ausleihe a ON a.buch_id = b.id
            GROUP BY b.id, b.titel
          """),
          "Jedes Buch bleibt in der Liste. Zähle nur echte Ausleihen, eine leere Bücherzeile zählt nicht mit.",
          "bibliothek",
          alt=(c("""
            SELECT b.titel, (
                SELECT COUNT(a.id) FROM ausleihe a WHERE a.buch_id = b.id
            ) AS anzahl
            FROM buch b
          """),),
          falsch=(c("""
            SELECT b.titel, COUNT(a.id) AS anzahl
            FROM buch b
            JOIN ausleihe a ON a.buch_id = b.id
            GROUP BY b.id, b.titel
          """),)),
        A("Offen je Leser",
          "Leser und wie viele Bücher sie noch nicht zurückgegeben haben. Spalten: leser, offen. Alle Leser sollen vorkommen. Wer schon alles zurückgegeben hat, steht mit 0 da.",
          c("""
            SELECT leser, COUNT(CASE WHEN bis IS NULL THEN 1 END) AS offen
            FROM ausleihe
            GROUP BY leser
          """),
          "Mira hat keine offene Ausleihe und bleibt trotzdem mit 0 in der Liste.",
          "bibliothek",
          alt=(c("""
            SELECT leser, SUM(CASE WHEN bis IS NULL THEN 1 ELSE 0 END) AS offen
            FROM ausleihe
            GROUP BY leser
          """),),
          falsch=(c("""
            SELECT leser, COUNT(id) AS offen
            FROM ausleihe
            WHERE bis IS NULL
            GROUP BY leser
          """),)),
        A("Seiten je Autor",
          "Je Autor die Summe der Seiten seiner Bücher. Spalten: autor, seiten.",
          c("""
            SELECT a.name AS autor, SUM(b.seiten) AS seiten
            FROM autor a
            JOIN buch b ON b.autor_id = a.id
            GROUP BY a.id, a.name
          """),
          "Die Seiten aller Bücher eines Autors zusammenzählen. Bücher ohne Autor gehören nicht dazu.",
          "bibliothek",
          alt=(c("""
            SELECT a.name AS autor, (
                SELECT SUM(b.seiten) FROM buch b WHERE b.autor_id = a.id
            ) AS seiten
            FROM autor a
          """),),
          falsch=(c("""
            SELECT a.name AS autor, COUNT(b.id) AS seiten
            FROM autor a
            JOIN buch b ON b.autor_id = a.id
            GROUP BY a.id, a.name
          """),)),
        A("Ausleihe für Nora",
          "Trage eine neue Ausleihe mit der Nummer 6 ein. Das Buch Salz hat die Nummer 4. Leserin ist Nora, Beginn ist 2024-06-01, zurückgegeben ist noch nichts.",
          c("""
            INSERT INTO ausleihe (id, buch_id, leser, von, bis)
            VALUES (6, 4, 'Nora', '2024-06-01', NULL)
          """),
          "Neue Zeile: Nummer 6, Buch 4, Leserin Nora, Beginn 2024-06-01, Rückgabe bleibt leer.",
          "bibliothek",
          probe="SELECT id, leser, buch_id FROM ausleihe ORDER BY id",
          alt=(c("""
            INSERT INTO ausleihe (id, buch_id, leser, von)
            VALUES (6, 4, 'Nora', '2024-06-01')
          """),),
          falsch=(c("""
            INSERT INTO ausleihe (id, buch_id, leser, von, bis)
            VALUES (6, 1, 'Nora', '2024-06-01', NULL)
          """),)),
        A("Bücher ab 2018",
          "Bücher ab 2018, mit Titel und Jahr. Spalten: titel, jahr. Das neueste Jahr steht zuerst.",
          c("""
            SELECT titel, jahr
            FROM buch
            WHERE jahr >= 2018
            ORDER BY jahr DESC
          """),
          "Das Jahr 2018 gehört dazu. Sortiere so, dass das größte Jahr oben steht.",
          "bibliothek",
          alt=(c("""
            SELECT b.titel, b.jahr
            FROM buch b
            WHERE b.jahr > 2017
            ORDER BY b.jahr DESC
          """),),
          falsch=(c("""
            SELECT titel, jahr
            FROM buch
            WHERE jahr >= 2018
            ORDER BY jahr
          """),)),
    ],
    "bibliothek",
))

LESSONS.append(lektion(
    "l23",
    "Projekt Shop",
    5,
    "Ein Bericht über Kunden, Artikel und den Umsatz.",
    c("""
        Die Datenbank shop ist ein kleiner Versand. kunde speichert Name und Stadt. Jonas Vogel aus Herford hat keine Bestellung. artikel speichert Name, Preis und Lagerbestand. Preise sind ganze Euro, keine Cent. bestellung speichert, welcher Kunde an welchem Tag bestellt hat. position ist eine Zeile davon: welcher Artikel und welche Menge.

        Der Bericht ist die Kasse. Er zeigt jede Bestellzeile mit Kunde, Datum, Artikel, Menge und Preis. Der Umsatz einer Zeile ist Menge mal Preis. Daraus werden der Umsatz je Bestellung, je Kunde und je Stadt, die verkaufte Menge je Artikel und die Artikel, deren Lager die verkaufte Menge nicht deckt. Danach legst du den Artikel Mappe an und setzt das Lager der Lampe auf 6.

        Kunde, Bestellung, Position und Artikel hängen über mehrere Verbindungen aneinander. Jonas hat keine Bestellung. JOIN lässt ihn weg. Sollen alle Kunden und alle Städte in der Liste bleiben, brauchst du LEFT JOIN, und die leere Summe wird mit COALESCE zu 0. Sonst fehlt Jonas, oder bei ihm steht NULL statt 0. Herford hat nur diesen Kunden, darum ist der Umsatz der Stadt 0.

        GROUP BY bildet die Gruppen: eine Bestellung, ein Kunde, eine Stadt oder ein Artikel. SUM(menge * preis) ist der Umsatz, SUM(menge) die Stückzahl. Welche Artikel weniger auf Lager haben, als verkauft wurde, filterst du nach dem Zusammenzählen. Dafür ist HAVING da, oder ein Vergleich mit einer Unterabfrage. WHERE sieht die Summe noch nicht, weil sie erst mit GROUP BY entsteht. In den Ausgangsdaten trifft das auf die Lampe zu: Lager 0, einmal verkauft. Die Prüfung kann das Lager eines weiteren Artikels senken. Den Artikelnamen darfst du darum nicht fest eintragen.

        INSERT legt den neuen Artikel mit einer eigenen Nummer an. UPDATE setzt das Lager. Die Bedingung muss die Lampe treffen und die anderen Artikel in Ruhe lassen. Die Prüfung liest danach die Artikelliste.

        Das Beispiel rechnet den Umsatz je Artikel aus Menge mal Preis. Artikel ohne Verkauf kämen darin nicht vor. In den Aufgaben zur Menge und zum Kunden soll so eine Zeile mit 0 stehen bleiben.
    """),
    c("""
        SELECT a.name AS artikel, SUM(p.menge * a.preis) AS umsatz
        FROM artikel a
        JOIN position p ON p.artikel_id = a.id
        GROUP BY a.id, a.name
        ORDER BY umsatz DESC, a.name
    """),
    "Menge mal Preis und COALESCE schreibst du in MySQL genauso. Neue Artikelnummern setzt du selbst, ohne AUTO_INCREMENT.",
    [
        Q("Wie entsteht der Umsatz einer Bestellzeile?",
          ["Menge plus Preis", "Menge mal Preis", "nur das Lager", "Preis geteilt durch die Menge"],
          1, "Jede Zeile nimmt ihre Menge und den Preis des Artikels."),
        Q("Jonas hat keine Bestellung. Was soll bei seinem Umsatz stehen?",
          ["er fehlt", "0", "der teuerste Artikel", "seine Stadt als Zahl"],
          1, "Die Kundenliste behält ihn. Die leere Summe wird zu 0."),
        Q("Die Lampe hat Lager 0 und wurde einmal verkauft. Ist das Lager zu klein?",
          ["nein, 0 heißt unendlich", "ja, 0 ist kleiner als 1", "nur wenn der Preis unter 1 liegt", "nur in Herford"],
          1, "Verkauft wurde mehr, als auf Lager liegt."),
        Q("Warum reicht WHERE nicht, um Gruppen nach ihrer Summe auszusieben?",
          ["WHERE kennt die Summe der Gruppe noch nicht", "WHERE darf nur Text vergleichen", "WHERE löscht die Tabelle", "WHERE sortiert schon"],
          0, "Die Summe entsteht erst mit GROUP BY. Danach filtert HAVING."),
    ],
    [
        A("Bestellzeilen",
          "Zu jeder Bestellzeile Kundenname, Datum, Artikelname, Menge und Preis. Spalten: kunde, datum, artikel, menge, preis.",
          c("""
            SELECT k.name AS kunde, b.datum, a.name AS artikel, p.menge, a.preis
            FROM bestellung b
            JOIN kunde k ON k.id = b.kunde_id
            JOIN position p ON p.bestellung_id = b.id
            JOIN artikel a ON a.id = p.artikel_id
          """),
          "Eine Zeile je Position: wer bestellt hat, wann, welcher Artikel, wie viele und zu welchem Preis.",
          "shop",
          alt=(c("""
            SELECT kunde.name AS kunde, bestellung.datum, artikel.name AS artikel, position.menge, artikel.preis
            FROM position
            JOIN bestellung ON bestellung.id = position.bestellung_id
            JOIN kunde ON kunde.id = bestellung.kunde_id
            JOIN artikel ON artikel.id = position.artikel_id
          """),),
          falsch=(c("""
            SELECT k.name AS kunde, b.datum, a.name AS artikel, p.menge, p.menge AS preis
            FROM bestellung b
            JOIN kunde k ON k.id = b.kunde_id
            JOIN position p ON p.bestellung_id = b.id
            JOIN artikel a ON a.id = p.artikel_id
          """),)),
        A("Umsatz je Bestellung",
          "Umsatz je Bestellung. Der Umsatz einer Zeile ist Menge mal Preis. Spalten: bestellung_id, umsatz.",
          c("""
            SELECT b.id AS bestellung_id, SUM(p.menge * a.preis) AS umsatz
            FROM bestellung b
            JOIN position p ON p.bestellung_id = b.id
            JOIN artikel a ON a.id = p.artikel_id
            GROUP BY b.id
          """),
          "Je Bestellung die Zeilen aus Menge mal Preis zusammenzählen.",
          "shop",
          alt=(c("""
            SELECT p.bestellung_id, SUM(p.menge * a.preis) AS umsatz
            FROM position p
            JOIN artikel a ON a.id = p.artikel_id
            GROUP BY p.bestellung_id
          """),),
          falsch=(c("""
            SELECT b.id AS bestellung_id, SUM(p.menge) AS umsatz
            FROM bestellung b
            JOIN position p ON p.bestellung_id = b.id
            GROUP BY b.id
          """),)),
        A("Umsatz je Kunde",
          "Umsatz je Kunde. Spalten: name, umsatz. Jonas hat keine Bestellung und soll mit 0 vorkommen.",
          c("""
            SELECT k.name, COALESCE(SUM(p.menge * a.preis), 0) AS umsatz
            FROM kunde k
            LEFT JOIN bestellung b ON b.kunde_id = k.id
            LEFT JOIN position p ON p.bestellung_id = b.id
            LEFT JOIN artikel a ON a.id = p.artikel_id
            GROUP BY k.id, k.name
          """),
          "Auch Kunden ohne Bestellung bleiben in der Liste. Ihr Umsatz ist 0.",
          "shop",
          alt=(c("""
            SELECT k.name, SUM(COALESCE(p.menge * a.preis, 0)) AS umsatz
            FROM kunde k
            LEFT JOIN bestellung b ON b.kunde_id = k.id
            LEFT JOIN position p ON p.bestellung_id = b.id
            LEFT JOIN artikel a ON a.id = p.artikel_id
            GROUP BY k.id, k.name
          """),),
          falsch=(c("""
            SELECT k.name, SUM(p.menge * a.preis) AS umsatz
            FROM kunde k
            JOIN bestellung b ON b.kunde_id = k.id
            JOIN position p ON p.bestellung_id = b.id
            JOIN artikel a ON a.id = p.artikel_id
            GROUP BY k.id, k.name
          """),)),
        A("Verkaufte Menge",
          "Artikel und verkaufte Menge. Spalten: name, menge. Die Menge ist die Summe der bestellten Stückzahlen. Jeder Artikel bleibt in der Liste, auch mit der Menge 0.",
          c("""
            SELECT a.name, COALESCE(SUM(p.menge), 0) AS menge
            FROM artikel a
            LEFT JOIN position p ON p.artikel_id = a.id
            GROUP BY a.id, a.name
          """),
          "Stückzahlen je Artikel zusammenzählen, nicht die Preise. Kein Artikel darf fehlen.",
          "shop",
          alt=(c("""
            SELECT a.name, (
                SELECT COALESCE(SUM(p.menge), 0)
                FROM position p
                WHERE p.artikel_id = a.id
            ) AS menge
            FROM artikel a
          """),),
          falsch=(c("""
            SELECT name, lager AS menge
            FROM artikel
          """),)),
        A("Lager zu klein",
          "Artikel, deren Lager kleiner ist als die verkaufte Menge. Spalte: name.",
          c("""
            SELECT a.name
            FROM artikel a
            JOIN position p ON p.artikel_id = a.id
            GROUP BY a.id, a.name, a.lager
            HAVING a.lager < SUM(p.menge)
          """),
          "Vergleiche den Lagerbestand mit der verkauften Stückzahl. Nur Artikel, bei denen das Lager kleiner ist.",
          "shop",
          alt=(c("""
            SELECT a.name
            FROM artikel a
            WHERE a.lager < (
                SELECT COALESCE(SUM(p.menge), 0)
                FROM position p
                WHERE p.artikel_id = a.id
            )
          """),),
          falsch=(c("""
            SELECT name
            FROM artikel
            WHERE lager < 10
          """),),
          extra=(T("shop\nUPDATE artikel SET lager = 1 WHERE name = 'Heft';"),)),
        A("Umsatz je Stadt",
          "Umsatz je Stadt. Spalten: stadt, umsatz. Auch eine Stadt ohne Verkauf bleibt mit 0, das ist Herford.",
          c("""
            SELECT k.stadt, COALESCE(SUM(p.menge * a.preis), 0) AS umsatz
            FROM kunde k
            LEFT JOIN bestellung b ON b.kunde_id = k.id
            LEFT JOIN position p ON p.bestellung_id = b.id
            LEFT JOIN artikel a ON a.id = p.artikel_id
            GROUP BY k.stadt
          """),
          "Den Umsatz aller Kunden einer Stadt zusammenzählen. Herford hat keinen Verkauf und steht mit 0 da.",
          "shop",
          alt=(c("""
            SELECT k.stadt, COALESCE(SUM(x.betrag), 0) AS umsatz
            FROM kunde k
            LEFT JOIN (
                SELECT b.kunde_id, p.menge * a.preis AS betrag
                FROM bestellung b
                JOIN position p ON p.bestellung_id = b.id
                JOIN artikel a ON a.id = p.artikel_id
            ) x ON x.kunde_id = k.id
            GROUP BY k.stadt
          """),),
          falsch=(c("""
            SELECT k.stadt, SUM(p.menge * a.preis) AS umsatz
            FROM kunde k
            JOIN bestellung b ON b.kunde_id = k.id
            JOIN position p ON p.bestellung_id = b.id
            JOIN artikel a ON a.id = p.artikel_id
            GROUP BY k.stadt
          """),)),
        A("Artikel Mappe",
          "Lege den Artikel mit der Nummer 5 an. Name: Mappe. Preis: 4 Euro. Lager: 15.",
          c("""
            INSERT INTO artikel (id, name, preis, lager) VALUES (5, 'Mappe', 4, 15)
          """),
          "Neue Artikelzeile: Nummer 5, Name Mappe, Preis 4, Lager 15.",
          "shop",
          probe="SELECT id, name, preis, lager FROM artikel ORDER BY id",
          alt=(c("""
            INSERT INTO artikel (lager, preis, name, id) VALUES (15, 4, 'Mappe', 5)
          """),),
          falsch=(c("""
            INSERT INTO artikel (id, name, preis, lager) VALUES (5, 'Mappe', 4, 0)
          """),)),
        A("Lager der Lampe",
          "Setze das Lager der Lampe auf 6.",
          c("""
            UPDATE artikel SET lager = 6 WHERE name = 'Lampe'
          """),
          "Nur bei der Lampe den Lagerbestand auf 6 ändern.",
          "shop",
          probe="SELECT id, name, lager FROM artikel ORDER BY id",
          alt=(c("""
            UPDATE artikel SET lager = 6 WHERE id = 4
          """),),
          falsch=(c("""
            UPDATE artikel SET lager = 6
          """),)),
    ],
    "shop",
))

LESSONS.append(lektion(
    "l24",
    "Projekt Fußballliga",
    5,
    "Ein Bericht über Spiele, Tore und die Tabelle.",
    c("""
        Die Datenbank fussball ist eine kleine Liga. verein speichert die drei Vereine FC Detmold, SC Bielefeld und TuS Herford mit ihrer Stadt. spieler speichert Name, Verein, Position und Tore. Tim Kraft hat keinen Verein, bei ihm ist der Verein leer. spiel speichert Heim, Gast, die Tore beider Seiten und das Datum. Ein Spiel endet unentschieden: TuS Herford gegen FC Detmold, 0:0.

        Der Bericht zeigt jedes Spiel mit beiden Namen und dem Ergebnis, die Tore und die Punkte je Verein, die Spieler samt Verein, den besten Torschützen und die Vereine, die mindestens einmal verloren haben. Danach trägst du ein weiteres Spiel ein und baust die Tabelle: die meisten Punkte zuerst, bei gleicher Punktzahl der Name von A nach Z.

        Tore und Punkte eines Vereins stehen nicht fertig in der Vereinstabelle. Die Spalte tore beim Spieler ist eine andere Zahl und gehört nicht in diese Rechnung. Ein Verein ist mal Heim und mal Gast. Als Heim zählen heim_tore, als Gast gast_tore. Beide Richtungen hängst du mit UNION ALL untereinander und summierst je Verein. UNION ohne ALL wirft gleiche Paare weg. In diesen Spielen kollidiert das zufällig nicht. Richtig bleibt UNION ALL, weil jedes Spiel zählen muss, auch wenn Torzahl und Verein schon einmal vorkamen.

        Punkte nach derselben Aufteilung. Ein Sieg gibt 3, ein Unentschieden 1, eine Niederlage 0. Mehr Tore als der Gegner ist ein Sieg, gleich viele Tore sind ein Unentschieden, weniger ist eine Niederlage. Das 0:0 gibt beiden Vereinen einen Punkt. CASE bildet aus dem Vergleich die 3, die 1 oder die 0. Die Tabelle sortierst du mit ORDER BY punkte DESC, verein. Zwei Vereine können gleich viele Punkte haben. Der Name macht die Reihenfolge fest. Ohne Sortierung bleibt die Einfügereihenfolge der Vereine, und die ist nicht die Tabelle.

        Spieler und Verein verbindest du von links, vom Spieler aus. Tim bleibt dann stehen, der Vereinsname ist NULL. JOIN würde ihn streichen. Der beste Torschütze ist die Zeile mit der höchsten Torzahl, nicht eine fest eingetragene Zahl. Die Prüfung setzt einen weiteren Spieler mit mehr Toren ein. Vereine mit einer Niederlage suchst du in beiden Richtungen: zu Hause und auswärts. Jeder Name nur einmal.

        Das Beispiel zeigt je Spiel, wie viele Punkte der Heimverein daraus mitnimmt. Für die Tabelle musst du die Gastseite genauso rechnen und beides addieren.
    """),
    c("""
        SELECT h.name AS heim, g.name AS gast,
               CASE WHEN s.heim_tore > s.gast_tore THEN 3
                    WHEN s.heim_tore = s.gast_tore THEN 1
                    ELSE 0 END AS punkte_heim
        FROM spiel s
        JOIN verein h ON h.id = s.heim_id
        JOIN verein g ON g.id = s.gast_id
        ORDER BY s.datum
    """),
    "CASE und UNION ALL gelten in MySQL genauso. Aus zwei Textteilen machst du dort CONCAT, hier die Tore mit || und einem Doppelpunkt.",
    [
        Q("Wie viele Punkte gibt ein Unentschieden?",
          ["0", "1 für jeden der beiden Vereine", "3 für den Heimverein", "2 insgesamt, nur für den Gast"],
          1, "Gleichstand gibt beiden Vereinen einen Punkt."),
        Q("Woher kommen die Tore eines Vereins in der Torliste der Liga?",
          ["aus der Torzahl der Spieler", "aus den Heimtoren, wenn er Heim ist, und aus den Gasttoren, wenn er Gast ist", "immer nur aus den Heimtoren", "aus der Stadt des Vereins"],
          1, "Jedes Spiel zählt einmal pro Richtung. Die Spielertabelle ist eine andere Liste."),
        Q("Zwei Vereine haben gleich viele Punkte. Was macht die Tabellenreihenfolge fest?",
          ["der Zufall", "zusätzlich der Name von A nach Z", "die Anzahl der Spieler", "nur die Heimtore"],
          1, "Die Punktzahl allein lässt die Reihenfolge offen. Der Name entscheidet den Gleichstand."),
        Q("Tim hat keinen Verein. Was zeigt eine Verbindung, die alle Spieler behält?",
          ["Tim fehlt", "Tim bleibt, der Vereinsname ist leer", "Tim bekommt den ersten Verein", "die Abfrage bricht ab"],
          1, "LEFT JOIN vom Spieler aus lässt Tim stehen. Der Vereinsname bleibt leer."),
    ],
    [
        A("Spiele mit Ergebnis",
          "Jedes Spiel mit beiden Vereinsnamen und dem Ergebnis. Spalten: heim, gast, ergebnis. Das Ergebnis schreibt die Heimtore, einen Doppelpunkt und die Gasttore, zum Beispiel 2:1.",
          c("""
            SELECT h.name AS heim, g.name AS gast, s.heim_tore || ':' || s.gast_tore AS ergebnis
            FROM spiel s
            JOIN verein h ON h.id = s.heim_id
            JOIN verein g ON g.id = s.gast_id
          """),
          "Heimname, Gastname und das Ergebnis als Text mit Doppelpunkt dazwischen.",
          "fussball",
          alt=(c("""
            SELECT h.name AS heim, g.name AS gast, printf('%d:%d', s.heim_tore, s.gast_tore) AS ergebnis
            FROM spiel s
            JOIN verein h ON h.id = s.heim_id
            JOIN verein g ON g.id = s.gast_id
          """),),
          falsch=(c("""
            SELECT h.name AS heim, g.name AS gast, s.gast_tore || ':' || s.heim_tore AS ergebnis
            FROM spiel s
            JOIN verein h ON h.id = s.heim_id
            JOIN verein g ON g.id = s.gast_id
          """),)),
        A("Tore je Verein",
          "Tore je Verein, gezählt aus den Spielen und nicht aus der Spielertabelle. Als Heim zählen die Heimtore, als Gast die Gasttore. Beides wird je Verein zusammengezählt. Spalten: verein, tore.",
          c("""
            SELECT v.name AS verein, SUM(t.tore) AS tore
            FROM verein v
            JOIN (
                SELECT heim_id AS verein_id, heim_tore AS tore FROM spiel
                UNION ALL
                SELECT gast_id, gast_tore FROM spiel
            ) t ON t.verein_id = v.id
            GROUP BY v.id, v.name
          """),
          "Zähle die Tore aus beiden Richtungen eines Spiels zusammen. Die Torliste der Spieler bleibt außen vor.",
          "fussball",
          alt=(c("""
            SELECT v.name AS verein,
                   COALESCE((SELECT SUM(heim_tore) FROM spiel WHERE heim_id = v.id), 0)
                   + COALESCE((SELECT SUM(gast_tore) FROM spiel WHERE gast_id = v.id), 0) AS tore
            FROM verein v
          """),),
          falsch=(c("""
            SELECT v.name AS verein, SUM(s.tore) AS tore
            FROM verein v
            JOIN spieler s ON s.verein_id = v.id
            GROUP BY v.id, v.name
          """),)),
        A("Punkte je Verein",
          "Punkte je Verein aus den Spielen. Ein Sieg gibt 3 Punkte, ein Unentschieden 1 Punkt, eine Niederlage 0. Spalten: verein, punkte.",
          c("""
            SELECT v.name AS verein, SUM(t.punkte) AS punkte
            FROM verein v
            JOIN (
                SELECT heim_id AS verein_id,
                       CASE WHEN heim_tore > gast_tore THEN 3
                            WHEN heim_tore = gast_tore THEN 1
                            ELSE 0 END AS punkte
                FROM spiel
                UNION ALL
                SELECT gast_id,
                       CASE WHEN gast_tore > heim_tore THEN 3
                            WHEN gast_tore = heim_tore THEN 1
                            ELSE 0 END
                FROM spiel
            ) t ON t.verein_id = v.id
            GROUP BY v.id, v.name
          """),
          "Dieselbe Aufteilung in Heim und Gast. Sieg 3, Unentschieden 1, Niederlage 0, dann je Verein zusammenzählen.",
          "fussball",
          alt=(c("""
            SELECT v.name AS verein,
                   COALESCE((
                       SELECT SUM(CASE WHEN heim_tore > gast_tore THEN 3 WHEN heim_tore = gast_tore THEN 1 ELSE 0 END)
                       FROM spiel WHERE heim_id = v.id
                   ), 0)
                   + COALESCE((
                       SELECT SUM(CASE WHEN gast_tore > heim_tore THEN 3 WHEN gast_tore = heim_tore THEN 1 ELSE 0 END)
                       FROM spiel WHERE gast_id = v.id
                   ), 0) AS punkte
            FROM verein v
          """),),
          falsch=(c("""
            SELECT v.name AS verein,
                   SUM(CASE WHEN s.heim_tore > s.gast_tore THEN 3
                            WHEN s.heim_tore = s.gast_tore THEN 1
                            ELSE 0 END) AS punkte
            FROM verein v
            JOIN spiel s ON s.heim_id = v.id
            GROUP BY v.id, v.name
          """),)),
        A("Spieler und Verein",
          "Spieler mit Vereinsname und Toren. Spalten: name, verein, tore. Tim hat keinen Verein und bleibt in der Liste, der Vereinsname ist ein leeres Feld.",
          c("""
            SELECT s.name, v.name AS verein, s.tore
            FROM spieler s
            LEFT JOIN verein v ON v.id = s.verein_id
          """),
          "Alle Spieler bleiben in der Liste. Fehlt der Verein, bleibt der Vereinsname leer.",
          "fussball",
          alt=(c("""
            SELECT s.name, (
                SELECT v.name FROM verein v WHERE v.id = s.verein_id
            ) AS verein, s.tore
            FROM spieler s
          """),),
          falsch=(c("""
            SELECT s.name, v.name AS verein, s.tore
            FROM spieler s
            JOIN verein v ON v.id = s.verein_id
          """),)),
        A("Bester Torschütze",
          "Bester Torschütze. Spalten: name, tore. Wenn mehrere gleichauf sind, zeige alle.",
          c("""
            SELECT name, tore
            FROM spieler
            WHERE tore = (SELECT MAX(tore) FROM spieler)
          """),
          "Der Spieler mit den meisten Toren. Trag die Torzahl nicht als feste Zahl ein.",
          "fussball",
          alt=(c("""
            SELECT s.name, s.tore
            FROM spieler s
            JOIN (SELECT MAX(tore) AS spitze FROM spieler) m ON m.spitze = s.tore
          """),),
          falsch=(c("""
            SELECT name, tore
            FROM spieler
            WHERE position = 'Sturm'
          """),),
          extra=(T("fussball\nINSERT INTO spieler (id, name, verein_id, position, tore) VALUES (7, 'Sami Kaya', 3, 'Sturm', 9);"),)),
        A("Mit Niederlage",
          "Vereine, die mindestens ein Spiel verloren haben. Jeden Namen nur einmal. Spalte: name.",
          c("""
            SELECT DISTINCT v.name
            FROM verein v
            JOIN spiel s ON (s.heim_id = v.id AND s.heim_tore < s.gast_tore)
                          OR (s.gast_id = v.id AND s.gast_tore < s.heim_tore)
          """),
          "Ein Verein zählt, sobald er ein Spiel als Heim oder als Gast verloren hat. Keinen Namen doppelt.",
          "fussball",
          alt=(c("""
            SELECT v.name
            FROM verein v
            JOIN spiel s ON s.heim_id = v.id AND s.heim_tore < s.gast_tore
            UNION
            SELECT v.name
            FROM verein v
            JOIN spiel s ON s.gast_id = v.id AND s.gast_tore < s.heim_tore
          """),),
          falsch=(c("""
            SELECT v.name
            FROM verein v
            JOIN spiel s ON s.heim_id = v.id AND s.heim_tore < s.gast_tore
          """),)),
        A("Spiel 5 eintragen",
          "Trage das Spiel mit der Nummer 5 ein. Heim ist TuS Herford mit der Nummer 3, Gast ist FC Detmold mit der Nummer 1. Ergebnis 1:1. Datum 2024-09-08.",
          c("""
            INSERT INTO spiel (id, heim_id, gast_id, heim_tore, gast_tore, datum)
            VALUES (5, 3, 1, 1, 1, '2024-09-08')
          """),
          "Neue Spielzeile: Nummer 5, Heim 3, Gast 1, Tore 1 und 1, Datum 2024-09-08.",
          "fussball",
          probe="SELECT id, heim_id, gast_id, heim_tore, gast_tore FROM spiel ORDER BY id",
          alt=(c("""
            INSERT INTO spiel (datum, gast_tore, heim_tore, gast_id, heim_id, id)
            VALUES ('2024-09-08', 1, 1, 1, 3, 5)
          """),),
          falsch=(c("""
            INSERT INTO spiel (id, heim_id, gast_id, heim_tore, gast_tore, datum)
            VALUES (5, 3, 1, 1, 0, '2024-09-08')
          """),)),
        A("Tabelle",
          "Tabelle: Vereinsname und Punkte, die meisten Punkte zuerst. Bei gleicher Punktzahl der Name von A nach Z. Ein Sieg gibt 3 Punkte, ein Unentschieden 1, eine Niederlage 0. Spalten: verein, punkte.",
          c("""
            SELECT v.name AS verein, SUM(t.punkte) AS punkte
            FROM verein v
            JOIN (
                SELECT heim_id AS verein_id,
                       CASE WHEN heim_tore > gast_tore THEN 3
                            WHEN heim_tore = gast_tore THEN 1
                            ELSE 0 END AS punkte
                FROM spiel
                UNION ALL
                SELECT gast_id,
                       CASE WHEN gast_tore > heim_tore THEN 3
                            WHEN gast_tore = heim_tore THEN 1
                            ELSE 0 END
                FROM spiel
            ) t ON t.verein_id = v.id
            GROUP BY v.id, v.name
            ORDER BY punkte DESC, verein
          """),
          "Punkte je Verein berechnen. Die höchste Punktzahl steht oben, bei Gleichstand der Name von A nach Z.",
          "fussball",
          alt=(c("""
            SELECT v.name AS verein,
                   COALESCE((
                       SELECT SUM(CASE WHEN heim_tore > gast_tore THEN 3 WHEN heim_tore = gast_tore THEN 1 ELSE 0 END)
                       FROM spiel WHERE heim_id = v.id
                   ), 0)
                   + COALESCE((
                       SELECT SUM(CASE WHEN gast_tore > heim_tore THEN 3 WHEN gast_tore = heim_tore THEN 1 ELSE 0 END)
                       FROM spiel WHERE gast_id = v.id
                   ), 0) AS punkte
            FROM verein v
            ORDER BY punkte DESC, verein
          """),),
          falsch=(c("""
            SELECT v.name AS verein, SUM(t.punkte) AS punkte
            FROM verein v
            JOIN (
                SELECT heim_id AS verein_id,
                       CASE WHEN heim_tore > gast_tore THEN 3
                            WHEN heim_tore = gast_tore THEN 1
                            ELSE 0 END AS punkte
                FROM spiel
                UNION ALL
                SELECT gast_id,
                       CASE WHEN gast_tore > heim_tore THEN 3
                            WHEN gast_tore = heim_tore THEN 1
                            ELSE 0 END
                FROM spiel
            ) t ON t.verein_id = v.id
            GROUP BY v.id, v.name
          """),)),
    ],
    "fussball",
))

GLOSSARY.extend([
    begriff(
        "Bericht",
        "Eine Abfrage, die eine Frage über eine oder mehrere Tabellen beantwortet und eine fertige Ergebnistabelle liefert.",
        "SELECT s.vorname, k.name AS klasse\nFROM schueler s\nJOIN klasse k ON k.id = s.klasse_id",
    ),
    begriff(
        "Auswertung",
        "Eine Zusammenfassung: Gruppen und Kennzahlen, zum Beispiel der Schnitt je Fach oder der Umsatz je Kunde.",
        "SELECT name AS fach, ROUND(AVG(punkte)) AS schnitt\nFROM note JOIN fach ON fach.id = note.fach_id\nGROUP BY fach.id, fach.name",
    ),
    begriff(
        "Bestand",
        "Wie viele Stück eines Artikels noch im Lager liegen. Im Shop steht das in der Spalte lager.",
        "SELECT name, lager FROM artikel",
    ),
    begriff(
        "Ausleihe",
        "Ein Leser hat ein Buch ab einem Startdatum. Solange das Rückgabedatum leer ist, ist die Ausleihe offen.",
        "SELECT leser, buch_id FROM ausleihe WHERE bis IS NULL",
    ),
    begriff(
        "Umsatz",
        "Eingenommenes Geld in ganzen Euro. Eine Bestellzeile rechnet Menge mal Preis. Mehrere Zeilen werden zusammengezählt.",
        "SELECT SUM(menge * preis) AS umsatz\nFROM position JOIN artikel ON artikel.id = position.artikel_id",
    ),
    begriff(
        "Punktspiel",
        "Ein Ligaspiel, das in die Tabelle eingeht. Ein Sieg gibt 3 Punkte, ein Unentschieden 1, eine Niederlage 0.",
        "SELECT heim_id, gast_id, heim_tore, gast_tore FROM spiel",
    ),
    begriff(
        "Tabelle der Liga",
        "Vereine mit ihren Punkten. Oben stehen die meisten Punkte. Haben zwei Vereine gleich viele, entscheidet der Name von A nach Z.",
        "SELECT name AS verein FROM verein ORDER BY name",
    ),
    begriff(
        "Offener Vorgang",
        "Eine Zeile, die noch nicht abgeschlossen ist. Bei der Ausleihe ist das Rückgabedatum leer. Der Vorgang zählt mit, bis er geschlossen wird.",
        "SELECT id, leser FROM ausleihe WHERE bis IS NULL",
    ),
])
