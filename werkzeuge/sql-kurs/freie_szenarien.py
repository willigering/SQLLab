# Freie Aufgaben zu den Szenarien IT-Tickets, Netzwerk, Klinik (erfunden), Personal und Warenlager.
# Sie werden hinten angehängt, damit die Ids der älteren Aufgaben (fl1 …) gleich bleiben.
from baukasten import A, T, c


def N(titel, ziel, text, loesung, tipp, db, alt, falsch, thema, probe="", extra=()):
    return A(titel, text + "\n\nLernziel: " + ziel, c(loesung), tipp, db, probe=probe,
             alt=tuple(c(x) for x in alt), falsch=tuple(c(x) for x in falsch), thema=thema, extra=extra)


LEICHT = [
    N("Dringende Meldungen", "Zeilen nach zwei Bedingungen gleichzeitig auswählen.",
      "Der Bereitschaftsdienst braucht die Betreffzeilen aller offenen Tickets mit Priorität 1 oder 2.",
      """SELECT betreff FROM ticket WHERE status = 'offen' AND prioritaet <= 2""",
      "Beide Bedingungen müssen zusammen gelten. Eine kleine Zahl bedeutet dringend.", "ticket",
      ["""SELECT betreff FROM ticket WHERE prioritaet IN (1, 2) AND status = 'offen'"""],
      ["""SELECT betreff FROM ticket WHERE status = 'offen' OR prioritaet <= 2"""], "IT-Tickets"),
    N("Niemand zuständig", "Fehlende Werte sicher finden.",
      "Welche Tickets haben noch keinen Techniker? Zeige Nummer (id) und Betreff.",
      """SELECT id, betreff FROM ticket WHERE techniker_id IS NULL""",
      "Ein fehlender Wert ist mit keinem Gleichheitszeichen zu finden.", "ticket",
      ["""SELECT t.id, t.betreff FROM ticket AS t WHERE t.techniker_id IS NULL"""],
      ["""SELECT id, betreff FROM ticket WHERE techniker_id = 0"""], "IT-Tickets",
      extra=(T("ticket\nUPDATE ticket SET techniker_id = NULL WHERE id = 1;"),)),
    N("Meldungen der ersten Märztage", "Einen Zeitraum mit beiden Rändern angeben.",
      "Zeige Betreff und Erstelldatum aller Tickets vom 4. bis einschließlich 5. März 2025.",
      """SELECT betreff, erstellt FROM ticket WHERE erstellt BETWEEN '2025-03-04' AND '2025-03-05'""",
      "Das Datum steht als Jahr-Monat-Tag in der Tabelle und lässt sich so vergleichen.", "ticket",
      ["""SELECT betreff, erstellt FROM ticket WHERE erstellt >= '2025-03-04' AND erstellt <= '2025-03-05'"""],
      ["""SELECT betreff, erstellt FROM ticket WHERE erstellt > '2025-03-04' AND erstellt <= '2025-03-05'"""], "IT-Tickets"),
    N("Lager-Netz", "Nach einem Zahlenwert filtern und das Ergebnis sortieren.",
      "Liste die Hostnamen aller Geräte im VLAN 20, alphabetisch.",
      """SELECT hostname FROM geraet WHERE vlan = 20 ORDER BY hostname""",
      "Erst auswählen, dann die Reihenfolge festlegen.", "netz",
      ["""SELECT g.hostname FROM geraet AS g WHERE g.vlan = 20 ORDER BY g.hostname ASC"""],
      ["""SELECT hostname FROM geraet WHERE vlan = 20 ORDER BY hostname DESC"""], "Netzwerk"),
    N("Switche im Namen", "Texte nach ihrem Anfang durchsuchen.",
      "Zeige Hostname und IP-Adresse aller Geräte, deren Hostname mit sw- beginnt.",
      """SELECT hostname, ip FROM geraet WHERE hostname LIKE 'sw-%'""",
      "Ein Platzhalter steht für den beliebigen Rest des Namens.", "netz",
      ["""SELECT hostname, ip FROM geraet WHERE substr(hostname, 1, 3) = 'sw-'"""],
      ["""SELECT hostname, ip FROM geraet WHERE hostname = 'sw-'"""], "Netzwerk",
      extra=(T("netz\nINSERT INTO geraet (id, hostname, typ, ip, vlan, standort_id) VALUES (20, 'sw-neu', 'Switch', '10.0.0.9', 1, 1);"),)),
    N("Verwendete Netze", "Doppelte und fehlende Werte aus einer Liste entfernen.",
      "Welche VLAN-Nummern kommen bei den Geräten vor? Jede Nummer nur einmal, aufsteigend. Geräte ohne VLAN zählen nicht.",
      """SELECT DISTINCT vlan FROM geraet WHERE vlan IS NOT NULL ORDER BY vlan""",
      "Zwei Dinge stören: Wiederholungen und leere Felder.", "netz",
      ["""SELECT vlan FROM geraet WHERE vlan IS NOT NULL GROUP BY vlan ORDER BY vlan"""],
      ["""SELECT vlan FROM geraet WHERE vlan IS NOT NULL ORDER BY vlan"""], "Netzwerk"),
    N("Noch auf Station", "Laufende Vorgänge an einem leeren Enddatum erkennen.",
      "Zeige Patientennummer (patient_id) und Aufnahmetag aller Aufenthalte, die noch nicht beendet sind.",
      """SELECT patient_id, aufnahme FROM aufenthalt WHERE entlassung IS NULL""",
      "Wer noch da ist, hat kein Entlassungsdatum.", "klinik",
      ["""SELECT a.patient_id, a.aufnahme FROM aufenthalt AS a WHERE a.entlassung IS NULL"""],
      ["""SELECT patient_id, aufnahme FROM aufenthalt WHERE entlassung IS NOT NULL"""], "Klinik"),
    N("Lebensjahre berechnen", "Mit Spalten rechnen und das Ergebnis benennen.",
      "Zeige zu jedem Patienten den Namen und in der Spalte alter_2025, wie viele Lebensjahre er im Jahr 2025 erreicht.",
      """SELECT name, 2025 - geburtsjahr AS alter_2025 FROM patient""",
      "Die gesuchte Zahl steht nirgends, sie ergibt sich aus zwei Jahreszahlen.", "klinik",
      ["""SELECT p.name, (2025 - p.geburtsjahr) AS alter_2025 FROM patient p"""],
      ["""SELECT name, geburtsjahr - 2025 AS alter_2025 FROM patient"""], "Klinik"),
    N("Nachbestellen", "Zwei Spalten derselben Zeile miteinander vergleichen.",
      "Welche Teile liegen unter ihrem Mindestbestand? Zeige Bezeichnung, Bestand und Mindestbestand.",
      """SELECT bezeichnung, bestand, mindestbestand FROM teil WHERE bestand < mindestbestand""",
      "Die Grenze ist bei jedem Teil eine andere und steht in derselben Zeile.", "lager",
      ["""SELECT bezeichnung, bestand, mindestbestand FROM teil WHERE mindestbestand > bestand"""],
      ["""SELECT bezeichnung, bestand, mindestbestand FROM teil WHERE bestand < 5"""], "Warenlager"),
    N("Neueste Einstellungen", "Eine Rangfolge bilden und nur die Spitze zeigen.",
      "Zeige Name und Eintrittsdatum der zwei zuletzt eingestellten Personen, die neueste zuerst.",
      """SELECT name, eintritt FROM mitarbeiter ORDER BY eintritt DESC LIMIT 2""",
      "Sortiere zuerst passend, dann genügen die ersten Zeilen.", "personal",
      ["""SELECT m.name, m.eintritt FROM mitarbeiter AS m ORDER BY m.eintritt DESC LIMIT 2 OFFSET 0"""],
      ["""SELECT name, eintritt FROM mitarbeiter ORDER BY eintritt LIMIT 2"""], "Personal"),
    N("Visitenschild", "Texte zusammensetzen (SQLite-Schreibweise).",
      "Erzeuge eine Spalte schild im Format Name (Eintrittsjahr), zum Beispiel Kai Roth (2019).",
      """SELECT name || ' (' || substr(eintritt, 1, 4) || ')' AS schild FROM mitarbeiter""",
      "SQLite verbindet Texte mit zwei senkrechten Strichen. MySQL und MariaDB nutzen dafür die Funktion CONCAT.", "personal",
      ["""SELECT name || ' (' || strftime('%Y', eintritt) || ')' AS schild FROM mitarbeiter"""],
      ["""SELECT name || ' ' || substr(eintritt, 1, 4) AS schild FROM mitarbeiter"""], "Personal"),
    N("Meldungen aus Detmold", "Texte nach einem Muster durchsuchen.",
      "Im Büro Detmold ist die Internetleitung schlecht. Zeige Nummer (id) und Betreff aller Tickets, deren Betreff mit dem Ortsnamen Detmold beginnt.",
      """SELECT id, betreff FROM ticket WHERE betreff LIKE 'Detmold%'""",
      "Der Rest des Betreffs ist egal. Ein Platzhalter steht für beliebig viele Zeichen.", "ticket",
      ["""SELECT id, betreff FROM ticket WHERE substr(betreff, 1, 7) = 'Detmold'"""],
      ["""SELECT id, betreff FROM ticket WHERE betreff LIKE 'Detmold'"""], "IT-Tickets",
      extra=(T("ticket\nINSERT INTO ticket (id, betreff, prioritaet, status, techniker_id, erstellt, geloest) VALUES (20, 'Detmold: DSL nur 6 Mbit', 2, 'offen', 1, '2025-03-08', NULL), (21, 'Drucker in Detmold klemmt', 3, 'offen', 2, '2025-03-08', NULL);"),)),
]

MITTEL = [
    N("Last je Status", "Zeilen zu Gruppen zusammenfassen und zählen.",
      "Zeige zu jedem Ticketstatus in der Spalte anzahl, wie viele Tickets ihn haben.",
      """SELECT status, COUNT(*) AS anzahl FROM ticket GROUP BY status""",
      "Pro Status soll genau eine Zeile entstehen.", "ticket",
      ["""SELECT status, COUNT(id) AS anzahl FROM ticket GROUP BY status"""],
      ["""SELECT status, COUNT(techniker_id) AS anzahl FROM ticket GROUP BY status"""], "IT-Tickets"),
    N("Auch ohne Arbeit", "Beim Verbinden Zeilen ohne Partner behalten.",
      "Zeige jeden Techniker mit der Anzahl seiner noch nicht gelösten Tickets (Spalte offen). Wer keines hat, erscheint mit 0.",
      """SELECT te.name, COUNT(ti.id) AS offen FROM techniker AS te LEFT JOIN ticket AS ti ON ti.techniker_id = te.id AND ti.status <> 'geloest' GROUP BY te.id""",
      "Überlege, ob die Statusbedingung beim Verbinden oder erst danach greifen darf.", "ticket",
      ["""SELECT name, (SELECT COUNT(*) FROM ticket WHERE ticket.techniker_id = techniker.id AND status <> 'geloest') AS offen FROM techniker"""],
      ["""SELECT te.name, COUNT(ti.id) AS offen FROM techniker AS te LEFT JOIN ticket AS ti ON ti.techniker_id = te.id WHERE ti.status <> 'geloest' GROUP BY te.id"""], "IT-Tickets"),
    N("Bearbeitungsdauer", "Tage zwischen zwei Datumswerten berechnen (SQLite-Schreibweise).",
      "Zeige für jedes gelöste Ticket den Betreff und in der Spalte tage die Zahl der Tage vom Erstellen bis zur Lösung.",
      """SELECT betreff, CAST(julianday(geloest) - julianday(erstellt) AS INTEGER) AS tage FROM ticket WHERE geloest IS NOT NULL""",
      "SQLite rechnet mit julianday. MySQL und MariaDB haben dafür DATEDIFF.", "ticket",
      ["""SELECT betreff, julianday(geloest) - julianday(erstellt) AS tage FROM ticket WHERE geloest IS NOT NULL"""],
      ["""SELECT betreff, geloest - erstellt AS tage FROM ticket WHERE geloest IS NOT NULL"""], "IT-Tickets"),
    N("Standorte mit vielen Geräten", "Gruppen nach ihrem Ergebnis filtern.",
      "Welche Standorte haben mindestens 3 Geräte? Zeige den Namen und die Anzahl in der Spalte geraete.",
      """SELECT s.name, COUNT(*) AS geraete FROM standort AS s JOIN geraet AS g ON g.standort_id = s.id GROUP BY s.id HAVING COUNT(*) >= 3""",
      "Die Bedingung betrifft die fertige Gruppe, nicht das einzelne Gerät.", "netz",
      ["""SELECT name, geraete FROM (SELECT s.name AS name, COUNT(g.id) AS geraete FROM standort s JOIN geraet g ON g.standort_id = s.id GROUP BY s.id) WHERE geraete >= 3"""],
      ["""SELECT s.name, COUNT(*) AS geraete FROM standort AS s JOIN geraet AS g ON g.standort_id = s.id GROUP BY s.id HAVING COUNT(*) > 3"""], "Netzwerk"),
    N("Kabelplan", "Dieselbe Tabelle zweimal mit verschiedenen Rollen verbinden.",
      "Zeige jede Verbindung mit den Hostnamen beider Enden (Spalten oben und unten) und der Geschwindigkeit mbit.",
      """SELECT o.hostname AS oben, u.hostname AS unten, v.mbit FROM verbindung AS v JOIN geraet AS o ON o.id = v.oben_id JOIN geraet AS u ON u.id = v.unten_id""",
      "Die Geräteliste wird zweimal gebraucht, jedes Mal unter einem anderen Kurznamen.", "netz",
      ["""SELECT (SELECT hostname FROM geraet WHERE id = oben_id) AS oben, (SELECT hostname FROM geraet WHERE id = unten_id) AS unten, mbit FROM verbindung"""],
      ["""SELECT u.hostname AS oben, o.hostname AS unten, v.mbit FROM verbindung AS v JOIN geraet AS o ON o.id = v.oben_id JOIN geraet AS u ON u.id = v.unten_id"""], "Netzwerk"),
    N("Freie Betten", "Eine Summe aus einer zweiten Tabelle von einem Grundwert abziehen.",
      "Zeige je Station den Namen und in der Spalte frei, wie viele Betten gerade nicht belegt sind.",
      """SELECT s.name, s.betten - COUNT(a.id) AS frei FROM station AS s LEFT JOIN aufenthalt AS a ON a.station_id = s.id AND a.entlassung IS NULL GROUP BY s.id""",
      "Auch eine leere Station muss in der Liste stehen. Beendete Aufenthalte belegen kein Bett.", "klinik",
      ["""SELECT name, betten - (SELECT COUNT(*) FROM aufenthalt WHERE station_id = station.id AND entlassung IS NULL) AS frei FROM station"""],
      ["""SELECT s.name, s.betten - COUNT(a.id) AS frei FROM station AS s LEFT JOIN aufenthalt AS a ON a.station_id = s.id GROUP BY s.id"""], "Klinik"),
    N("Wiederkehrer", "Personen finden, die mehrfach vorkommen.",
      "Welche Patienten waren mehr als einmal aufgenommen? Zeige nur die Namen.",
      """SELECT p.name FROM patient AS p JOIN aufenthalt AS a ON a.patient_id = p.id GROUP BY p.id HAVING COUNT(*) > 1""",
      "Zähle die Aufenthalte je Person.", "klinik",
      ["""SELECT name FROM patient WHERE (SELECT COUNT(*) FROM aufenthalt WHERE patient_id = patient.id) > 1"""],
      ["""SELECT DISTINCT p.name FROM patient AS p JOIN aufenthalt AS a ON a.patient_id = p.id"""], "Klinik",
      extra=(T("klinik\nINSERT INTO aufenthalt (id, patient_id, station_id, aufnahme) VALUES (9, 5, 3, '2025-03-01'), (10, 5, 3, '2025-04-01');"),)),
    N("Über dem Schnitt", "Mit einem berechneten Vergleichswert filtern.",
      "Zeige Name und Gehalt aller Personen, die mehr als das durchschnittliche Gehalt der ganzen Firma verdienen.",
      """SELECT name, gehalt FROM mitarbeiter WHERE gehalt > (SELECT AVG(gehalt) FROM mitarbeiter)""",
      "Der Durchschnitt muss zuerst für sich berechnet werden.", "personal",
      ["""SELECT m.name, m.gehalt FROM mitarbeiter m, (SELECT AVG(gehalt) AS schnitt FROM mitarbeiter) s WHERE m.gehalt > s.schnitt"""],
      ["""SELECT name, gehalt FROM mitarbeiter WHERE gehalt > 4000"""], "Personal"),
    N("Wer berichtet an wen", "Eine Tabelle mit sich selbst verbinden.",
      "Zeige jede Person (Spalte person) mit dem Namen ihrer Leitung (Spalte leitung). Ganz oben bleibt das Feld leer.",
      """SELECT m.name AS person, l.name AS leitung FROM mitarbeiter AS m LEFT JOIN mitarbeiter AS l ON l.id = m.leitung_id""",
      "Die Leitung ist selbst eine Zeile derselben Tabelle.", "personal",
      ["""SELECT name AS person, (SELECT x.name FROM mitarbeiter x WHERE x.id = mitarbeiter.leitung_id) AS leitung FROM mitarbeiter"""],
      ["""SELECT m.name AS person, l.name AS leitung FROM mitarbeiter AS m JOIN mitarbeiter AS l ON l.id = m.leitung_id"""], "Personal"),
    N("Bestellliste mit Lieferant", "Fehlende Angaben durch einen Ersatztext sichtbar machen.",
      "Zeige für alle Teile unter Mindestbestand die Bezeichnung, die Fehlmenge bis zum Mindestbestand (Spalte fehlt) und den Lieferantennamen (Spalte lieferant). Ohne Lieferant steht dort unbekannt.",
      """SELECT t.bezeichnung, t.mindestbestand - t.bestand AS fehlt, COALESCE(l.name, 'unbekannt') AS lieferant FROM teil AS t LEFT JOIN lieferant AS l ON l.id = t.lieferant_id WHERE t.bestand < t.mindestbestand""",
      "Es gibt eine Funktion, die den ersten vorhandenen Wert nimmt.", "lager",
      ["""SELECT t.bezeichnung, t.mindestbestand - t.bestand AS fehlt, IFNULL(l.name, 'unbekannt') AS lieferant FROM teil t LEFT JOIN lieferant l ON t.lieferant_id = l.id WHERE t.mindestbestand > t.bestand"""],
      ["""SELECT t.bezeichnung, t.mindestbestand - t.bestand AS fehlt, l.name AS lieferant FROM teil AS t JOIN lieferant AS l ON l.id = t.lieferant_id WHERE t.bestand < t.mindestbestand"""], "Warenlager"),
    N("Zugang und Abgang", "Eine Summe nach dem Vorzeichen aufteilen.",
      "Zeige je Teilenummer (teil_id) die Summe aller Zugänge (Spalte zugang) und aller Abgänge als positive Zahl (Spalte abgang).",
      """SELECT teil_id, SUM(CASE WHEN menge > 0 THEN menge ELSE 0 END) AS zugang, SUM(CASE WHEN menge < 0 THEN -menge ELSE 0 END) AS abgang FROM bewegung GROUP BY teil_id""",
      "Innerhalb der Summe lässt sich je Zeile entscheiden, was gezählt wird.", "lager",
      ["""SELECT teil_id, SUM(MAX(menge, 0)) AS zugang, SUM(MAX(-menge, 0)) AS abgang FROM bewegung GROUP BY teil_id"""],
      ["""SELECT teil_id, SUM(menge) AS zugang, SUM(-menge) AS abgang FROM bewegung GROUP BY teil_id"""], "Warenlager"),
    N("Detmold wartet noch", "Zeilen nach Muster und Status zählen.",
      "Die Leitung nach Detmold macht Ärger. Wie viele Tickets, deren Betreff mit Detmold beginnt, sind noch offen? Die Spalte heißt anzahl.",
      """SELECT COUNT(*) AS anzahl FROM ticket WHERE betreff LIKE 'Detmold%' AND status = 'offen'""",
      "Erst nach dem Betreff und dem Status auswählen, dann zählen.", "ticket",
      ["""SELECT COUNT(id) AS anzahl FROM ticket WHERE status = 'offen' AND betreff LIKE 'Detmold%'"""],
      ["""SELECT COUNT(*) AS anzahl FROM ticket WHERE betreff LIKE 'Detmold%'"""], "IT-Tickets",
      extra=(T("ticket\nINSERT INTO ticket (id, betreff, prioritaet, status, techniker_id, erstellt, geloest) VALUES (20, 'Detmold: DSL nur 6 Mbit', 2, 'offen', 1, '2025-03-08', NULL), (21, 'Detmold: Leitung fällt aus', 1, 'offen', 1, '2025-03-09', NULL), (22, 'Drucker in Detmold klemmt', 3, 'offen', 2, '2025-03-08', NULL);"),)),
]

SCHWER = [
    N("Ticket übernehmen", "Genau die gemeinten Zeilen ändern.",
      "Nora Lind (Nummer 1) übernimmt alle offenen Tickets, die noch niemandem gehören. Ihr Status wird in Arbeit.",
      """UPDATE ticket SET techniker_id = 1, status = 'in Arbeit' WHERE techniker_id IS NULL AND status = 'offen'""",
      "Prüfe vor dem Ändern in Gedanken, welche Zeilen deine Bedingung trifft.", "ticket",
      ["""UPDATE ticket SET status = 'in Arbeit', techniker_id = (SELECT id FROM techniker WHERE name = 'Nora Lind') WHERE status = 'offen' AND techniker_id IS NULL"""],
      ["""UPDATE ticket SET techniker_id = 1, status = 'in Arbeit' WHERE status = 'offen'"""], "Ändern",
      probe="SELECT id, status, techniker_id FROM ticket ORDER BY id"),
    N("Probelauf zurücknehmen", "Mit Sicherungspunkten einen Teil einer Transaktion verwerfen.",
      "Setze in einer Transaktion zuerst Ticket 1 auf in Arbeit. Probiere danach aus, alle Tickets zu entfernen, und nimm nur diesen zweiten Schritt wieder zurück. Am Ende bleibt die erste Änderung dauerhaft gespeichert.",
      """BEGIN;
UPDATE ticket SET status = 'in Arbeit' WHERE id = 1;
SAVEPOINT probe;
DELETE FROM ticket;
ROLLBACK TO probe;
COMMIT""",
      "Merke dir zwischen den beiden Schritten eine Stelle, zu der du zurückkehren kannst.", "ticket",
      ["""BEGIN TRANSACTION;
UPDATE ticket SET status = 'in Arbeit' WHERE id = 1;
SAVEPOINT vor_dem_leeren;
DELETE FROM ticket WHERE id > 0;
ROLLBACK TO SAVEPOINT vor_dem_leeren;
RELEASE vor_dem_leeren;
COMMIT"""],
      ["""BEGIN;
UPDATE ticket SET status = 'in Arbeit' WHERE id = 1;
DELETE FROM ticket;
ROLLBACK"""], "Transaktion", probe="SELECT id, status FROM ticket ORDER BY id"),
    N("Sicht für die Zentrale", "Eine wiederverwendbare Abfrage als Sicht speichern.",
      "Lege die Sicht offene_dringend an. Sie liefert id und betreff aller nicht gelösten Tickets mit Priorität 1 oder 2.",
      """CREATE VIEW offene_dringend AS SELECT id, betreff FROM ticket WHERE status <> 'geloest' AND prioritaet <= 2""",
      "Eine Sicht speichert die Frage, nicht die Antwort.", "ticket",
      ["""CREATE VIEW offene_dringend (id, betreff) AS SELECT t.id, t.betreff FROM ticket t WHERE t.prioritaet IN (1, 2) AND t.status IN ('offen', 'in Arbeit')"""],
      ["""CREATE VIEW offene_dringend AS SELECT id, betreff FROM ticket WHERE status = 'offen' AND prioritaet <= 2"""], "Sicht",
      probe="SELECT id, betreff FROM offene_dringend ORDER BY id",
      extra=(T("ticket\nUPDATE ticket SET status = 'offen', prioritaet = 1 WHERE id = 3;", "SELECT id, betreff FROM offene_dringend ORDER BY id"),)),
    N("Schneller suchen", "Einen Index über zwei Spalten in sinnvoller Reihenfolge anlegen.",
      "Häufig wird zuerst nach dem Standort und darin nach dem Gerätetyp gesucht. Lege dafür den Index idx_geraet_ort_typ an.",
      """CREATE INDEX idx_geraet_ort_typ ON geraet (standort_id, typ)""",
      "Die Spalte, nach der immer zuerst gesucht wird, steht vorn.", "netz",
      ["""CREATE INDEX IF NOT EXISTS idx_geraet_ort_typ ON geraet(standort_id ASC, typ ASC)"""],
      ["""CREATE INDEX idx_geraet_ort_typ ON geraet (typ, standort_id)"""], "Index",
      probe="SELECT seqno, name FROM pragma_index_info('idx_geraet_ort_typ') ORDER BY seqno"),
    N("Alles hinter einem Switch", "Eine Hierarchie beliebiger Tiefe durchlaufen.",
      "Fällt sw-core aus, sind alle darunter hängenden Geräte betroffen, auch indirekt. Zeige ihre Hostnamen.",
      """WITH RECURSIVE unter(id) AS (
  SELECT unten_id FROM verbindung WHERE oben_id = (SELECT id FROM geraet WHERE hostname = 'sw-core')
  UNION
  SELECT v.unten_id FROM verbindung AS v JOIN unter AS u ON v.oben_id = u.id
)
SELECT g.hostname FROM unter JOIN geraet AS g ON g.id = unter.id""",
      "Eine gemeinsame Tabellenabfrage darf sich selbst aufrufen, bis nichts Neues mehr dazukommt.", "netz",
      ["""WITH RECURSIVE baum(id, hostname) AS (
  SELECT id, hostname FROM geraet WHERE hostname = 'sw-core'
  UNION ALL
  SELECT g.id, g.hostname FROM baum b JOIN verbindung v ON v.oben_id = b.id JOIN geraet g ON g.id = v.unten_id
)
SELECT hostname FROM baum WHERE hostname <> 'sw-core'"""],
      ["""SELECT g.hostname FROM verbindung v JOIN geraet g ON g.id = v.unten_id WHERE v.oben_id = 2"""], "Rekursion",
      extra=(T("netz\nINSERT INTO geraet (id, hostname, typ, ip, vlan, standort_id) VALUES (30, 'pc-neu', 'PC', '10.0.20.40', 20, 2);\nINSERT INTO verbindung (id, oben_id, unten_id, mbit) VALUES (30, 5, 30, 100);"),)),
    N("Entlassen und löschen", "Die Wirkung von Fremdschlüsseln auf abhängige Zeilen nutzen.",
      "Bela Beispiel (Patient 2) verlangt die Löschung seiner Daten. Entferne ihn so, dass auch keine Aufenthalte von ihm zurückbleiben.",
      """DELETE FROM patient WHERE id = 2""",
      "Sieh dir an, was die Tabelle aufenthalt beim Verschwinden eines Patienten selbst erledigt.", "klinik",
      ["""DELETE FROM aufenthalt WHERE patient_id = 2;
DELETE FROM patient WHERE name = 'Bela Beispiel'"""],
      ["""DELETE FROM aufenthalt WHERE patient_id = 2"""], "Integrität",
      probe="SELECT 'patient' AS art, id FROM patient UNION ALL SELECT 'aufenthalt', patient_id FROM aufenthalt ORDER BY art, id"),
    N("Diagnosen sauber ablegen", "Eine n:m-Beziehung mit Zwischentabelle und Schlüsseln entwerfen.",
      "Diagnosen sollen normalisiert gespeichert werden. Lege die Tabelle diagnose (id, text) und die Zwischentabelle befund (aufenthalt_id, diagnose_id) an. In befund bilden beide Spalten zusammen den Primärschlüssel, jede verweist auf ihre Tabelle.",
      """CREATE TABLE diagnose (id INTEGER PRIMARY KEY, text TEXT NOT NULL);
CREATE TABLE befund (
  aufenthalt_id INTEGER NOT NULL REFERENCES aufenthalt(id),
  diagnose_id INTEGER NOT NULL REFERENCES diagnose(id),
  PRIMARY KEY (aufenthalt_id, diagnose_id)
)""",
      "Ein Aufenthalt kann viele Diagnosen haben und umgekehrt. Dafür braucht es eine dritte Tabelle.", "klinik",
      ["""CREATE TABLE diagnose (id INTEGER PRIMARY KEY, text TEXT);
CREATE TABLE befund (
  aufenthalt_id INTEGER NOT NULL,
  diagnose_id INTEGER NOT NULL,
  PRIMARY KEY (aufenthalt_id, diagnose_id),
  FOREIGN KEY (aufenthalt_id) REFERENCES aufenthalt(id),
  FOREIGN KEY (diagnose_id) REFERENCES diagnose(id)
)"""],
      ["""CREATE TABLE diagnose (id INTEGER PRIMARY KEY, text TEXT);
CREATE TABLE befund (aufenthalt_id INTEGER, diagnose_id INTEGER)"""], "Entwurf",
      probe="SELECT f.\"table\" AS ziel, f.\"from\" AS spalte, p.pk > 0 AS teil_des_schluessels FROM pragma_foreign_key_list('befund') AS f JOIN pragma_table_info('befund') AS p ON p.name = f.\"from\" ORDER BY spalte"),
    N("Spitzenverdienst je Abteilung", "Innerhalb von Teilmengen eine Rangfolge bilden.",
      "Zeige für jede Abteilungsnummer die Person mit dem höchsten Gehalt: abteilung_id, name, gehalt.",
      """SELECT abteilung_id, name, gehalt FROM (
  SELECT abteilung_id, name, gehalt, RANK() OVER (PARTITION BY abteilung_id ORDER BY gehalt DESC) AS platz FROM mitarbeiter
) WHERE platz = 1""",
      "Nummeriere die Personen innerhalb jeder Abteilung und behalte den ersten Platz.", "personal",
      ["""SELECT m.abteilung_id, m.name, m.gehalt FROM mitarbeiter m WHERE m.gehalt = (SELECT MAX(x.gehalt) FROM mitarbeiter x WHERE x.abteilung_id = m.abteilung_id)"""],
      ["""SELECT abteilung_id, name, gehalt FROM mitarbeiter ORDER BY gehalt DESC LIMIT 3"""], "Fenster"),
    N("Gehaltsanteil", "Einen Einzelwert ins Verhältnis zu seiner Teilsumme setzen.",
      "Zeige je Person den Namen und in der Spalte anteil ihren Anteil am Gehaltstopf der eigenen Abteilung in ganzen Prozent (gerundet).",
      """SELECT name, CAST(ROUND(100.0 * gehalt / SUM(gehalt) OVER (PARTITION BY abteilung_id)) AS INTEGER) AS anteil FROM mitarbeiter""",
      "Rechne mit Kommazahlen, sonst schneidet die Division alles ab.", "personal",
      ["""WITH topf AS (SELECT abteilung_id, SUM(gehalt) AS alles FROM mitarbeiter GROUP BY abteilung_id)
SELECT m.name, ROUND(m.gehalt * 100.0 / t.alles) AS anteil FROM mitarbeiter m JOIN topf t ON t.abteilung_id = m.abteilung_id"""],
      ["""SELECT name, ROUND(100.0 * gehalt / (SELECT SUM(gehalt) FROM mitarbeiter)) AS anteil FROM mitarbeiter"""], "Fenster"),
    N("Bestandsverlauf", "Eine laufende Summe über die Zeit bilden.",
      "Zeige für Teil 1 und Teil 2 jede Bewegung mit teil_id, tag, menge und in der Spalte verlauf die Summe aller Bewegungen dieses Teils bis dahin.",
      """SELECT teil_id, tag, menge, SUM(menge) OVER (PARTITION BY teil_id ORDER BY tag) AS verlauf FROM bewegung WHERE teil_id IN (1, 2) ORDER BY teil_id, tag""",
      "Die Summe wächst je Teil getrennt in der Reihenfolge der Tage.", "lager",
      ["""SELECT b.teil_id, b.tag, b.menge, (SELECT SUM(x.menge) FROM bewegung x WHERE x.teil_id = b.teil_id AND x.tag <= b.tag) AS verlauf FROM bewegung b WHERE b.teil_id < 3 ORDER BY b.teil_id, b.tag"""],
      ["""SELECT teil_id, tag, menge, SUM(menge) OVER (ORDER BY teil_id, tag) AS verlauf FROM bewegung WHERE teil_id IN (1, 2) ORDER BY teil_id, tag"""], "Fenster"),
    N("Entnahme buchen", "Zwei zusammengehörende Änderungen gemeinsam speichern.",
      "Von Teil 2 werden 10 Stück entnommen. Vermerke eine Bewegung (id 7, Menge -10, Tag 2025-05-20) und senke den Bestand. Beides gehört in eine Transaktion.",
      """BEGIN;
INSERT INTO bewegung (id, teil_id, menge, tag) VALUES (7, 2, -10, '2025-05-20');
UPDATE teil SET bestand = bestand - 10 WHERE id = 2;
COMMIT""",
      "Der Bestand soll sich aus seinem bisherigen Wert ergeben, nicht aus einer festen Zahl.", "lager",
      ["""BEGIN IMMEDIATE;
UPDATE teil SET bestand = bestand + (-10) WHERE id = 2;
INSERT INTO bewegung VALUES (7, 2, -10, '2025-05-20');
COMMIT"""],
      ["""INSERT INTO bewegung (id, teil_id, menge, tag) VALUES (7, 2, -10, '2025-05-20')"""], "Transaktion",
      probe="SELECT t.bestand, b.menge, b.tag FROM teil AS t JOIN bewegung AS b ON b.teil_id = t.id AND b.id = 7 WHERE t.id = 2",
      extra=(T("lager\nUPDATE teil SET bestand = 77 WHERE id = 2;", "SELECT t.bestand, b.menge, b.tag FROM teil AS t JOIN bewegung AS b ON b.teil_id = t.id AND b.id = 7 WHERE t.id = 2"),)),
]
