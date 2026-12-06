CREATE TABLE autor (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL
);
CREATE TABLE buch (
  id INTEGER PRIMARY KEY,
  titel TEXT NOT NULL,
  autor_id INTEGER,
  jahr INTEGER,
  seiten INTEGER NOT NULL,
  FOREIGN KEY (autor_id) REFERENCES autor(id)
);
CREATE TABLE ausleihe (
  id INTEGER PRIMARY KEY,
  buch_id INTEGER NOT NULL,
  leser TEXT NOT NULL,
  von TEXT NOT NULL,
  bis TEXT,
  FOREIGN KEY (buch_id) REFERENCES buch(id)
);
INSERT INTO autor (id, name) VALUES
  (1, 'Anna Frei'),
  (2, 'Kurt Holm'),
  (3, 'Lea Soto');
INSERT INTO buch (id, titel, autor_id, jahr, seiten) VALUES
  (1, 'Der Fluss', 1, 2018, 240),
  (2, 'Nachtzug', 1, 2021, 180),
  (3, 'Kiebitz', 2, 2015, 320),
  (4, 'Salz', 2, 2019, 150),
  (5, 'Moos', 3, 2020, 210),
  (6, 'Ohne Namen', NULL, 2010, 90);
INSERT INTO ausleihe (id, buch_id, leser, von, bis) VALUES
  (1, 1, 'Mira', '2024-01-10', '2024-01-20'),
  (2, 1, 'Omar', '2024-03-01', NULL),
  (3, 3, 'Mira', '2024-02-02', '2024-02-18'),
  (4, 5, 'Lea', '2024-04-04', NULL),
  (5, 2, 'Omar', '2024-05-05', '2024-05-12');
