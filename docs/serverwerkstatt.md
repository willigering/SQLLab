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

## Lokale Runtime: Download und Start als nicht freigegebener Entwicklungsentwurf

Freigabe erst nach vollständiger Umsetzung und Prüfung:
1. MariaDB Community Server 11.4.14 (LTS, 16.11.2026) ist für den optionalen Direktdownload gepinnt. SHA-256 aus offizieller HTTPS-API; HTTPS-Spiegel, begrenzte Downloadgröße, sichere Extraktion in lokalen AppData-Ordner, Lizenzdateien bleiben erhalten. SQLLab verteilt den Server nicht. Noch offen: realen Windows-Download samt Archivlayout und Prüfsummen-API testen, Versionspflege, Signaturprüfung und Installer/Portable testen.
2. Eigenes Binärverzeichnis und exklusives Datenverzeichnis unter lokalem AppData; nicht im Lernstand- oder Cloud-Sync-Verzeichnis. Keine fremden MariaDB-Datenverzeichnisse anfassen. Dateirechte auf aktuellen Windows-Benutzer begrenzen.
3. Initialisierung ohne offen erreichbaren ungeschützten Server; zufällige individuelle Administrations- und Arbeitskonten-Geheimnisse, sichere Übergabe ohne Prozessargumente oder Logs, DPAPI CurrentUser für gespeicherte Geheimnisse. Arbeitskonto auf eigene Übungsdatenbanken begrenzen; kein FILE, SUPER, GRANT OPTION, Plugin-Verwaltung oder Zugriff auf fremde Schemas. Privilegierte Operationen separat und gezielt. Kein Root-Login im Editor. Kein passwortloser Root.
4. Nur Loopback-Bindung, keine Firewall-Ausnahme, kein Windows-Dienst und keine Elevation. Eigenen Port prüfen; keine fremden Prozesse beenden; Instanzidentität und Bereitschaft verifizieren. Mehrfachstarts synchronisieren, Prozessüberwachung, geordnetes Shutdown mit Zeitlimit; Datenbankwiederherstellung nach Absturz testen.
5. Logische Sicherung vor Engine-Upgrade und Wiederherstellung testen. Sicherungen optional in Cloud-Ordner; aktive DB-Dateien nicht synchronisieren. Update der Serverkomponente separat überwachen. Kein Löschen der Datenbanken beim Deinstallieren ohne explizite Zustimmung.
6. MariaDB-Lernmodus mit getrennten Übungsdatenbanken und Aufgaben-Dialekt; CREATE DATABASE, USE, AUTO_INCREMENT, ALTER TABLE, Fremdschlüssel und Datentypen real ausführen; SQLite-Modus bewahren. DBeaver-semantische Tabellen-/Spaltenfärbung und passende Autovervollständigung separat ergänzen.
7. Abnahme: Windows ohne Adminrechte und ohne XAMPP; Portkonflikt mit bestehendem XAMPP; Start/Stop/Absturz/Neustart; Datenpersistenz, Backup/Restore, Upgrade, Offline-Modus, Netzwerktest von anderem Rechner. Externe TLS-Verbindungen inklusive ungültigem Zertifikat testen. SQLLab bestehende Tests und WPF-UI-Rauchtests müssen grün sein. Testfall: vier Tabellen photoladen mit drei FK, INSERT, ALTER und korrektes ER-Diagramm. Farben in beiden Modi mit der DBeaver-Referenz vergleichen.
8. Erst nach bestandener Abnahme Release und DEV-Suite-Update veröffentlichen.

## Rechtliche und Datenschutz-Checkliste vor Veröffentlichung

- SQLLab MIT und MySqlConnector MIT: vollständige Upstream-Lizenz in THIRD-PARTY-NOTICES. Transitive Abhängigkeiten anhand des tatsächlichen Release-Builds erfassen und Lizenzhinweise mit Installer und ZIP ausliefern.
- MariaDB Community Server GPLv2-only; eigenständiger Prozess, optionaler Direktdownload, keine Weiterverteilung durch Gering Digital. GPL und Drittanbieterhinweise des Originalarchivs erhalten. Bei eigener Weiterverteilung § 3 GPLv2 (vollständiger korrespondierender Quellcode bzw. zulässige Bereitstellungsoption), Build-Skripte, Copyright und weitere Komponenten prüfen. Keine proprietäre Enterprise-Version nutzen.
- Kein DBeaver-Code oder Markenmaterial ohne Lizenzprüfung; keine Verbindung zu MariaDB/DBeaver behaupten.
- Download erst nach Nutzerentscheidung; IP-Adresse und technische HTTP-Daten gehen an MariaDB bzw. dessen Spiegel. Datenschutzerklärung der Website und App vor Freigabe um Empfänger, Zweck, Rechtsgrundlage, Drittlandtransfer soweit zutreffend und Speicherdauer soweit bekannt ergänzen. Keine Zugangsdaten, SQL-Inhalte oder Ergebnisdaten an KI, Telemetrie oder Feedback übermitteln. Keine personenbezogenen Daten als Beispiele.
- Impressum/Anbieterkennzeichnung und ggf. Verbraucherrecht bei kommerzieller Bereitstellung prüfen. Keine gesetzlichen Gewährleistungs- oder Haftungsrechte pauschal ausschließen.
- EU Cyber Resilience Act: Anwendbarkeit anhand des tatsächlichen Geschäftsmodells (auch kostenlose Software kann kommerziell bereitgestellt werden) dokumentieren; rein nichtkommerzielles FOSS grundsätzlich außerhalb des Anwendungsbereichs. Bei Herstellerpflichten Meldeverfahren für aktiv ausgenutzte Schwachstellen und schwere Sicherheitsvorfälle seit 11.09.2026 beachten, wesentliche Anforderungen ab 11.12.2027. Sicherheitskontakt, Schwachstellenmanagement, Abhängigkeitsinventar, Supportzeitraum und Update-Prozess vor Freigabe festlegen. Steward-Pflichten gesondert beurteilen.
- Quellen: https://mariadb.com/docs/general-resources/community/community/faq/licensing-questions/licensing-faq ; https://mariadb.org/downloads-rest-api/ ; https://www.gnu.org/licenses/old-licenses/gpl-2.0.html ; https://digital-strategy.ec.europa.eu/en/policies/cra-open-source ; https://digital-strategy.ec.europa.eu/en/policies/cra-reporting .
- Keine abschließende Rechtsberatung oder Freigabe; tatsächliche Verteilung und Geschäftsmodell vor Release juristisch prüfen.

Dieser Branch ist ein ungetesteter Entwicklungsentwurf, kein freigegebenes Serverpaket. Der lokale Serverstart ist im Entwurf implementiert, aber nicht abgenommen: separate Offline-Bootstrap-Phasen, Zufallsgeheimnis und DPAPI CurrentUser, Loopback 3307, Instanzprüfung, Passwortlos-Test, Arbeitskonto auf ein ausgewähltes Schema begrenzt, kein FILE/SUPER/GRANT OPTION, Prozessstopp beim Trennen. Die MariaDB-11.4-spezifische zweite Bootstrap-Phase sowie alle Windows- und Sicherheitsannahmen müssen real verifiziert werden. Schema-Namen sind vorläufig nur ASCII-Buchstaben und Ziffern; weitere Datenbank per Trennen/Start mit neuem Namen auswählen. Kein automatischer Upgrade oder Backup/Restore; ausschließlich Testdaten verwenden. Kein Release vor vollständiger Abnahme.
