CREATE TABLE standort (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL
);
CREATE TABLE geraet (
  id INTEGER PRIMARY KEY,
  hostname TEXT NOT NULL UNIQUE,
  typ TEXT NOT NULL,
  ip TEXT UNIQUE,
  vlan INTEGER,
  standort_id INTEGER NOT NULL,
  FOREIGN KEY (standort_id) REFERENCES standort(id)
);
CREATE TABLE verbindung (
  id INTEGER PRIMARY KEY,
  oben_id INTEGER NOT NULL,
  unten_id INTEGER NOT NULL,
  mbit INTEGER NOT NULL,
  FOREIGN KEY (oben_id) REFERENCES geraet(id),
  FOREIGN KEY (unten_id) REFERENCES geraet(id)
);
INSERT INTO standort (id, name) VALUES
  (1, 'Zentrale'),
  (2, 'Lager'),
  (3, 'Filiale');
INSERT INTO geraet (id, hostname, typ, ip, vlan, standort_id) VALUES
  (1, 'rtr-01', 'Router', '10.0.0.1', NULL, 1),
  (2, 'sw-core', 'Switch', '10.0.0.2', 1, 1),
  (3, 'sw-lager', 'Switch', '10.0.20.2', 20, 2),
  (4, 'srv-datei', 'Server', '10.0.10.5', 10, 1),
  (5, 'pc-lager1', 'PC', '10.0.20.11', 20, 2),
  (6, 'pc-lager2', 'PC', NULL, 20, 2),
  (7, 'ap-flur', 'Access Point', '10.0.30.2', 30, 1);
INSERT INTO verbindung (id, oben_id, unten_id, mbit) VALUES
  (1, 1, 2, 10000),
  (2, 2, 3, 1000),
  (3, 2, 4, 10000),
  (4, 3, 5, 1000),
  (5, 3, 6, 100),
  (6, 2, 7, 1000);
