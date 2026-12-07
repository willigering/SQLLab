CREATE TABLE lieferant (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  ort TEXT
);
CREATE TABLE teil (
  id INTEGER PRIMARY KEY,
  bezeichnung TEXT NOT NULL,
  bestand INTEGER NOT NULL CHECK (bestand >= 0),
  mindestbestand INTEGER NOT NULL,
  lieferant_id INTEGER,
  FOREIGN KEY (lieferant_id) REFERENCES lieferant(id)
);
CREATE TABLE bewegung (
  id INTEGER PRIMARY KEY,
  teil_id INTEGER NOT NULL,
  menge INTEGER NOT NULL,
  tag TEXT NOT NULL,
  FOREIGN KEY (teil_id) REFERENCES teil(id)
);
INSERT INTO lieferant (id, name, ort) VALUES
  (1, 'Kabelwerk Nord', 'Hameln'),
  (2, 'Schraubenhof', 'Detmold'),
  (3, 'Papier Quast', NULL);
INSERT INTO teil (id, bezeichnung, bestand, mindestbestand, lieferant_id) VALUES
  (1, 'Patchkabel 1 m', 12, 20, 1),
  (2, 'Patchkabel 5 m', 30, 10, 1),
  (3, 'Netzteil 65 W', 4, 5, NULL),
  (4, 'Schraube M3', 500, 200, 2),
  (5, 'Etiketten', 0, 3, 3);
INSERT INTO bewegung (id, teil_id, menge, tag) VALUES
  (1, 1, 50, '2025-05-02'),
  (2, 1, -38, '2025-05-06'),
  (3, 2, -5, '2025-05-06'),
  (4, 4, -120, '2025-05-07'),
  (5, 2, 15, '2025-05-09'),
  (6, 3, -2, '2025-05-12');
