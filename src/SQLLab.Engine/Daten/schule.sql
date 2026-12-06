CREATE TABLE klasse (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  raum TEXT
);
CREATE TABLE schueler (
  id INTEGER PRIMARY KEY,
  vorname TEXT NOT NULL,
  nachname TEXT NOT NULL,
  klasse_id INTEGER,
  geburt TEXT,
  FOREIGN KEY (klasse_id) REFERENCES klasse(id)
);
CREATE TABLE fach (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL
);
CREATE TABLE note (
  id INTEGER PRIMARY KEY,
  schueler_id INTEGER NOT NULL,
  fach_id INTEGER NOT NULL,
  punkte INTEGER NOT NULL,
  FOREIGN KEY (schueler_id) REFERENCES schueler(id),
  FOREIGN KEY (fach_id) REFERENCES fach(id)
);
INSERT INTO klasse (id, name, raum) VALUES
  (1, '7a', 'R12'),
  (2, '7b', 'R14'),
  (3, '8a', 'R21');
INSERT INTO schueler (id, vorname, nachname, klasse_id, geburt) VALUES
  (1, 'Lena', 'Berg', 1, '2012-04-03'),
  (2, 'Tim', 'Kraft', 1, '2012-11-19'),
  (3, 'Ayla', 'Demir', 2, '2012-01-28'),
  (4, 'Jonas', 'Vogel', 2, '2011-09-02'),
  (5, 'Mara', 'Hoff', 3, '2011-06-15'),
  (6, 'Eli', 'Nguyen', 3, '2011-12-07'),
  (7, 'Noel', 'Schwarz', NULL, '2012-08-21');
INSERT INTO fach (id, name) VALUES
  (1, 'Mathe'),
  (2, 'Deutsch'),
  (3, 'Sport');
INSERT INTO note (id, schueler_id, fach_id, punkte) VALUES
  (1, 1, 1, 12),
  (2, 1, 2, 11),
  (3, 2, 1, 8),
  (4, 2, 2, 14),
  (5, 3, 1, 15),
  (6, 3, 3, 10),
  (7, 4, 1, 6),
  (8, 5, 2, 13),
  (9, 6, 3, 9),
  (10, 5, 1, 10);
