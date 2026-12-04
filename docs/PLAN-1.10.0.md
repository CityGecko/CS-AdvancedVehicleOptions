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
| P4 | Dialoge (entschieden: klein): `UIConfirmModal` bleibt (Text kopieren, nicht-modale Meldungen, 21:9-Korrektur) und wird an das neue Hauptfenster angeglichen – Abstände, Schrift, Breite für lange Übersetzungen, Tastatur (Enter = Ja, Escape = Nein/Schließen). Das „What's New“-Fenster wandert nach P5 (AlgernonCommons `WhatsNew` setzt `ModBase` voraus). | erledigt, im Spiel getestet: Titelleiste wie Hauptfenster (rot bei Warnungen, blau sonst), Enter = Ja, Knöpfe nach Textbreite, Tastatur zurück an die Liste. Dazu (Zusatzwünsche): Warnzeichen „(!)“ (gelb-orange) in der Kategorie-Auswahl + Warnsymbol mit Tooltip (`Utils/CategoryWarnings.cs`, auch für die Ladeprüfung – dabei Off-by-one der DLC-Prüfung behoben), einheitliche Tooltip-Regel (`GUI/TooltipPlacement.cs`: unter dem Element, sonst darüber, Umbruch ~70 Zeichen), Statuszeile in der Vorschau für die Ortsmarke (fährt mit x km/h (erlaubt y), steht, parkt ein, parkt; auch geparkte Fahrzeuge; Tooltip: Anzahl außerhalb des Stadtgebiets), Anhänger-Sync in „Erscheinen & Kompatibilität“, Häkchen-Texte einzeilig. |
| P5 | Konsolidierung: Übersetzung, Hotkey und Logging auf AlgernonCommons; Dateikompatibilität (s. o.) Pflicht. Zusätzlich: AVO-Knopf in den Fahrzeugfenstern des Spiels (Citizen/Tourist/CityService/PublicTransport-VehicleWorldInfoPanel), Symbol wie der AVO-Button in der Toolbar (`InfoIconTrafficCongestion`): öffnet AVO über denselben Weg wie Button/Hotkey, Kategorie des Fahrzeugs, Name in der Suche, genau dieses Prefab ausgewählt (gleichnamige Fahrzeuge!), Liste hat die Tastatur, Escape leert die Suche; freie Stelle in der Titelleiste suchen (andere Mods), Fahrzeuge ohne AVO-Eintrag: Knopf aus oder Hinweis. Zusätzlich: „What's New“-Fenster (AlgernonCommons `WhatsNew`, gesehene Version in den Settings), Inhalt für 1.10.0 vorher abstimmen. Neu (Wunsch aus dem P2-Test): Sprachwechsel (Spielsprache oder AVO-Sprache) wirkt sofort auf das AVO-Fenster – Fenster wird beim Sprachwechsel neu aufgebaut, bisher erst nach Neustart. | **erledigt, im Spiel getestet (30.11.2026)** |
| P6 | Testmatrix (Kategorien, DLC-Felder, IPT/TLM/VCX, Hide-Button/Hotkey, Sprachen, Auflösungen/UI-Skalierung), README-Eintrag 1.10.0. Offen aus P3: Workshop-Knopf in der Fahrzeugliste (nur ohne `--noWorkshop` testbar); No Big Truck mit „Large Vehicle“ im Spielablauf (kleine Geschäfte nur Vans). | offen |

Nach jeder Phase: bauen (0 Fehler/Warnungen), lokal auf `dev/1.10.0` committen, Test im Spiel
durch den User. Kein Push.

## Stand / Übergabe (24.11.2026, vor P5)

- Branch `dev/1.10.0`, Worktree `Programmierung\CS-AdvancedVehicleOptions-1.10`, letzter Commit siehe `git log`;
  alles lokal, nichts gepusht. P0–P4 samt Zusatzwünschen vom User im Spiel getestet.
- Mod-Ordner `Addons\Mods\AdvancedVehicleOptions` teilen sich 1.9.16 (master) und 1.10 – der letzte Build gilt
  (vom User so entschieden). Vor einem 1.10-Test prüfen, ob gerade 1.10 deployt ist (DLL-Hash mit `bin\Release`).
- Crowdin: alle Text-Änderungen in `docs/CROWDIN-1.10.0.md`; Crowdin liest `en.csv` aus GitHub-master, also erst
  nach dem 1.10-Release. Deutsche Texte dort ebenfalls eintragen (Crowdin überschreibt `de-DE.csv`).
- An den 1.9.16-Chat gemeldet (dort entscheiden): 21:9-Zentrierung (`GetScreenResolution`), No-Big-Trucks-Option
  (`!stable | !beta` → `&&`), Off-by-one der DLC-Prüfung beim Laden, origin/master hat Crowdin-Commit 3f647e7.
- No Big Truck wird in einer eigenen Session aufgefrischt (extern, nicht in AVO). Seine Patches auf AVO
  (`UIOptionPanel.OnCheckChanged`/`m_isLargeVehicle`, `NoBigTruckCompatibilityPatch.IsNBTActive`) bleiben stabil.
- Arbeitsweise mit dem User: Phase für Phase, nach jeder Änderung bauen + lokal committen + kurze nummerierte
  Testliste (GUI-Elemente eindeutig benennen), Ergebnisse kommen einzeln, „fertig“ am Ende; Screenshots erbitten.
  Antworten auf Deutsch. Spielcode-Referenz: `AVO-GameBaseline\1.21.1-f9_2026-10-14` (dll + scan-ilspy11\src),
  ilspycmd über PowerShell.

### P5 – Reihenfolge (Vorschlag)

1. AVO-Mod-Klasse auf AlgernonCommons-Grundlagen (`ModBase`/Translations/Logging/Keybinding) – Kompatibilität
   Pflicht: `AdvancedVehicleOptions_Settings.xml` (inkl. `ToggleKey`, `PanelX/Y`), VehicleData-XML, Spielstand-ID
   „AVO“, 14 CSV-Dateien mit unveränderten Keys (AVO-Dateinamen wie `en.csv` beachten), Namespace bleibt.
2. Sofortiger Sprachwechsel: Fenster bei Wechsel von Spiel- oder AVO-Sprache neu aufbauen (`UpdateGUI`).
3. AVO-Knopf in den Fahrzeugfenstern des Spiels (siehe Tabelle).
4. What's-New-Fenster (Inhalt vorher mit dem User abstimmen), Texte in die Crowdin-Liste.
5. Log-Zeilen „window placed / window closed“ (P2-Diagnose) zurück auf Debug-Logging.

### Hinweise aus der NBT-Session (26.11.2026) – für P5 prüfen

Quelle: Notiz `avo-hinweise-aus-nbt.md` (No Big Truck Revisited 2.0.0, `github.com/CityGecko/CS-NoBigTruckRevisited`).
- Schnittstelle zu NBT bleibt (siehe „Fremd-Patches“). In 1.10 bereits erledigt: Sperre der NBT-Option (`&&`),
  „Large Vehicle“ auch ohne Anhänger.
- NBT-Erkennung (`NoBigTruckCompatibilityPatch`) nur über Workshop-IDs 2069057130 / 2513186434. Revisited bekommt eine
  neue ID, lokale Builds haben keine → zusätzlich über Assembly-Name `NoBigTruck` erkennen (Vorbild NBT `Plugins.cs`),
  neue Workshop-ID ergänzen, sobald bekannt.
- `isLargeVehicle` liegt im Spielstand, nicht in der VehicleData-XML → ggf. im Tooltip erwähnen.
- Zu P5.1: AlgernonCommons-Translator erwartet `en-EN.csv` als Default und den Schlüssel `LANGUAGE` für die
  Sprachauswahl; AVO nutzt `en.csv`. Beim Umstieg klären, ohne Keys/Dateinamen für Crowdin zu brechen.
- Vorschlag des Users: Sprachen an NBT angleichen. In AVO fehlen da-DK, en-GB, fi-FI, hu-HU, id-ID, ro-RO, th-TH,
  uk-UA, vi-VN, zh-TW (~2300 Texte). Weg wie bei NBT: maschinell übersetzen, als „unapproved“ in Crowdin, Platzhalter
  prüfen. Crowdin-Erfahrungen (CSV-Schema, „Delete String“ löscht projektweit) stehen in der Notiz.
- Sprachwechsel in den Mod-Optionen: Neuaufbau einen Frame später (1.9.16-Fix af68e3a, hier 36f701d). Beim Umstieg
  auf AlgernonCommons beibehalten: auch `OptionsPanelManager<T>.LocaleChanged()` nicht direkt aus dem Dropdown-Ereignis rufen.

## Neue Wünsche (27.11.2026, Konzept vom User bestätigt)

### Platzhalter bei leerer Liste (in P5 mit aufnehmen)
- Suche ohne Treffer: rechte Spalte (Vorschau + Options-Feld) ausblenden, Hinweis „Kein Fahrzeug gefunden für „…““
  mit Tipp (Suchbegriff ändern / Kategorie wechseln) und Knopf „Suche löschen“.
- Leere Kategorie: „Diese Kategorie enthält keine Fahrzeuge“.
- Zusatz: Anzahl Treffer in anderen Kategorien anzeigen, anklickbar (wechselt zu „Alle“).
- 3–4 neue Keys (Crowdin-Liste ergänzen).

### Speicherplätze für die Fahrzeugkonfiguration (eigene Phase nach P5, „P5b“)
- Slots 2–5 sind „Archive“ für andere Szenarien; gespielt wird immer mit Slot 1.
- **Slot 1 „Standard“** = `AdvancedVehicleOptions_VehicleData.xml` (unverändert). Nicht umbenennbar, nicht löschbar.
  Nur Slot 1 ist Arbeitsstand: Autosave schreibt immer in Slot 1, und Slot 1 entspricht dem, was im Spielstand
  liegt. Die Slots 2–5 kommen **nie** in den Spielstand.
- **Slots 2–5** = `AdvancedVehicleOptions_VehicleData_2.xml` … `_5.xml`, gleicher Ordner; leer = Datei fehlt.
- Name (z. B. „Classic 1970“) steht **in der XML** (zusätzliches Element, ältere AVO-Versionen ignorieren es),
  dazu Speicherdatum, AVO-Version, Fahrzeuganzahl. Dateiname bleibt nummeriert → Weitergabe: Datei als `_N.xml`
  in den Ordner legen, Name erscheint beim Empfänger.
- Oberfläche: Import/Export öffnen ein Slot-Fenster (Stil der P4-Dialoge) mit 5 Zeilen (Nr., Name, Datum, Anzahl,
  „– leer –“). Ohne Auswahl gilt Slot 1 (Import/Export wie bisher). Export: Slot wählen, Name eingeben,
  Rückfrage bei belegtem Slot. Umbenennen/Löschen für 2–5; Löschen: Rückfrage („kann nicht rückgängig gemacht werden“), dann
  endgültig löschen – auf allen Systemen gleich, kein Papierkorb, keine `.bak`-Dateien (Entscheidung User). Knopf „Ordner öffnen“
  (Explorer). Kein Datei-Öffnen-Dialog.
- **Laden von Slot 2–5:** vorher Rückfrage/Meldung, dass Slot 1 (Standard) mit dem Inhalt von Slot N überschrieben
  wird und dieser damit der neue Standard ist; Slot N selbst bleibt unverändert. Danach Slot 1 sofort schreiben.
- Nach dem Import Hinweis, wie viele Fahrzeuge der Datei im Spiel fehlen (fremde Assets nicht abonniert).
- Neue Keys für Fenster, Meldungen und Tooltips in die Crowdin-Liste.

### Hinweis auf No Big Truck Revisited (27.11.2026, vom User entschieden)
- Nur beim Start des Spiels (Hauptmenü, einmal pro Spielstart, nicht beim Laden einer Stadt) prüfen: altes NBT aktiv (2069057130 oder Beta 2513186434) und
  Revisited (3846463309) nicht → Box im Stil der P4-Dialoge: Hinweis auf Revisited, Knöpfe „Im Steam Workshop öffnen“
  und „OK“, Häkchen „Nicht mehr anzeigen“ (neues Element in `AdvancedVehicleOptions_Settings.xml`).
- Nur das alte NBT melden, keine Versionsprüfung von Revisited (Workshop-Abo aktualisiert selbst).
- Kein NBT installiert → keine Meldung.
- Workshop öffnen: `PlatformService.ActivateGameOverlayToWorkshopItem(new PublishedFileId(3846463309))`, Fallback
  `Application.OpenURL` auf die Workshop-Seite, wenn das Steam-Overlay aus ist.
- Revisited ist im Workshop noch „Versteckt“ – Meldung erst aktivieren, wenn öffentlich.

## master nach dev/1.10.0 übernehmen (vor P5, 29.11.2026)
- 1.9.16 ist released: origin/master f78d15b, Tag Release_29-11-2026.
- master hat `.gitattributes` (`* text=auto`), 19 Dateien jetzt LF gespeichert (628d408) → mergen mit
  `git merge -X renormalize master`, `.gitattributes` behalten.
- Von master behalten: de OP25/OP48, OP49 (13 Sprachen), pt-PT „Português“, AVO_DESC „1.21.2-f5“, 10 neue
  Sprachdateien, `crowdin.yml`, README 1.9.16. 1.10-Version (`1.10.0 beta…`) und neue Keys bleiben.

### Option „Realistische Werte“ pro Kategorie (29.11.2026, Wunsch des User, Details offen)
- Anlass: Workshop-Mod „Realistic Vehicle Motion“ (3847339014) nutzt AVO-Code ohne GPL-Hinweis. Deren Werte/Code
  **nicht** übernehmen (keine Quelle, unstimmig, fremder Code).
- Einmalig schreiben, keine dauernde Automatik; danach normal in AVO änderbar und gespeichert (Slot 1 / Spielstand).
- Gilt für alle Fahrzeuge **und** Trailer einer AVO-Kategorie (`VehicleOptions.Category`); Fahrrad nur bei
  `VehicleType.Bicycle` (1.9.16-Fix).
- Felder (Vorschlag): maxSpeed, acceleration, braking, turning, springs, dampers, leanMultiplier, nodMultiplier;
  Kapazität und Farben unangetastet.
- Rückfrage (UIConfirmModal) vor dem Überschreiben; evtl. pro Kategorie anwendbar.
- „Zurücksetzen“ stellt weiter die Werkswerte her, nicht die Presets.
- Werte: eigene Recherche mit Quellen (separate Session), umgerechnet in Spieleinheiten (Tempo × 6,25 = km/h;
  Beschleunigung/Bremsen erst kalibrieren). Vanilla-Basis:
  `AVO-GameBaseline\1.21.2-f5_2026-11-24\AdvancedVehicleOptions_VehicleData_2026-11-24.xml`.
- Neue Keys über Crowdin.
- **Entschieden (29.11.2026):** Keine Mod-Option. Fester Eintrag „Realistische Werte (eingebaut)“ im Slot-Fenster
  (P5b), unter Slot 2–5; nur laden, nicht umbenennen/löschen/exportieren.
  - Technisch Regeln im Code je (Category, VehicleType), keine Datei – gilt so auch für Assets und Trailer.
  - Überschreibt nur Fahrwerte (maxSpeed, acceleration, braking, turning; Optik-Felder nach Datengrundlage),
    Kapazität, Farben, Aktivierung usw. bleiben. Ergebnis landet in Slot 1 (wie Laden eines Slots).
  - Rückfrage nennt beides ausdrücklich (nur Fahrwerte; Slot 1 wird überschrieben); Häkchen „Nur aktuelle Kategorie“.
  - Zurücksetzen = Werkswerte. Bremsen ≥ Beschleunigung erzwingen; Felder pro Regel „nicht setzen“ möglich.
  - Datengrundlage: `docs/REALISTIC-VALUES-1.10.0.md` (offene Punkte in Abschnitt 5, Spieltest vor Freigabe).

### P5 – Entscheidung zu Schritt 1 (30.11.2026)
- Übersetzung, Logging und Hotkey bleiben AVO-eigen (AVOs Translator ist bereits AlgernonCommons-Code mit `en`/`NAME`).
  Kein ModBase, keine AlgernonCommons-Notifications; Meldungen (NBT-Hinweis, What's New) über `UIConfirmModal`.
- **Am Ende von 1.10** (mit dem Merge nach master) Sprachdateien auf AlgernonCommons-Format umstellen: `en.csv` →
  `en-EN.csv`, `NAME` → `LANGUAGE`, `TRN_SYS` → `LANGUAGE_GAME`, `crowdin.yml`; gespeichertes `en` → `en-EN` mappen;
  in Crowdin Datei vorher umbenennen (sonst neue Datei + Verlust), Wortlimit beachten. Ein Crowdin-Umbau zusammen mit
  den neuen 1.10-Keys.

## P5 – Stand (30.11.2026, vom User im Spiel getestet)

- Schritt 1 verkleinert (AVO-Übersetzung/Logging/Hotkey bleiben; Formatumstellung am Ende von 1.10).
- Sofortiger Sprachwechsel (AVO- und Spielsprache): Fenster wird neu aufgebaut, Kategorie/Suche/Fahrzeug/Sichtbarkeit
  bleiben; öffnet erst nach Schließen der Spieloptionen/Pausemenü wieder; Toolbar-Lasche wird vorher freigegeben.
- Hinweis bei leerer Liste (MP73–76), Such-Tooltip beim Tippen aus, „(Trailer)“ übersetzbar (MP77, alle Sprachen).
- AVO-Knopf in den vier Fahrzeugfenstern (MP78/79): Position links der Titel-Icons, Namensfeld gekürzt, feste
  Sprites (InfoIconBaseHovered + InfoIconTrafficCongestion, Hover blau), prüft alle 0,25 s; öffnet AVO mit Kategorie,
  Name in der Suche, genau diesem Prefab und der Statuszeile dieses Fahrzeugs; erstes Escape leert die Suche.
- Hinweis auf No Big Truck Revisited (MP80–82): Hauptmenü nach Aktivierung aller Mods oder beim Laden der Stadt,
  einmal pro Spielstart, erkennt auch lokale Kopien; `HideNBTRevisitedHint` in den Settings.
- What's New 1.10.0 (MP83–85): einmal pro Version (`LastWhatsNewVersion`), nach dem NBT-Hinweis; Kopfzeile mit
  Spielversion (`AVOMod.GameVersion`) und Build-Zeit (AssemblyInformationalVersion).
- Gruppenüberschriften-Fix (isVisibleSelf), Log-Zeilen der Fensterposition nur mit Debug-Logging.

Nächster Schritt: P5b (Speicherplätze + „Realistische Werte“), danach P6.

### P5b – Stand (30.11.2026)
- Speicherplätze 1–5 + Fenster, ein Knopf „Import / Export“, Weichzeichner-Fix: vom User getestet.
- „Realistische Werte (eingebaut)“: getestet (Bus-Kategorie, alle, Hubschrauber, Zweiräder, Standardwerte).
- Messung Verkehrsfluss (Infoansicht Verkehr, gleiche Stadt): Werkswerte 81–83 %, volle realistische Werte 71–73 %.
  Entscheidung: Straßenfahrzeuge nur Tempo und Kurven, Beschleunigung/Bremsen bleiben Spielwerte; Schiene, Schiff,
  Flugzeug unverändert. Nachmessung steht aus.
- Statuszeile: zweite Zeile bei Einsatzfahrten (Tempolimit verdoppelt, MP112).
- Zwei Varianten (1.12.2026): „Schwierigkeit: mittel“ (Straße nur Tempo, Rest Spielwerte; Schiene/Schiff/Flugzeug
  voll) = 76–78 %; „Schwierigkeit: hoch“ (alles) = 72–73 %; Spielwerte 82–83 %. Die mittlere Variante setzt
  Beschleunigung/Bremsen/Kurven der Straßenfahrzeuge aktiv auf Spielwerte (Wechsel von „hoch“ ohne Reset).
- **P5b erledigt und vom User getestet (1.12.2026):** Speicherplätze, ein Knopf „Import / Export“, graue Knöpfe,
  Weichzeichner, „Realistische Werte“ in zwei Zeilen (Laden in der Slot-Spalte, Schwierigkeit gelb/rot-orange),
  Workshop-Assets nur nach oben begrenzt, Statuszeile mit Einsatz-Zeile.
- Nächster Schritt: P6 (Testmatrix, README 1.10.0, Sprachdateien auf AlgernonCommons-Format, Übersetzung aller neuen
  Keys MP64–MP132/GRP01–04 in alle Sprachen, Crowdin-Umbau mit dem Merge nach master).

### P5c – Presets anderer Mods (RVM), Stand 1.12.2026
- `Compatibility/ModPresets.cs`: liest `AVO_Presets.xml` (Format 1, mit Ra6mt/RVM abgestimmt) aus dem Ordner eines aktiven
  Mods (lokale Kopie ohne Datei: aus einer anderen Kopie mit derselben DLL). Nie automatisch, nur auf Klick mit Rückfrage,
  Ergebnis in Slot 1. Vorrang Vehicle > Preset mit vehicleType > Preset. Werte 1:1 (keine Regel Bremsen ≥ Beschleunigung,
  auch Workshop-Assets). Ungültige Zeilen werden übersprungen und geloggt; Abbruch bei kaputter XML oder formatVersion > 1.
- Slot-Fenster: Zeile vor den AVO-Presets mit Name aus `source`, „Provided by mod maintainer“, Version, Revision, erstellt,
  Autor; Status „Last loaded“ bzw. gelber Hinweis bei neuerer Revision (Settings `RvmPresetRevision`/`RvmPresetGenerated`).
- Meldungen sind modal, solange ein AVO-Fenster modal ist (lagen vorher hinter dem Slot-Fenster).
- Neue Keys MP119–MP132; MP105/MP114 beginnen jetzt mit „AVO presets:“.
- **Vom User getestet (1.12.2026), Punkte 1–7 ok.**

### P5d – Schnittstelle für andere Mods, Stand 2.12.2026
- `ExternalApi.cs` (DO NOT RENAME): `IsAvailable()`, `OpenPresetWindow()`, `Version = 1`, Aufruf per Reflection.
  Schließt Spieloptionen/Pausenmenü, öffnet AVO-Fenster und „Import / Export“, Mod-Preset-Zeile im Listen-Blau markiert.
  Lädt nichts – der Spieler klickt „Load“.
- Testmod `Programmierung\AVO-RvmProbe` (Knopf + Link in den Mod-Optionen, `AvoLink.cs` CC0 als Vorlage für RVM),
  Zip fürs GitHub-Issue: `AVO-RvmProbe\AVO-RvmProbe.zip`.
- „Reset All“ schreibt bei Autosave jetzt auch Slot 1 (vorher kamen die alten Werte beim nächsten Start zurück).
- **Vom User getestet (2.12.2026), alles ok.**
- Nachtrag: Nach dem Laden der Presets des aufrufenden Mods schließt OK AVO ganz und öffnet Pausenmenü/Optionen
  wieder (nur bei Aufruf über die API); ein eigenes Fenster des Mods bleibt offen, AVO kommt davor. Getestet, ok.
- Nachtrag 3.12.2026: `OpenPresetWindow(string modPath)` – AVO erkennt den Aufrufer am Mod-Ordner, markiert dessen
  Zeile und nennt ihn im Log; jedes Mod mit `AVO_Presets.xml` hat eine eigene Zeile, Stand pro Mod (Settings
  `ModPresetsLoaded`). Probe 0.2 mit eigener Testdatei. Vom User getestet (1–5 ok), Log geprüft.
- Für die P6-Testmatrix (3.12.2026): NullProbe mit leerer Klasse ResidentialLow/Level1 (Sedan-Klasse), einmal ohne und
  einmal mit TM:PE – greift der TouristAI-Finalizer auch, wenn TM:PE die Fahrzeugwahl der Touristen patcht? Hintergrund:
  `sedan-pflicht.md` im Notizordner (keine Pflicht für ein bestimmtes Fahrzeug, nur pro Bürger-PKW-Klasse).

### P5e – Layout für lange Sprachen, Stand 3.12.2026 (vom User getestet)
- Texte: lange Rückfragen/Hinweise mit Zeilenumbrüchen (docs/TEXT-REVIEW-1.10.0.md), EN + DE übernommen.
- Messung der Textbreiten (nur detailliertes Logging): längster Kategoriename ~290 px (uk-UA), längster Fahrzeugname 250 px.
- Hauptfenster: Kategorie und Suche in zwei Zeilen mit Symbolspalte (Warnzeichen / (X)), Felder und Liste rechts bündig,
  linke Spalte 520 px, Liste schließt bündig mit dem Optionsfeld ab (17 Zeilen).
- Knöpfe wachsen mit dem Text (`GUI/ButtonRow.cs`), Verkleinern nur bei voller Reihe; de/es OP38/OP40 gekürzt.
- Mod-Optionen: drei Reiter (Allgemein, Mod-Kompatibilität mit Mod-Status, Werkzeuge), Häkchen-Texte brechen um,
  Optionen inaktiver Mods werden entfernt statt deaktiviert.

## Entfernte Mess-Werkzeuge (4.12.2026, für später aufheben)

Vor dem Release aus dem Code genommen, liegen vollständig in Commit **888edba** (letzter Stand mit den Werkzeugen):
- `UIMainPanel.LogTextWidths()` + `Translator.AllLanguages()`/`Translations.AllLanguages()`: misst bei Debug-Logging
  einmal die Pixelbreiten aller Kategorienamen in allen Sprachen (Dropdown) und aller Fahrzeugnamen (Liste, 50/90/99 %/max).
  Wichtig: Probe-Label vor `Destroy` mit `RemoveUIComponent` aus dem Elternteil nehmen.
- `VehicleInfoButtons.LogLayout()`: listet die Kinder eines Info-Panels (Name, Typ, Position, Größe) – zum Platzieren
  des AVO-Knopfs neben Knöpfen anderer Mods.
- Logzeilen: ButtonRow „made smaller to fit“, Fensterposition beim Öffnen/Schließen, Breite des Fahrzeugnamen-Felds.
Zurückholen: `git show 888edba:AdvancedVehicleOptions/GUI/UIMainPanel.cs` (bzw. die anderen Dateien).
