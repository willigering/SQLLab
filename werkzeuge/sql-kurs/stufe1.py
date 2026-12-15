# SQLLab Stufe 1 – lesen, filtern, ordnen, rechnen, Doppelte.
import textwrap

from baukasten import c, Q, A, T, lektion, begriff


def text(absatz):
    return textwrap.dedent(absatz).strip()


LESSONS = [
    lektion(
        "l01",
        "Zeilen lesen",
        1,
        "Eine Abfrage liest Zeilen aus einer Tabelle. Du sagst, welche Spalten du sehen willst.",
        text("""
            Eine Tabelle ist eine Liste. Jede Zeile ist ein Ding, zum Beispiel ein Schüler.
            Jede Spalte ist eine Eigenschaft, zum Beispiel der Vorname. In der Tabelle
            schueler heißen die Spalten id, vorname, nachname, klasse_id und geburt.

            SELECT wählt die Spalten, FROM nennt die Tabelle. SELECT vorname FROM schueler
            zeigt den Vornamen jeder Zeile. Die übrigen Spalten bleiben unsichtbar, die
            Zeilen selbst bleiben alle da. Du änderst dabei nichts an den gespeicherten Daten.

            Mehrere Spalten trennst du mit einem Komma. Die Reihenfolge im SELECT ist die
            Reihenfolge in der Ausgabe. SELECT vorname, nachname FROM schueler stellt den
            Vornamen links und den Nachnamen rechts. SELECT nachname, vorname wäre eine
            andere Antwort, auch wenn dieselben Menschen darin stehen.

            Ohne WHERE kommt jede Zeile mit, auch eine Zeile mit einem leeren Feld. Diese
            Lektion filtert nicht und sortiert nicht. Sie liest nur die genannten Spalten
            aus allen Zeilen.

            Ein Tabellenalias ist ein kurzer Beiname hinter AS. SELECT s.vorname AS vorname
            FROM schueler AS s liest dieselbe Spalte vorname. Der Alias ändert keinen Wert,
            er macht nur deutlich, aus welcher Tabelle die Spalte kommt.
        """),
        c("""
            SELECT vorname, nachname
            FROM schueler
        """),
        "In MySQL und MariaDB schreibst du SELECT und FROM in derselben Schreibweise.",
        [
            Q(
                "Welche Anweisung liest Spalten, ohne Daten zu ändern?",
                [
                    "DELETE FROM schueler",
                    "SELECT vorname FROM schueler",
                    "UPDATE schueler SET vorname = 'Tim'",
                    "INSERT INTO schueler VALUES (8, 'Kim', 'Otto', 1, '2012-01-01')",
                ],
                1,
                "SELECT liest Zeilen, die drei anderen Befehle ändern die Tabelle.",
            ),
            Q(
                "Wozu steht das Komma in SELECT vorname, nachname?",
                [
                    "Es trennt zwei Spalten.",
                    "Es lässt Zeilen weg.",
                    "Es sortiert von A bis Z.",
                    "Es benennt die Tabelle um.",
                ],
                0,
                "Zwischen zwei Spaltennamen steht ein Komma, die Reihenfolge bleibt erhalten.",
            ),
            Q(
                "Was liefert SELECT ohne WHERE?",
                [
                    "Nur die erste Zeile",
                    "Nur Zeilen mit einem leeren Feld",
                    "Alle Zeilen der Tabelle",
                    "Gar keine Zeile",
                ],
                2,
                "Ohne WHERE bleibt keine Zeile aus.",
            ),
        ],
        [
            A(
                "Vornamen",
                "Zeige die Vornamen aller Schüler.",
                c("""
                    SELECT vorname
                    FROM schueler
                """),
                "Gefragt ist nur die Spalte mit dem Vornamen, und keine Zeile darf fehlen.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname
                    FROM schueler AS s
                """),),
                falsch=(c("""
                    SELECT nachname
                    FROM schueler
                """),),
            ),
            A(
                "Vorname und Nachname",
                "Zeige von jedem Schüler den Vornamen und den Nachnamen.",
                c("""
                    SELECT vorname, nachname
                    FROM schueler
                """),
                "Beide Namensspalten gehören in die Ausgabe, der Vorname zuerst.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname, s.nachname AS nachname
                    FROM schueler AS s
                """),),
                falsch=(c("""
                    SELECT vorname, geburt
                    FROM schueler
                """),),
            ),
            A(
                "Klassen",
                "Zeige von jeder Klasse den Namen und den Raum.",
                c("""
                    SELECT name, raum
                    FROM klasse
                """),
                "Neben dem Klassennamen steht der Raum, nicht die Nummer der Klasse.",
                "schule",
                alt=(c("""
                    SELECT k.name AS name, k.raum AS raum
                    FROM klasse AS k
                """),),
                falsch=(c("""
                    SELECT name, id
                    FROM klasse
                """),),
            ),
            A(
                "Fächer",
                "Zeige die Namen aller Fächer.",
                c("""
                    SELECT name
                    FROM fach
                """),
                "Gefragt ist nur der Name des Fachs, nicht seine Nummer.",
                "schule",
                alt=(c("""
                    SELECT f.name AS name
                    FROM fach AS f
                """),),
                falsch=(c("""
                    SELECT id
                    FROM fach
                """),),
            ),
            A(
                "Bücher",
                "Zeige von jedem Buch den Titel und die Seitenzahl.",
                c("""
                    SELECT titel, seiten
                    FROM buch
                """),
                "Neben dem Titel steht die Zahl der Seiten, nicht das Erscheinungsjahr.",
                "bibliothek",
                alt=(c("""
                    SELECT b.titel AS titel, b.seiten AS seiten
                    FROM buch AS b
                """),),
                falsch=(c("""
                    SELECT titel, jahr
                    FROM buch
                """),),
            ),
            A(
                "Artikel",
                "Zeige von jedem Artikel den Namen und den Preis.",
                c("""
                    SELECT name, preis
                    FROM artikel
                """),
                "Neben dem Namen steht der Preis in Euro, nicht der Lagerbestand.",
                "shop",
                alt=(c("""
                    SELECT a.name AS name, a.preis AS preis
                    FROM artikel AS a
                """),),
                falsch=(c("""
                    SELECT name, lager
                    FROM artikel
                """),),
            ),
            A(
                "Vereine",
                "Zeige von jedem Verein den Namen und die Stadt.",
                c("""
                    SELECT name, stadt
                    FROM verein
                """),
                "Neben dem Vereinsnamen steht die Stadt, nicht die Nummer des Vereins.",
                "fussball",
                alt=(c("""
                    SELECT v.name AS name, v.stadt AS stadt
                    FROM verein AS v
                """),),
                falsch=(c("""
                    SELECT name, id
                    FROM verein
                """),),
            ),
            A(
                "Spieler",
                "Zeige von jedem Spieler den Namen und die Tore.",
                c("""
                    SELECT name, tore
                    FROM spieler
                """),
                "Neben dem Spielernamen steht die Zahl der Tore, nicht die Position.",
                "fussball",
                alt=(c("""
                    SELECT s.name AS name, s.tore AS tore
                    FROM spieler AS s
                """),),
                falsch=(c("""
                    SELECT name, position
                    FROM spieler
                """),),
            ),
        ],
        "schule",
    ),
    lektion(
        "l02",
        "Filtern",
        1,
        "Oft brauchst du nicht alle Zeilen. Eine Bedingung lässt nur die passenden stehen.",
        text("""
            WHERE steht hinter dem Tabellennamen und prüft jede Zeile für sich. Nur wo die
            Bedingung stimmt, kommt die Zeile ins Ergebnis. SELECT vorname FROM schueler
            WHERE klasse_id = 1 zeigt die Vornamen der Klasse mit der Nummer 1.

            Das Gleichheitszeichen vergleicht zwei Seiten. Texte stehen in einfachen
            Anführungszeichen, Zahlen nicht. stadt = 'Detmold' sucht das Wort Detmold.
            position = 'Sturm' sucht genau diese Position. Groß- und Kleinschreibung
            zählen beim Gleichheitszeichen mit.

            Weitere Vergleiche sind < für kleiner, > für größer, <= für kleiner oder gleich
            und >= für größer oder gleich. punkte >= 12 nimmt die 12 mit, punkte > 12 lässt
            sie weg. preis < 10 meint Preise unter 10 Euro, die 10 selbst gehört nicht dazu.

            Du kannst zwei Spalten derselben Zeile vergleichen. heim_tore > gast_tore stimmt
            nur, wenn die Heimmannschaft mehr Tore hat als die Gastmannschaft. Ein Gleichstand
            fällt durch, weil keiner mehr Tore hat.

            AND verbindet zwei Bedingungen, die beide stimmen müssen. Ein Geburtsdatum ist
            als Text gespeichert, zum Beispiel 2012-04-03, also der ganze Tag und nicht nur
            das Jahr. Die Spanne vom ersten bis zum letzten Tag des Jahres trifft deshalb
            genau dieses Jahr. Wer davor oder danach geboren ist, fällt weg.

            Die Spalten hinter SELECT sind von der Bedingung unabhängig. Du kannst die Spalte,
            nach der du filterst, anzeigen oder weglassen. WHERE streicht Zeilen, es streicht
            keine Spalten und es sortiert auch nicht.
        """),
        c("""
            SELECT vorname, nachname
            FROM schueler
            WHERE klasse_id = 1
        """),
        "In MySQL und MariaDB filterst du mit WHERE in derselben Schreibweise.",
        [
            Q(
                "Welcher Vergleich nimmt die 12 selbst mit?",
                ["punkte > 12", "punkte < 12", "punkte >= 12", "punkte = 10"],
                2,
                ">= bedeutet größer oder gleich, die 12 zählt also mit.",
            ),
            Q(
                "Woran erkennt man einen Text in einer Bedingung?",
                [
                    "An den einfachen Anführungszeichen",
                    "An einem Komma vor dem Wort",
                    "An einem Stern vor dem Wort",
                    "An Großbuchstaben im Befehl",
                ],
                0,
                "Texte stehen in einfachen Anführungszeichen, Zahlen schreibt man ohne.",
            ),
            Q(
                "Was vergleicht heim_tore > gast_tore?",
                [
                    "Die Heimtore mit der Zahl 0",
                    "Zwei Spalten derselben Zeile",
                    "Die Anzahl aller Spiele",
                    "Die Gasttore mit der Zahl 1",
                ],
                1,
                "Beide Seiten sind Spalten, der Vergleich gilt Zeile für Zeile.",
            ),
        ],
        [
            A(
                "Klasse 7a",
                "Welche Schüler haben in der Spalte klasse_id den Wert 1? Zeige Vorname und Nachname.",
                c("""
                    SELECT vorname, nachname
                    FROM schueler
                    WHERE klasse_id = 1
                """),
                "Nur die Zeilen, deren Klassennummer gleich 1 ist.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname, s.nachname AS nachname
                    FROM schueler AS s
                    WHERE 1 = s.klasse_id
                """),),
                falsch=(c("""
                    SELECT vorname, nachname
                    FROM schueler
                    WHERE klasse_id = 2
                """),),
            ),
            A(
                "Hohe Noten",
                "Welche Noten haben mindestens 12 Punkte? Zeige die Schülernummer und die Punkte.",
                c("""
                    SELECT schueler_id, punkte
                    FROM note
                    WHERE punkte >= 12
                """),
                "Die 12 gehört dazu, jede kleinere Punktzahl nicht.",
                "schule",
                alt=(c("""
                    SELECT n.schueler_id AS schueler_id, n.punkte AS punkte
                    FROM note AS n
                    WHERE n.punkte > 11
                """),),
                falsch=(c("""
                    SELECT schueler_id, punkte
                    FROM note
                    WHERE punkte > 12
                """),),
            ),
            A(
                "Günstige Artikel",
                "Welche Artikel kosten unter 10 Euro? Zeige Name und Preis.",
                c("""
                    SELECT name, preis
                    FROM artikel
                    WHERE preis < 10
                """),
                "Der Preis muss kleiner als 10 sein, die 10 selbst zählt nicht.",
                "shop",
                alt=(c("""
                    SELECT a.name AS name, a.preis AS preis
                    FROM artikel AS a
                    WHERE a.preis <= 9
                """),),
                falsch=(c("""
                    SELECT name, preis
                    FROM artikel
                    WHERE preis > 10
                """),),
            ),
            A(
                "Stürmer",
                "Welche Spieler spielen auf der Position Sturm? Zeige den Namen.",
                c("""
                    SELECT name
                    FROM spieler
                    WHERE position = 'Sturm'
                """),
                "Die Position muss genau Sturm sein.",
                "fussball",
                alt=(c("""
                    SELECT s.name AS name
                    FROM spieler AS s
                    WHERE s.position = 'Sturm'
                """),),
                falsch=(c("""
                    SELECT name
                    FROM spieler
                    WHERE position = 'Mitte'
                """),),
            ),
            A(
                "Dicke Bücher",
                "Welche Bücher haben mehr als 200 Seiten? Zeige Titel und Seitenzahl.",
                c("""
                    SELECT titel, seiten
                    FROM buch
                    WHERE seiten > 200
                """),
                "Die Seitenzahl muss größer als 200 sein.",
                "bibliothek",
                alt=(c("""
                    SELECT b.titel AS titel, b.seiten AS seiten
                    FROM buch AS b
                    WHERE b.seiten >= 201
                """),),
                falsch=(c("""
                    SELECT titel, seiten
                    FROM buch
                    WHERE seiten > 240
                """),),
            ),
            A(
                "Kunden aus Detmold",
                "Welche Kunden wohnen in Detmold? Zeige Name und Stadt.",
                c("""
                    SELECT name, stadt
                    FROM kunde
                    WHERE stadt = 'Detmold'
                """),
                "Die Stadt muss genau Detmold sein.",
                "shop",
                alt=(c("""
                    SELECT k.name AS name, k.stadt AS stadt
                    FROM kunde AS k
                    WHERE k.stadt = 'Detmold'
                """),),
                falsch=(c("""
                    SELECT name, stadt
                    FROM kunde
                    WHERE stadt = 'Bielefeld'
                """),),
            ),
            A(
                "Heimsiege",
                "Bei welchen Spielen hat die Heimmannschaft mehr Tore als die Gastmannschaft? Zeige Heimnummer, Gastnummer, Heimtore und Gasttore.",
                c("""
                    SELECT heim_id, gast_id, heim_tore, gast_tore
                    FROM spiel
                    WHERE heim_tore > gast_tore
                """),
                "Die Heimtore müssen größer sein als die Gasttore derselben Zeile.",
                "fussball",
                alt=(c("""
                    SELECT s.heim_id AS heim_id, s.gast_id AS gast_id, s.heim_tore AS heim_tore, s.gast_tore AS gast_tore
                    FROM spiel AS s
                    WHERE s.gast_tore < s.heim_tore
                """),),
                falsch=(c("""
                    SELECT heim_id, gast_id, heim_tore, gast_tore
                    FROM spiel
                    WHERE heim_tore < gast_tore
                """),),
            ),
            A(
                "Jahrgang 2012",
                "Welche Schüler sind im Jahr 2012 geboren? Zeige Vorname und Nachname.",
                c("""
                    SELECT vorname, nachname
                    FROM schueler
                    WHERE geburt >= '2012-01-01' AND geburt <= '2012-12-31'
                """),
                "Das Geburtsdatum ist ein ganzer Tag. Es zählt das ganze Jahr 2012, vom ersten Tag bis zum letzten.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname, s.nachname AS nachname
                    FROM schueler AS s
                    WHERE s.geburt >= '2012' AND s.geburt < '2013'
                """),),
                falsch=(c("""
                    SELECT vorname, nachname
                    FROM schueler
                    WHERE geburt = '2012'
                """),),
            ),
        ],
        "schule",
    ),
    lektion(
        "l03",
        "Leere Felder, Muster und Bereiche",
        1,
        "Felder können leer sein. Werte kannst du als Muster suchen oder in einem Bereich.",
        text("""
            Ein leeres Feld ist kein leerer Text und keine Zahl 0. Es ist gar kein Eintrag.
            In SQL heißt das NULL. Du prüfst es mit IS NULL. klasse_id IS NULL findet Schüler
            ohne Klasse, autor_id IS NULL findet Bücher ohne Autor, bis IS NULL findet
            Ausleihen, die noch nicht zurück sind.

            klasse_id = NULL findet niemanden. Ein leeres Feld ist keinem Wert gleich, auch
            nicht einem anderen leeren Feld. IS NOT NULL ist das Gegenteil und meint: hier
            steht ein Eintrag.

            LIKE sucht ein Muster in einem Text. Das Prozentzeichen steht für beliebig viele
            Zeichen, auch für keins. vorname LIKE '%a%' heißt: irgendwo im Vornamen steht
            ein a. vorname LIKE 'a%' heißt: der Name beginnt mit a. In SQLite unterscheidet
            LIKE bei den Buchstaben a bis z nicht zwischen groß und klein, deshalb trifft
            %a% auch einen Namen wie Ayla.

            BETWEEN meint einen Bereich einschließlich beider Enden. punkte BETWEEN 10 AND 12
            ist dasselbe wie punkte >= 10 AND punkte <= 12. Die 10 und die 12 zählen mit.
            Lässt du die Enden weg, fehlen genau die Zeilen auf der Grenze. Die kleinere
            Zahl steht zuerst, die größere danach.

            IN prüft, ob ein Wert eine von mehreren Angaben ist. name IN ('Mathe', 'Sport')
            ist dasselbe wie name = 'Mathe' OR name = 'Sport'. OR stimmt, sobald mindestens
            eine Seite stimmt. Was nicht in der Liste steht, fällt weg.
        """),
        c("""
            SELECT titel
            FROM buch
            WHERE autor_id IS NULL
        """),
        "In MySQL und MariaDB schreibst du IS NULL und BETWEEN genauso; ob LIKE Großbuchstaben unterscheidet, hängt dort von der Kollation ab.",
        [
            Q(
                "Wie findest du ein leeres Feld?",
                ["spalte = NULL", "spalte IS NULL", "spalte = ''", "spalte = 0"],
                1,
                "Ein leeres Feld prüfst du mit IS NULL, nicht mit einem Gleichheitszeichen.",
            ),
            Q(
                "Was trifft vorname LIKE '%a%'?",
                [
                    "Nur Vornamen, die mit a beginnen",
                    "Nur den Vornamen a",
                    "Nur Vornamen, die mit a enden",
                    "Vornamen, in denen a irgendwo steht",
                ],
                3,
                "Das Prozentzeichen steht für beliebige Zeichen davor und dahinter.",
            ),
            Q(
                "Zählen bei punkte BETWEEN 10 AND 12 die Enden mit?",
                [
                    "Nein, nur die Zahlen dazwischen",
                    "Nur die 10",
                    "Ja, 10 und 12 gehören dazu",
                    "Nur die 12",
                ],
                2,
                "BETWEEN ist einschließlich, beide Enden zählen mit.",
            ),
        ],
        [
            A(
                "Ohne Klasse",
                "Welche Schüler haben bei der Klasse ein leeres Feld? Zeige Vorname und Nachname.",
                c("""
                    SELECT vorname, nachname
                    FROM schueler
                    WHERE klasse_id IS NULL
                """),
                "Nimm nur Zeilen, in denen bei der Klasse kein Eintrag steht.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname, s.nachname AS nachname
                    FROM schueler AS s
                    WHERE s.klasse_id IS NULL
                """),),
                falsch=(c("""
                    SELECT vorname, nachname
                    FROM schueler
                    WHERE klasse_id = NULL
                """),),
                extra=(T(
                    "schule\nINSERT INTO schueler (id, vorname, nachname, klasse_id, geburt) "
                    "VALUES (8, 'Kim', 'Otto', NULL, '2012-03-03');"
                ),),
            ),
            A(
                "Ohne Autor",
                "Welche Bücher haben beim Autor ein leeres Feld? Zeige den Titel.",
                c("""
                    SELECT titel
                    FROM buch
                    WHERE autor_id IS NULL
                """),
                "Nimm nur Bücher, bei denen kein Autor eingetragen ist.",
                "bibliothek",
                alt=(c("""
                    SELECT b.titel AS titel
                    FROM buch AS b
                    WHERE b.autor_id IS NULL
                """),),
                falsch=(c("""
                    SELECT titel
                    FROM buch
                    WHERE autor_id = NULL
                """),),
                extra=(T(
                    "bibliothek\nINSERT INTO buch (id, titel, autor_id, jahr, seiten) "
                    "VALUES (7, 'Nebel', NULL, 2022, 110);"
                ),),
            ),
            A(
                "Noch nicht zurück",
                "Welche Ausleihen sind noch nicht zurück? Das Rückgabefeld ist ein leeres Feld. Zeige die Nummer der Ausleihe, die Buchnummer und den Leser.",
                c("""
                    SELECT id, buch_id, leser
                    FROM ausleihe
                    WHERE bis IS NULL
                """),
                "Die Rückgabe ist leer, das Buch ist also noch unterwegs.",
                "bibliothek",
                alt=(c("""
                    SELECT a.id AS id, a.buch_id AS buch_id, a.leser AS leser
                    FROM ausleihe AS a
                    WHERE a.bis IS NULL
                """),),
                falsch=(c("""
                    SELECT id, buch_id, leser
                    FROM ausleihe
                    WHERE bis = NULL
                """),),
            ),
            A(
                "Buchstabe a",
                "Welche Vornamen enthalten den Buchstaben a? Zeige den Vornamen.",
                c("""
                    SELECT vorname
                    FROM schueler
                    WHERE vorname LIKE '%a%'
                """),
                "Der Buchstabe a darf irgendwo im Vornamen stehen. Groß und klein gelten gleich.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname
                    FROM schueler AS s
                    WHERE s.vorname LIKE '%A%'
                """),),
                falsch=(c("""
                    SELECT vorname
                    FROM schueler
                    WHERE vorname LIKE 'a%'
                """),),
            ),
            A(
                "Mittlere Noten",
                "Welche Noten haben Punkte von 10 bis 12? Beide Enden zählen mit. Zeige Schülernummer, Fachnummer und Punkte.",
                c("""
                    SELECT schueler_id, fach_id, punkte
                    FROM note
                    WHERE punkte BETWEEN 10 AND 12
                """),
                "10 und 12 gehören dazu, 9 und 13 nicht.",
                "schule",
                alt=(c("""
                    SELECT n.schueler_id AS schueler_id, n.fach_id AS fach_id, n.punkte AS punkte
                    FROM note AS n
                    WHERE n.punkte >= 10 AND n.punkte <= 12
                """),),
                falsch=(c("""
                    SELECT schueler_id, fach_id, punkte
                    FROM note
                    WHERE punkte > 10 AND punkte < 12
                """),),
            ),
            A(
                "Mathe oder Sport",
                "Welche Fächer sind eine von diesen: Mathe oder Sport? Zeige den Namen.",
                c("""
                    SELECT name
                    FROM fach
                    WHERE name IN ('Mathe', 'Sport')
                """),
                "Deutsch gehört nicht dazu, die beiden genannten Namen schon.",
                "schule",
                alt=(c("""
                    SELECT f.name AS name
                    FROM fach AS f
                    WHERE f.name = 'Mathe' OR f.name = 'Sport'
                """),),
                falsch=(c("""
                    SELECT name
                    FROM fach
                    WHERE name = 'Mathe'
                """),),
            ),
            A(
                "Zwei Räume",
                "Welche Klassen haben einen Raum, der eine von diesen ist: R12 oder R21? Zeige Name und Raum.",
                c("""
                    SELECT name, raum
                    FROM klasse
                    WHERE raum IN ('R12', 'R21')
                """),
                "Der Raum R14 gehört nicht dazu.",
                "schule",
                alt=(c("""
                    SELECT k.name AS name, k.raum AS raum
                    FROM klasse AS k
                    WHERE k.raum = 'R12' OR k.raum = 'R21'
                """),),
                falsch=(c("""
                    SELECT name, raum
                    FROM klasse
                    WHERE raum = 'R12' OR raum = 'R14'
                """),),
            ),
            A(
                "Lagerbestand",
                "Bei welchen Artikeln liegt das Lager von 1 bis 40? Beide Enden zählen mit. Zeige Name und Lagerbestand.",
                c("""
                    SELECT name, lager
                    FROM artikel
                    WHERE lager BETWEEN 1 AND 40
                """),
                "0 liegt darunter und 100 liegt darüber. 1 und 40 gehören dazu.",
                "shop",
                alt=(c("""
                    SELECT a.name AS name, a.lager AS lager
                    FROM artikel AS a
                    WHERE a.lager >= 1 AND a.lager <= 40
                """),),
                falsch=(c("""
                    SELECT name, lager
                    FROM artikel
                    WHERE lager > 1 AND lager < 40
                """),),
            ),
        ],
        "bibliothek",
    ),
    lektion(
        "l04",
        "Reihenfolge und Grenze",
        1,
        "Die Zeilen liegen nicht automatisch in der Reihenfolge, die du brauchst. Du sortierst sie und kannst die Liste kürzen.",
        text("""
            ORDER BY stellt die fertige Ausgabe um. Es steht hinter WHERE, falls du filterst.
            SELECT vorname FROM schueler ORDER BY vorname sortiert die Vornamen von A bis Z.
            Das ist aufsteigend. Dazu kannst du ASC schreiben. Weglassen darfst du es, denn
            aufsteigend ist die Voreinstellung.

            DESC dreht die Richtung um. ORDER BY punkte DESC stellt die höchste Punktzahl
            nach oben, ORDER BY seiten DESC das Buch mit den meisten Seiten, ORDER BY tore DESC
            den Spieler mit den meisten Toren. Die umgekehrte Richtung ist eine andere Antwort.
            Bei gleichen Werten ist die Reihenfolge dieser Zeilen untereinander nicht festgelegt,
            solange du keine weitere Spalte zum Sortieren nennst.

            Ohne ORDER BY darfst du dich auf keine Reihenfolge verlassen. Dass die Zeilen beim
            Speichern schon passend lagen, ist Zufall und keine Sortierung. Eine Abfrage ohne
            ORDER BY kann dieselben Zeilen in anderer Folge liefern.

            LIMIT schneidet die Liste nach dem Sortieren ab und steht ganz am Ende.
            ORDER BY nachname LIMIT 3 liefert die drei ersten Nachnamen von A bis Z, nicht
            die drei zuerst gespeicherten Schüler. ORDER BY preis DESC LIMIT 2 liefert die
            zwei teuersten Artikel: erst den höchsten Preis nach oben, dann nur zwei Zeilen.

            LIMIT ohne ORDER BY nimmt irgendwelche Zeilen. Für die ersten, die teuersten oder
            die besten brauchst du beides, und die Sortierrichtung muss zur Frage passen.
        """),
        c("""
            SELECT vorname
            FROM schueler
            ORDER BY vorname
            LIMIT 3
        """),
        "LIMIT gibt es in MySQL und MariaDB auch und steht dort ebenfalls hinter ORDER BY.",
        [
            Q(
                "Welche Sortierung stellt die große Zahl nach oben?",
                [
                    "ORDER BY punkte ASC",
                    "ORDER BY punkte",
                    "WHERE punkte DESC",
                    "ORDER BY punkte DESC",
                ],
                3,
                "DESC bedeutet absteigend, der größte Wert kommt zuerst.",
            ),
            Q(
                "Wann wird LIMIT angewendet?",
                [
                    "Vor dem Lesen der Tabelle",
                    "Nach der Sortierung",
                    "Statt der Spaltenliste",
                    "Nur wenn keine Zeile übrig ist",
                ],
                1,
                "LIMIT steht am Ende und kürzt die schon sortierte Liste.",
            ),
            Q(
                "Was gilt ohne ORDER BY?",
                [
                    "Die Zeilen kommen immer von A bis Z.",
                    "Die Zeilen kommen immer absteigend.",
                    "Es gibt sofort einen Fehler.",
                    "Die Reihenfolge ist nicht festgelegt.",
                ],
                3,
                "Ohne ORDER BY darfst du dich nicht auf eine Reihenfolge verlassen.",
            ),
        ],
        [
            A(
                "Vornamen von A bis Z",
                "Zeige die Vornamen aller Schüler von A bis Z.",
                c("""
                    SELECT vorname
                    FROM schueler
                    ORDER BY vorname
                """),
                "Sortiere die Vornamen aufsteigend, von A nach Z.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname
                    FROM schueler AS s
                    ORDER BY s.vorname ASC
                """),),
                falsch=(c("""
                    SELECT vorname
                    FROM schueler
                    ORDER BY vorname DESC
                """),),
            ),
            A(
                "Beste Noten zuerst",
                "Zeige Schülernummer und Punkte aller Noten. Die höchsten Punkte stehen zuerst.",
                c("""
                    SELECT schueler_id, punkte
                    FROM note
                    ORDER BY punkte DESC
                """),
                "Sortiere nach den Punkten, sodass die große Zahl oben steht.",
                "schule",
                alt=(c("""
                    SELECT n.schueler_id AS schueler_id, n.punkte AS punkte
                    FROM note AS n
                    ORDER BY n.punkte DESC
                """),),
                falsch=(c("""
                    SELECT schueler_id, punkte
                    FROM note
                    ORDER BY punkte ASC
                """),),
            ),
            A(
                "Dickste Bücher zuerst",
                "Zeige Titel und Seitenzahl aller Bücher. Die meisten Seiten stehen zuerst.",
                c("""
                    SELECT titel, seiten
                    FROM buch
                    ORDER BY seiten DESC
                """),
                "Sortiere nach der Seitenzahl, sodass die große Zahl oben steht.",
                "bibliothek",
                alt=(c("""
                    SELECT b.titel AS titel, b.seiten AS seiten
                    FROM buch AS b
                    ORDER BY b.seiten DESC
                """),),
                falsch=(c("""
                    SELECT titel, seiten
                    FROM buch
                    ORDER BY seiten ASC
                """),),
            ),
            A(
                "Drei erste Nachnamen",
                "Zeige Vorname und Nachname der drei ersten Schüler, wenn die Nachnamen von A bis Z stehen.",
                c("""
                    SELECT vorname, nachname
                    FROM schueler
                    ORDER BY nachname
                    LIMIT 3
                """),
                "Sortiere zuerst nach dem Nachnamen von A nach Z und nimm dann nur die drei obersten Zeilen.",
                "schule",
                alt=(c("""
                    SELECT s.vorname AS vorname, s.nachname AS nachname
                    FROM schueler AS s
                    ORDER BY s.nachname ASC
                    LIMIT 3
                """),),
                falsch=(c("""
                    SELECT vorname, nachname
                    FROM schueler
                    ORDER BY nachname DESC
                    LIMIT 3
                """),),
            ),
            A(
                "Zwei teuerste Artikel",
                "Zeige Name und Preis der zwei teuersten Artikel. Der höchste Preis steht zuerst.",
                c("""
                    SELECT name, preis
                    FROM artikel
                    ORDER BY preis DESC
                    LIMIT 2
                """),
                "Der höchste Preis steht oben. Davon nimmst du nur die zwei obersten Zeilen.",
                "shop",
                alt=(c("""
                    SELECT a.name AS name, a.preis AS preis
                    FROM artikel AS a
                    ORDER BY a.preis DESC
                    LIMIT 2
                """),),
                falsch=(c("""
                    SELECT name, preis
                    FROM artikel
                    ORDER BY preis ASC
                    LIMIT 2
                """),),
            ),
            A(
                "Vereine nach Stadt",
                "Zeige Name und Stadt aller Vereine, die Städte von A bis Z.",
                c("""
                    SELECT name, stadt
                    FROM verein
                    ORDER BY stadt
                """),
                "Sortiere nach der Stadt, nicht nach dem Vereinsnamen.",
                "fussball",
                alt=(c("""
                    SELECT v.name AS name, v.stadt AS stadt
                    FROM verein AS v
                    ORDER BY v.stadt ASC
                """),),
                falsch=(c("""
                    SELECT name, stadt
                    FROM verein
                    ORDER BY stadt DESC
                """),),
            ),
            A(
                "Spiele nach Datum",
                "Zeige Heimnummer, Gastnummer und Datum aller Spiele. Das späteste Datum steht zuerst.",
                c("""
                    SELECT heim_id, gast_id, datum
                    FROM spiel
                    ORDER BY datum DESC
                """),
                "Sortiere nach dem Datum, sodass das neue Datum oben steht.",
                "fussball",
                alt=(c("""
                    SELECT s.heim_id AS heim_id, s.gast_id AS gast_id, s.datum AS datum
                    FROM spiel AS s
                    ORDER BY s.datum DESC
                """),),
                falsch=(c("""
                    SELECT heim_id, gast_id, datum
                    FROM spiel
                    ORDER BY datum ASC
                """),),
            ),
            A(
                "Torjäger",
                "Zeige Name und Tore aller Spieler. Die meisten Tore stehen zuerst.",
                c("""
                    SELECT name, tore
                    FROM spieler
                    ORDER BY tore DESC
                """),
                "Sortiere nach den Toren, sodass die große Zahl oben steht.",
                "fussball",
                alt=(c("""
                    SELECT s.name AS name, s.tore AS tore
                    FROM spieler AS s
                    ORDER BY s.tore DESC
                """),),
                falsch=(c("""
                    SELECT name, tore
                    FROM spieler
                    ORDER BY tore ASC
                """),),
            ),
        ],
        "schule",
    ),
    lektion(
        "l05",
        "Rechnen und Namen",
        1,
        "Aus vorhandenen Spalten kannst du einen neuen Wert berechnen. Diesem Wert gibst du einen festen Namen.",
        text("""
            In der Spaltenliste darf eine Rechnung stehen. Sie gilt für jede Zeile einzeln
            und ändert die gespeicherten Daten nicht. preis * 2 verdoppelt den Preis,
            tore * 2 verdoppelt die Tore, punkte - 1 zieht einen Punkt ab. preis * lager
            multipliziert den Preis mit dem Lagerbestand. Plus rechnet genauso in die
            andere Richtung: heim_tore + gast_tore ist die Summe beider Torzahlen.

            Texte verbindet in SQLite der Operator ||. vorname || ' ' || nachname setzt
            Vorname, ein Leerzeichen und Nachname zu einem Namen zusammen. Aus Lena und Berg
            wird so Lena Berg. Ohne das Leerzeichen in den einfachen Anführungszeichen kleben
            die Wörter aneinander. CONCAT gibt es in dieser SQLite-Version nicht.

            Eine berechnete Spalte braucht einen Namen mit AS. preis * 2 AS doppelt erscheint
            in der Ausgabe als doppelt. Der Name ist festgelegt: eine andere Bezeichnung ist
            eine andere Spalte, auch wenn die Zahlen dieselben sind. Spalten, die du nur
            abliest, behalten ihren eigenen Namen. SELECT name, preis * 2 AS doppelt zeigt
            den Artikelnamen wie gespeichert und daneben die Rechnung.

            length(titel) AS laenge zählt die Zeichen des Titels. Buchstaben und Leerzeichen
            zählen mit. upper(name) AS gross wandelt Buchstaben in Großbuchstaben um. Aus 7a
            wird 7A. Ziffern bleiben Ziffern. Auch diese beiden Funktionen bekommen ihren
            Namen mit AS, sonst heißt die Spalte wie die Formel und nicht wie verlangt.
        """),
        c("""
            SELECT vorname || ' ' || nachname AS name
            FROM schueler
        """),
        "In MySQL und MariaDB verbindest du Texte mit CONCAT, weil || dort oft kein Verbinden ist, sondern ein Oder.",
        [
            Q(
                "Womit verbindet diese SQLite-Version zwei Texte?",
                ["CONCAT", "+", "||", "&"],
                2,
                "Zwei Texte verbindet der Operator ||, CONCAT kann diese Version nicht.",
            ),
            Q(
                "Wozu steht AS hinter einer Rechnung?",
                [
                    "Die Spalte bekommt einen festen Namen.",
                    "Die Zeilen werden gefiltert.",
                    "Doppelte Werte fallen weg.",
                    "Die Tabelle wird geleert.",
                ],
                0,
                "AS gibt der berechneten Spalte den Namen, den die Ausgabe verlangt.",
            ),
            Q(
                "Was ergibt preis * lager?",
                [
                    "Preis plus Lagerbestand",
                    "Den größeren der beiden Werte",
                    "Preis mal Lagerbestand",
                    "Den Preis als Text",
                ],
                2,
                "Der Stern multipliziert die beiden Spalten Zeile für Zeile.",
            ),
        ],
        [
            A(
                "Voller Name",
                "Bilde für jeden Schüler den vollen Namen aus Vorname, einem Leerzeichen und Nachname. Die Spalte heißt name.",
                c("""
                    SELECT vorname || ' ' || nachname AS name
                    FROM schueler
                """),
                "Hänge Vorname, ein Leerzeichen und Nachname aneinander. Die Spalte heißt name.",
                "schule",
                alt=(c("""
                    SELECT s.vorname || ' ' || s.nachname AS name
                    FROM schueler AS s
                """),),
                falsch=(c("""
                    SELECT vorname || nachname AS name
                    FROM schueler
                """),),
            ),
            A(
                "Doppelter Preis",
                "Zeige den Artikelnamen und den doppelten Preis. Die zweite Spalte heißt doppelt.",
                c("""
                    SELECT name, preis * 2 AS doppelt
                    FROM artikel
                """),
                "Nimm den Preis mal zwei. Die neue Spalte heißt doppelt.",
                "shop",
                alt=(c("""
                    SELECT a.name AS name, a.preis + a.preis AS doppelt
                    FROM artikel AS a
                """),),
                falsch=(c("""
                    SELECT name, preis + 2 AS doppelt
                    FROM artikel
                """),),
            ),
            A(
                "Tore zusammen",
                "Zeige von jedem Spiel die Heimnummer, die Gastnummer und die Summe aus Heimtoren und Gasttoren. Die Summe heißt tore.",
                c("""
                    SELECT heim_id, gast_id, heim_tore + gast_tore AS tore
                    FROM spiel
                """),
                "Addiere Heimtore und Gasttore. Die neue Spalte heißt tore.",
                "fussball",
                alt=(c("""
                    SELECT s.heim_id AS heim_id, s.gast_id AS gast_id, (s.heim_tore + s.gast_tore) AS tore
                    FROM spiel AS s
                """),),
                falsch=(c("""
                    SELECT heim_id, gast_id, heim_tore - gast_tore AS tore
                    FROM spiel
                """),),
            ),
            A(
                "Länge des Titels",
                "Zeige zu jedem Buch den Titel und wie viele Zeichen der Titel hat. Die zweite Spalte heißt laenge.",
                c("""
                    SELECT titel, length(titel) AS laenge
                    FROM buch
                """),
                "Zähle die Zeichen des Titels, Leerzeichen zählen mit. Die neue Spalte heißt laenge.",
                "bibliothek",
                alt=(c("""
                    SELECT b.titel AS titel, LENGTH(b.titel) AS laenge
                    FROM buch AS b
                """),),
                falsch=(c("""
                    SELECT titel, length(titel) + 1 AS laenge
                    FROM buch
                """),),
            ),
            A(
                "Großbuchstaben",
                "Zeige jeden Klassennamen in Großbuchstaben. Die Spalte heißt gross.",
                c("""
                    SELECT upper(name) AS gross
                    FROM klasse
                """),
                "Wandle die Buchstaben des Klassennamens in große Buchstaben um. Die Spalte heißt gross.",
                "schule",
                alt=(c("""
                    SELECT UPPER(k.name) AS gross
                    FROM klasse AS k
                """),),
                falsch=(c("""
                    SELECT lower(name) AS gross
                    FROM klasse
                """),),
            ),
            A(
                "Lagerwert",
                "Zeige den Artikelnamen und den Wert aus Preis mal Lagerbestand. Die zweite Spalte heißt wert.",
                c("""
                    SELECT name, preis * lager AS wert
                    FROM artikel
                """),
                "Multipliziere Preis und Lagerbestand. Die neue Spalte heißt wert.",
                "shop",
                alt=(c("""
                    SELECT a.name AS name, (a.preis * a.lager) AS wert
                    FROM artikel AS a
                """),),
                falsch=(c("""
                    SELECT name, preis + lager AS wert
                    FROM artikel
                """),),
            ),
            A(
                "Ein Punkt weniger",
                "Zeige die Punkte und daneben die Punkte minus 1. Die zweite Spalte heißt zuvor.",
                c("""
                    SELECT punkte, punkte - 1 AS zuvor
                    FROM note
                """),
                "Ziehe von den Punkten eins ab. Die neue Spalte heißt zuvor.",
                "schule",
                alt=(c("""
                    SELECT n.punkte AS punkte, (n.punkte - 1) AS zuvor
                    FROM note AS n
                """),),
                falsch=(c("""
                    SELECT punkte, punkte + 1 AS zuvor
                    FROM note
                """),),
            ),
            A(
                "Doppelte Tore",
                "Zeige den Spielernamen und die Tore mal zwei. Die zweite Spalte heißt doppelt.",
                c("""
                    SELECT name, tore * 2 AS doppelt
                    FROM spieler
                """),
                "Verdopple die Tore. Die neue Spalte heißt doppelt.",
                "fussball",
                alt=(c("""
                    SELECT s.name AS name, s.tore + s.tore AS doppelt
                    FROM spieler AS s
                """),),
                falsch=(c("""
                    SELECT name, tore + 2 AS doppelt
                    FROM spieler
                """),),
            ),
        ],
        "schule",
    ),
    lektion(
        "l06",
        "Doppelte Werte",
        1,
        "Derselbe Wert steht oft in vielen Zeilen. Manchmal willst du ihn nur einmal sehen.",
        text("""
            SELECT stadt FROM kunde zeigt die Stadt jeder Zeile. Wohnen zwei Kunden in Detmold,
            steht Detmold zweimal in der Ausgabe. DISTINCT zieht gleiche Ausgabezeilen zusammen.
            SELECT DISTINCT stadt FROM kunde zeigt jede Stadt nur einmal.

            Es zählen nur die Spalten, die hinter SELECT stehen. SELECT DISTINCT position
            FROM spieler merkt sich jede Position einmal, auch wenn drei Spieler stürmen.
            Die Namen der Spieler spielen dann keine Rolle, weil sie nicht in der Ausgabe
            stehen. SELECT DISTINCT buch_id FROM ausleihe zeigt jedes ausgeliehene Buch einmal,
            auch wenn es zweimal verliehen wurde.

            Kommen in der gewählten Spalte keine Doppelten vor, ändert DISTINCT das Ergebnis
            nicht. Deshalb nimmt man es dort, wo ein Wert wirklich mehrfach steht: dieselbe
            Stadt, dieselbe Position, derselbe Leser, dieselbe Nummer. Verschiedene Werte
            bleiben alle erhalten. Es fällt nur die Wiederholung weg.

            DISTINCT filtert nicht nach einer Bedingung und sortiert nicht. WHERE würde Zeilen
            nach einem Kriterium streichen. DISTINCT streicht nur Ausgabezeilen, die in allen
            genannten Spalten gleich sind. Ohne ORDER BY ist die Reihenfolge nicht festgelegt
            und hier auch nicht gefragt.

            Eine Summe oder eine Anzahl brauchst du dafür nicht. Du willst den Wert selbst
            einmal sehen, nicht ausrechnen, wie oft er vorkommt.
        """),
        c("""
            SELECT DISTINCT stadt
            FROM kunde
        """),
        "DISTINCT schreibst du in MySQL und MariaDB in derselben Schreibweise.",
        [
            Q(
                "Was macht DISTINCT mit der Ausgabe?",
                [
                    "Es sortiert die Zeilen von A bis Z.",
                    "Es löscht die Tabelle.",
                    "Es lässt jede Wertekombination nur einmal stehen.",
                    "Es zählt die Zeilen.",
                ],
                2,
                "DISTINCT entfernt Wiederholungen und lässt jeden Ausgabe-Wert nur einmal übrig.",
            ),
            Q(
                "Was bleibt von Detmold, Detmold und Herford mit DISTINCT?",
                [
                    "Nur Detmold",
                    "Detmold und Herford",
                    "Detmold, Detmold und Herford",
                    "Nur Herford",
                ],
                1,
                "Das zweite Detmold fällt weg, zwei verschiedene Städte bleiben beide stehen.",
            ),
            Q(
                "Braucht DISTINCT ein ORDER BY?",
                [
                    "Ja, sonst gibt es einen Fehler.",
                    "Nur bei Zahlen",
                    "Nur bei Texten",
                    "Nein, die Sortierung ist eine eigene Frage.",
                ],
                3,
                "DISTINCT und die Sortierung sind unabhängig voneinander.",
            ),
        ],
        [
            A(
                "Städte einmal",
                "Zeige die Städte der Kunden, jede Stadt nur einmal.",
                c("""
                    SELECT DISTINCT stadt
                    FROM kunde
                """),
                "Dieselbe Stadt darf nur einmal in der Ausgabe stehen.",
                "shop",
                alt=(c("""
                    SELECT DISTINCT k.stadt AS stadt
                    FROM kunde AS k
                """),),
                falsch=(c("""
                    SELECT stadt
                    FROM kunde
                """),),
            ),
            A(
                "Positionen einmal",
                "Zeige die Positionen der Spieler, jede Position nur einmal.",
                c("""
                    SELECT DISTINCT position
                    FROM spieler
                """),
                "Dieselbe Position darf nicht mehrfach in der Ausgabe stehen.",
                "fussball",
                alt=(c("""
                    SELECT DISTINCT s.position AS position
                    FROM spieler AS s
                """),),
                falsch=(c("""
                    SELECT position
                    FROM spieler
                """),),
            ),
            A(
                "Leser einmal",
                "Zeige die Namen der Leser, jeden Namen nur einmal.",
                c("""
                    SELECT DISTINCT leser
                    FROM ausleihe
                """),
                "Wer mehrfach ausgeliehen hat, steht trotzdem nur in einer Zeile.",
                "bibliothek",
                alt=(c("""
                    SELECT DISTINCT a.leser AS leser
                    FROM ausleihe AS a
                """),),
                falsch=(c("""
                    SELECT leser
                    FROM ausleihe
                """),),
            ),
            A(
                "Bücher einmal",
                "Zeige die Nummern der ausgeliehenen Bücher, jede Nummer nur einmal.",
                c("""
                    SELECT DISTINCT buch_id
                    FROM ausleihe
                """),
                "Ein Buch, das mehrfach verliehen wurde, erscheint nur einmal.",
                "bibliothek",
                alt=(c("""
                    SELECT DISTINCT a.buch_id AS buch_id
                    FROM ausleihe AS a
                """),),
                falsch=(c("""
                    SELECT buch_id
                    FROM ausleihe
                """),),
            ),
            A(
                "Fächer einmal",
                "Zeige die Nummern der Fächer, die eine Note haben, jede Nummer nur einmal.",
                c("""
                    SELECT DISTINCT fach_id
                    FROM note
                """),
                "Ein Fach mit mehreren Noten erscheint nur einmal.",
                "schule",
                alt=(c("""
                    SELECT DISTINCT n.fach_id AS fach_id
                    FROM note AS n
                """),),
                falsch=(c("""
                    SELECT fach_id
                    FROM note
                """),),
            ),
            A(
                "Schüler einmal",
                "Zeige die Nummern der Schüler, die eine Note haben, jede Nummer nur einmal.",
                c("""
                    SELECT DISTINCT schueler_id
                    FROM note
                """),
                "Ein Schüler mit mehreren Noten erscheint nur einmal.",
                "schule",
                alt=(c("""
                    SELECT DISTINCT n.schueler_id AS schueler_id
                    FROM note AS n
                """),),
                falsch=(c("""
                    SELECT schueler_id
                    FROM note
                """),),
            ),
            A(
                "Kunden einmal",
                "Zeige die Nummern der Kunden, die eine Bestellung haben, jede Nummer nur einmal.",
                c("""
                    SELECT DISTINCT kunde_id
                    FROM bestellung
                """),
                "Ein Kunde mit mehreren Bestellungen erscheint nur einmal.",
                "shop",
                alt=(c("""
                    SELECT DISTINCT b.kunde_id AS kunde_id
                    FROM bestellung AS b
                """),),
                falsch=(c("""
                    SELECT kunde_id
                    FROM bestellung
                """),),
            ),
            A(
                "Artikel einmal",
                "Zeige die Nummern der Artikel, die in einer Bestellung stehen, jede Nummer nur einmal.",
                c("""
                    SELECT DISTINCT artikel_id
                    FROM position
                """),
                "Ein Artikel, der in mehreren Bestellungen steht, erscheint nur einmal.",
                "shop",
                alt=(c("""
                    SELECT DISTINCT p.artikel_id AS artikel_id
                    FROM position AS p
                """),),
                falsch=(c("""
                    SELECT artikel_id
                    FROM position
                """),),
            ),
        ],
        "shop",
    ),
]


GLOSSARY = [
    begriff(
        "Abfrage",
        "Eine Abfrage liest Daten und liefert eine Ergebnistabelle. Sie beginnt mit SELECT und nennt mit FROM die Tabelle.",
        "SELECT vorname FROM schueler",
    ),
    begriff(
        "Tabelle",
        "Eine Tabelle speichert gleichartige Dinge in Spalten und Zeilen, zum Beispiel alle Schüler oder alle Bücher.",
        "SELECT name, raum FROM klasse",
    ),
    begriff(
        "Spalte",
        "Eine Spalte ist eine Eigenschaft aller Zeilen, zum Beispiel vorname oder preis. SELECT wählt die Spalten der Ausgabe.",
        "SELECT vorname, nachname FROM schueler",
    ),
    begriff(
        "Zeile",
        "Eine Zeile ist ein einzelner Eintrag in der Tabelle, zum Beispiel ein Schüler oder ein Spiel. WHERE lässt Zeilen weg.",
        "SELECT name FROM artikel WHERE preis < 10",
    ),
    begriff(
        "Bedingung",
        "Eine Bedingung steht hinter WHERE und prüft jede Zeile. Nur wo sie stimmt, bleibt die Zeile im Ergebnis.",
        "SELECT name FROM spieler WHERE position = 'Sturm'",
    ),
    begriff(
        "Sortierung",
        "Die Sortierung legt die Reihenfolge der Ausgabe fest. ORDER BY sortiert aufsteigend, ORDER BY ... DESC absteigend.",
        "SELECT vorname FROM schueler ORDER BY vorname",
    ),
    begriff(
        "Muster",
        "Ein Muster sucht einen Text, der nicht genau festliegt. LIKE mit Prozentzeichen trifft zum Beispiel jeden Vornamen, der ein a enthält.",
        "SELECT vorname FROM schueler WHERE vorname LIKE '%a%'",
    ),
    begriff(
        "Leeres Feld",
        "Ein leeres Feld hat keinen Eintrag. In SQL ist das NULL. Du prüfst es mit IS NULL, nicht mit einem Gleichheitszeichen.",
        "SELECT vorname FROM schueler WHERE klasse_id IS NULL",
    ),
    begriff(
        "Alias",
        "Ein Alias ist ein Name, den du mit AS vergibst. So heißt eine Rechnung in der Ausgabe doppelt oder name statt wie die Formel.",
        "SELECT vorname || ' ' || nachname AS name FROM schueler",
    ),
    begriff(
        "Doppelte Werte",
        "Doppelte Werte sind gleiche Ausgaben, die mehrfach vorkommen. DISTINCT lässt jede Kombination nur einmal stehen.",
        "SELECT DISTINCT stadt FROM kunde",
    ),
    begriff(
        "Primärschlüssel",
        "Der Primärschlüssel erkennt jede Zeile eindeutig, meist die Spalte id. PRIMARY KEY verbietet doppelte und leere Werte.",
        "id INTEGER PRIMARY KEY",
    ),
    begriff(
        "Grenze",
        "LIMIT schneidet das Ergebnis nach einer Anzahl Zeilen ab. Zusammen mit einer Sortierung sind das die ersten Zeilen in dieser Reihenfolge.",
        "SELECT vorname FROM schueler ORDER BY vorname LIMIT 3",
    ),
    begriff(
        "Datentyp",
        "Der Datentyp sagt, was in einer Spalte steht. INTEGER ist eine ganze Zahl, TEXT ein Text, REAL eine Kommazahl.",
        "name TEXT",
    ),
    begriff(
        "Bereich",
        "BETWEEN prüft, ob ein Wert zwischen zwei Grenzen liegt. Beide Enden zählen mit.",
        "SELECT name FROM artikel WHERE preis BETWEEN 2 AND 12",
    ),
]
