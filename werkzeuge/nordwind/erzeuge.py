#!/usr/bin/env python3
"""Erzeugt src/SQLLab.Engine/Daten/nordwind.sql aus der SQLite-Fassung von Northwind – mit deutschen Namen.

Quelle: https://github.com/jpwhite3/northwind-SQLite3 (src/create.sql, MIT, Commit 4f56e7f)
        nach Microsofts Northwind (https://github.com/microsoft/sql-server-samples, MIT).
Vorbild für die deutschen Namen: die deutsche Access-Ausgabe "Nordwind" (Artikel, Bestellungen, Bestelldetails …).

Aufruf:  python3 erzeuge.py <create.sql> <ausgabe.sql>

Was geändert wird (die Daten bleiben im Originalumfang):
  - Aufbau wie die deutsche Access-Ausgabe: 8 Tabellen (Artikel, Bestelldetails, Bestellungen, Kategorien, Kunden,
    Lieferanten, Personal, Versandfirmen) und 3 Sichten (Artikelliste, Bestellsummen, Kategorieumsätze)
  - Schlüssel mit Bindestrich wie in Access (Kunden-Code, Artikel-Nr, Bestell-Nr …), in SQL in Backticks: `Kunden-Code`
  - Spalten ohne Leerzeichen; Umlaute und ß wie in Access (Straße, Empfänger, VersandÜber)
  - Typen wie im SQL-Server-Original (VARCHAR(5), VARCHAR(40) …, DATE, REAL); die Daten passen in jede Länge
  - ohne die Tabellen Regions, Territories und EmployeeTerritories, die es in der Access-Ausgabe nicht gibt
  - Kategorienamen und -beschreibungen auf Deutsch; Länder auf Deutsch (Land, Bestimmungsland: Germany → Deutschland,
    UK → Großbritannien …); Firmen-, Produkt- und Personennamen bleiben wie im Original
  - ohne die Foto-/Bild-Spalten (Photo, Picture, PhotoPath) und ohne die zwei leeren Demo-Tabellen
  - ohne die zwei Zusatz-Kunden der SQLite-Fassung (VAL2, VALON), die nicht im Original stehen
  - Datumswerte als JJJJ-MM-TT (im Original immer 00:00:00 Uhr), Auslaufartikel als 0/1, Preise als REAL
  - viele Zeilen je INSERT, damit das Laden schnell bleibt
"""
import sqlite3, sys

quelle, ziel = sys.argv[1], sys.argv[2]
q = sqlite3.connect(":memory:")
q.executescript(open(quelle, encoding="utf-8").read())
q.execute("DELETE FROM Customers WHERE CustomerID IN ('Val2 ', 'VALON')")

KATEGORIEN = {
    "Beverages": ("Getränke", "Alkoholfreie Getränke, Kaffee, Tee, Bier und Wein"),
    "Condiments": ("Gewürze", "Süße und herzhafte Soßen, Relishes, Brotaufstriche und Gewürze"),
    "Confections": ("Süßwaren", "Desserts, Süßigkeiten und süßes Gebäck"),
    "Dairy Products": ("Milchprodukte", "Käse"),
    "Grains/Cereals": ("Getreideprodukte", "Brot, Cracker, Nudeln und Müsli"),
    "Meat/Poultry": ("Fleisch/Geflügel", "Zubereitete Fleischwaren"),
    "Produce": ("Obst/Gemüse", "Trockenobst und Bohnenquark"),
    "Seafood": ("Meeresfrüchte", "Seetang und Fisch"),
}

# Länder auf Deutsch (Spalten Land und Bestimmungsland). Die Quelle schreibt einmal "Sweden " mit Leerzeichen.
LAENDER = {
    "Argentina": "Argentinien", "Australia": "Australien", "Austria": "Österreich", "Belgium": "Belgien",
    "Brazil": "Brasilien", "Canada": "Kanada", "Denmark": "Dänemark", "Finland": "Finnland", "France": "Frankreich",
    "Germany": "Deutschland", "Ireland": "Irland", "Italy": "Italien", "Japan": "Japan", "Mexico": "Mexiko",
    "Netherlands": "Niederlande", "Norway": "Norwegen", "Poland": "Polen", "Portugal": "Portugal",
    "Singapore": "Singapur", "Spain": "Spanien", "Sweden": "Schweden", "Switzerland": "Schweiz",
    "UK": "Großbritannien", "USA": "USA", "Venezuela": "Venezuela",
}
LAND_SPALTEN = {"Country", "ShipCountry"}

# (Quelltabelle, Zieltabelle, [(Quellspalte, Zielspalte, Typ und Einschränkungen)], Tabellenzusätze)
# Aufbau wie die deutsche Access-Ausgabe: acht Tabellen, Schlüssel mit Bindestrich (Kunden-Code, Artikel-Nr …),
# Textlängen wie im SQL-Server-Original (varchar(5), varchar(40) …). Namen mit Bindestrich stehen in SQL in Backticks.
T = [
    ("Categories", "Kategorien", [
        ("CategoryID", "Kategorie-Nr", "INTEGER PRIMARY KEY"),
        ("CategoryName", "Kategoriename", "VARCHAR(20) NOT NULL"),
        ("Description", "Beschreibung", "TEXT")], []),
    ("Suppliers", "Lieferanten", [
        ("SupplierID", "Lieferanten-Nr", "INTEGER PRIMARY KEY"),
        ("CompanyName", "Firma", "VARCHAR(40) NOT NULL"),
        ("ContactName", "Kontaktperson", "VARCHAR(30)"),
        ("ContactTitle", "Position", "VARCHAR(30)"),
        ("Address", "Straße", "VARCHAR(60)"),
        ("City", "Ort", "VARCHAR(15)"),
        ("Region", "Region", "VARCHAR(15)"),
        ("PostalCode", "PLZ", "VARCHAR(10)"),
        ("Country", "Land", "VARCHAR(15)"),
        ("Phone", "Telefon", "VARCHAR(24)"),
        ("Fax", "Telefax", "VARCHAR(24)"),
        ("HomePage", "Homepage", "TEXT")], []),
    ("Products", "Artikel", [
        ("ProductID", "Artikel-Nr", "INTEGER PRIMARY KEY"),
        ("ProductName", "Artikelname", "VARCHAR(40) NOT NULL"),
        ("SupplierID", "Lieferanten-Nr", "INTEGER"),
        ("CategoryID", "Kategorie-Nr", "INTEGER"),
        ("QuantityPerUnit", "Liefereinheit", "VARCHAR(20)"),
        ("UnitPrice", "Einzelpreis", "REAL DEFAULT 0"),
        ("UnitsInStock", "Lagerbestand", "INTEGER DEFAULT 0"),
        ("UnitsOnOrder", "BestellteEinheiten", "INTEGER DEFAULT 0"),
        ("ReorderLevel", "Mindestbestand", "INTEGER DEFAULT 0"),
        ("Discontinued", "Auslaufartikel", "BOOLEAN NOT NULL DEFAULT 0")],
     ["FOREIGN KEY (`Lieferanten-Nr`) REFERENCES Lieferanten(`Lieferanten-Nr`)",
      "FOREIGN KEY (`Kategorie-Nr`) REFERENCES Kategorien(`Kategorie-Nr`)"]),
    ("Customers", "Kunden", [
        ("CustomerID", "Kunden-Code", "VARCHAR(5) PRIMARY KEY"),
        ("CompanyName", "Firma", "VARCHAR(40) NOT NULL"),
        ("ContactName", "Kontaktperson", "VARCHAR(30)"),
        ("ContactTitle", "Position", "VARCHAR(30)"),
        ("Address", "Straße", "VARCHAR(60)"),
        ("City", "Ort", "VARCHAR(15)"),
        ("Region", "Region", "VARCHAR(15)"),
        ("PostalCode", "PLZ", "VARCHAR(10)"),
        ("Country", "Land", "VARCHAR(15)"),
        ("Phone", "Telefon", "VARCHAR(24)"),
        ("Fax", "Telefax", "VARCHAR(24)")], []),
    ("Employees", "Personal", [
        ("EmployeeID", "Personal-Nr", "INTEGER PRIMARY KEY"),
        ("LastName", "Nachname", "VARCHAR(20) NOT NULL"),
        ("FirstName", "Vorname", "VARCHAR(10) NOT NULL"),
        ("Title", "Position", "VARCHAR(30)"),
        ("TitleOfCourtesy", "Anrede", "VARCHAR(25)"),
        ("BirthDate", "Geburtsdatum", "DATE"),
        ("HireDate", "Einstellung", "DATE"),
        ("Address", "Straße", "VARCHAR(60)"),
        ("City", "Ort", "VARCHAR(15)"),
        ("Region", "Region", "VARCHAR(15)"),
        ("PostalCode", "PLZ", "VARCHAR(10)"),
        ("Country", "Land", "VARCHAR(15)"),
        ("HomePhone", "Telefon", "VARCHAR(24)"),
        ("Extension", "Durchwahl", "VARCHAR(4)"),
        ("Notes", "Bemerkungen", "TEXT"),
        ("ReportsTo", "Vorgesetzter", "INTEGER")],
     ["FOREIGN KEY (Vorgesetzter) REFERENCES Personal(`Personal-Nr`)"]),
    ("Shippers", "Versandfirmen", [
        ("ShipperID", "Firmen-Nr", "INTEGER PRIMARY KEY"),
        ("CompanyName", "Firma", "VARCHAR(40) NOT NULL"),
        ("Phone", "Telefon", "VARCHAR(24)")], []),
    ("Orders", "Bestellungen", [
        ("OrderID", "Bestell-Nr", "INTEGER PRIMARY KEY"),
        ("CustomerID", "Kunden-Code", "VARCHAR(5)"),
        ("EmployeeID", "Personal-Nr", "INTEGER"),
        ("OrderDate", "Bestelldatum", "DATE"),
        ("RequiredDate", "Lieferdatum", "DATE"),
        ("ShippedDate", "Versanddatum", "DATE"),
        ("ShipVia", "VersandÜber", "INTEGER"),
        ("Freight", "Frachtkosten", "REAL DEFAULT 0"),
        ("ShipName", "Empfänger", "VARCHAR(40)"),
        ("ShipAddress", "Straße", "VARCHAR(60)"),
        ("ShipCity", "Ort", "VARCHAR(15)"),
        ("ShipRegion", "Region", "VARCHAR(15)"),
        ("ShipPostalCode", "PLZ", "VARCHAR(10)"),
        ("ShipCountry", "Bestimmungsland", "VARCHAR(15)")],
     ["FOREIGN KEY (`Kunden-Code`) REFERENCES Kunden(`Kunden-Code`)",
      "FOREIGN KEY (`Personal-Nr`) REFERENCES Personal(`Personal-Nr`)",
      "FOREIGN KEY (VersandÜber) REFERENCES Versandfirmen(`Firmen-Nr`)"]),
    ("Order Details", "Bestelldetails", [
        ("OrderID", "Bestell-Nr", "INTEGER NOT NULL"),
        ("ProductID", "Artikel-Nr", "INTEGER NOT NULL"),
        ("UnitPrice", "Einzelpreis", "REAL NOT NULL DEFAULT 0"),
        ("Quantity", "Anzahl", "INTEGER NOT NULL DEFAULT 1"),
        ("Discount", "Rabatt", "REAL NOT NULL DEFAULT 0")],
     ["PRIMARY KEY (`Bestell-Nr`, `Artikel-Nr`)",
      "CHECK (Rabatt >= 0 AND Rabatt <= 1)",
      "CHECK (Anzahl > 0)",
      "CHECK (Einzelpreis >= 0)",
      "FOREIGN KEY (`Bestell-Nr`) REFERENCES Bestellungen(`Bestell-Nr`)",
      "FOREIGN KEY (`Artikel-Nr`) REFERENCES Artikel(`Artikel-Nr`)"]),
]

# Drei Sichten wie die Abfragen der Access-Ausgabe
VIEWS = [
    ("Artikelliste", """SELECT a.`Artikel-Nr`, a.Artikelname, k.Kategoriename, a.Liefereinheit, a.Einzelpreis, a.Lagerbestand
FROM Artikel a
JOIN Kategorien k ON k.`Kategorie-Nr` = a.`Kategorie-Nr`
WHERE a.Auslaufartikel = 0"""),
    ("Bestellsummen", """SELECT b.`Bestell-Nr`, b.Bestelldatum, k.Firma,
       ROUND(SUM(d.Einzelpreis * d.Anzahl * (1 - d.Rabatt)), 2) AS Summe
FROM Bestellungen b
JOIN Kunden k ON k.`Kunden-Code` = b.`Kunden-Code`
JOIN Bestelldetails d ON d.`Bestell-Nr` = b.`Bestell-Nr`
GROUP BY b.`Bestell-Nr`, b.Bestelldatum, k.Firma"""),
    ("Kategorieumsätze", """SELECT k.Kategoriename,
       ROUND(SUM(d.Einzelpreis * d.Anzahl * (1 - d.Rabatt)), 2) AS Umsatz
FROM Bestelldetails d
JOIN Artikel a ON a.`Artikel-Nr` = d.`Artikel-Nr`
JOIN Kategorien k ON k.`Kategorie-Nr` = a.`Kategorie-Nr`
GROUP BY k.Kategoriename"""),
]


def name(n):
    """Namen mit Bindestrich oder anderen Sonderzeichen stehen in Backticks (wie in DBeaver und MariaDB)."""
    return n if all(c.isalnum() or c == "_" for c in n) else "`" + n + "`"


DATUM = {"BirthDate", "HireDate", "OrderDate", "RequiredDate", "ShippedDate"}


def lit(spalte, v, tabelle):
    if v is None:
        return "NULL"
    if tabelle == "Categories" and spalte in ("CategoryName", "Description"):
        name, beschr = KATEGORIEN[CAT_NAME]
        v = name if spalte == "CategoryName" else beschr
    if spalte in LAND_SPALTEN:
        v = LAENDER[str(v).strip()]
    if spalte in DATUM:
        return "'" + str(v)[:10] + "'"
    if spalte == "Discontinued":
        return "1" if str(v) in ("1", "True", "true") else "0"
    if isinstance(v, int):
        return repr(v)
    if isinstance(v, float):
        return repr(int(v)) if v.is_integer() else repr(v)
    return "'" + str(v).replace("'", "''") + "'"


import re
LAENGE = re.compile(r"VARCHAR\((\d+)\)")
aus = ["-- Nordwind: die Beispieldatenbank Northwind (Microsoft) mit deutschen Namen, nach der SQLite-Fassung von JP White.",
       "-- Beide Quellen stehen unter der MIT-Lizenz, siehe THIRD-PARTY-NOTICES.txt.",
       "-- Erfundene Beispieldaten einer Feinkostfirma: 91 Kunden, 830 Bestellungen, 2155 Bestelldetails, 77 Artikel.",
       "-- Aufbau wie die deutsche Access-Ausgabe: 8 Tabellen und 3 Sichten. Namen mit Bindestrich stehen in Backticks, z. B. `Kunden-Code`."]
for qt, zt, spalten, extra in T:
    defs = ["  %s %s" % (name(z), d) for _, z, d in spalten] + ["  " + e for e in extra]
    aus.append("CREATE TABLE %s (\n%s\n);" % (name(zt), ",\n".join(defs)))
    qc = [s for s, _, _ in spalten]
    zc = [name(z) for _, z, _ in spalten]
    ordnung = " ORDER BY 1, 2" if qt == "Order Details" else " ORDER BY 1"
    zeilen = q.execute("SELECT %s FROM [%s]%s" % (", ".join(qc), qt, ordnung)).fetchall()
    # Die Daten müssen in die angegebenen Längen passen (wichtig für Kopien nach MariaDB).
    for (s, z, d) in spalten:
        m = LAENGE.search(d)
        if not m:
            continue
        i = qc.index(s)
        laengste = max((len(str(r[i])) for r in zeilen if r[i] is not None), default=0)
        if s in LAND_SPALTEN:
            laengste = max([laengste] + [len(n) for n in LAENDER.values()])
        if qt == "Categories" and s == "CategoryName":
            laengste = max(len(n) for n, _ in KATEGORIEN.values())
        assert laengste <= int(m.group(1)), (zt, z, laengste)
    for i in range(0, len(zeilen), 100):
        aus.append("INSERT INTO %s (%s) VALUES" % (name(zt), ", ".join(zc)))
        teil = []
        for z in zeilen[i:i + 100]:
            if qt == "Categories":
                CAT_NAME = z[1]
            teil.append("  (" + ", ".join(lit(c, v, qt) for c, v in zip(qc, z)) + ")")
        aus.append(",\n".join(teil) + ";")
for vn, vsql in VIEWS:
    aus.append("CREATE VIEW %s AS\n%s;" % (name(vn), vsql))
open(ziel, "w", encoding="utf-8", newline="\n").write("\n".join(aus) + "\n")
