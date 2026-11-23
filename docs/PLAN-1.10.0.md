# AVO 1.10.0 – Plan Oberflächen-Umbau

Branch `dev/1.10.0` (abgezweigt von master = 1.9.16 Beta 10). 1.9.16 bleibt auf master und
erscheint nach dem DLC „Mansions & Manors“; Fixes aus 1.9.16 kommen per Merge von master
nach `dev/1.10.0`.

## Grundsätze

- Fenster nur **verschiebbar**, nicht größenänderbar; Position wird gemerkt.
- Options-Feld als **eine Seite mit Gruppen**, Platz für lange Übersetzungen.
- Bausteine aus **AlgernonCommons** (MIT, Git-Submodul `AlgernonCommons/`, gepinnt auf
  `3197277` vom 04.10.2025), eingebunden als Shared Project
  (`AlgernonCommonsShared.projitems`, ohne Patching-Teil – AVO behält seinen eigenen
  Harmony-Patcher). AlgernonCommons-Übersetzungen werden nach `Translations/Core` deployt.
- Bestehende Dateien bleiben kompatibel: `AdvancedVehicleOptions_Settings.xml`
  (inkl. `ToggleKey`), `AdvancedVehicleOptions_VehicleData.xml`, AVO-Daten im Spielstand
  (`SerializableDataExtension`, ID unverändert), die 14 CSV-Sprachdateien (Keys bleiben).
- Toolbar-Integration (AVO-Button, `Patches/MainToolbarPatch.cs`, Hotkey-Sync `TogglePanel`,
  „Hide GUI button“) und Fenster-Lebenszyklus bleiben, wie sie sind.

## Fremd-Patches in AVO (dürfen nicht brechen)

**No Big Truck** (MacSergey, Workshop 2069057130, Beta 2513186434; Quelltext unter
`Programmierung\NoBigTruck-master`, `NoBigTruck/Mod.cs` → `AVOPatch`) patcht AVO per Harmony über Namen:

1. Postfix auf `AdvancedVehicleOptionsUID.GUI.UIOptionPanel.OnCheckChanged(UIComponent component, bool state)`
   mit Feld-Injektion `___m_isLargeVehicle` (privates `UICheckBox`-Feld). Leert seinen Fahrzeug-Cache, wenn das
   Häkchen „Large Vehicle“ geändert wird.
   → Klasse, Methode, Parametername `component` und Feld `m_isLargeVehicle` bleiben; das Häkchen muss weiter
   `OnCheckChanged` auslösen. Fehlt etwas, schlägt sein Patch fehl.
2. Prefix auf `AdvancedVehicleOptionsUID.Compatibility.NoBigTruckCompatibilityPatch.IsNBTActive()` → gibt `true`.
   → Läuft No Big Truck, erkennt AVO ihn auch ohne Workshop-ID (lokale Kopie, `--noWorkshop`).

No Big Truck findet AVO (ModsCommon `PluginSearcher`) über Workshop-ID 1548831935 **oder** – ohne Workshop-ID –
über den Mod-Namen (enthält „Advanced Vehicle Options“, Groß-/Kleinschreibung egal). `AVOMod.Name` muss das
also weiter enthalten. In 1.9.16 und 1.10.0 (nach P1/P2) ist alles erfüllt; die Stellen sind im Code mit
„DO NOT RENAME“ markiert.

## Namespace `AdvancedVehicleOptionsUID` bleibt (entschieden)

„UID“ = „Update Industry DLC“. Eine Rückbenennung wäre nicht folgenlos: Der Spielstand enthält den vollen
Klassennamen (`DataSerializer`, `AdvancedVehicleOptionsUID.Configuration`), No Big Truck patcht AVO über den
Namespace als Text (`AccessTools.TypeByName("AdvancedVehicleOptionsUID…")`), andere Mods evtl. ebenso.
Entscheidung des Users: bleibt, um Probleme mit alten Spielständen (und No Big Truck) zu vermeiden.

## Phasen

| Phase | Inhalt | Status |
|---|---|---|
| P0 | Branch/Worktree, AlgernonCommons-Submodul + Shared Project, Version 1.10.0 beta1, dieser Plan | erledigt, im Spiel getestet |
| P1 | Logik von der Oberfläche trennen: Wertänderungen (Prefab setzen, `UpdateTransfertVehicles`, `UpdateCapacityUnits`, `UpdateBackEngines`, Autosave/Export, Rückfrage leere Fahrzeugklasse) aus `GUI/UIOptionPanel.cs` in eigene Klasse (`VehicleOptionsEditor.cs`). Keine sichtbare Änderung. | erledigt, im Spiel getestet |
| P2 | Hauptfenster `GUI/UIMainPanel.cs`: ca. 860 hoch (max. ~900), links 560, rechts 460; Kategorie-Dropdown aus freier Breite; größere Vorschau; verschiebbar + Position merken; Fahrzeugliste auf AlgernonCommons `UIList`/`UIListRow` (ersetzt `UIFastList`/`UIVehicleItem`). | erledigt, im Spiel getestet (1080p, 1440p, 2160p, 3440×1440): 860 / 560 / 460, Position als `PanelX`/`PanelY` in den Settings über `GetScreenResolution`, Vorschau-Zoom 4, neue Zeile `GUI/UIVehicleRow.cs` |
| P3 | Options-Feld `GUI/UIOptionPanel.cs` neu: eine Seite mit Gruppen (Fahrverhalten, Kapazität, Farben, Erscheinen/Kompatibilität), abgeleitete Konstanten bzw. `UILayout.PositionUnder/RightOf`. Alle Sonderfälle erhalten (Fahrzeugtyp, DLC, IPT/TLM/VCX/ACX, Anhänger-Sync, Stand-Type, Kapazitätsfelder). | erledigt, im Spiel getestet: 460 × 490, Zeilen werden je Fahrzeug gestapelt (ausgeblendete Zeilen ohne Lücke), lange Texte werden verkleinert, Anhänger-Hinweis als Fließtext, Standgröße neben der Kapazität, Hilfe-Symbol hinter dem Text; „Large Vehicle“ für alle Lieferfahrzeuge (Industrie – Allgemein) außer Anhängern. Zusätzlich: Tastatur in der Fahrzeugliste (Fokus beim Öffnen, Pfeil hoch/runter wählt, Leertaste schaltet „Erscheinen“, Escape schließt das Fenster), Suche mit (X) und Escape zum Leeren. Neue Keys `AVO_MOD_GRP01`–`04`, `AVO_MOD_MP64` (en/de, Rest über Crowdin) |
| P4 | Dialoge (entschieden: klein): `UIConfirmModal` bleibt (Text kopieren, nicht-modale Meldungen, 21:9-Korrektur) und wird an das neue Hauptfenster angeglichen – Abstände, Schrift, Breite für lange Übersetzungen, Tastatur (Enter = Ja, Escape = Nein/Schließen). Das „What's New“-Fenster wandert nach P5 (AlgernonCommons `WhatsNew` setzt `ModBase` voraus). | offen |
| P5 | Konsolidierung: Übersetzung, Hotkey und Logging auf AlgernonCommons; Dateikompatibilität (s. o.) Pflicht. Zusätzlich: AVO-Knopf in den Fahrzeugfenstern des Spiels (Citizen/Tourist/CityService/PublicTransport-VehicleWorldInfoPanel), Symbol wie der AVO-Button in der Toolbar (`InfoIconTrafficCongestion`): öffnet AVO über denselben Weg wie Button/Hotkey, Kategorie des Fahrzeugs, Name in der Suche, genau dieses Prefab ausgewählt (gleichnamige Fahrzeuge!), Liste hat die Tastatur, Escape leert die Suche; freie Stelle in der Titelleiste suchen (andere Mods), Fahrzeuge ohne AVO-Eintrag: Knopf aus oder Hinweis. Zusätzlich: „What's New“-Fenster (AlgernonCommons `WhatsNew`, gesehene Version in den Settings), Inhalt für 1.10.0 vorher abstimmen. Neu (Wunsch aus dem P2-Test): Sprachwechsel (Spielsprache oder AVO-Sprache) wirkt sofort auf das AVO-Fenster – Fenster wird beim Sprachwechsel neu aufgebaut, bisher erst nach Neustart. | offen |
| P6 | Testmatrix (Kategorien, DLC-Felder, IPT/TLM/VCX, Hide-Button/Hotkey, Sprachen, Auflösungen/UI-Skalierung), README-Eintrag 1.10.0. Offen aus P3: Workshop-Knopf in der Fahrzeugliste (nur ohne `--noWorkshop` testbar); No Big Truck mit „Large Vehicle“ im Spielablauf (kleine Geschäfte nur Vans). | offen |

Nach jeder Phase: bauen (0 Fehler/Warnungen), lokal auf `dev/1.10.0` committen, Test im Spiel
durch den User. Kein Push.
