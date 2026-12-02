# Realistic driving values: AVO 1.10.0 vs. Realistic Vehicle Motion 1.2.2

As of 1 December 2026. This compares four sets of values:
- **Vanilla:** the game's own values.
- **AVO "moderate":** the "Realistic values – difficulty: moderate" preset of AVO 1.10.0.
- **AVO "high":** the "Realistic values – difficulty: high" preset of AVO 1.10.0.
- **RVM 1.2.2:** the built-in presets of Realistic Vehicle Motion (Workshop 3847339014).

Where the values come from:
- **AVO:** `AdvancedVehicleOptions/Utils/RealisticValues.cs`. Research, sources and derivation are in
  `docs/REALISTIC-VALUES-1.10.0.md` (German).
- **RVM:** read from the published 1.2.2 DLL (`VehicleCategorizer.GetPreset` / `GetMask`). RVM's changelog says the
  mod is now GPLv2. The RVM values were looked at only for this comparison; AVO's values were researched independently
  before.
- **Vanilla:** CS1 1.21.2-f5, `AdvancedVehicleOptions_VehicleData_2026-11-24.xml`.

---

## 1. Converting game units to real units

Derived from the game code (CS1 1.21.2-f5, decompiled):

| Value | Conversion | Why |
|---|---|---|
| Speed | 1 unit = **6.25 km/h** | `CalculateTargetSpeed`: `8 * speedLimit`, and speed limit 1.0 shows as 50 km/h |
| Acceleration / braking | 1 unit = **3.014 m/s²** | A vehicle moves `velocity` metres per simulation step, so one step is 0.576 s in the km/h scale. Speed changes by at most `acceleration` / `braking` per step |

Accuracy is about ±10–15 %. The time base follows from the km/h label, not from the in-game clock.

Things in the game code that matter when you compare the values:
- **Braking is the planned deceleration**, not an emergency stop. The AI plans stops, curves and gaps with
  `braking × 0.9`, and it reserves lane space over `0.5·v²/braking`. Lower braking means longer reservations, so
  junctions stay blocked longer.
- **Braking below acceleration has no effect.** The game decelerates with `max(acceleration, braking)`.
- **Emergency runs (siren) double** acceleration and braking.
- **Helicopters ignore braking.** They use acceleration for both.
- **Bicycles ignore speed, acceleration and braking.** They move with the citizen's walking speed × 1.5 (× 2 on a
  bike lane).
- **Planes take off at maxSpeed / 2.** The ground roll is (maxSpeed / 2)² / (2 · acceleration) metres.
- **turning:** in a 90° bend, the target speed is about `turning · R + 2` units (R in metres). Emergency vehicle AIs
  count turning twice, trains half.
- **springs, dampers, lean and nod are visual only.** They control how the body sways.

---

## 2. In-game values

Format: speed / acceleration / braking / turning. "–" means the field is not set and the vanilla value stays.

**How AVO applies its presets:**
- **"Moderate":** road vehicles (cars, buses, trucks, trolley buses) get only the speed. Their acceleration, braking and
  turning are actively set back to vanilla. Rail, ships and planes get the full values.
- **"High":** everything gets the full values.
- **Both:** Workshop assets get the preset speed only as an upper limit, and braking is never set below acceleration.

**How RVM applies its presets:**
- Road categories also get springs, dampers, lean and nod (section 4).
- Rail and trolley bus get speed, acceleration, braking, turning, springs and dampers.
- Ships, ferries and aircraft get only speed, acceleration and braking.

### 2.1 Road

| Category | Vanilla | AVO moderate | AVO high | RVM 1.2.2 |
|---|---|---|---|---|
| Citizen (cars) | 20 / 1.0 / 2.0 / 0.2 | 28 / 1.0 / 2.0 / 0.2 | 28 / 0.8 / 1.5 / 0.15 | 20 / 0.5 / 0.9 / 0.2 (default preset) |
| Citizen two-wheelers (scooter, e-scooter) | 20 / 1.0 / 2.0 / 0.2 | no preset | no preset | as cars (default preset) |
| Taxi | 20 / 1.0 / 2.0 / 0.2 | 28 / vanilla | 28 / 0.8 / 1.5 / 0.15 | 20 / 0.5 / 0.9 / 0.15 |
| Police car | 20 / 1.0 / 2.0 / 0.2 | 32 / vanilla | 32 / 0.8 / 1.5 / – | 24 / 0.7 / 0.8 / 0.2 |
| Fire truck, disaster response | 20 / 1.0 / 2.0 / 0.2 | 16 / vanilla | 16 / 0.4 / 1.2 / – | 24 / 0.7 / 0.8 / 0.2 |
| Ambulance | 20 / 1.0 / 2.0 / 0.2 | 22 / vanilla | 22 / 0.6 / 1.3 / – | 24 / 0.7 / 0.8 / 0.2 |
| Hearse | 20 / 1.0 / 2.0 / 0.1 | 24 / vanilla | 24 / 0.6 / 1.3 / 0.075 | 24 / 0.7 / 0.8 / 0.2 |
| Prison van | 20 / 1.0 / 2.0 / 0.2 | 22 / vanilla | 22 / 0.6 / 1.3 / 0.15 | 22.4 / 0.6 / 0.8 / 0.2 |
| Bank (cash transport) | 20 / 1.0 / 2.0 / 0.2 | 22 / vanilla | 22 / 0.6 / 1.3 / 0.15 | 20 / 0.5 / 0.9 / 0.2 (default preset) |
| Ore, generic industry, player industry | 20 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.5 / 1.2 / 0.15 | 12.8 / 0.45 / 0.7 / 0.05 |
| Oil | 20 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.5 / 1.2 / 0.15 | 10.4 / 0.45 / 0.7 / 0.05 |
| Forestry | 20 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.4 / 1.2 / 0.15 | 12.8 / 0.45 / 0.7 / 0.05 |
| Farming (incl. tractors) | 20 / 1.0 / 2.0 / 0.2 | 9.6 / vanilla | 9.6 / 0.4 / 1.2 / 0.15 | 12.8 / 0.45 / 0.7 / 0.05 |
| Garbage | 20 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.4 / 1.2 / 0.15 | 19.2 / 0.45 / 0.6 / 0.1 |
| Waste transfer | 20 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.5 / 1.2 / 0.15 | 19.2 / 0.45 / 0.6 / 0.1 |
| Maintenance, postal service | 20 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.5 / 1.2 / 0.15 | 19.2 / 0.45 / 0.6 / 0.1 |
| Fishing trucks | 15 / 1.0 / 2.0 / 0.2 | 14.4 / vanilla | 14.4 / 0.5 / 1.2 / 0.15 | 3.2 / 0.2 / 0.5 / 0.1 (fishing boat preset) |
| City bus, tour bus | 20 / 1.0 / 2.0 / 0.2 | 13 / vanilla | 13 / 0.5 / 1.0 / 0.12 | 20 / 0.5 / 0.6 / 0.15 (tour bus: default preset) |
| Intercity bus | 20 / 1.0 / 2.0 / 0.2 | 16 / vanilla | 16 / 0.4 / 1.0 / 0.12 | 20 / 0.5 / 0.6 / 0.15 |
| Trolley bus | 15 / 1.0 / 2.0 / 0.2 | 11.2 / vanilla | 11.2 / 0.5 / 1.0 / 0.12 | 16 / 0.4 / 0.4 / 0.15 |
| Bicycle | 5 / 1.0 / 2.0 / 0.2 (no effect) | no preset | no preset | 4 / 0.25 / 0.5 / 0.2 (no effect) |
| Race day cars / bikes | 12 / 6 / 16 / 16; 8 / 2.5 / 16 / 16 | no preset | no preset | 12 / 3 / 8 / 8; 8 / 1.5 / 8 / 8 |

### 2.2 Rail, water, air

| Category | Vanilla | AVO (moderate = high) | RVM 1.2.2 |
|---|---|---|---|
| Metro | 20 / 1.0 / 2.0 / 0.2 | 14.4 / 0.4 / 0.5 / – | 16 / 0.15 / 0.2 / 0.2 |
| Tram | 20 / 2.0 / 2.0 / 0.2 (models 8–25) | 11.2 / 0.4 / 0.6 / – | 16 / 0.4 / 0.4 / 0.15 |
| Monorail | 24 / 1.0 / 2.0 / 0.15 | 12.8 / 0.33 / 0.4 / – | 24 / 0.4 / 0.4 / 0.15 |
| Passenger train | 24 / 1.0 / 2.0 / 0.1 (models 18–36) | – / 0.4 / 0.5 / – | 24 / 0.4 / **0.3** / 0.1 (braking below acceleration) |
| Cargo train | 24 / 1.0 / 2.0 / 0.1 | 16 / 0.2 / 0.4 / – | 24 / 0.3 / **0.2** / 0.1 (braking below acceleration) |
| Cable car | 5 / 1.0 / 2.0 / 0.01 | 3.5 / – / – / – | 4 / 0.4 / 0.8 / 0.05 |
| Cargo ship, passenger ship | 20 / 1.0 / 1.0 | 8 / 0.2 / 0.3 | 4.8 / 0.15 / 0.15 |
| Ferries | 10–23.75 / 1.0–1.5 / 2.0 | – / 0.4 / 0.6 | 17.6 / 0.75 / 0.8 |
| Fishing boats | 8–20 / 0.06–0.3 / 1.0 | no preset | 3.2 / 0.2 / 0.5 |
| Passenger plane | 48 / 1.5 / 1.5 | 56 / 1.0 / 1.0 | 32 / 0.75 / 0.75 |
| Cargo plane | 48 / 1.5 / 1.5 | 56 / 1.0 / 1.0 | 48 / 0.75 / 0.75 |
| Light aircraft (aviation club) | 20 / 0.8 / 1.5 | 32 / 0.6 / – | 20 / 0.5 / 0.9 (default preset) |
| Passenger / cargo helicopter | 15 / 1.0 / 2.0 | 40 / – / – | 20 / 0.5 / 0.8 |
| Police, fire, medical, disaster helicopter | 20–30 / 1.0 / 2.0 | 40 / – / – | 24 / 0.7 / 0.8 (road emergency preset) |
| Blimp | 10 / 0.5 / 0.5 | 12 / – / – | 20 / 0.5 / 0.9 (default preset) |
| Balloons, monuments, meteors, vortex | various | no preset | 20 / 0.5 / 0.9 (default preset) |

---

## 3. Real-world values

Format: speed km/h / acceleration m/s² / braking m/s². "(eff.)" is the braking the game really uses when braking is
set below acceleration. With a siren, emergency vehicles get twice the acceleration and braking.

### 3.1 Road

| Category | Vanilla | AVO moderate | AVO high | RVM 1.2.2 | Real reference (AVO research) |
|---|---|---|---|---|---|
| Citizen (cars) | 125 / 3.0 / 6.0 | 175 / 3.0 / 6.0 | 175 / 2.4 / 4.5 | 125 / 1.5 / 2.7 | top speed ~180; everyday 2.0, full throttle 3.0; comfortable braking 3.4 (AASHTO), UN R13-H minimum 6.43 |
| Taxi | 125 / 3.0 / 6.0 | 175 / 3.0 / 6.0 | 175 / 2.4 / 4.5 | 125 / 1.5 / 2.7 | taxis, 90th percentile: 1.16 / 1.41 (tachograph study) |
| Police car | 125 / 3.0 / 6.0 | 200 / 3.0 / 6.0 | 200 / 2.4 / 4.5 | 150 / 2.1 / 2.4 | like cars |
| Fire truck | 125 / 3.0 / 6.0 | 100 / 3.0 / 6.0 | 100 / 1.2 / 3.6 | 150 / 2.1 / 2.4 | NFPA 1901: 0–56 km/h in ≤ 25 s (≥ 0.62), at least 80 km/h |
| Ambulance | 125 / 3.0 / 6.0 | 138 / 3.0 / 6.0 | 138 / 1.8 / 3.9 | 150 / 2.1 / 2.4 | van-based, 140–160 |
| Hearse | 125 / 3.0 / 6.0 | 150 / 3.0 / 6.0 | 150 / 1.8 / 3.9 | 150 / 2.1 / 2.4 | car/van-based |
| Prison van | 125 / 3.0 / 6.0 | 138 / 3.0 / 6.0 | 138 / 1.8 / 3.9 | 140 / 1.8 / 2.4 | van |
| Heavy trucks (ore, industry) | 125 / 3.0 / 6.0 | 90 / 3.0 / 6.0 | 90 / 1.5 / 3.6 | 80 / 1.36 / 2.1 | EU speed limiter 90 (Dir. 2002/85/EC); 90th percentile 0.77 / 1.09 |
| Oil trucks | 125 / 3.0 / 6.0 | 90 / 3.0 / 6.0 | 90 / 1.5 / 3.6 | 65 / 1.36 / 2.1 | as above |
| Farming (incl. tractors) | 125 / 3.0 / 6.0 | 60 / 3.0 / 6.0 | 60 / 1.2 / 3.6 | 80 / 1.36 / 2.1 | tractors 40 (Ta) or > 40 (Tb), Reg. (EU) 167/2013 |
| Garbage, maintenance, postal | 125 / 3.0 / 6.0 | 90 / 3.0 / 6.0 | 90 / 1.2–1.5 / 3.6 | 120 / 1.36 / 1.8 | N2/N3 limiter 90 |
| Fishing trucks | 94 / 3.0 / 6.0 | 90 / 3.0 / 6.0 | 90 / 1.5 / 3.6 | **20** / 0.6 / 1.5 | trucks, limiter 90 |
| City bus | 125 / 3.0 / 6.0 | 81 / 3.0 / 6.0 | 81 / 1.5 / 3.0 | 125 / 1.5 / 1.8 | city bus ~80; standing passengers comfortable at ≤ 1.0–1.5 |
| Intercity bus | 125 / 3.0 / 6.0 | 100 / 3.0 / 6.0 | 100 / 1.2 / 3.0 | 125 / 1.5 / 1.8 | M3 limiter 100 |
| Trolley bus | 94 / 3.0 / 6.0 | 70 / 3.0 / 6.0 | 70 / 1.5 / 3.0 | 100 / 1.2 / 1.2 | Solaris Trollino 70 |

### 3.2 Rail, water, air

| Category | Vanilla | AVO (both) | RVM 1.2.2 | Real reference (AVO research) |
|---|---|---|---|---|
| Metro | 125 / 3.0 / 6.0 | 90 / 1.2 / 1.5 | 100 / 0.45 / 0.6 | Siemens Inspiro: 80–90 km/h, 1.2 starting acceleration, 1.2 service braking |
| Tram | 125 / 6.0 / 6.0 | 70 / 1.2 / 1.8 | 100 / 1.2 / 1.2 | 70–80; service braking ≤ 2.0 (VDV), emergency ~2.5 (BOStrab) |
| Monorail | 150 / 3.0 / 6.0 | 80 / 1.0 / 1.2 | 150 / 1.2 / 1.2 | Bombardier Innovia 300: 80 / 1.0 / 1.0 |
| Passenger train | 150 / 3.0 / 6.0 | vanilla / 1.2 / 1.5 | 150 / 1.2 / 0.9 (eff. 1.2) | FLIRT 160 km/h, 1.2–1.3; service braking ~0.5–1.0 |
| Cargo train | 150 / 3.0 / 6.0 | 100 / 0.6 / 1.2 | 150 / 0.9 / 0.6 (eff. 0.9) | ~100–120 km/h; braking ~0.3 |
| Cable car | 31 / 3.0 / 6.0 | 22 / 3.0 / 6.0 | 25 / 1.2 / 2.4 | EN 12929-1: max. 6 m/s = 21.6 km/h |
| Cargo / passenger ship | 125 / 3.0 / 3.0 | 50 / 0.6 / 0.9 | 30 / 0.45 / 0.45 | Triple-E: 35 km/h (19 kn) optimum, 43–46 max |
| Ferries | 63–148 / 3.0–4.5 / 6.0 | vanilla / 1.2 / 1.8 | 110 / 2.3 / 2.4 | conventional 28–37, fast ferries 55–75 |
| Fishing boats | 50–125 / 0.2–0.9 / 3.0 | vanilla | 20 / 0.6 / 1.5 | ~20 (10–12 kn), not well sourced |
| Passenger plane | 300 / 4.5 / 4.5 | 350 / 3.0 / 3.0 | 200 / 2.3 / 2.3 | A320 rotation ~250–285 km/h, take-off acceleration ~1.9 |
| Cargo plane | 300 / 4.5 / 4.5 | 350 / 3.0 / 3.0 | 300 / 2.3 / 2.3 | as above |
| Light aircraft | 125 / 2.4 / 4.5 | 200 / 1.8 / 4.5 | 125 / 1.5 / 2.7 | Cessna 172S: cruise 230 km/h, rotation 102 km/h, ground roll 293 m |
| Helicopters | 94–188 / 3.0 / – | 250 / 3.0 / – | 125–150 / 1.5–2.1 / – | Airbus H135: fast cruise 254–257 km/h |
| Blimp | 63 / 1.5 / 1.5 | 75 / 1.5 / 1.5 | 125 / 1.5 / 2.7 | Zeppelin NT: max. 125, sightseeing ~70 |

Plane take-off (lift-off at maxSpeed / 2):

| | Lift-off speed | Ground roll in game |
|---|---|---|
| Vanilla | 150 km/h | 192 m |
| AVO | 175 km/h | 392 m |
| RVM passenger plane | 100 km/h | 171 m |
| RVM cargo plane | 150 km/h | 384 m |
| Real A320 | ~270 km/h | ~1.5 km |

---

## 4. Differences in how the presets are applied

| Topic | AVO 1.10.0 | RVM 1.2.2 |
|---|---|---|
| When applied | Once, on request (save slot window), confirmed in a dialog; optionally only the current category | Automatically once on first run for all vehicles (`appliedPresetGeneration`); data source can be switched later (RVM / AVO / vanilla / keep) |
| Key | Category **and** vehicle type | Category only |
| Helicopters in police, fire, medical, disaster | Own helicopter values | Road emergency preset (150 km/h, lean/nod 0.4 instead of −1) |
| Fishing category | Trucks get truck values, boats none | Trucks **and** boats get the boat preset (trucks drive 20 km/h) |
| Two-wheelers in Citizen (scooter, e-scooter) | Excluded | Car default preset, lean 0.5 instead of −3 (lean direction flips) |
| Vehicles in the bicycle class | Only real bicycles (VehicleType.Bicycle) | Everything in sub-service ResidentialHigh, so Workshop cars of that class get the bicycle preset |
| Workshop assets | Preset speed is only an upper limit (slow vintage cars and tractors keep their speed) | Preset overwrites up and down |
| Braking below acceleration | Prevented | Occurs (passenger and cargo trains); the game uses the acceleration instead |
| Visual sway (springs, dampers, lean, nod) | Not touched (tuned per model in vanilla) | Set for all road vehicles: articulated buses lean 0.001 → 0.15, trucks 1.0 → 0.3, cars 1.0 → 0.5 |
| Turning, trucks | 0.15 (−25 %) | 0.05 (−75 %): about 19 km/h in a 20 m bend instead of 37 km/h |
| Train and ferry speeds | Not changed (vanilla tells models apart) | One value per category (e.g. bullet train 36 → 24) |
| Special vehicles (monuments, meteors, race) | No preset | Default preset (e.g. ChirpX crawler 1 → 20, meteors 100 → 20) |
| Reset | "Default values" / "Reset all" restore the game's values | Since 1.1.1 "Reset" applies the RVM presets |
| Driving patches | None; AVO only writes vehicle values | Also patches `CalculateTargetSpeed`, `CheckOtherVehicle`, `UpdatePathTargetPositions` (overlaps with TM:PE) |

---

## 5. Our experience with the two AVO presets

**Series 2 – traffic flow, AVO vs. RVM** (1 Dec 2026):
- City: vanilla city, 150,000 citizens, no DLC, no TM:PE.
- Mods: AVO (or RVM), Loading Screen, Harmony.
- Measured in the traffic info view after 5 minutes. The game was restarted and the city reloaded for every run.

| Values | Start | Run 1 | Run 2 | vs. vanilla |
|---|---|---|---|---|
| Vanilla | 75 % | 72–73 % | 71–72 % | – |
| AVO "moderate" | 75 % | 69–70 % | 69–71 % | about −2 points |
| AVO "high" | 71 % | 63–64 % | 63–64 % | about −8.5 points |
| RVM 1.2.2 values only (AVO slot file, RVM not loaded) | 71 % | 61–62 % | 61–62 % | about −10.5 points |
| RVM 1.2.2 complete (RVM mod, AVO not loaded) | 73 % | 59–60 % | 59–60 % | about −12.5 points |

- **Spread:** at most about 1 point between runs; the start values were identical in both runs.
- **RVM's values** cost about 2 points more than AVO "high".
- **RVM's own driving patches** cost about another 2 points. They do not improve flow.

**Series 1 – AVO only** (other city, 30 Nov – 1 Dec 2026):

| Values | Traffic flow |
|---|---|
| Vanilla | 81–83 % (second run 82–83 %) |
| AVO "high" (all values) | 71–73 % (second run 72–73 %) |
| Road vehicles with speed and turning only | 76–77 % |
| AVO "moderate" (road: speed only) | 76–78 % |

**What we learned:**
- Road acceleration and braking cost about 4–5 points of flow on top of the speed change. This fits the code: lower
  braking means longer lane reservations and earlier slowing down, so junctions stay blocked longer.
- The lower top speeds alone (trucks 90 km/h, buses 81 km/h) cost about 5 points.
- So we ship two variants:
  - **"Moderate"** (default): the road speeds are realistic, everything else on the road stays vanilla. Rail, water and
    air get the full values.
  - **"High"**: all values, with a red warning in the dialog.
- "Moderate" actively writes the vanilla acceleration, braking and turning back. Switching from "high" to "moderate"
  therefore needs no reset first; at first it kept the "high" values, which we fixed.
- Workshop assets get the preset speed only as an upper limit. A slow vintage car or tractor kept getting faster
  otherwise.
- Emergency runs: the status line now has a second line "speed limit doubled". With the siren the game doubles
  acceleration and braking, so we kept the base values at normal driving level.

**Tested in game:** one category only (bus), all categories, helicopters, two-wheelers, reset to default values.

**Not tested yet:**
- runway length with plane 56 / 1.0 (ground roll 392 m)
- harbour throughput with ships 8 / 0.2 / 0.3
- cargo stations with cargo trains 0.2 / 0.4

**RVM (measured in series 2):**
- RVM's values cost more flow than AVO "high". Likely reasons, read from the values but not measured one by one:
  - lower road braking (0.6–0.9 = 1.8–2.7 m/s², against 1.0–1.5 in AVO "high")
  - truck turning 0.05
  - fishing trucks at 20 km/h
- RVM complete (values plus its own driving patches) ends about 10 points below AVO "moderate".

---

## 6. Which vehicles get new values (selection logic)

| Step | AVO 1.10.0 | RVM 1.2.2 |
|---|---|---|
| Category | From the item class: service, sub-service, level (e.g. police level 4 = prison, garbage level 3/4 = waste transfer) | Same mapping (taken over from AVO) |
| Before the category | – | Type flags first (rocket, balloon, meteor/vortex); names with "swat", "bearcat", "lapd" count as police |
| Vehicle type | Checked: helicopters get helicopter values everywhere; road presets only for Car / Trolleybus; two-wheelers excluded | Not checked: every vehicle of a category gets its preset (helicopters get road emergency values, fish trucks the boat preset) |
| No preset | Left unchanged: bicycle, race day / parade, monument, natural, fishing boats, balloons | Car-like default (20 / 0.5 / 0.9) for everything else, incl. monuments, rockets, balloons, meteors, blimp, light aircraft |
| Fields | Speed, acceleration, braking, turning ("moderate": road speed only); train and ferry speeds stay per model | Road: all 8 incl. sway; rail: 6; ships/aircraft: 3; one speed per category |
| Safeguards | Braking ≥ acceleration; Workshop assets: speed only capped | None |
| Result (277 vehicles) | 239 changed, 38 left alone on purpose | All 277 changed, 130 with changed sway |

**Impact:**
- **AVO "moderate"** costs about 2 points of flow, **AVO "high"** about 8.5.
- **RVM's values** cost about 10.5 points, **RVM complete** about 12.5.
- **On top of that:** RVM ignores the vehicle type and fills gaps with a default, so special vehicles, helicopters and
  fish trucks get values that do not fit them.
