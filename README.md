# SQLLab – Der interaktive SQL-Trainer

Eigenständiger Ableger von [PythonLab](https://github.com/willigering/PythonLab) für SQL.
Windows-App (WPF, .NET 10) mit **eingebettetem SQLite** – für den Lernmodus ist kein Server erforderlich.

Der SQLite-Lernpfad enthält den Kurs: 33 Lektionen in 6 Stufen, 264 Übungen, 122 Quizfragen, 70 Begriffe und 75 freie Aufgaben.

Entwickelt von Willi Gering, Gering Digital. MIT-Lizenz.

## Funktionen

- **Lernpfad** mit 33 Lektionen in 6 Stufen (Grundlagen, Zusammenfassen, Verbinden, Ändern, Projekte, Fachinformatik):
  Theorie-Seite, Quiz, Knopf „Zu den Übungen“ und 8 Übungen pro Lektion
  („Nächste Lektion“ ab 5 gelösten, grün bei 8). Zusätzlich 119 Quizfragen, 67 Begriffe und 75 freie Aufgaben in drei Schwierigkeitsgraden.
- **Fachinformatik:** Entitäten, Beziehungen, Schlüssel, referentielle Integrität, ER- und Relationenmodell, Normalformen, DDL/DML/DQL/DCL/TCL, ACID, Sichten, Indizes und die Unterschiede von SQLite, MySQL und MariaDB. Die Übungssimulation ist keine offizielle IHK-Prüfung.
- **Werkstatt:** eigene Datenbankdatei, mehrere SQL-Reiter, Tabellenentwurf, ER-Diagramm, CSV-Import mit Spaltenzuordnung, Export, Transaktionen.
- **Optionale Serverwerkstatt (1.3.0, Vorschau für Übungsdaten):** echte MariaDB-/MySQL-Abfragen, Tabellenliste und ER-Diagramm; externe Verbindung oder lokaler MariaDB-Community-Server über einen optionalen Herstellerdownload. Kein XAMPP für den lokalen Modus erforderlich. SQL-Sicherung von InnoDB-Basistabellen und Wiederherstellung in eine leere Datenbank. Einschränkungen und Sicherheitsinformationen: [Serverwerkstatt](docs/serverwerkstatt.md).
- **MariaDB-Lernpfad (Entwicklungsvorschau):** in der Serverwerkstatt nach Vorbereitung der lokalen Runtime den Button „MariaDB-Lernpfad: Datenbankaufbau“ wählen. Neun aufeinander aufbauende Lektionen am Gitarrenshop, angefangen bei CREATE DATABASE und USE bis zu vier Tabellen, drei Fremdschlüsseln, ALTER TABLE und verbundenen Datensätzen. Die Prüfungen lesen den tatsächlichen Datenbankzustand; Hinweise und Lösungen sind separat abrufbar. Die eingeschränkte lokale Verbindung hat Rechte nur auf `sqllabkursgitarren`; bestehende Übungsdaten bleiben erhalten. Bei einem Neustart beginnt die Lektionenfolge erneut, der bisherige Datenbankzustand kann erneut geprüft werden. Keine externe Verbindung, keine KI-Übertragung und noch keine Lernstand-Synchronisation in diesem Vorschaupfad.
- **Editor** (AvalonEdit) mit SQL-Syntaxfarben, Schema-Leiste (Tabellen und Spalten, ohne die gespeicherten Zeilen)
  und **Autovervollständigung** für SQL-Wörter, Tabellen und Spalten. Codeausschnitte mit Kürzel + Tab Tab (`sel`, `wh`, `ob`, `jn` …).
- **Ausführen** in einer frischen Datenbank im Speicher. Das Ergebnis erscheint als Tabelle.
  Abbruch und Zeitlimit stoppen die Abfrage. Fehlermeldungen werden auf Deutsch gezeigt.
- **KI-Hilfe** (gestufte Hinweise, dann Lösung; Zeilenmarkierung; Erklären/Fragen) – sprachbewusst (`language: "sql"`).
- Datenbank-Hintergrund in Blau und Anthrazit: Tabellen füllen sich an Ort und Stelle und blenden aus. Logo: „SQL“-Kachel.

Beispieldatenbanken: Schule, Bibliothek, Shop, Fußballliga. Der Kurs nennt kurz, wo MySQL und MariaDB abweichen.

## Aufbau

| Ordner | Inhalt |
|---|---|
| `src/SQLLab` | WPF-Oberfläche |
| `src/SQLLab.Engine` | Logik ohne UI: SQLite, Prüfer, Schema, Lektionen, KI-Anfragen |
| `src/SQLLab.Engine/Daten` | SQL der Beispieldatenbanken |
| `tests/SQLLab.Tests` | xUnit-Tests |
| `werkzeuge/sql-kurs/` | Kursgenerator → `Lektionen.json` |
| `werkzeuge/logo/` | Logo und `app.ico` |
| `installer/` | Portable ZIP und NSIS-Installer |

Die Server-Seite der KI-Hilfe und des Feedbacks liegt im Repo der Website (`sharplab/ki.php`, `sharplab/feedback.php` in `willigering/gering-digital`). SQLLab meldet sich dort mit `language:"sql"` und `app:"SQLLab"`.

## Bauen

```bash
dotnet build src/SQLLab/SQLLab.csproj -c Release -p:EnableWindowsTargeting=true
bash installer/release-bauen.sh release       # SQLLab-Windows.zip + SQLLab-Setup.exe
```

Tests:

```bash
dotnet test tests/SQLLab.Tests/SQLLab.Tests.csproj
```

Der Kurs entsteht mit Python 3 und dem Modul sqlite3:

```bash
python werkzeuge/sql-kurs/kurs.py
```

## Lizenz

MIT – © 2026 Willi Gering, Gering Digital. Komponenten Dritter (Microsoft.Data.Sqlite, SQLite, AvalonEdit,
JetBrains Mono, .NET, MySqlConnector): siehe [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
