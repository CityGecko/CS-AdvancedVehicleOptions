# Testmatrix AVO 1.10.0 (P6)

Stand 3.12.2026. Abhaken mit `[x]`, Auffälligkeiten mit Stichwort dahinter (z. B. `[!] Knopf abgeschnitten`).
Die Punkte sind so gewählt, dass jeder einen ganzen Bereich abdeckt. Was in P0–P5e schon getestet wurde, steht hier
nur, wenn es mit anderen Einstellungen (DLC, Mods, Auflösung) noch nicht geprüft ist.

## A. Spielumgebung

- [x] A1 Frisches Spiel ohne Settings-Datei: AVO startet mit Standardwerten, What's New erscheint einmal (8.12.2026, RC4)
- [x] A2 Upgrade von 1.9.16: vorhandene `AdvancedVehicleOptions_Settings.xml` und `_VehicleData.xml` werden gelesen, nichts geht verloren (8.12.2026, RC3: 277/277 Fahrzeuge, alle Einstellungen)
- [x] A3 Spielstand mit AVO-Daten aus 1.9.16 laden: Werte stimmen (8.12.2026, Spielstand vom 21.11.)
- [x] A4 Ohne Workshop-Mods (`--noWorkshop`) und mit Workshop-Mods je einmal starten (8.12.2026, RC4)
- [x] A5 Hauptmenü → Spielstand → Hauptmenü → anderer Spielstand: kein Fehler im Log, Fenster funktioniert (8.12.2026)

## B. DLC-Kombinationen (Kategorien und Felder)

Regel im Code (`UIMainPanel.CategoryAvailability`): Eine Kategorie erscheint nur, wenn ihr DLC da ist. Geprüft wird je
DLC einmal „vorhanden“ und einmal „fehlt“ (über die DLC-Auswahl im Paradox Launcher).

- [x] B1 Alle DLCs: alle Kategorien vorhanden, Warnzeichen nur bei leeren Klassen (8.12.2026, RC5)
- [x] B2 Sunset Harbor fehlt: keine Kategorien Angeln, Lokaler Luftverkehr, Trolleybus, Hubschrauber, Intercity-Bus, Müllumladung (8.12.2026, RC4)
- [x] B3 Mass Transit fehlt: keine Monorail, Seilbahn, Fähre, Blimp (8.12.2026, RC4)
- [x] B4 Industries fehlt: keine Spieler-Industrie, kein Post-Dienst; Frachtflugzeuge nur mit Industries oder Airports (8.12.2026, RC4)
- [x] B5 Snowfall fehlt: keine Tram; Wartung nur mit Snowfall oder Parklife (8.12.2026, RC4)
- [x] B6 Parklife / Financial Districts / Race Day fehlen: keine Touren / Geldtransporte / Rennwagen und Rennräder (8.12.2026, RC4)
- [x] B7 Frachtfähren und Frachthubschrauber nur mit dem Mod Additional Freight Transporters (8.12.2026, RC4: beide Kategorien mit dem Mod da)
- [x] B8 Natural Disasters fehlt: keine Katastrophen-Kategorien (8.12.2026, RC4)

Geprüft am 8.12.2026 in einem Durchgang mit allen neun DLCs aus (auch Airports), die Oder-Regeln (Frachtflugzeuge, Wartung) nur mit beiden aus.

## C. Hauptfenster

- [x] C1 Öffnen per Knopf und per Hotkey, Schließen per X, Escape und Hotkey (8.12.2026, RC3)
- [x] C2 „Schaltfläche ausblenden“ an: nur Hotkey öffnet das Fenster (8.12.2026, RC4)
- [x] C3 Fenster verschieben, Spiel neu starten: Position bleibt (8.12.2026, RC4)
- [x] C4 Auflösungen 1920×1080, 2560×1440, 3440×1440 (21:9) und UI-Skalierung 80 % / 100 % / 120 %: nichts ragt aus dem Bildschirm (8.12.2026, RC4: passt schon bei 1280×720 im Fenster, größere Auflösungen und UI-Skalierung ebenfalls gut)
- [x] C5 Suche, (X), Tastatur in der Liste (Pfeile, Leertaste, Escape, Enter) (8.12.2026, RC3)
- [x] C6 Vorschau drehen/zoomen, Standort-Knopf mit Statuszeile (8.12.2026, RC3)
- [x] C7 Workshop-Knopf in der Fahrzeugliste (nur mit Workshop-Mods, offen aus P3) (8.12.2026, RC4)

## D. Optionsfeld und Werte

- [x] D1 Je ein Fahrzeug pro Fahrzeugtyp (Auto, Bus, Zug, Schiff, Flugzeug, Hubschrauber, Fahrrad): passende Felder sichtbar (8.12.2026, RC3)
- [x] D2 Werte ändern, Spiel speichern und laden: Werte bleiben (8.12.2026, RC4)
- [x] D3 „Standardwerte“, „Reset All“ (mit und ohne Autosave), „Fahrende/Parkende entfernen“ (8.12.2026, RC4; Autosave nicht in beiden Stellungen geprüft)
- [x] D4 Anhänger-Sync, Kapazität, Farben, „Erscheinen“ aus/an (8.12.2026, RC4)
- [x] D5 Letztes Fahrzeug einer Klasse abwählen: Warnung OP52/OP53, „trotzdem“ und „nein“ (8.12.2026, RC4)

## E. Speicherplätze und Presets

- [x] E1 Slots 1–5: Speichern, Laden, Umbenennen, Löschen; Meldungen liegen vorn (8.12.2026, RC4, Slots 2 und 3)
- [x] E2 Realistic values mittel/hoch, mit und ohne „nur aktuelle Kategorie“ (8.12.2026, RC4: Werte in der XML stimmen mit der Tabelle)
- [x] E3 Mod-Presets (RVM) laden, Revision-Hinweis, Aufruf über AVO RVM Probe mit Rückkehr (8.12.2026, RC4: Laden geprüft; Aufruf über die Probe und Revision-Hinweis nicht erneut)

## F. Mod-Kompatibilität

- [x] F1 Improved Public Transport aktiv: betroffene Felder rot, Status „aktiv“ im Reiter (ab RC5 auch IPT3, IPT4 und Preview; IPT Essentials nur „aktiv“ ohne rote Felder) (8.12.2026, RC5: IPT2, IPT3, IPT4 und Essentials)
- [x] F2 Transport Lines Manager aktiv: dito (8.12.2026, RC4)
- [-] F3 Vehicle/Asset Color Expander aktiv: Farb-Option gesperrt, Status „aktiv“ (entfällt: Unterstützung in RC5 entfernt)
- [x] F4 No Big Truck Revisited aktiv: „Large Vehicle“-Häkchen wirkt im Spielablauf (kleine Geschäfte nur Lieferwagen, offen aus P3) (mit AVO 1.11.0 Beta 1 + NBT 2.1 bestanden, Testreihen 7.12.2026 mit NBT-DeliveryLogger; Gegentest 8.12.2026 mit RC4: nur der Hotdog Van war klein, nur er belieferte ein 1x1-Geschäft)
- [x] F5 Altes No Big Truck aktiv: Hinweis im Hauptmenü, „Nicht mehr anzeigen“ (8.12.2026, RC4)
- [x] F6 TM:PE aktiv: NullProbe mit leerer Klasse ResidentialLow/Level1 (Sedan-Klasse), ohne und mit TM:PE – 0 Fehler mit AVO (mit TM:PE 11.9.4 bestanden 8.12.2026, RC4: 0 von 10000 für Sedan- und Elektro-Klasse; TM:PE ersetzt `TouristAI.GetVehicleInfo` ganz und prüft auf null, der Finalizer wird dort nicht gebraucht. Ohne TM:PE ebenfalls 0 von 10000 für beide Klassen, AVO hat den Spielfehler abgefangen und einmal gemeldet)
- [x] F7 Realistic Vehicle Motion aktiv: Presets-Zeile, kein Konflikt beim Laden (8.12.2026, RC4)

## G. Sprachen

- [x] G1 Jede Sprache einmal: Hauptfenster, Optionsfeld, Slot-Fenster, Mod-Optionen (drei Reiter) – nichts abgeschnitten (3.12.2026; leicht verkleinert nur fr/es/nl/pl/ru/uk-Knöpfe im Optionsfeld)
- [x] G2 Sprachwechsel bei offenem AVO-Fenster und in den Optionen: Neuaufbau ohne Fehler, Reiter starten auf „Allgemein“
- [x] G3 Spielsprache „System“ (Option „Sprache des Spiels“): AVO folgt der Spielsprache (3.12.2026)
- [x] G4 Nach der Format-Umstellung (en-EN.csv): gespeicherte Sprache wird übernommen, Spielsprache, Englisch nach Neustart (3.12.2026)

## H. Log

- [x] H1 Nach einer normalen Spielrunde: keine Exceptions von AVO im `output_log.txt` (8.12.2026, RC4; nur die abgefangene Meldung `CSharpCodeCompiler` von Monos XmlSerializer nach vielen Speicherungen, harmlos)
- [-] H2 entfällt (Textbreiten-Messung am 4.12. entfernt)

## Gefunden beim Test am 8.12.2026, behoben in RC4

- Anhänger-Sync lief erst nach dem Speichern: Warndreieck blieb, letzte Änderung fehlte in der XML.
- Tempo-Feld anklicken und verlassen schrieb den gerundeten Anzeigewert zurück (20 -> 20,08 bei mph; wie in 1.9.16).
- Log bei jedem Start: `duplicate translation key LANGUAGE_GAME` für 18 Dateien in `Translations/Core`.

## Wünsche aus dem Test (vorgemerkt für 1.11.0)

- Waggon: Fahrwerte sperren, wenn der Anhänger-Sync aktiv ist. Der Haken gilt für alle Züge und wird nur mit „Remember Engine/Trailer Synchronisation setting“ gemerkt; nur Waggons sperren, die schon zur Lok passen. Hinweistext am Feld.
- „Fahrende/Parkende entfernen“: aktuelle Anzahl schon im Tooltip zeigen (steht bisher in der Rückfrage).
- Slot-Fenster: „Umbenennen“ nur aktiv, wenn der Name im Feld vom gespeicherten abweicht; nach dem Umbenennen wieder inaktiv (`UISlotWindow.RefreshRows`).
- Kategorienliste: Scrollbalken in der aufgeklappten Liste (bisher nur Mausrad, `UIUtils.CreateDropDown`).
- Fahrzeugliste: Filter-Schalter neben der Suche (alle, nur Vanilla, nur Workshop alle/aktiv/inaktiv).
- Reiter „Kompatibilität“: Additional Freight Transporters anzeigen.
