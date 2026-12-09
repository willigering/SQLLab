# SQLLab: MariaDB/MySQL – Entwurf und Freigabekriterien

## In diesem Entwicklungsstand

- Separate Serverwerkstatt, erreichbar aus der vorhandenen SQLite-Werkstatt.
- MariaDB/MySQL-Verbindung über MySqlConnector; Verbindung bleibt für USE und Transaktionen erhalten.
- Verbindungsdaten werden nicht gespeichert; kein Versand an KI.
- Für Nicht-Loopback-Verbindungen wird TLS mit Hostname- und Zertifikatsprüfung erzwungen. LOCAL INFILE ist deaktiviert.
- Bestätigung vor jeder vom Benutzer eingegebenen Server-Anweisung. Ein eingeschränkter DB-Account wird empfohlen. Keine Sicherheitsgrenze durch SQL-Wortfilter.
- SQL-Ergebnistabs, Abbruch, Tabellenliste und ER-Diagramm im gewählten Schema. Das vorhandene Diagramm-Modell bildet noch keine zusammengesetzten oder schemaübergreifenden Fremdschlüssel ab.
- DBeaver-Dark-Farbwerte aus https://github.com/dbeaver/dbeaver/blob/devel/plugins/org.jkiss.dbeaver.ui.editors.sql/css/e4-dark-sql-editor.css ; Light aus den Farbdefinitionen in https://github.com/dbeaver/dbeaver/blob/devel/plugins/org.jkiss.dbeaver.ui.editors.sql/plugin.xml . Lexikalische Hervorhebung; keine vollständige semantische DBeaver-Analyse. Haupteditor weiterhin dunkel; Servereditor hell/dunkel umschaltbar.
- Keine Änderung am SQLite-Lernpfad oder an dessen Übungsdaten.

## Noch nicht implementiert: mitgelieferter lokaler MariaDB-Server ohne XAMPP

Freigabe erst nach vollständiger Umsetzung und Prüfung:
1. Gepflegte MariaDB-LTS-Windows-ZIP-Version pinnen, offiziellen Ursprung und kryptografische Integrität in Build prüfen; GPLv2-Lizenz/Quellcodebereitstellung für exakt die verteilte Version und Abhängigkeiten prüfen. Installer und portable Paketierung testen.
2. Eigenes Binärverzeichnis und exklusives Datenverzeichnis unter lokalem AppData; nicht im Lernstand- oder Cloud-Sync-Verzeichnis. Keine fremden MariaDB-Datenverzeichnisse anfassen. Dateirechte auf aktuellen Windows-Benutzer begrenzen.
3. Initialisierung ohne offen erreichbaren ungeschützten Server; zufällige individuelle Administrations- und Arbeitskonten-Geheimnisse, sichere Übergabe ohne Prozessargumente oder Logs, DPAPI CurrentUser für gespeicherte Geheimnisse. Arbeitskonto auf eigene Übungsdatenbanken begrenzen; kein FILE, SUPER, GRANT OPTION, Plugin-Verwaltung oder Zugriff auf fremde Schemas. Privilegierte Operationen separat und gezielt. Kein Root-Login im Editor. Kein passwortloser Root.
4. Nur Loopback-Bindung, keine Firewall-Ausnahme, kein Windows-Dienst und keine Elevation. Eigenen Port prüfen; keine fremden Prozesse beenden; Instanzidentität und Bereitschaft verifizieren. Mehrfachstarts synchronisieren, Prozessüberwachung, geordnetes Shutdown mit Zeitlimit; Datenbankwiederherstellung nach Absturz testen.
5. Logische Sicherung vor Engine-Upgrade und Wiederherstellung testen. Sicherungen optional in Cloud-Ordner; aktive DB-Dateien nicht synchronisieren. Update der Serverkomponente separat überwachen. Kein Löschen der Datenbanken beim Deinstallieren ohne explizite Zustimmung.
6. MariaDB-Lernmodus mit getrennten Übungsdatenbanken und Aufgaben-Dialekt; CREATE DATABASE, USE, AUTO_INCREMENT, ALTER TABLE, Fremdschlüssel und Datentypen real ausführen; SQLite-Modus bewahren. DBeaver-semantische Tabellen-/Spaltenfärbung und passende Autovervollständigung separat ergänzen.
7. Abnahme: Windows ohne Adminrechte und ohne XAMPP; Portkonflikt mit bestehendem XAMPP; Start/Stop/Absturz/Neustart; Datenpersistenz, Backup/Restore, Upgrade, Offline-Modus, Netzwerktest von anderem Rechner. Externe TLS-Verbindungen inklusive ungültigem Zertifikat testen. SQLLab bestehende Tests und WPF-UI-Rauchtests müssen grün sein. Testfall: vier Tabellen photoladen mit drei FK, INSERT, ALTER und korrektes ER-Diagramm. Farben in beiden Modi mit der DBeaver-Referenz vergleichen.
8. Erst nach bestandener Abnahme Release und DEV-Suite-Update veröffentlichen.

Dieser Branch ist ein ungetesteter Entwicklungsentwurf, kein freigegebenes Serverpaket.
