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
