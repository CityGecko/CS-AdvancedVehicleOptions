# Realistische Werte je Kategorie – Datengrundlage für AVO 1.10.0

Stand 29.11.2026. Recherche für die Option „Realistische Werte“ (siehe `docs/PLAN-1.10.0.md`).
Spielbasis: CS1 1.21.2-f5, dekompilierte Quellen in `AVO-GameBaseline\1.21.2-f5_2026-11-24\scan\src`,
Vanilla-Werte aus `AdvancedVehicleOptions_VehicleData_2026-11-24.xml` (277 Einträge).
Werte der Mod „Realistic Vehicle Motion“ (3847339014) wurden weder angesehen noch verwendet.

---

## 1. Umrechnung Spieleinheiten ↔ real (Herleitung aus dem Spielcode)

### 1.1 Tempo
- `VehicleAI.CalculateTargetSpeed`: `b = 8f * speedLimit`; Spur-`m_speedLimit` 1,0 ist im UI 50 km/h.
  Also sind 8 Einheiten 50 km/h, und **1 Einheit entspricht 6,25 km/h** (bestätigt die Vorgabe).
- `TrainAI.CalculateTargetSpeed` und `AircraftAI` nutzen dieselbe Formel (`8f * speedLimit`).

### 1.2 Zeitbasis
- `CarAI.SimulationStep` (Z. 280 und 582) macht pro Simulationsschritt zweimal `m_position += m_velocity * 0.5f`.
  Das Fahrzeug kommt also **pro Schritt um `velocity` Meter** weiter (1 Einheit ≈ 1 m, Raster 8 m).
  Bei Zügen und Trams ist es 0,4 + 0,6 bzw. 0,5 + 0,5, also zusammen ebenfalls 1,0.
- Tempo 1 Einheit heißt also 1 m/Schritt, und das soll 6,25 km/h = 1,736 m/s sein.
  Daraus folgt die **effektive Schrittdauer Δt = 1 / 1,736 = 0,576 s** (in der Zeitbasis des km/h-Labels).

### 1.3 Beschleunigung und Bremsen
- `CarAI` Z. 545–554: `num12 = Min(maxSpeed, v + Max(acc, …))` bzw. `Max(maxSpeed, v − Max(acc, Min(brake, v)))`.
  Die Geschwindigkeit ändert sich pro Schritt um höchstens `m_acceleration` bzw. `m_braking` (Einheit m/Schritt²).
- Umrechnung: 1 m/Schritt² = 1 / 0,576² m/s² = **3,014 m/s²**.

| Größe | Formel | Beispiel |
|---|---|---|
| Tempo | Spiel = km/h ÷ 6,25 | 90 km/h → 14,4 |
| Beschleunigung / Bremsen | Spiel = m/s² ÷ 3,014 (≈ × 0,332) | 1,5 m/s² → 0,50 |
| umgekehrt | m/s² = Spiel × 3,014 | Vanilla-Pkw 1/2 → 3,0 / 6,0 m/s² |

**Plausibilitätsprobe:** Vanilla-Pkw mit Beschleunigung 1,0 entspricht 3,0 m/s², das sind 0–100 km/h in 9,2 s
(typischer Kompaktwagen bei Volllast). Bremsen 2,0 entspricht 6,0 m/s² (kräftige Bremsung). Beides ist
größenordnungsmäßig realistisch. Das spricht dafür, dass die Entwickler genau diese Zeitbasis im Kopf hatten.

### 1.4 Unsicherheit der Kalibrierung
1. **Zeitbasis ist eine Konvention.** Das km/h-Label legt Δt fest; die echte Echtzeit pro Schritt (Spieltempo 1/2/3)
   und die Spieluhr (Tag/Nacht) passen nicht dazu. Die Umrechnung stimmt also in sich (Tempo, Weg und Beschleunigung
   konsistent), aber nicht mit der Uhr. Für die Option ist das die richtige Basis, weil AVO Tempo in km/h zeigt.
2. **Längenmaßstab:** Annahme 1 Einheit = 1 m (Raster 8 m, Fahrspur ≈ 3 m, Pkw-Modelle ≈ 4–5 m). Fehler eher < 10 %.
3. **Diskretisierung:** Ein Schritt = 0,576 s. Unter `v < braking` stoppt ein Fahrzeug in einem Schritt;
   Werte unter etwa 0,05 rechnen zwar korrekt, wirken aber wie „Kriechen“.
4. **Fehler insgesamt:** Ich schätze ±10–15 % auf die Beschleunigungs-/Bremsumrechnung (vor allem Längenmaßstab).

### 1.5 Wichtige Code-Effekte für die Spielbarkeit
- **Bremsen ist die geplante Verzögerung, keine Notbremsung.** Die KI plant Halte, Kurven und Abstände mit
  `braking * 0.9` (`CalculateMaxSpeed(…, num2 * 0.9f)`, `CheckOtherVehicles(…, num2 * 0.9f)`). Realistisch ist deshalb
  die **Betriebs-/Komfortbremsung** der passende Vergleich, nicht die Normmindestverzögerung.
- **Niedriges Bremsen verlängert Vorausschau und Reservierungen.** `num3 = (v+acc)·(0,5 + 0,5·(v+acc)/braking)` und
  `ReserveSpace` mit `0,5·v²/braking` (CarAI Z. 292, 361). Halbes Bremsen heißt rund doppelt so lange Spurreservierung:
  Fahrzeuge bremsen früher und blockieren Kreuzungen länger. Das ist der Mechanismus hinter „niedrige Bremswerte → Stau“.
- **Bremsen < Beschleunigung:** `Max(acc, Min(brake, v))`: Die tatsächliche Verzögerung je Schritt ist nie kleiner
  als die Beschleunigung. Geplant (Haltepunkte, Kurven, Spurreservierung) wird aber mit dem niedrigen Bremswert, das
  Fahrzeug bremst also früher als nötig. Bremswert darum ≥ Beschleunigung setzen.
  (Korrigiert am 01.12.2026; vorher stand hier „wirkungslos“.)
- **Blaulicht verdoppelt beides.** `Emergency2` → `num *= 2; num2 *= 2` (CarAI Z. 284). Einsatzfahrzeuge also mit
  normalen Fahrwerten belegen; mit Sonderrechten fahren sie dann doppelt so „scharf“.
- **Hubschrauber ignorieren `m_braking`.** `HelicopterAI` bremst mit `m_acceleration * 0.9`.
- **Fahrräder ignorieren Tempo/Beschleunigung/Bremsen.** `BicycleAI.SimulationStep` übernimmt Position und
  Geschwindigkeit vom Bürger; `HumanAI` (dekompiliert, Z. 567–575) fährt mit `m_walkSpeed × 1,5`, auf dem Radweg × 2.
  Ein Preset hat dort praktisch keine Wirkung.
- **Rennwagen/-räder nutzen `racerData`** (`RaceCarAI` Z. 410), nicht die VehicleInfo-Werte.
- **Flugzeuge heben bei `v > maxSpeed · 0,5` ab** (`AircraftAI` Z. 183). Mit höherem maxSpeed brauchen sie mehr Startbahn
  (Startrollstrecke = (0,5·maxSpeed)² / (2·acc) in m).
- **springs, dampers, leanMultiplier, nodMultiplier sind rein optisch** (Schwingen der Karosserie, `Vehicle.cs` Z. 331 f.,
  `CarAI` Z. 583). Vanilla setzt sie pro Modell gezielt, z. B. 0,001 bei Gelenkbussen/Trailern und negative Werte bei
  Zweirädern und Bahnen.

### 1.6 turning (Kurvenfaktor)
- `CalculateTargetSpeed`: `a = 1000/(1 + curve·1000/turning) + 2`. Laut `NetLane` (dekompiliert, Z. 798) gilt
  `m_curve = π/2·(1 − cos θ)/L`. Für einen 90°-Bogen ist das genau 1/R.
- Daraus folgt näherungsweise **v_Kurve ≈ turning · R + 2** (Einheiten, R in m). Das Spiel ist also linear in R,
  nicht in √R wie die Physik. Ein fester Querbeschleunigungswert lässt sich darum nicht exakt abbilden.
- Einsatzfahrzeuge (Ambulance-, FireTruck-, Police-, DisasterResponse-AI) rechnen mit `curve·500`, also effektiv
  doppeltem turning. Züge rechnen mit `curve·2000` (halbes turning) + `m_minTurningSpeed`.

| R (90°-Bogen) | Vanilla Pkw (0,2) | a_quer | turning 0,15 | a_quer | Bus bei 1,5 m/s²* |
|---|---|---|---|---|---|
| 10 m | 4,0 E = 25 km/h | 4,8 m/s² | 3,5 E = 22 km/h | 3,7 m/s² | 3,9 m/s = 14 km/h |
| 20 m | 6,0 E = 37 km/h | 5,4 m/s² | 5,0 E = 31 km/h | 3,7 m/s² | 5,5 m/s = 20 km/h |
| 50 m | 11,9 E = 74 km/h | 8,5 m/s² | 9,0 E = 56 km/h | 4,8 m/s² | 8,7 m/s = 31 km/h |

\* Querbeschleunigung, ab der stehende Fahrgäste es „unangenehm“ finden (Feldstudie Singapur, s. Quelle Q12).

---

## 2. Kategorien: Werte und Vorschläge

Spalten: **Real** = recherchierter Wert mit Quelle (Q-Nummer, Abschnitt 4); **Spiel** = umgerechnet;
**Vanilla** = Werte aus der XML (Tempo/Beschl./Bremsen); **Vorschlag** = Kompromiss realistisch/spielbar.
Bei „⚠“ gehen realistisch und spielbar deutlich auseinander.

### 2.0 Übersicht: Vanilla → Vorschlag

Format: **Spielwert (reale Einheit)**. Tempo in km/h, Beschleunigung und Bremsen in m/s².
Vanilla ist der häufigste Wert der Kategorie; Ausreißer stehen in Klammern als „sonst …“.
„–“ heißt: Feld nicht setzen (Vanilla bleibt).

| Kategorie | Tempo Vanilla → Vorschlag | Beschl. Vanilla → Vorschlag | Bremsen Vanilla → Vorschlag | turning Vanilla → Vorschlag |
|---|---|---|---|---|
| Citizen (Pkw) | 20 (125) → **28** (175) | 1,0 (3,0) → **0,8** (2,4) | 2,0 (6,0) → **1,5** (4,5) | 0,2 (Sport/E 0,3) → **0,15** |
| TransportTaxi | 20 (125) → **28** (175) | 1,0 (3,0) → **0,8** (2,4) | 2,0 (6,0) → **1,5** (4,5) | 0,2 → **0,15** |
| Police (Pkw) | 20 (125), sonst 30 → **32** (200) | 1,0 (3,0), sonst 0,75–1,5 → **0,8** (2,4) | 2,0 (6,0), sonst 1,0 → **1,5** (4,5) | 0,2 → – |
| BankService | 20 (125) → **22** (138) | 1,0 (3,0) → **0,6** (1,8) | 2,0 (6,0) → **1,3** (3,9) | 0,2 → **0,15** |
| Prison | 20 (125) → **22** (138) | 1,0 (3,0) → **0,6** (1,8) | 2,0 (6,0) → **1,3** (3,9) | 0,2 → **0,15** |
| Deathcare | 20 (125), sonst 25 → **24** (150) | 1,0 (3,0), sonst 0,25–1,25 → **0,6** (1,8) | 2,0 (6,0), sonst 1,0 → **1,3** (3,9) | 0,1 → **0,075** |
| Healthcare (Car) | 20 (125), sonst 25–28 → **22** (138) | 1,0 (3,0), sonst 0,66–0,85 → **0,6** (1,8) | 2,0 (6,0), sonst 1,0 → **1,3** (3,9) | 0,2 → – |
| Ore, Oil, IndustryPlayer, WasteTransfer | 20 (125) → **14,4** (90) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| IndustryGeneric | 20 (125) → **14,4** (90) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| PostalService | 20 (125) → **14,4** (90) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| Maintenance | 20 (125) → **14,4** (90) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| Garbage | 20 (125), sonst 15–22 → **14,4** (90) | 1,0 (3,0), sonst 0,5–1,5 → **0,4** (1,2) | 2,0 (6,0), sonst 1,0 → **1,2** (3,6) | 0,2 → **0,15** |
| Forestry | 20 (125) → **14,4** (90) | 1,0 (3,0) → **0,4** (1,2) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| Farming | 20 (125) → **9,6** (60) | 1,0 (3,0) → **0,4** (1,2) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| Fishing (Lkw) | 15 (94) → **14,4** (90) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → **0,15** |
| FireSafety (Car) | 20 (125), sonst 25 → **16** (100) | 1,0 (3,0), sonst 0,75–1,5 → **0,4** (1,2) | 2,0 (6,0), sonst 1,0 → **1,2** (3,6) | 0,2 → – |
| Disaster (Car) | 20 (125) → **16** (100) | 1,0 (3,0) → **0,4** (1,2) | 2,0 (6,0) → **1,2** (3,6) | 0,2 → – |
| TransportBus | 20 (125), sonst 15 → **13** (81) | 1,0 (3,0), sonst 0,25–1,25 → **0,5** (1,5) | 2,0 (6,0), sonst 1,0 → **1,0** (3,0) | 0,2 → **0,12** |
| TransportIntercityBus | 20 (125) → **16** (100) | 1,0 (3,0) → **0,4** (1,2) | 2,0 (6,0) → **1,0** (3,0) | 0,2 → **0,12** |
| TransportTrolleyBus | 15 (94) → **11,2** (70) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,0** (3,0) | 0,2 → **0,12** |
| TransportTours (Bus) | 20 (125) → **13** (81) | 1,0 (3,0) → **0,5** (1,5) | 2,0 (6,0) → **1,0** (3,0) | 0,2 → **0,12** |
| TransportMetro | 20 (125), sonst 15–25 → **14,4** (90) | 1,0 (3,0), sonst 0,5–1,5 → **0,4** (1,2) | 2,0 (6,0), sonst 1,0 → **0,5** (1,5) | 0,2 → – |
| TransportTram | 20 (125), sonst 8–25 → **11,2** (70) | 2,0 (6,0), sonst 0,5–1,5 → **0,4** (1,2) | 2,0 (6,0), sonst 0,5–1,2 → **0,6** (1,8) | 0,1–0,2 → – |
| TransportMonorail | 24 (150) → **12,8** (80) | 1,0 (3,0) → **0,33** (1,0) | 2,0 (6,0) → **0,4** (1,2) | 0,15 → – |
| TransportTrain | 24 (150), sonst 18–36 → – | 1,0 (3,0), sonst 0,5–1,5 → **0,4** (1,2) | 2,0 (6,0), sonst 1,0 → **0,5** (1,5) | 0,1 → – |
| CargoTrain | 24 (150) → **16** (100) | 1,0 (3,0) → **0,2** (0,6) | 2,0 (6,0) → **0,4** (1,2) | 0,1 → – |
| TransportCableCar | 5 (31) → **3,5** (22) | 1,0 (3,0) → – | 2,0 (6,0) → – | 0,01 → – |
| CargoShip | 20 (125) → **8** (50) | 1,0 (3,0) → **0,2** (0,6) | 1,0 (3,0) → **0,3** (0,9) | 1,0 → – |
| TransportShip | 20 (125) → **8** (50) | 1,0 (3,0) → **0,2** (0,6) | 1,0 (3,0) → **0,3** (0,9) | 1,0 → – |
| TransportFerry, CargoFerry | 10–23,75 (63–148) → – | 1,5 (4,5), sonst 1,0 → **0,4** (1,2) | 2,0 (6,0) → **0,6** (1,8) | 0,1–0,5 → – |
| Fishing (Boote) | 8–20 (50–125) → – | 0,06–0,3 (0,2–0,9) → – | 1,0 (3,0) → – | 0,1 → – |
| TransportPlane, CargoPlane | 48 (300) → **56** (350) | 1,5 (4,5) → **1,0** (3,0) | 1,5 (4,5) → **1,0** (3,0) | 0,01 → – |
| LocalAirTraffic | 20 (125) → **32** (200) | 0,8 (2,4) → **0,6** (1,8) | 1,5 (4,5) → – | 0,01 → – |
| Hubschrauber (alle Kategorien) | 15–30 (94–188) → **40** (250) | 1,0 (3,0) → – | 2,0 (wirkungslos) → – | 0,2 → – |
| TransportBlimp | 10 (63) → **12** (75) | 0,5 (1,5) → – | 0,5 (1,5) → – | 0,1 → – |
| Bicycle, RaceDay, Monument, Natural, Ballone | kein Preset (s. 2.7) | | | |

### 2.1 Straße: Pkw und leichte Fahrzeuge

| Kategorie | Größe | Real (Quelle) | Spiel | Vanilla | Vorschlag |
|---|---|---|---|---|---|
| **Citizen** (Pkw) | Tempo | Höchstgeschw. aktueller Pkw ~180 km/h (Herstellerangaben, Größenordnung) | 28,8 | 20 | **28** (nur wirksam bei Limits > 125 km/h, z. B. TM:PE) |
| | Beschl. | Alltagsanfahren ~2,0 m/s²; Spitze Benziner 2,87 m/s² (Q2); Volllast 0–100 in ~9 s ≈ 3,0 m/s² | 0,66 / 1,0 | 1,0 | **0,8** (2,4 m/s²) |
| | Bremsen | Komfortbremsung 3,4 m/s² (AASHTO, Q4); Mindestwert Betriebsbremse M1 6,43 m/s² (UN R13-H, Q1) | 1,13 / 2,13 | 2,0 | **1,5** (4,5 m/s²) ⚠ realistisch 1,13 |
| **TransportTaxi** | alle | wie Pkw; Taxi-Anfahren 90. Perzentil 1,16 m/s², Bremsen 1,41 m/s² (Tachograph, Q3) | 0,38 / 0,47 | 20 / 1 / 2 | **wie Citizen** (28 / 0,8 / 1,5) |
| **Police** (Pkw) | alle | wie Pkw; Blaulicht verdoppelt im Code | – | 20 / 1 / 2 (Supercar 30 / 1,5 / 2) | **32 / 0,8 / 1,5** → mit Blaulicht 1,6 / 3,0 (4,8 / 9,0 m/s²) |
| **BankService** (Geldtransporter, Transporter) | alle | N1/N2-Transporter, gepanzert, schwer; kein Begrenzer < 3,5 t | – | 20 / 1 / 2 | **22 / 0,6 / 1,3** (Schätzung, keine Norm) |
| **Prison** (Polizeitransporter) | alle | wie BankService | – | 20 / 1 / 2 | **22 / 0,6 / 1,3** |
| **Deathcare** (Leichenwagen) | alle | Pkw-/Transporterbasis | – | 20 / 1 / 2; mp10: 20–25 / 0,25–1,25 / 1 | **24 / 0,6 / 1,3** |
| **Healthcare** (Rettungswagen, Car) | Tempo | Transporterbasis (EN 1789), typ. 140–160 km/h | 22–25 | 20–28 | **22** |
| | Beschl./Bremsen | ohne Normwert; Blaulicht ×2 | – | 1 / 2 (mp10 0,66–0,85 / 1) | **0,6 / 1,3** → Blaulicht 1,2 / 2,6 |

### 2.2 Straße: Lkw und Nutzfahrzeuge

Gemeinsame Basis für schwere Lkw (N2/N3):
- **Tempo:** Geschwindigkeitsbegrenzer 90 km/h Pflicht (RL 2002/85/EG Art. 3, Q5) → **14,4**.
- **Beschleunigung:** Lkw 90. Perzentil 0,77 m/s² im Stadtverkehr (Q3) → 0,26 ⚠.
- **Bremsen:** Lkw 90. Perzentil 1,09 m/s² (Q3) → 0,36 ⚠. Norm-Mindestverzögerung der Betriebsbremse für
  M2/M3/N nach UN R13 Typ-0 ca. 5 m/s² (Q1b; Wert am Originaltext nicht eindeutig bestätigt) → 1,66.

| Kategorie | Fahrzeuge (Vanilla) | Vanilla | Vorschlag Tempo / Beschl. / Bremsen | Anmerkung |
|---|---|---|---|---|
| **Ore, Oil, IndustryPlayer, WasteTransfer** | Sattelzüge mit Trailer | 20 / 1 / 2 | **14,4 / 0,5 / 1,2** | ⚠ realistisch 0,26 / 0,36; Kompromiss 1,5 / 3,6 m/s² |
| **IndustryGeneric** | Lorry, Lieferwagen (Donut-, Hotdog-Van …) | 20 / 1 / 2 | **14,4 / 0,5 / 1,2** | Kleintransporter werden dadurch zu langsam; s. offene Punkte |
| **Garbage** | Müllwagen (26 t) | 20 / 1 / 2; mp10 15–22 | **14,4 / 0,4 / 1,2** | Müllwagen meist ≤ 90 km/h |
| **PostalService** | Post-Van (N1) + Post-Lkw | 20 / 1 / 2 | **14,4 / 0,5 / 1,2** | Mischkategorie |
| **Maintenance** | Straßen-, Park-, Wasserdienst | 20 / 1 / 2 | **14,4 / 0,5 / 1,2** | Parkfahrzeuge sind teils Kleinfahrzeuge |
| **Forestry** | Holz-Lkw + Forwarder | 20 / 1 / 2 | **14,4 / 0,4 / 1,2** | Forwarder real ≤ 40 km/h (Q9), Mischkategorie |
| **Farming** | Farm Truck + Traktor + Anhänger | 20 / 1 / 2 | **9,6 / 0,4 / 1,2** | Traktor Ta ≤ 40 km/h = 6,4, Tb > 40 km/h (VO (EU) 167/2013, Q9). 9,6 = 60 km/h als Kompromiss für die Lkw |
| **Fishing** (Lkw-Anteil) | Fish Truck + Trailer | 15 / 1 / 2 | **14,4 / 0,5 / 1,2** | Boote: s. 2.5 |
| **FireSafety** (Car) | Löschfahrzeug, Drehleiter | 20 / 1 / 2; Tiller 25 / 0,75 / 1 | **16 / 0,4 / 1,2** | NFPA 1901: 0–56 km/h in ≤ 25 s (≥ 0,62 m/s² → 0,21) und ≥ 80 km/h (Q6); vom Begrenzer befreit (Q5). Blaulicht ×2 → 0,8 / 2,4 |
| **Disaster** (Car) | Disaster Response Vehicle | 20 / 1 / 2 | **16 / 0,4 / 1,2** | wie Feuerwehr |

### 2.3 Straße: Busse

| Kategorie | Größe | Real (Quelle) | Spiel | Vanilla | Vorschlag |
|---|---|---|---|---|---|
| **TransportBus** | Tempo | Stadtbus 80 km/h (Citaro je nach Variante 70–100, Q7); Begrenzer M3 100 km/h (Q5) | 12,8–16 | 20 (mp10 15) | **13** (81 km/h) |
| | Beschl. | Komfortgrenze stehende Fahrgäste 1,0–1,5 m/s² (Q12, Q13); Bus 90. Perzentil 0,82 m/s² (Q3) | 0,27–0,5 | 1,0 (0,25–1,25) | **0,5** (1,5 m/s²) |
| | Bremsen | Bus 90. Perzentil 1,04 m/s² (Q3); Komfort ≤ 1,5 m/s² | 0,35–0,5 | 2,0 (1,0) | **1,0** (3,0 m/s²) ⚠ realistisch 0,5 |
| **TransportIntercityBus** | Tempo | Reisebus, Begrenzer 100 km/h (Q5) | 16 | 20 | **16** |
| | Beschl./Bremsen | wie Stadtbus | – | 1 / 2 | **0,4 / 1,0** |
| **TransportTrolleyBus** | Tempo | Solaris Trollino: 70 km/h (Herstellerangabe, Q8) | 11,2 | 15 | **11,2** |
| | Beschl./Bremsen | wie Stadtbus | – | 1 / 2 | **0,5 / 1,0** |
| **TransportTours** (Bus-Anteil) | – | wie Stadtbus | – | 20 / 1 / 2 | **13 / 0,5 / 1,0**; Ballone ausnehmen (s. 2.6) |

### 2.4 Schiene

| Kategorie | Größe | Real (Quelle) | Spiel | Vanilla | Vorschlag |
|---|---|---|---|---|---|
| **TransportMetro** | Tempo | Siemens Inspiro: 80 km/h Betrieb, 90 km/h Auslegung (Q14) | 12,8–14,4 | 20 (15–25) | **14,4** |
| | Beschl. | Anfahrbeschleunigung 1,2 m/s² (Riyadh Metro, Q14) | 0,40 | 1,0 (0,5–1,5) | **0,4** |
| | Bremsen | mittlere Betriebsbremsung 1,2 m/s² (Q14) | 0,40 | 2,0 / 1,0 | **0,5** (1,5 m/s²) |
| **TransportTram** | Tempo | typ. Fahrzeug-vmax 70–80 km/h (Herstellerangaben, Größenordnung) | 11,2–12,8 | 20 (8–25) | **11,2** |
| | Beschl. | typ. 1,0–1,3 m/s² (Größenordnung, nicht einzeln belegt) | 0,33–0,43 | 0,5–2,0 | **0,4** |
| | Bremsen | Betriebsbremsung ≤ 2,0 m/s² wegen stehender Fahrgäste (VDV TR Br, Q10); Gefahrbremsung ca. 2,5 m/s² bei 50 km/h (BOStrab Anl. 2, Q10) | ≤ 0,66 | 0,5–2,0 | **0,6** (1,8 m/s²) |
| **TransportMonorail** | Tempo | Bombardier Innovia 300: 80 km/h (Q15) | 12,8 | 24 | **12,8** |
| | Beschl./Bremsen | 1,0 / 1,0 m/s² Betrieb (Q15, ein Datenblatt) | 0,33 / 0,33 | 1 / 2 | **0,33 / 0,4** |
| **TransportTrain** | Tempo | Regional-EMU 160 km/h (FLIRT, Q16); Hochgeschwindigkeit 300–320 km/h (Velaro D, Q17) | 25,6 / 48–51 | 18–36 | **maxSpeed nicht setzen** (Vanilla unterscheidet bewusst Modelle) |
| | Beschl. | FLIRT 1,2–1,3 m/s² (Q16); HGV deutlich weniger (kein Herstellerwert gefunden) | 0,40–0,43 | 0,5–1,5 | **0,4** |
| | Bremsen | Betriebsbremsung ~0,5–1,0 m/s² (Sekundärquellen, Q18) | 0,17–0,33 | 1–2 | **0,5** (1,5 m/s²) ⚠ realistisch 0,3 |
| **CargoTrain** | Tempo | Güterzug in DE meist 100 km/h, teils 120 km/h (Betriebspraxis; keine Norm abgerufen) | 16 | 24 | **16** |
| | Beschl. | sehr gering, Größenordnung 0,1–0,2 m/s² (nicht belegt) | 0,03–0,07 | 1,0 | **0,2** ⚠ |
| | Bremsen | Lehrbeispiel 0,3 m/s² (Engineers Australia, Q18) | 0,10 | 2,0 | **0,4** ⚠ (Bremsweg aus 100 km/h im Spiel: 16²/(2·0,36) ≈ 360 m statt 1,3 km realistisch) |
| **TransportCableCar** | Tempo | Kabinenbahn max. 6 m/s = 21,6 km/h (EN 12929-1, Q11) | 3,5 | 5 | **3,5** |
| | Beschl./Bremsen | keine belastbare Angabe | – | 1 / 2 | **Vanilla lassen** |

### 2.5 Wasser

| Kategorie | Größe | Real (Quelle) | Spiel | Vanilla | Vorschlag |
|---|---|---|---|---|---|
| **CargoShip** | Tempo | Großcontainerschiff (Triple-E): optimal 19 kn = 35 km/h, max. 23–25 kn (Q19) | 5,6 (max 7,4) | 20 | **8** (50 km/h ≈ 27 kn) ⚠ realistisch 5,6; Schiffe brauchen dann 2,5× länger vom Kartenrand |
| | Beschl./Bremsen | Größenordnung 0,01 m/s² (nicht belegt) | ~0,003 | 1 / 1 | **0,2 / 0,3** ⚠ |
| **TransportShip** | alle | Kreuzfahrt-/Passagierschiff ~20 kn (Größenordnung) | 5,9 | 20 / 1 / 1 | **8 / 0,2 / 0,3** |
| **TransportFerry, CargoFerry** | Tempo | konventionelle Fähre 15–20 kn, Schnellfähre 30–40 kn (Größenordnung) | 4,4–11,9 | 10–23,75 | **maxSpeed nicht setzen** (Vanilla modellabhängig) |
| | Beschl./Bremsen | – | – | 1–1,5 / 2 | **0,4 / 0,6** |
| **Fishing** (Boote) | alle | Fischkutter ~10–12 kn (Größenordnung, nicht belegt) | 3,0–3,6 | 8–20 / 0,06–0,3 / 1 | **kein Preset** (Vanilla schon langsam und modellabhängig) |

### 2.6 Luft

| Kategorie | Größe | Real (Quelle) | Spiel | Vanilla | Vorschlag |
|---|---|---|---|---|---|
| **TransportPlane, CargoPlane** | Tempo | A320 Rotation 130–155 kn ≈ 250–285 km/h (Q20). Abheben im Spiel bei maxSpeed/2, also maxSpeed ≈ 2·Vr | ≈ 86–90 | 48 | **56** ⚠ (Abheben bei 175 km/h); realistisch würde die Startbahn sprengen |
| | Beschl. | Startlauf ~1,9 m/s² (aus Vr 151 kn und ~1,6 km Rollstrecke abgeschätzt) | 0,63 | 1,5 | **1,0** (Rollstrecke im Spiel 28²/2 ≈ 390 m statt 190 m Vanilla) |
| | Bremsen | Landung mit Autobrake ~1,7–3 m/s² (Größenordnung, nicht belegt) | 0,6–1,0 | 1,5 | **1,0** |
| **LocalAirTraffic** (Cessna) | Tempo | C172S: Reise 124 kn = 230 km/h; Startrollstrecke 960 ft (Q21) | 36,8 | 20 | **32** |
| | Beschl. | aus Vr 55 kn und 293 m: 1,37 m/s² | 0,45 | 0,8 | **0,6** (Rollstrecke 16²/1,2 ≈ 210 m) |
| | Bremsen | – | – | 1,5 | **Vanilla lassen** |
| **TransportHelicopter, CargoHelicopter** und Hubschrauber in Police/FireSafety/Healthcare/Disaster | Tempo | Airbus H135: schneller Reiseflug 136–139 kn ≈ 254–257 km/h (Q22) | 40,6–41,1 | 15–30 | **40** |
| | Beschl. | keine Angabe; `m_acceleration` ist im Code auch Bremswert | – | 1 | **Vanilla lassen** |
| **TransportBlimp** | Tempo | Zeppelin NT: max. 125 km/h, Reise 115 km/h, Rundflug ~70 km/h (Q23) | 18,4 / 11,2 | 10 | **12** |
| | Beschl./Bremsen | – | – | 0,5 / 0,5 | **Vanilla lassen** |

### 2.7 Nicht anfassen (kein Preset)

| Kategorie | Grund |
|---|---|
| **Bicycle** | Bewegung kommt von `HumanAI` (walkSpeed × 1,5 / × 2), VehicleInfo-Werte wirken nicht. Realwert zum Vergleich: Pedelec-Unterstützung bis 25 km/h = 4,0 |
| **RaceDayCars, RaceDayBicycles** | `RaceCarAI` nutzt `racerData` aus dem Event |
| **Monument** (ChirpX-Rakete/Crawler), **Natural** (Meteor, Vortex) | Szenario-/Effektfahrzeuge |
| **TransportTours** (Ballone), Parade Floats | Ballone wetter-/skriptgesteuert, Paradewagen absichtlich 0,9 |

---

## 3. Optionale Felder

- **turning:** Vanilla 0,2 ergibt im Spiel 5–8 m/s² Querbeschleunigung in typischen Stadtkurven (Tabelle 1.6).
  Das ist deutlich mehr, als Fahrgäste komfortabel finden (1,5 m/s², Q12).
  - Vorschlag relativ zu Vanilla: **Pkw/Taxi ×0,75 (0,15); Bus/Trolleybus/Reisebus ×0,6 (0,12); Lkw ×0,75 (0,15)**.
  - Schiene, Wasser, Luft und Einsatzfahrzeuge: **unverändert**. Einsatzfahrzeuge haben im Code ohnehin das doppelte
    turning; Züge rechnen anders.
  - ⚠ Realistisch wäre für Busse 0,06–0,08; dann kriechen sie durch jede Kreuzung. Wirkung auf den Durchsatz
    ist nicht getestet.
- **springs, dampers, leanMultiplier, nodMultiplier:** **nicht ins Preset aufnehmen.** Sie wirken nur optisch, sind pro
  Modell abgestimmt (0,001 bei Gelenkbussen/Trailern, negative Werte bei Zweirädern und Bahnen), und ein
  Kategorie-Einheitswert würde Gelenkfahrzeuge sichtbar wackeln lassen. Dafür gibt es keine realen Vergleichswerte.

---

## 4. Quellen

- **Q1** UN-Regelung Nr. 13-H (Pkw-Bremsen), Typ-0-Prüfung, Motor ausgekuppelt: s ≤ 0,1 v + 0,0060 v², dm ≥ 6,43 m/s².
  [EUR-Lex 42023X0401](https://eur-lex.europa.eu/legal-content/EN/TXT/PDF/?uri=CELEX%3A42023X0401),
  [UNECE R13-H Rev.3](https://unece.org/fileadmin/DAM/trans/main/wp29/wp29regs/2015/R13hr3e_.pdf)
- **Q1b** UN-Regelung Nr. 13 (M2/M3/N). Der Mindestwert von ca. 5 m/s² ist aus der Suche nicht eindeutig der Kategorie
  zugeordnet; vor Übernahme im Originaltext prüfen. [EUR-Lex OJ L 2026/746](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=OJ%3AL_202600746)
- **Q2** Bokare, P. S.; Maurya, A. K. (2017): Acceleration-Deceleration Behaviour of Various Vehicle Types.
  Transportation Research Procedia 25, 4733–4749. [ScienceDirect](https://www.sciencedirect.com/science/article/pii/S2352146517307937/pdf?md5=e064f5a5649d49cd98f125f2305716d5)
  (Spitzenwert 2,87 m/s² für Benziner aus einer Spiegelfassung, nicht am Original geprüft)
- **Q3** Lee, J. (2022): Acceleration and Deceleration Rates in Interrupted Flow Based on Empirical Digital Tachograph Data.
  Sustainability 14(18), 11165. [doi:10.3390/su141811165](https://doi.org/10.3390/su141811165).
  90. Perzentil: Beschleunigung Bus 0,82 / Taxi 1,16 / Lkw 0,77 m/s²; Verzögerung 1,04 / 1,41 / 1,09 m/s²
  (Datenauflösung ±0,28 m/s²)
- **Q4** AASHTO Green Book: Verzögerung 11,2 ft/s² = 3,4 m/s² für Haltesichtweite („komfortabel, nass erreichbar“).
  Sekundär: [FHWA Speed Concepts, Kap. 4](https://highways.dot.gov/safety/speed-management/speed-concepts-informational-guide/chapter-4-engineering-and-technical),
  [WSDOT Design Manual 1260](https://wsdot.wa.gov/publications/manuals/fulltext/M22-01/1260.pdf)
- **Q5** Richtlinie 2002/85/EG (Geschwindigkeitsbegrenzer): M2/M3 100 km/h, N2/N3 90 km/h; Ausnahmen u. a. für
  Feuerwehr und Rettung (RL 92/6/EWG). [EUR-Lex 32002L0085](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=celex:32002L0085)
- **Q6** NFPA 1901 (2016): 0–35 mph (56 km/h) in ≤ 25 s, mindestens 50 mph (80 km/h).
  [Textauszug](https://miweblink.metro-inet.us/LakeElmoPublic/0/edoc/340115/Fire%20apparatus%20standards.pdf),
  [Fire Engineering](https://www.fireengineering.com/fire-apparatus/specifying-the-small-stuff/)
- **Q7** Mercedes-Benz Citaro, technische Daten: [Daimler Buses PDF](https://www.buildersbuses.net/public/MB-CS-2-EN-07_18.pdf);
  Variantenangaben 70–100 km/h laut [BLS-Flotte](https://www.bls.ch/en/freizeit-und-ferien/charter/flotte-mercedes-benz-citaro-c2-bus)
- **Q8** Solaris, InnoTrans 2018: Trolleybus-Höchstgeschwindigkeit 70 km/h.
  [solarisbus.com](https://www.solarisbus.com/en/press/direction-no-emissions-solaris-at-the-innotrans-2018-990)
- **Q9** Verordnung (EU) Nr. 167/2013 (land- und forstwirtschaftliche Fahrzeuge): Unterklasse „a“ ≤ 40 km/h, „b“ > 40 km/h.
  [EUR-Lex 32013R0167](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=celex:32013R0167)
- **Q10** BOStrab § 36 und Anlage 2; VDV Technische Regeln Bremsen (TR Br).
  [§ 36 BOStrab](https://lxgesetze.de/bostrab/36), [VDV TR Br](https://www.vdv.de/technische-regeln-bremsen.pdfx).
  Die Tabellenwerte (z. B. 2,47 m/s² bei 50 km/h) stammen aus einem Auszug; am amtlichen Text prüfen
- **Q11** EN 12929-1:2015: Einseil-Kabinenbahn max. 6 m/s (Abweichungen genehmigungsfähig).
  [SEMSA](https://www.semsa.ad/en/derogations-to-the-maximum-speed-of-monocable-gondola-lifts/)
- **Q12** Querbeschleunigungs-Schwellen Busfahrgäste 1,5 / 1,75 / 2,0 m/s² (Feldstudie Singapur).
  [NTU](https://dr.ntu.edu.sg/server/api/core/bitstreams/2e8e95da-ade2-4d19-b564-bb093d6c3054/content)
- **Q13** Karekla (UCL, Dissertation): Längsbeschleunigung für stehende Fahrgäste ≤ 1,0–1,5 m/s².
  [UCL Discovery](https://discovery.ucl.ac.uk/1478090/1/KareklaX_E-THESIS.pdf),
  [PMC8343014](https://pmc.ncbi.nlm.nih.gov/articles/PMC8343014/)
- **Q14** Siemens Inspiro, Broschüre und Datenblatt Riyadh Metro (80/90 km/h, 1,2 m/s² Anfahren, 1,2 m/s² Betriebsbremsung).
  [Inspiro-Broschüre](https://assets.new.siemens.com/siemens/assets/api/uuid:a79346b3-db17-4397-bbd1-237fbe2504c8/brochure-metro-inspiro-en.pdf),
  [Riyadh-Datenblatt](https://assets.new.siemens.com/siemens/assets/api/uuid:07c858eb-efae-4950-92f8-7f515346c0e2/siemens-mobility-riyadh-metro-project-datasheet-en.pdf)
- **Q15** Bombardier Innovia Monorail 300: 80 km/h; 1,0 m/s² Anfahren und Bremsen (ein Spec-Sheet).
  [Bombardier](https://rail.bombardier.com/en/solutions-and-technologies/urban/monorail.html),
  [Spec-Sheet](https://studylib.net/doc/18898080/bombardier-innovia-300-monorail-technology)
- **Q16** Stadler FLIRT (BLS): Anfahrbeschleunigung 1,3 m/s², 160 km/h.
  [Stadler-Datenblatt BLS](https://www.stadlerrail.com/api/docs/x/eec07631ae/flirt-bls_en.pdf),
  [Stadler FLIRT](https://www.stadlerrail.com/en/solutions/rolling-stock/mainline-flirt)
- **Q17** Siemens Velaro D: 320 km/h. [Datenblatt](https://assets.new.siemens.com/siemens/assets/api/uuid:2f82dc92-66be-40b7-be36-78bd0f1bd0b1/high-speed-train-velaro-d-data-sheet-en.pdf)
- **Q18** Zugbremsung: Lehrbeispiel Güterzug 0,3 m/s² (Engineers Australia, Saville 2017).
  [PDF](https://www.engineersaustralia.org.au/sites/default/files/Braking%20Systems%2026%20October%202017.pdf).
  Betriebsbremsung Personenzug 0,5–1,0 m/s² nur aus Sekundärquellen (z. B. [railwaynews](https://railwaynews.net/wiki/train-braking-distance-how-long-does-a-train-take-to-stop));
  schwach belegt, besser UIC 544-1 / EN 14531 heranziehen
- **Q19** Maersk Triple-E: optimal 19 kn, max. 23–25 kn. [gCaptain](https://gcaptain.com/maersk-triple-e-detailed/)
- **Q20** A320-Rotationsgeschwindigkeit 130–155 kn (gewichtsabhängig). [v1prep](https://v1prep.com/a320-v-speeds-explained.html),
  [aircraftinvestigation](https://www.aircraftinvestigation.info/airplanes/Airbus_A320neo.html) (Sekundärquellen; besser FCOM)
- **Q21** Cessna 172S POH: 124 KTAS Reise (75 %, 8500 ft), Startrollstrecke 960 ft.
  [Plane & Pilot](https://planeandpilotmag.com/2006-cessna-172s-skyhawk-sp/) (Primärquelle wäre das POH)
- **Q22** Airbus H135: schneller Reiseflug 136–139 kn. [BJT Online](https://www.bjtonline.com/aircraft/airbus-helicopters-h135-t3)
- **Q23** Zeppelin NT: max. 125 km/h. [Zeppelin NT Technik](https://zeppelin-nt.de/en/zeppelin-NT/technology.html)

Nicht belegt (nur Größenordnung, vor Übernahme besser belegen oder Vanilla lassen): Pkw-Höchstgeschwindigkeit,
Tram-vmax/-Beschleunigung, Güterzug-Beschleunigung, Schiffs-Beschleunigung, Fähren, Fischkutter, Landeverzögerung.

---

## 5. Offene Punkte für die Umsetzung

1. **Mischkategorien nach VehicleType trennen.** Police, FireSafety, Healthcare und Disaster enthalten Hubschrauber;
   Fishing enthält Boote und Lkw; TransportTours enthält Bus und Ballon. Das Preset braucht den Schlüssel
   (Category, VehicleType), sonst bekommen Hubschrauber Lkw-Werte.
2. **Zweiräder in Citizen.** „Scooter“ (Moped, L1e max. 45 km/h → 7,2) und „Personal Electric Transport“ sind Car-Typen
   in Citizen. Mit dem Pkw-Preset würden sie 175 km/h schnell. Entweder ausnehmen (z. B. `leanMultiplier < 0` bei Car)
   oder eigener Wert.
3. **Gemischte Größen in einer Kategorie** (Lieferwagen und Lkw in IndustryGeneric/PostalService; Traktor und Lkw in
   Farming): Kompromisswerte oben. Alternative: das Preset nur auf Fahrzeuge mit Anhänger bzw. nach Fahrzeuglänge.
4. **maxSpeed bei Zug und Fähre nicht überschreiben**, weil Vanilla dort Modelle sinnvoll unterscheidet. Das Preset
   sollte pro Feld „nicht setzen“ erlauben.
5. **Bremsen ≥ Beschleunigung** beim Schreiben erzwingen (sonst wirkungslos, s. 1.5).
6. **Spieltest** vor Freigabe: Kreuzungsdurchsatz (Pkw/Lkw-Bremsen 1,2–1,5), Startbahnlänge bei Flugzeug
   maxSpeed 56 / acc 1,0, Hafen mit Schiff 8 / 0,2 / 0,3, Güterbahnhof mit 0,2 / 0,4.
