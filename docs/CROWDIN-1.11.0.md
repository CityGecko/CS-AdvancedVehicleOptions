# Crowdin – Änderungen für 1.11.0

Stand: `dev/1.11.0` gegenüber `dev/1.10.0` (`8184c14`).
Alle 24 Sprachdateien enthalten die neuen Keys (maschinell durch Claude übersetzt, in Crowdin als „unapproved“ importieren).

## Neue Keys (Lkw einer anderen Industrie zuordnen)

| Key | Englisch (Quelle) | Deutsch | Wo |
|---|---|---|---|
| `AVO_OPT_GEN_TRUCKCLASS` | Allow assigning trucks to another industry | Lkw einer anderen Industrie zuordnen erlauben | Mod-Optionen, Allgemein → Verhalten |
| `AVO_OPT_GEN_TRUCKCLASS_TT` | Shows a symbol in the options of industry trucks: … | Zeigt in den Optionen von Industrie-Lkw ein Symbol: … | Tooltip dazu (4 Zeilen) |
| `AVO_MOD_TC01` | Delivers for:␣ | Liefert für:␣ | Text vor der Industrie im Options-Feld (Leerzeichen am Ende bleibt!) |
| `AVO_MOD_TC02` | Click: assign this truck to another industry. … | Klick: diesen Lkw einer anderen Industrie zuordnen. … | Tooltip des Symbols (3 Zeilen) |
| `AVO_MOD_TC03` | Industry - Animal Products | Industrie - Tierprodukte | Eintrag in der Liste (Industries-DLC) |
| `AVO_MOD_TC04` | Industry - Luxury Products | Industrie - Luxusgüter | Eintrag in der Liste (Industries-DLC) |
| `AVO_MOD_TC05` | (Original) | (Original) | Zusatz an der eigenen Industrie in der Liste |
| `AVO_MOD_TC06` | Truck returns to: {0} | Lkw kehrt zurück zu: {0} | Checkbox in der Rückfrage zu „Standardwerte“, `{0}` = Industrie (bleibt stehen!) |
| `AVO_MOD_TC07` | Reassigned trucks return to their own industry | Umgestellte Lkw kehren in ihre eigene Industrie zurück | Checkbox in der Rückfrage zu „Zurücksetzen“ (Kategorie / alle) |
| `AVO_MOD_TC08` | Stand size returns to: {0} | Parkposition kehrt zurück zu: {0} | Checkbox in der Rückfrage zu „Standardwerte“ bei Flugzeugen, `{0}` = Standgröße (bleibt stehen!) |
| `AVO_MOD_TC09` | Planes return to their own stand size | Flugzeuge kehren zu ihrer eigenen Parkposition zurück | Checkbox in der Rückfrage zu „Zurücksetzen“, nur Flugzeuge geändert |
| `AVO_MOD_TC10` | Reassigned trucks and planes return to their own class | Umgestellte Lkw und Flugzeuge kehren in ihre eigene Klasse zurück | Checkbox in der Rückfrage zu „Zurücksetzen“, Lkw und Flugzeuge geändert |
| `AVO_MOD_TC11` | Assign this truck to the other industry anyway? | Diesen Lkw trotzdem der anderen Industrie zuordnen? | Frage, wenn der Lkw das letzte Fahrzeug seiner Kategorie / Fahrzeugklasse war |

Begriffe „Standardwerte“ und die Kategorienamen aus den vorhandenen Texten der jeweiligen Sprache übernommen.

## Geänderte Keys

| Key | Änderung | Wo |
|---|---|---|
| `AVO_MOD_OP26` | Neue zweite Zeile: EN „With No Big Truck Revisited 2.1 they also do not deliver raw materials or intermediate products to zoned industry.“ / DE „Mit No Big Truck Revisited 2.1 liefern sie auch keine Rohstoffe oder Zwischenprodukte an Zonen-Industrie.“ | Tooltip des Häkchens „Large Vehicle“, das jetzt bei allen Industrie-Lkw erscheint (nicht nur Generic) |

In allen 24 Sprachen angepasst (maschinell durch Claude). Crowdin zeigt sie nach dem Upload der Quelle als veraltet, bis die Übersetzungen importiert sind.

## zh-CN (Pull Request 52 von wkmyeve)

131 Texte aus dem Pull Request übernommen, OP26 neu übersetzt, OP31/OP34 korrigiert (Linienübersicht des Spiels, nicht TLM), 58 neuere Texte an die Begriffe angeglichen (载具, 拖车, 默认值, 全部重置).
Nach dem Push in Crowdin importieren („Always import new translations“ an, Sync Now, wieder aus), sonst kann der nächste Abgleich sie überschreiben.

## Beta 2 (8.12.2026)

Neue Keys, in allen 24 Sprachen maschinell durch Claude übersetzt:

| Key | Deutsch | Wo |
|---|---|---|
| `AVO_MOD_FI01`–`FI05` | Alle, Vanilla, Workshop, Workshop aktiv, Workshop inaktiv | Filter-Knopf neben der Suche (kurz halten!) |
| `AVO_MOD_FI06` | Filtert die Fahrzeugliste. … | Tooltip des Filter-Knopfs |
| `AVO_MOD_FI07` | Der Filter „{0}“ ist aktiv. | Hinweis bei leerer Liste, `{0}` = Filter (bleibt stehen!) |
| `AVO_MOD_FI08` | Der Filter zählt hier nicht: … | Rückfrage zu „Zurücksetzen“ |
| `AVO_MOD_FI09` | Die Fahrwerte folgen der Zugmaschine: … | Hinweis über gesperrten Fahrwerten eines Waggons |
| `AVO_MOD_FI10` | Derzeit in der Stadt: {0} | Tooltip von „Fahrende/Parkende entfernen“, `{0}` = Anzahl (bleibt stehen!) |
| `AVO_OPT_COMP_AFT_TT` | Fügt Frachtfähren und Frachthubschrauber hinzu. … | Reiter „Mod-Kompatibilität“, Additional Freight Transporters |

Entfernt (seit 1.10.0 RC5 ungenutzt): `AVO_OPT_COMP_VCX`, `AVO_OPT_COMP_VCX_TT`, `AVO_MOD_OP20`.

## Aufräumen (10.12.2026)

Entfernt, weil der Code sie nicht mehr nutzt: `AVO_OPT_GEN`, `AVO_OPT_BAL` (alte Gruppentitel), `AVO_MOD_MP48`, `AVO_MOD_MP50` (alte Import/Export-Tooltips), `AVO_MOD_WM01` („Warnung!“). Kommen mit dem Release-Push auf master und verschwinden dann aus Crowdin.
