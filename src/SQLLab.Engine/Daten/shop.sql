CREATE TABLE kunde (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  stadt TEXT
);
CREATE TABLE artikel (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  preis INTEGER NOT NULL,
  lager INTEGER NOT NULL
);
CREATE TABLE bestellung (
  id INTEGER PRIMARY KEY,
  kunde_id INTEGER NOT NULL,
  datum TEXT NOT NULL,
  FOREIGN KEY (kunde_id) REFERENCES kunde(id)
);
CREATE TABLE position (
  id INTEGER PRIMARY KEY,
  bestellung_id INTEGER NOT NULL,
  artikel_id INTEGER NOT NULL,
  menge INTEGER NOT NULL,
  FOREIGN KEY (bestellung_id) REFERENCES bestellung(id),
  FOREIGN KEY (artikel_id) REFERENCES artikel(id)
);
INSERT INTO kunde (id, name, stadt) VALUES
  (1, 'Lena Berg', 'Detmold'),
  (2, 'Tim Kraft', 'Bielefeld'),
  (3, 'Ayla Demir', 'Detmold'),
  (4, 'Jonas Vogel', 'Herford');
INSERT INTO artikel (id, name, preis, lager) VALUES
  (1, 'Heft', 2, 40),
  (2, 'Stift', 1, 100),
  (3, 'Rucksack', 35, 8),
  (4, 'Lampe', 12, 0);
INSERT INTO bestellung (id, kunde_id, datum) VALUES
  (1, 1, '2024-09-01'),
  (2, 1, '2024-10-02'),
  (3, 2, '2024-10-02'),
  (4, 3, '2024-11-11');
INSERT INTO position (id, bestellung_id, artikel_id, menge) VALUES
  (1, 1, 1, 3),
  (2, 1, 2, 2),
  (3, 2, 3, 1),
  (4, 3, 1, 10),
  (5, 3, 4, 1),
  (6, 4, 2, 4);
