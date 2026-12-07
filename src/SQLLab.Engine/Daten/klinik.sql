-- Alle Personen sind frei erfunden.
CREATE TABLE station (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  betten INTEGER NOT NULL
);
CREATE TABLE patient (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  geburtsjahr INTEGER NOT NULL
);
CREATE TABLE aufenthalt (
  id INTEGER PRIMARY KEY,
  patient_id INTEGER NOT NULL,
  station_id INTEGER NOT NULL,
  aufnahme TEXT NOT NULL,
  entlassung TEXT,
  FOREIGN KEY (patient_id) REFERENCES patient(id) ON DELETE CASCADE,
  FOREIGN KEY (station_id) REFERENCES station(id)
);
INSERT INTO station (id, name, betten) VALUES
  (1, 'Ahorn', 3),
  (2, 'Birke', 2),
  (3, 'Eiche', 4);
INSERT INTO patient (id, name, geburtsjahr) VALUES
  (1, 'Frieda Muster', 1948),
  (2, 'Bela Beispiel', 1990),
  (3, 'Carla Probe', 2012),
  (4, 'Dario Test', 1975),
  (5, 'Edda Demo', 1961);
INSERT INTO aufenthalt (id, patient_id, station_id, aufnahme, entlassung) VALUES
  (1, 1, 1, '2025-01-02', '2025-01-09'),
  (2, 2, 2, '2025-01-05', NULL),
  (3, 3, 1, '2025-01-08', NULL),
  (4, 1, 2, '2025-02-01', NULL),
  (5, 4, 1, '2025-02-03', '2025-02-04');
