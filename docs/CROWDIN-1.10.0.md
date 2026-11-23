# Crowdin – Änderungen für 1.10.0

Stand: Vergleich `dev/1.10.0` mit master `fb5a9cc` (1.9.16 Beta 10), Dateien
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

## Geänderte Texte

| Key | Alt (Englisch) | Neu (Englisch) |
|---|---|---|
| `AVO_MOD_OP26` | Prevent vehicles with trailer to deliver to small buildings. / This feature is controlled by the No Big Trucks mod. | Large vehicles do not deliver goods to small shops. / Vehicles with more cargo than a normal van (6000) are usually candidates. / This feature is controlled by the No Big Trucks mod. |

Grund: „Large Vehicle“ gilt seit 1.10.0 für alle Lieferfahrzeuge (Industrie – Allgemein), nicht nur für solche
mit Anhänger. Alle Übersetzungen von `AVO_MOD_OP26` sind damit veraltet.

Nur Deutsch (Tippfehler): `AVO_MOD_OP25` „Markierte als Grosses Fahrzeug“ → „Als großes Fahrzeug markieren“.

## Zeilenumbrüche (nur in Crowdin, nicht im Code)

AVO lässt Umbrüche aus den Übersetzungen stehen und bricht zu lange Zeilen selbst um (Fließtext im Options-Feld,
Tooltips bei etwa 70 Zeichen). Unerwünschte feste Umbrüche bitte in Crowdin entfernen, gewollte (aus Kontextgründen)
stehen lassen. Bekannt: `AVO_MOD_OP34` (Anhänger-Hinweis: „Trailers spawning is controlled / by the main vehicle …“);
die übrigen mehrzeiligen Tooltips (`AVO_MOD_OP07`, `OP09`–`OP17`, `OP19`, `OP22`, `OP30`, `OP32`, …) bei Gelegenheit
ebenfalls prüfen.

## Noch offen (P5)

Mit der Umstellung auf AlgernonCommons (P5) kommen voraussichtlich weitere Keys hinzu (What's-New-Texte für 1.10.0).
Diese Liste wird dann ergänzt.
