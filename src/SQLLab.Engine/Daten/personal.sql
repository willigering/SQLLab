CREATE TABLE abteilung (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL UNIQUE
);
CREATE TABLE mitarbeiter (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  abteilung_id INTEGER NOT NULL,
  leitung_id INTEGER,
  gehalt INTEGER NOT NULL,
  eintritt TEXT NOT NULL,
  FOREIGN KEY (abteilung_id) REFERENCES abteilung(id),
  FOREIGN KEY (leitung_id) REFERENCES mitarbeiter(id)
);
INSERT INTO abteilung (id, name) VALUES
  (1, 'IT'),
  (2, 'Einkauf'),
  (3, 'Vertrieb');
INSERT INTO mitarbeiter (id, name, abteilung_id, leitung_id, gehalt, eintritt) VALUES
  (1, 'Vera Stern', 1, NULL, 6200, '2015-04-01'),
  (2, 'Kai Roth', 1, 1, 4100, '2019-08-15'),
  (3, 'Mona Weiss', 1, 2, 3300, '2023-02-01'),
  (4, 'Jan Peters', 2, 1, 3900, '2018-01-10'),
  (5, 'Lia Sommer', 3, 1, 4500, '2021-06-01'),
  (6, 'Ben Winter', 3, 5, 3100, '2024-09-01');
