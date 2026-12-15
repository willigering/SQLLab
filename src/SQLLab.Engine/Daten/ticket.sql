CREATE TABLE techniker (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL,
  team TEXT NOT NULL
);
CREATE TABLE ticket (
  id INTEGER PRIMARY KEY,
  betreff TEXT NOT NULL,
  prioritaet INTEGER NOT NULL CHECK (prioritaet >= 1),
  status TEXT NOT NULL,
  techniker_id INTEGER,
  erstellt TEXT NOT NULL,
  geloest TEXT,
  FOREIGN KEY (techniker_id) REFERENCES techniker(id)
);
INSERT INTO techniker (id, name, team) VALUES
  (1, 'Nora Lind', 'Netz'),
  (2, 'Pavel Orlow', 'Client'),
  (3, 'Sina Falk', 'Client'),
  (4, 'Omar Haddad', 'Server');
INSERT INTO ticket (id, betreff, prioritaet, status, techniker_id, erstellt, geloest) VALUES
  (1, 'Drucker druckt nicht', 3, 'offen', 2, '2025-03-03', NULL),
  (2, 'Detmold: Leitung bricht ab', 1, 'in Arbeit', 1, '2025-03-03', NULL),
  (3, 'Passwort vergessen', 4, 'geloest', 3, '2025-03-04', '2025-03-04'),
  (4, 'Detmold: Internet sehr langsam', 2, 'offen', NULL, '2025-03-05', NULL),
  (5, 'Monitor flackert', 3, 'geloest', 2, '2025-03-05', '2025-03-07'),
  (6, 'WLAN im Flur schwach', 2, 'geloest', 1, '2025-03-06', '2025-03-10'),
  (7, 'Laptop startet nicht', 1, 'offen', NULL, '2025-03-07', NULL);
