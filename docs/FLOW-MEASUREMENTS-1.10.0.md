# Verkehrsfluss-Messungen – Realistische Werte vs. RVM

## Messreihe 2 (ab 01.12.2026)

**Aufbau:**
- Stadt: Vanilla-Stadt, ca. 150.000 Einwohner (erste Karte mit 112.000 hatte einen Fehler, verworfen)
- DLC: keine
- Mods: AVO 1.10.0, Loading Screen, Harmony. Kein TM:PE.
- Messwert: Infoansicht Verkehr (Verkehrsfluss %)
- Vorgehen: nach jedem Wechsel gleich lange laufen lassen; jede Variante zweimal messen. Spielgeschwindigkeit und Despawn-Einstellung bleiben gleich.

| # | Variante | Wie geladen | Lauf 1 | Lauf 2 | Bemerkung |
|---|---|---|---|---|---|
| 0 | ~~Startwert nach dem Laden~~ | – | ~~77 %~~ | | **verworfen:** Karte hatte einen Fehler, Messung abgebrochen |
| 0 | Startwert nach dem Laden (neue Karte) | Werte aus AVO-Speicherplatz 1 beim Laden | 71 % | | Orientierung, Stadt noch nicht eingeschwungen. Nach 1 min: 60–61 % |
| 1 | Werkswerte | „Zurücksetzen“ / „Alle zurücksetzen“ | 72–73 % | 71–72 % | Laufzeit je Messung: 5 min. Lauf 1: „Alle zurücksetzen“, Start 75 %. Lauf 2: Start 75 % |
| 2 | AVO „Schwierigkeit: mittel“ | Slot-Fenster, Realistische Werte; vorher Spiel neu gestartet und Karte neu geladen | 69–70 % | 69–71 % | Lauf 1: Start 75 % (Startwert des ersten Ladens war 71 %, prüft der User nach). Lauf 2: Start 75 % |
| 3 | AVO „Schwierigkeit: hoch“ | Slot-Fenster, Realistische Werte | 63–64 % | 63–64 % | Lauf 1: Start 71 %, zweimal gleich (Karte neu geladen → Zurücksetzen → „hoch“). Lauf 2: Start 71 % |
| 4 | RVM-1.2.2-Werte (nur Werte) | Speicherplatz 4 „RVM 1.2.2 values (flow test)“ | 61–62 % | 61–62 % | Lauf 1: Start 71 %, kurz darauf schon 64 % (Zwischenwert vor Ablauf der 5 min). Lauf 2: Start 71 %. Geladen geprüft: Speicherplatz 1 enthält danach die RVM-Werte (Polizeiauto 24/0.7, Fisch-Lkw 3.2). DLC-Fahrzeuge der Datei fehlen (normal) |
| 5 | RVM 1.2.2 komplett | AVO deaktiviert, nur RVM (+ Loading Screen, Harmony) | 59–60 % | 59–60 % | Lauf 1: Start 73 %, Zwischenwert 65 %. Lauf 2: Start 73 %. RVM-Einstellungen wie Standard (Heading smoothing Medium, Road rumble Weak), Positionsexport aus, Logs aus. Werte + RVM-Fahrverhalten. RVM liest beim Start AVOs `AdvancedVehicleOptions_VehicleData.xml` (enthält gerade die RVM-Werte aus Speicherplatz 4, also keine Verfälschung) und setzt beim ersten Start seine Presets |

**Ergebnis** (01.12.2026, Stadt mit 150.000 Einwohnern, je 5 min nach Neustart und Laden, zwei Läufe):

| Variante | Start (beide Läufe) | Lauf 1 | Lauf 2 | Mittel | Differenz zu Werkswerten |
|---|---|---|---|---|---|
| Werkswerte | 75 % | 72–73 % | 71–72 % | ~72 % | – |
| AVO „mittel“ | 75 % | 69–70 % | 69–71 % | ~70 % | ~−2 |
| AVO „hoch“ | 71 % | 63–64 % | 63–64 % | ~63,5 % | ~−8,5 |
| RVM-1.2.2-Werte (ohne RVM-Patches) | 71 % | 61–62 % | 61–62 % | ~61,5 % | ~−10,5 |
| RVM 1.2.2 komplett (ohne AVO) | 73 % | 59–60 % | 59–60 % | ~59,5 % | ~−12,5 |

Streuung zwischen den Läufen: höchstens etwa 1 Punkt. Die Startwerte sind in beiden Läufen gleich.

**Auswertung:**
- 1 → 2 und 1 → 3: was AVOs Presets kosten
- 1 → 4: was RVMs Werte kosten
- 4 → 5: Wirkung von RVMs eigenen Patches

## Messreihe 1 (30.11.–01.12.2026, andere Stadt, zur Orientierung)

| Variante | Verkehrsfluss |
|---|---|
| Werkswerte | 81–83 % / 82–83 % |
| AVO „hoch“ | 71–73 % / 72–73 % |
| Straße nur Tempo + Kurven | 76–77 % |
| AVO „mittel“ | 76–78 % |
