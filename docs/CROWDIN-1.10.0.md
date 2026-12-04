# Crowdin – Änderungen für 1.10.0

Stand: Vergleich `dev/1.10.0` mit master `e8cbd60` (vor dem Umschreiben `fb5a9cc`) (1.9.16 Beta 10), Dateien
`AdvancedVehicleOptions/Translation/Translations/en.csv` (Quelle) und `de-DE.csv`.
Alle anderen Sprachdateien sind unverändert und zeigen neue Keys bis zur Übersetzung auf Englisch.

## Neue Keys

| Key | Englisch (Quelle) | Deutsch | Wo |
|---|---|---|---|
| `AVO_MOD_GRP01` | Driving | Fahrverhalten | Gruppenüberschrift im Options-Feld |
| `AVO_MOD_GRP02` | Capacity | Kapazität | Gruppenüberschrift im Options-Feld |
| `AVO_MOD_GRP03` | Colors | Farben | Gruppenüberschrift im Options-Feld |
| `AVO_MOD_GRP04` | Spawning & Compatibility | Erscheinen & Kompatibilität | Gruppenüberschrift im Options-Feld |
| `AVO_MOD_MP64` | Clear search | Suche löschen | Tooltip des (X) im Suchfeld |
| `AVO_MOD_MP65` | Vehicle found - driving at {0} | Fahrzeug gefunden - fährt mit {0} | Status in der Vorschau, `{0}` = z. B. „87 km/h“ (bleibt stehen!) |
| `AVO_MOD_MP66` | Vehicle found - stopped | Fahrzeug gefunden - steht | Status in der Vorschau |
| `AVO_MOD_MP67` | Vehicle found - parked | Fahrzeug gefunden - parkt | Status in der Vorschau |
| `AVO_MOD_MP68` | Vehicle found - parking | Fahrzeug gefunden - parkt ein | Status in der Vorschau |
| `AVO_MOD_MP69` | No vehicle of this type found in the city | Kein Fahrzeug dieses Typs in der Stadt gefunden | Status in der Vorschau |
| `AVO_MOD_MP70` | Vehicle no longer exists | Fahrzeug existiert nicht mehr | Status in der Vorschau |
| `AVO_MOD_MP72` | Vehicle found - driving at {0} (limit {1}) | Fahrzeug gefunden - fährt mit {0} (erlaubt {1}) | Status in der Vorschau, `{0}` Tempo, `{1}` Tempolimit der Fahrspur (beide bleiben stehen!) |
| `AVO_MOD_MP71` | {0} more vehicle(s) of this type are outside the city area - the camera cannot go there. | {0} weitere(s) Fahrzeug(e) dieses Typs außerhalb des Stadtgebiets - dorthin kann die Kamera nicht. | Tooltip der Statuszeile, `{0}` = Anzahl (bleibt stehen!) |
| `AVO_MOD_MP73` | No vehicle found for '{0}' | Kein Fahrzeug gefunden für „{0}“ | Hinweis bei leerer Liste, `{0}` = Suchtext (bleibt stehen!) |
| `AVO_MOD_MP74` | Change the search text or choose another category. | Ändere den Suchbegriff oder wähle eine andere Kategorie. | Hinweis bei leerer Liste |
| `AVO_MOD_MP75` | This category contains no vehicles. | Diese Kategorie enthält keine Fahrzeuge. | Hinweis bei leerer Kategorie |
| `AVO_MOD_MP76` | Show {0} match(es) in all categories | {0} Treffer in allen Kategorien anzeigen | Link im Hinweis, `{0}` = Anzahl (bleibt stehen!) |
| `AVO_MOD_MP77` | (Trailer) | (Anhänger) | Zusatz am Namen von Anhängern in der Liste (vorher fest „(Trailer)“); in allen 22 Sprachen bereits eingetragen, en-GB nutzt den Quelltext |
| `AVO_MOD_MP78` | Show this vehicle in Advanced Vehicle Options | Dieses Fahrzeug in Advanced Vehicle Options anzeigen | Tooltip des AVO-Knopfs in den Fahrzeugfenstern des Spiels |
| `AVO_MOD_MP79` | This vehicle is not listed in Advanced Vehicle Options | Dieses Fahrzeug ist in Advanced Vehicle Options nicht aufgeführt | Tooltip des ausgegrauten AVO-Knopfs |
| `AVO_MOD_MP80` | You are using the original No Big Truck. No Big Truck Revisited is an updated version … (siehe en.csv) | Du verwendest das ursprüngliche No Big Truck. … (siehe de-DE.csv) | Hinweis im Hauptmenü, wenn das alte NBT aktiv ist |
| `AVO_MOD_MP81` | Open in Steam Workshop | Im Steam Workshop öffnen | Knopf im Hinweis |
| `AVO_MOD_MP82` | Don't show again | Nicht mehr anzeigen | Häkchen im Hinweis |
| `AVO_MOD_MP83` | What's new in Advanced Vehicle Options {0} | Neu in Advanced Vehicle Options {0} | Titel von What's New, `{0}` = Version (bleibt stehen!) |
| `AVO_MOD_MP84` | (11 Zeilen, siehe en.csv) | (siehe de-DE.csv) | Text von What's New 1.10.0, Zeilen beginnen mit „- “, Umbrüche gewollt |
| `AVO_MOD_MP85` | For Cities: Skylines {0} - built {1} | Für Cities: Skylines {0} – erstellt am {1} | Kopfzeile von What's New, `{0}` Spielversion, `{1}` Build-Zeitpunkt (bleiben stehen!) |
| `AVO_MOD_MP86` | Vehicle configuration - save slots | Fahrzeugkonfiguration – Speicherplätze | Speicherplätze (P5b) |
| `AVO_MOD_MP87` | Standard | Standard | Speicherplätze (P5b) |
| `AVO_MOD_MP88` | - empty - | – leer – | Speicherplätze (P5b) |
| `AVO_MOD_MP89` | {0} vehicles, saved {1} | {0} Fahrzeuge, gespeichert {1} | Speicherplätze (P5b) |
| `AVO_MOD_MP90` | Load | Laden | Speicherplätze (P5b) |
| `AVO_MOD_MP91` | Save | Speichern | Speicherplätze (P5b) |
| `AVO_MOD_MP92` | Rename | Umbenennen | Speicherplätze (P5b) |
| `AVO_MOD_MP93` | Delete | Löschen | Speicherplätze (P5b) |
| `AVO_MOD_MP94` | Open folder | Ordner öffnen | Speicherplätze (P5b) |
| `AVO_MOD_MP95` | Close | Schließen | Speicherplätze (P5b) |
| `AVO_MOD_MP96` | Load slot {0} '{1}'? The vehicle settings of this game and slot 1 (Standard) are overwritten with it - from now on they are the new standard. Slot {0} itself stays unchanged. | Speicherplatz {0} „{1}“ laden? Die Fahrzeugeinstellungen dieses Spiels und Speicherplatz 1 (Standard) werden damit überschrieben – ab jetzt sind sie der neue Standard. Speicherplatz {0} selbst bleibt unverändert. | Speicherplätze (P5b) |
| `AVO_MOD_MP97` | Slot {0} '{1}' already contains a configuration. Overwrite it with the current vehicle settings? | Speicherplatz {0} „{1}“ enthält bereits eine Konfiguration. Mit den aktuellen Fahrzeugeinstellungen überschreiben? | Speicherplätze (P5b) |
| `AVO_MOD_MP98` | Delete slot {0} '{1}' for good? This cannot be undone. | Speicherplatz {0} „{1}“ endgültig löschen? Das kann nicht rückgängig gemacht werden. | Speicherplätze (P5b) |
| `AVO_MOD_MP99` | {0} of {1} vehicles in this file do not exist in your game (e.g. assets that are not subscribed). Their settings were skipped. | {0} von {1} Fahrzeugen aus dieser Datei gibt es in deinem Spiel nicht (z. B. nicht abonnierte Assets). Ihre Einstellungen wurden übersprungen. | Speicherplätze (P5b) |
| `AVO_MOD_MP100` | Name of this save slot - it is stored in the file, so whoever gets the file sees it too. | Name dieses Speicherplatzes – er steht in der Datei, so sieht ihn auch, wer die Datei bekommt. | Speicherplätze (P5b) |
| `AVO_MOD_MP101` | Slot {0} | Speicherplatz {0} | Speicherplätze (P5b) |
| `AVO_MOD_MP102` | Shows the folder with the configuration files. A file shared by someone else goes there as AdvancedVehicleOptions_VehicleData_2.xml to _5.xml. | Zeigt den Ordner mit den Konfigurationsdateien. Eine Datei von jemand anderem kommt dort als AdvancedVehicleOptions_VehicleData_2.xml bis _5.xml hinein. | Speicherplätze (P5b) |
| `AVO_MOD_MP103` | Slot 1 is used in the game: the savegame and the autosave use it. | Speicherplatz 1 wird im Spiel verwendet: Spielstand und automatisches Speichern nutzen ihn. | Speicherplätze (P5b) |
| `AVO_MOD_MP104` | Realistic values - difficulty: moderate | Realistische Werte – Schwierigkeit: mittel | Realistische Werte (P5b) |
| `AVO_MOD_MP105` | Road vehicles get a realistic maximum speed only; rail, ships and planes also acceleration and braking - capacity, colors and spawning stay. | Straßenfahrzeuge bekommen nur ein realistisches Höchsttempo, Schiene, Schiff und Flugzeug auch Beschleunigung und Bremsen – Kapazität, Farben und Erscheinen bleiben. | Realistische Werte (P5b) |
| `AVO_MOD_MP106` | Apply realistic values with difficulty moderate? Road vehicles get a realistic maximum speed (acceleration, braking and turning stay the game's); rail, ships and planes also realistic acceleration and braking. Capacity, colors and spawning stay. In a test city the traffic flow fell by about 5 percentage points. The result is written to slot 1 (Standard). 'Default Values' and 'Reset All' still restore the game's values. | Realistische Werte mit mittlerer Schwierigkeit übernehmen? Straßenfahrzeuge bekommen ein realistisches Höchsttempo (Beschleunigung, Bremsen und Kurven bleiben die des Spiels), Schiene, Schiff und Flugzeug zusätzlich realistische Beschleunigung und Bremsen. Kapazität, Farben und Erscheinen bleiben. In einer Test-Stadt sank der Verkehrsfluss um rund 5 Prozentpunkte. Das Ergebnis wird in Speicherplatz 1 (Standard) geschrieben. „Standardwerte“ und „Reset“ stellen weiterhin die Werte des Spiels her. | Realistische Werte (P5b) |
| `AVO_MOD_MP107` | Only the current category ({0}) | Nur die aktuelle Kategorie ({0}) | Speicherplätze / Realistische Werte (P5b) |
| `AVO_MOD_MP108` | Realistic values applied to {0} vehicles. | Realistische Werte für {0} Fahrzeuge übernommen. | Speicherplätze / Realistische Werte (P5b) |
| `AVO_MOD_MP109` | Import / Export | Import / Export | Speicherplätze / Realistische Werte (P5b) |
| `AVO_MOD_MP110` | Save slots: load or save vehicle configurations, or apply realistic values | Speicherplätze: Fahrzeugkonfigurationen laden oder speichern, oder realistische Werte übernehmen | Speicherplätze / Realistische Werte (P5b) |
| `AVO_MOD_MP111` | Realistic values applied to {0} vehicles in category {1}. | Realistische Werte für {0} Fahrzeuge der Kategorie {1} übernommen. | Meldung nach „Nur die aktuelle Kategorie“, `{0}` Anzahl, `{1}` Kategorie |
| `AVO_MOD_MP112` | On an emergency run - speed limit doubled ({0}) | Im Einsatz – Tempolimit verdoppelt ({0}) | 2. Zeile der Statuszeile bei Blaulicht, `{0}` = verdoppeltes Limit |
| `AVO_MOD_MP113` | Realistic values - difficulty: high | Realistische Werte – Schwierigkeit: hoch | Realistische Werte – Schwierigkeit hoch (P5b) |
| `AVO_MOD_MP114` | Also acceleration, braking and turning of road vehicles - less traffic flow, junctions stay blocked longer. | Auch Beschleunigung, Bremsen und Kurven der Straßenfahrzeuge – weniger Verkehrsfluss, Kreuzungen bleiben länger blockiert. | Realistische Werte – Schwierigkeit hoch (P5b) |
| `AVO_MOD_MP115` | Apply realistic values with difficulty high? All vehicles also get realistic acceleration, braking and turning. Road vehicles brake earlier and block junctions longer - in a test city the traffic flow fell by about 10 percentage points. The result is written to slot 1 (Standard). 'Default Values' and 'Reset All' still restore the game's values. | Realistische Werte mit hoher Schwierigkeit übernehmen? Alle Fahrzeuge bekommen zusätzlich realistische Beschleunigung, Bremsen und Kurvenverhalten. Straßenfahrzeuge bremsen früher und blockieren Kreuzungen länger – in einer Test-Stadt sank der Verkehrsfluss um rund 10 Prozentpunkte. Das Ergebnis wird in Speicherplatz 1 (Standard) geschrieben. „Standardwerte“ und „Reset“ stellen weiterhin die Werte des Spiels her. | Realistische Werte – Schwierigkeit hoch (P5b) |
| `AVO_MOD_MP116` | Realistic values | Realistische Werte | Eintrag im Speicherplatz-Fenster |
| `AVO_MOD_MP117` | Difficulty: moderate | Schwierigkeit: mittel | hinter „Laden“, gelb |
| `AVO_MOD_MP118` | Difficulty: high | Schwierigkeit: hoch | hinter „Laden“, rot-orange |

## Geänderte Texte

| Key | Alt (Englisch) | Neu (Englisch) |
|---|---|---|
| `AVO_MOD_OP26` | Prevent vehicles with trailer to deliver to small buildings. / This feature is controlled by the No Big Trucks mod. | Large vehicles do not deliver goods to small shops. / Vehicles with more cargo than a normal van (6000) are usually candidates. / This feature is controlled by the No Big Trucks mod. |

Grund: „Large Vehicle“ gilt seit 1.10.0 für alle Lieferfahrzeuge (Industrie – Allgemein), nicht nur für solche
mit Anhänger. Alle Übersetzungen von `AVO_MOD_OP26` sind damit veraltet.

Nur Deutsch (Tippfehler): `AVO_MOD_OP25` „Markierte als Grosses Fahrzeug“ → „Als großes Fahrzeug markieren“.

Nur Deutsch, in Crowdin zu korrigieren (in den Dateien unverändert):
- `AVO_MOD_OP48` hat einen festen Umbruch („Synchronisierung⏎Zugmaschine/Anhänger“). AVO zeigt Häkchen-Texte seit
  1.10.0 einzeilig (Umbruch → Leerzeichen), in Crowdin trotzdem entfernen.
- `AVO_MOD_OP49` ist kaputt: `"Wenn aktiviert"," the engine properties are synchronize to all trailers."` – halb
  übersetzt und am Komma zerteilt. Vorschlag: „Wenn aktiviert, werden die Werte der Zugmaschine auf alle Anhänger
  übertragen.“

## Zeilenumbrüche (nur in Crowdin, nicht im Code)

AVO lässt Umbrüche aus den Übersetzungen stehen und bricht zu lange Zeilen selbst um (Fließtext im Options-Feld,
Tooltips bei etwa 70 Zeichen). Unerwünschte feste Umbrüche bitte in Crowdin entfernen, gewollte (aus Kontextgründen)
stehen lassen. Bekannt: `AVO_MOD_OP34` (Anhänger-Hinweis: „Trailers spawning is controlled / by the main vehicle …“);
die übrigen mehrzeiligen Tooltips (`AVO_MOD_OP07`, `OP09`–`OP17`, `OP19`, `OP22`, `OP30`, `OP32`, …) bei Gelegenheit
ebenfalls prüfen.

## Noch offen (P5)

Mit der Umstellung auf AlgernonCommons (P5) kommen voraussichtlich weitere Keys hinzu (What's-New-Texte für 1.10.0).
Diese Liste wird dann ergänzt.

## Crowdin-Stand auf master (27.11.2026, aus der 1.9.16-Session)

Vollständige Notiz: `avo-crowdin-stand.md` im gemeinsamen Notizordner.
- `crowdin.yml` (master 16e9f0a): Quelle `en.csv`, Ziel `%locale%.csv`, Schema `identifier,source_or_translation`
  (keine Kontextspalte), `first_line_contains_header: false` (Zeile 1 `NAME` ist echter Key), `skip_untranslated_strings`,
  `update_as_unapproved`. 23 Sprachen, davon 10 neu (en-GB, da-DK, fi-FI, hu-HU, id-ID, ro-RO, th-TH, uk-UA, vi-VN,
  zh-TW, maschinell übersetzt, unapproved).
- GitHub-Integration nur auf **master** → Service-Branch `l10n_master` → PR nach master (jeden PR prüfen).
  Neue Quell-Keys kommen beim nächsten Sync automatisch. Übersetzungen aus dem Repo nur per Ablauf:
  „Always import new translations from the repository“ an → Sync Now → grüner Haken → wieder aus.
- Hosted-Word-Limit war fast erreicht; Open-Source-Plan beantragt. 1.10 bringt ~60 Wörter Quelltext dazu.

### Ablauf für 1.10 beim Merge nach master
1. Vor dem Merge master-Stand übernehmen, **nicht zurückdrehen**: komplettes `OP49` in allen 13 alten Sprachen
   (921e642), pt-PT `NAME` = „Português“, die 10 neuen Sprachdateien, erweiterte `crowdin.yml`.
   Damit sind die Punkte zu `OP49` (und ggf. `OP48`/`OP25`) oben evtl. schon erledigt – beim Merge prüfen.
2. Die 13 neuen Keys (GRP01–04, MP64–72) und das neue `OP26` auch in die 21 übrigen Sprachen bringen
   (maschinell wie bei den 10 neuen Sprachen, Platzhalter `{0}`/`{1}` prüfen), sonst zeigen sie Englisch.
3. Nach Push: Sync abwarten (neue Keys), dann Import-Ablauf für die Übersetzungen, Crowdin-PR prüfen.
4. Englischen Text bestehender Keys nur ändern, wenn nötig (Übersetzungen veralten) – betrifft bewusst nur `OP26`.

## Nachtrag 1.12.2026: Presets anderer Mods (RVM)

- Neu: `AVO_MOD_MP119`–`AVO_MOD_MP132` (Zeile „Realistic Vehicle Motion“ im Slot-Fenster, Rückfrage, Meldungen). en + de.
- Geändert (Quelltext, 1.10-eigene Keys, daher unkritisch): `AVO_MOD_MP105` und `AVO_MOD_MP114` beginnen mit „AVO presets:“.

## Nachtrag 3.12.2026: Texte und Knöpfe

- Englisch geändert (Zeilenumbrüche, eine Aussage pro Zeile): MP58, MP63, MP80, MP96, MP99, MP102, MP106, MP115, MP132,
  OP52, OP53 – Übersetzungen dieser Keys sind veraltet und werden in P6 neu gemacht.
- Übersetzungen im Repo direkt geändert (beim Crowdin-Import nicht überschreiben lassen, sondern nach Crowdin übernehmen):
  - de-DE OP38/OP40: „Fahrende entfernen“ / „Parkende entfernen“ (statt Abkürzungen)
  - es-ES OP38/OP40: „Quitar en circulación“ / „Quitar estacionados“ (zu lang für den Knopf)
- Knöpfe wachsen jetzt mit dem Text (ButtonRow); Verkleinerung nur, wenn die Reihe voll ist. Stand nach Messung:
  leicht verkleinert bleiben fr OP38/OP40, nl OP40, pl OP38, ru OP40, uk OP40 – kürzere Übersetzungen auf Crowdin lösen das.

## Sprachformat umgestellt (3.12.2026, dev/1.10.0)

- `en.csv` → `en-EN.csv` (git mv), Key `NAME` → `LANGUAGE`, `TRN_SYS` → `LANGUAGE_GAME` in allen 24 Dateien.
- Translator: Standard `en-EN`, Namens-Key `LANGUAGE`. Gespeichertes `en` aus 1.9.x findet `en-EN` über die ersten
  zwei Buchstaben (kein eigenes Mapping nötig); beim nächsten Speichern steht `en-EN` in den Settings.
- `crowdin.yml`: Quelle `en-EN.csv`.
- **Vor dem Push nach master:** In Crowdin die Quelldatei `en.csv` in `en-EN.csv` umbenennen (Files → Rename),
  sonst legt Crowdin eine neue Datei an und die Übersetzungen der alten gehen verloren. In Crowdin sind die Keys
  `NAME`/`TRN_SYS` dann neu (`LANGUAGE`/`LANGUAGE_GAME`) – die Sprachnamen kommen aus dem Repo mit.
- **Stand 4.12.2026:** Quelldatei in Crowdin ist bereits in `en-EN.csv` umbenannt, der GitHub-Sync ist deaktiviert.
  Nach dem Push nach master: Sync wieder einschalten, dann Import-Ablauf für die Übersetzungen (s. o.).

## Übersetzungen 1.10 (3.12.2026)

- 81 Keys in alle 21 übrigen Sprachen übersetzt (maschinell durch Claude, Platzhalter und Zeilenumbrüche geprüft):
  GRP01–04, MP64–MP132 (ohne MP77 – gab es schon –, ohne MP84 What's New), AVO_OPT_TAB_*, AVO_OPT_COMP_ACTIVE/INACTIVE/RVM_TT,
  dazu die geänderten MP58, MP63, OP52, OP53 neu übersetzt. en-GB aus dem Englischen (Colours, behaviour).
- Begriffe in Rückfragen („Standardwerte“, „Reset All“, „Großes Fahrzeug“) aus den vorhandenen Knopftexten der jeweiligen
  Sprache übernommen, damit Rückfrage und Knopf gleich heißen.
- In Crowdin als „unapproved“ importieren (wie die 10 neuen Sprachen); Muttersprachler können sie dort korrigieren.
- MP84 (What's New) neu geschrieben (EN/DE) und in alle 21 Sprachen + en-GB übersetzt. Alle 24 Sprachdateien haben jetzt alle 262 Keys.
- 4.12.2026: neu `AVO_MOD_MP151` (Tooltip "i" bei Wohnwagen/Camper Trailer: zufällig an Touristenautos gehängt), alle 24 Sprachen maschinell.
