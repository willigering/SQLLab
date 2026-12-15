CREATE TABLE verein (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  stadt TEXT NOT NULL
);
CREATE TABLE spieler (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  verein_id INTEGER,
  position TEXT,
  tore INTEGER NOT NULL,
  FOREIGN KEY (verein_id) REFERENCES verein(id)
);
CREATE TABLE spiel (
  id INTEGER PRIMARY KEY,
  heim_id INTEGER NOT NULL,
  gast_id INTEGER NOT NULL,
  heim_tore INTEGER NOT NULL,
  gast_tore INTEGER NOT NULL,
  datum TEXT NOT NULL,
  FOREIGN KEY (heim_id) REFERENCES verein(id),
  FOREIGN KEY (gast_id) REFERENCES verein(id)
);
INSERT INTO verein (id, name, stadt) VALUES
  (1, 'FC Detmold', 'Detmold'),
  (2, 'SC Bielefeld', 'Bielefeld'),
  (3, 'TuS Herford', 'Herford');
INSERT INTO spieler (id, name, verein_id, position, tore) VALUES
  (1, 'Mara Hoff', 1, 'Sturm', 7),
  (2, 'Eli Nguyen', 1, 'Mitte', 2),
  (3, 'Noel Schwarz', 2, 'Sturm', 5),
  (4, 'Jonas Vogel', 2, 'Tor', 0),
  (5, 'Ayla Demir', 3, 'Mitte', 4),
  (6, 'Tim Kraft', NULL, 'Sturm', 1);
INSERT INTO spiel (id, heim_id, gast_id, heim_tore, gast_tore, datum) VALUES
  (1, 1, 2, 2, 1, '2024-08-10'),
  (2, 3, 1, 0, 0, '2024-08-17'),
  (3, 2, 3, 3, 2, '2024-08-24'),
  (4, 1, 3, 1, 4, '2024-09-01');
