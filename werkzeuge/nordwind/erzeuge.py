#!/usr/bin/env python3
"""Erzeugt src/SQLLab.Engine/Daten/nordwind.sql aus der SQLite-Fassung von Northwind – mit deutschen Namen.

Quelle: https://github.com/jpwhite3/northwind-SQLite3 (src/create.sql, MIT, Commit 4f56e7f)
        nach Microsofts Northwind (https://github.com/microsoft/sql-server-samples, MIT).
Vorbild für die deutschen Namen: die deutsche Access-Ausgabe "Nordwind" (Artikel, Bestellungen, Bestelldetails …).

Aufruf:  python3 erzeuge.py <create.sql> <ausgabe.sql>

Was geändert wird (die Daten bleiben im Originalumfang):
  - Tabellen und Spalten deutsch, ohne Leerzeichen und ohne Umlaute (Artikel, Bestelldetails, ArtikelNr, Frachtkosten …)
  - Kategorienamen und -beschreibungen auf Deutsch; Firmen-, Produkt- und Personennamen sowie Länder bleiben wie im Original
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

# (Quelltabelle, Zieltabelle, [(Quellspalte, Zielspalte, Typ und Einschränkungen)], Tabellenzusätze)
T = [
    ("Categories", "Kategorien", [
        ("CategoryID", "KategorieNr", "INTEGER PRIMARY KEY"),
        ("CategoryName", "Kategoriename", "TEXT NOT NULL"),
        ("Description", "Beschreibung", "TEXT")], []),
    ("Suppliers", "Lieferanten", [
        ("SupplierID", "LieferantenNr", "INTEGER PRIMARY KEY"),
        ("CompanyName", "Firma", "TEXT NOT NULL"),
        ("ContactName", "Kontaktperson", "TEXT"),
        ("ContactTitle", "Position", "TEXT"),
        ("Address", "Adresse", "TEXT"),
        ("City", "Ort", "TEXT"),
        ("Region", "Region", "TEXT"),
        ("PostalCode", "PLZ", "TEXT"),
        ("Country", "Land", "TEXT"),
        ("Phone", "Telefon", "TEXT"),
        ("Fax", "Fax", "TEXT"),
        ("HomePage", "Homepage", "TEXT")], []),
    ("Products", "Artikel", [
        ("ProductID", "ArtikelNr", "INTEGER PRIMARY KEY"),
        ("ProductName", "Artikelname", "TEXT NOT NULL"),
        ("SupplierID", "LieferantenNr", "INTEGER"),
        ("CategoryID", "KategorieNr", "INTEGER"),
        ("QuantityPerUnit", "Liefereinheit", "TEXT"),
        ("UnitPrice", "Einzelpreis", "REAL DEFAULT 0"),
        ("UnitsInStock", "Lagerbestand", "INTEGER DEFAULT 0"),
        ("UnitsOnOrder", "BestellteEinheiten", "INTEGER DEFAULT 0"),
        ("ReorderLevel", "Mindestbestand", "INTEGER DEFAULT 0"),
        ("Discontinued", "Auslaufartikel", "INTEGER NOT NULL DEFAULT 0")],
     ["FOREIGN KEY (LieferantenNr) REFERENCES Lieferanten(LieferantenNr)",
      "FOREIGN KEY (KategorieNr) REFERENCES Kategorien(KategorieNr)"]),
    ("Customers", "Kunden", [
        ("CustomerID", "KundenCode", "TEXT PRIMARY KEY"),
        ("CompanyName", "Firma", "TEXT NOT NULL"),
        ("ContactName", "Kontaktperson", "TEXT"),
        ("ContactTitle", "Position", "TEXT"),
        ("Address", "Adresse", "TEXT"),
        ("City", "Ort", "TEXT"),
        ("Region", "Region", "TEXT"),
        ("PostalCode", "PLZ", "TEXT"),
        ("Country", "Land", "TEXT"),
        ("Phone", "Telefon", "TEXT"),
        ("Fax", "Fax", "TEXT")], []),
    ("Employees", "Personal", [
        ("EmployeeID", "PersonalNr", "INTEGER PRIMARY KEY"),
        ("LastName", "Nachname", "TEXT NOT NULL"),
        ("FirstName", "Vorname", "TEXT NOT NULL"),
        ("Title", "Position", "TEXT"),
        ("TitleOfCourtesy", "Anrede", "TEXT"),
        ("BirthDate", "Geburtsdatum", "TEXT"),
        ("HireDate", "Einstellung", "TEXT"),
        ("Address", "Adresse", "TEXT"),
        ("City", "Ort", "TEXT"),
        ("Region", "Region", "TEXT"),
        ("PostalCode", "PLZ", "TEXT"),
        ("Country", "Land", "TEXT"),
        ("HomePhone", "TelefonPrivat", "TEXT"),
        ("Extension", "Durchwahl", "TEXT"),
        ("Notes", "Notizen", "TEXT"),
        ("ReportsTo", "Vorgesetzter", "INTEGER")],
     ["FOREIGN KEY (Vorgesetzter) REFERENCES Personal(PersonalNr)"]),
    ("Regions", "Regionen", [
        ("RegionID", "RegionNr", "INTEGER PRIMARY KEY"),
        ("RegionDescription", "Regionsbezeichnung", "TEXT NOT NULL")], []),
    ("Territories", "Gebiete", [
        ("TerritoryID", "GebietNr", "TEXT PRIMARY KEY"),
        ("TerritoryDescription", "Gebietsbezeichnung", "TEXT NOT NULL"),
        ("RegionID", "RegionNr", "INTEGER NOT NULL")],
     ["FOREIGN KEY (RegionNr) REFERENCES Regionen(RegionNr)"]),
    ("EmployeeTerritories", "PersonalGebiete", [
        ("EmployeeID", "PersonalNr", "INTEGER NOT NULL"),
        ("TerritoryID", "GebietNr", "TEXT NOT NULL")],
     ["PRIMARY KEY (PersonalNr, GebietNr)",
      "FOREIGN KEY (PersonalNr) REFERENCES Personal(PersonalNr)",
      "FOREIGN KEY (GebietNr) REFERENCES Gebiete(GebietNr)"]),
    ("Shippers", "Versandfirmen", [
        ("ShipperID", "VersandNr", "INTEGER PRIMARY KEY"),
        ("CompanyName", "Firma", "TEXT NOT NULL"),
        ("Phone", "Telefon", "TEXT")], []),
    ("Orders", "Bestellungen", [
        ("OrderID", "BestellNr", "INTEGER PRIMARY KEY"),
        ("CustomerID", "KundenCode", "TEXT"),
        ("EmployeeID", "PersonalNr", "INTEGER"),
        ("OrderDate", "Bestelldatum", "TEXT"),
        ("RequiredDate", "Lieferdatum", "TEXT"),
        ("ShippedDate", "Versanddatum", "TEXT"),
        ("ShipVia", "Versandart", "INTEGER"),
        ("Freight", "Frachtkosten", "REAL DEFAULT 0"),
        ("ShipName", "Empfaenger", "TEXT"),
        ("ShipAddress", "Lieferadresse", "TEXT"),
        ("ShipCity", "Lieferort", "TEXT"),
        ("ShipRegion", "Lieferregion", "TEXT"),
        ("ShipPostalCode", "LieferPLZ", "TEXT"),
        ("ShipCountry", "Lieferland", "TEXT")],
     ["FOREIGN KEY (KundenCode) REFERENCES Kunden(KundenCode)",
      "FOREIGN KEY (PersonalNr) REFERENCES Personal(PersonalNr)",
      "FOREIGN KEY (Versandart) REFERENCES Versandfirmen(VersandNr)"]),
    ("Order Details", "Bestelldetails", [
        ("OrderID", "BestellNr", "INTEGER NOT NULL"),
        ("ProductID", "ArtikelNr", "INTEGER NOT NULL"),
        ("UnitPrice", "Einzelpreis", "REAL NOT NULL DEFAULT 0"),
        ("Quantity", "Anzahl", "INTEGER NOT NULL DEFAULT 1"),
        ("Discount", "Rabatt", "REAL NOT NULL DEFAULT 0")],
     ["PRIMARY KEY (BestellNr, ArtikelNr)",
      "CHECK (Rabatt >= 0 AND Rabatt <= 1)",
      "CHECK (Anzahl > 0)",
      "CHECK (Einzelpreis >= 0)",
      "FOREIGN KEY (BestellNr) REFERENCES Bestellungen(BestellNr)",
      "FOREIGN KEY (ArtikelNr) REFERENCES Artikel(ArtikelNr)"]),
]
DATUM = {"BirthDate", "HireDate", "OrderDate", "RequiredDate", "ShippedDate"}


def lit(spalte, v, tabelle):
    if v is None:
        return "NULL"
    if tabelle == "Categories" and spalte in ("CategoryName", "Description"):
        name, beschr = KATEGORIEN[CAT_NAME]
        v = name if spalte == "CategoryName" else beschr
    if spalte in DATUM:
        return "'" + str(v)[:10] + "'"
    if spalte == "Discontinued":
        return "1" if str(v) in ("1", "True", "true") else "0"
    if isinstance(v, int):
        return repr(v)
    if isinstance(v, float):
        return repr(int(v)) if v.is_integer() else repr(v)
    return "'" + str(v).replace("'", "''") + "'"


aus = ["-- Nordwind: die Beispieldatenbank Northwind (Microsoft) mit deutschen Namen, nach der SQLite-Fassung von JP White.",
       "-- Beide Quellen stehen unter der MIT-Lizenz, siehe THIRD-PARTY-NOTICES.txt.",
       "-- Erfundene Beispieldaten einer Feinkostfirma: 91 Kunden, 830 Bestellungen, 2155 Bestelldetails, 77 Artikel."]
for qt, zt, spalten, extra in T:
    defs = ["  %s %s" % (z, d) for _, z, d in spalten] + ["  " + e for e in extra]
    aus.append("CREATE TABLE %s (\n%s\n);" % (zt, ",\n".join(defs)))
    qc = [s for s, _, _ in spalten]
    zc = [z for _, z, _ in spalten]
    ordnung = " ORDER BY 1, 2" if qt in ("Order Details", "EmployeeTerritories") else " ORDER BY 1"
    zeilen = q.execute("SELECT %s FROM [%s]%s" % (", ".join(qc), qt, ordnung)).fetchall()
    for i in range(0, len(zeilen), 100):
        aus.append("INSERT INTO %s (%s) VALUES" % (zt, ", ".join(zc)))
        teil = []
        for z in zeilen[i:i + 100]:
            if qt == "Categories":
                CAT_NAME = z[1]
            teil.append("  (" + ", ".join(lit(c, v, qt) for c, v in zip(qc, z)) + ")")
        aus.append(",\n".join(teil) + ";")
open(ziel, "w", encoding="utf-8", newline="\n").write("\n".join(aus) + "\n")
