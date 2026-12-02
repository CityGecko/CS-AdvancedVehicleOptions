# AVO 1.10 "Realistic values": research, sources and decisions

As of 1 December 2026. This document summarises how AVO's "Realistic values" presets were derived: unit conversion
from the game code, real-world references with sources, the decisions where realism and playability conflict, and
the traffic-flow measurements.

**Basis:**
- **Game:** Cities: Skylines 1.21.2-f5, decompiled.
- **Vanilla values:** AVO's export of all base-game and DLC vehicles (277 vehicles).

**Status:** built and tested in game in the AVO 1.10 development version (`AdvancedVehicleOptions/Utils/RealisticValues.cs`).

---

## 1. Converting game units to real units

| Value | Conversion | Derivation |
|---|---|---|
| Speed | 1 unit = **6.25 km/h** | `VehicleAI.CalculateTargetSpeed`: `8 × speedLimit`, and a lane speed limit of 1.0 shows as 50 km/h |
| Time base | 1 simulation step = **0.576 s** | `CarAI.SimulationStep` moves the vehicle by `velocity` metres per step (2 × 0.5). Speed 1 = 1 m/step = 6.25 km/h = 1.736 m/s, so one step is 1 / 1.736 s |
| Acceleration / braking | 1 unit = **3.014 m/s²** | Speed changes by at most `m_acceleration` / `m_braking` per step: 1 m/step² = 1 / 0.576² m/s² |

**Check:** vanilla cars (acceleration 1.0, braking 2.0) give 3.0 m/s² and 6.0 m/s², i.e. 0–100 km/h in 9.2 s. That is
plausible for a compact car at full throttle, so the developers very likely used the same time base.

**Uncertainty:** about ±10–15 %.
- The time base follows the km/h label, not the in-game clock.
- 1 unit = 1 m is assumed (8 m grid, 3 m lanes, 4–5 m cars).

---

## 2. Game-code effects that matter

- **Braking is the planned deceleration, not an emergency stop.**
  - The AI plans stops, bends and gaps with `braking × 0.9`.
  - It reserves lane space over `0.5·v²/braking`.
  - Lower braking means longer reservations and earlier slowing, so junctions stay blocked longer. This is the main
    reason why realistic road braking costs traffic flow.
  - The right real-world reference is therefore comfortable service braking, not the legal minimum braking.
- **Braking below acceleration:** the game decelerates per step with `max(acceleration, min(braking, v))`, so the
  vehicle brakes with the acceleration value. But it plans stops with the low braking value, so it starts braking
  earlier than needed. AVO's own presets keep braking ≥ acceleration.
- **Emergency runs (siren) double** acceleration and braking (`Vehicle.Flags.Emergency2`), so base values should be
  normal driving values.
- **Helicopters ignore braking.** `HelicopterAI` uses `m_acceleration × 0.9` for slowing down too.
- **Bicycles ignore speed, acceleration and braking.** They move with the citizen's walking speed × 1.5 (× 2 on bike
  lanes, `HumanAI`).
- **Race day vehicles** use the event's racer data, not `VehicleInfo`.
- **Planes lift off at `maxSpeed / 2`.** The ground roll is (maxSpeed/2)² / (2·acceleration) metres, so a realistic
  cruise speed would need a runway far longer than the game's.
- **Turning:** `m_curve` of a 90° bend is 1/R, so the target speed is about `turning · R + 2` units. That is linear in
  R, not √R as in physics, so no single real lateral acceleration can be matched.
  - Vanilla 0.2 means 5–8 m/s² lateral acceleration in typical city bends.
  - Emergency AIs count turning twice, train AIs half.
- **springs, dampers, lean and nod are visual only** (body sway). Vanilla tunes them per model, e.g. articulated buses
  use lean 0.001 and two-wheelers negative values.

---

## 3. Real-world references

Q-numbers refer to the sources in section 8.

| Group | Real reference |
|---|---|
| Cars | Top speed of current cars ~180 km/h. Everyday acceleration ~2.0 m/s², full throttle ~3.0 m/s², petrol car peak 2.87 m/s² (Q2). Comfortable braking 3.4 m/s² (AASHTO, Q4). Legal minimum for M1 service brakes 6.43 m/s² (UN R13-H, Q1) |
| Taxis, buses, trucks in city traffic | 90th percentile acceleration: taxi 1.16, bus 0.82, truck 0.77 m/s². Deceleration: 1.41 / 1.04 / 1.09 m/s² (tachograph data, Q3) |
| Trucks, buses | EU speed limiters: N2/N3 90 km/h, M2/M3 100 km/h; fire and rescue exempt (Dir. 2002/85/EC, Q5). UN R13 minimum for M2/M3/N about 5 m/s² (Q1b, not fully verified) |
| Fire trucks | NFPA 1901: 0–56 km/h in ≤ 25 s (≥ 0.62 m/s²), at least 80 km/h (Q6) |
| City bus | ~80 km/h (Citaro 70–100 depending on variant, Q7). Standing passengers: longitudinal ≤ 1.0–1.5 m/s² (Q13), lateral discomfort from 1.5 m/s² (Q12) |
| Trolley bus | 70 km/h (Solaris, Q8) |
| Tractors | Category Ta ≤ 40 km/h, Tb > 40 km/h (Reg. (EU) 167/2013, Q9) |
| Metro | 80 km/h operating / 90 km/h design, 1.2 m/s² starting acceleration, 1.2 m/s² service braking (Siemens Inspiro / Riyadh, Q14) |
| Tram | 70–80 km/h. Service braking ≤ 2.0 m/s² for standing passengers (VDV), emergency braking ~2.5 m/s² at 50 km/h (BOStrab, Q10) |
| Monorail | 80 km/h, 1.0 / 1.0 m/s² (Bombardier Innovia 300, Q15) |
| Passenger trains | Regional EMU 160 km/h, 1.2–1.3 m/s² (Stadler FLIRT, Q16). High speed 300–320 km/h (Velaro D, Q17). Service braking ~0.5–1.0 m/s² (weak sources, Q18) |
| Cargo trains | ~100–120 km/h; braking ~0.3 m/s² (Q18); acceleration ~0.1–0.2 m/s² (not verified) |
| Cable car | Monocable gondola max 6 m/s = 21.6 km/h (EN 12929-1, Q11) |
| Container ships | Optimum 19 kn = 35 km/h, max 23–25 kn (Q19) |
| Airliners | A320 rotation 130–155 kn ≈ 250–285 km/h (Q20); take-off acceleration ~1.9 m/s² (estimated) |
| Light aircraft | Cessna 172S: cruise 124 kn = 230 km/h, rotation 55 kn, ground roll 293 m (≈ 1.37 m/s²) (Q21) |
| Helicopters | Airbus H135 fast cruise 136–139 kn ≈ 254–257 km/h (Q22) |
| Blimp | Zeppelin NT max 125 km/h, sightseeing ~70 km/h (Q23) |

Only order-of-magnitude values, without a reliable source:
- car top speed
- tram top speed and acceleration
- cargo train and ship acceleration
- ferries
- fishing boats
- landing deceleration

---

## 4. AVO's preset values (as built)

Game units with real units in brackets (km/h, m/s²). "–" = not set, the game's value stays.

| Rule | Applies to (category / vehicle type) | Speed | Accel. | Braking | Turning |
|---|---|---|---|---|---|
| Car | Citizen, Taxi / Car (not two-wheelers) | 28 (175) | 0.8 (2.4) | 1.5 (4.5) | 0.15 |
| Police car | Police / Car | 32 (200) | 0.8 (2.4) | 1.5 (4.5) | – |
| Van | Bank, Prison / Car | 22 (138) | 0.6 (1.8) | 1.3 (3.9) | 0.15 |
| Hearse | Deathcare / Car | 24 (150) | 0.6 (1.8) | 1.3 (3.9) | 0.075 |
| Ambulance | Healthcare / Car | 22 (138) | 0.6 (1.8) | 1.3 (3.9) | – |
| Truck | Ore, Oil, Player industry, Waste transfer, Generic industry, Postal, Maintenance, Fishing / Car | 14.4 (90) | 0.5 (1.5) | 1.2 (3.6) | 0.15 |
| Heavy truck | Garbage, Forestry / Car | 14.4 (90) | 0.4 (1.2) | 1.2 (3.6) | 0.15 |
| Tractor | Farming / Car | 9.6 (60) | 0.4 (1.2) | 1.2 (3.6) | 0.15 |
| Fire truck | FireSafety, Disaster / Car | 16 (100) | 0.4 (1.2) | 1.2 (3.6) | – |
| City bus | Bus, Tours / Car | 13 (81) | 0.5 (1.5) | 1.0 (3.0) | 0.12 |
| Coach | Intercity bus / Car | 16 (100) | 0.4 (1.2) | 1.0 (3.0) | 0.12 |
| Trolley bus | Trolley bus | 11.2 (70) | 0.5 (1.5) | 1.0 (3.0) | 0.12 |
| Metro | Metro | 14.4 (90) | 0.4 (1.2) | 0.5 (1.5) | – |
| Tram | Tram | 11.2 (70) | 0.4 (1.2) | 0.6 (1.8) | – |
| Monorail | Monorail | 12.8 (80) | 0.33 (1.0) | 0.4 (1.2) | – |
| Passenger train | Train | – (per model) | 0.4 (1.2) | 0.5 (1.5) | – |
| Cargo train | Cargo train | 16 (100) | 0.2 (0.6) | 0.4 (1.2) | – |
| Cable car | Cable car | 3.5 (22) | – | – | – |
| Ship | Cargo ship, passenger ship | 8 (50) | 0.2 (0.6) | 0.3 (0.9) | – |
| Ferry | Ferries | – (per model) | 0.4 (1.2) | 0.6 (1.8) | – |
| Airliner | Passenger and cargo planes | 56 (350) | 1.0 (3.0) | 1.0 (3.0) | – |
| Light aircraft | Local air traffic / Plane | 32 (200) | 0.6 (1.8) | – | – |
| Helicopter | Every category / Helicopter | 40 (250) | – | – | – |
| Blimp | Blimp | 12 (75) | – | – | – |

**No preset:** bicycles, two-wheelers (Car with negative lean), fishing boats, balloons, race day and parade vehicles,
monuments (rocket, crawler), meteors and vortex.

---

## 5. Decisions where realism and playability conflict

1. **Two variants.**
   - **"Moderate" (default):** road vehicles (Car, Trolleybus) get the preset top speed only. Their acceleration,
     braking and turning are written back to vanilla. Rail, water and air get the full values.
   - **"High" (red warning in the dialog):** all values.

   Reason: realistic road braking (comfortable service braking, 3–4.5 m/s² instead of vanilla 6 m/s²) and acceleration
   cost most of the flow; top speeds alone hardly matter (section 6).
2. **Compromise values instead of fully realistic ones** where realistic values would break the game. The realistic
   value is in brackets:

   | Vehicles | Value | Compromise | Realistic |
   |---|---|---|---|
   | Trucks | acceleration / braking | 0.5 / 1.2 | 0.26 / 0.36 |
   | City bus | braking | 1.0 | 0.35–0.5 |
   | Cars | braking | 1.5 | 1.13 |
   | Cargo trains | acceleration / braking | 0.2 / 0.4 | ~0.05 / 0.1 |
   | Ships | speed | 8 | 5.6 |
   | Ships | acceleration | 0.2 | ~0.003 |
   | Airliners | top speed | 56 | 2 × rotation speed ≈ 88 (would need a ~1.5 km runway) |
3. **Lookup key is category and vehicle type.** Helicopters in police, fire, health and disaster get helicopter values,
   fish trucks get truck values, and boats and balloons in road categories stay unchanged.
4. **No preset where values make no sense:**
   - bicycles: the values have no effect
   - race day: uses event data
   - special vehicles: monuments, meteors, balloons
   - fishing boats: vanilla is already slow and per model
5. **Passenger train and ferry speeds stay per model.** Vanilla deliberately separates bullet trains (225 km/h) from
   commuter trains.
6. **Braking is never set below acceleration** (see section 2).
7. **Workshop assets:** the preset speed is only an upper limit. A slow vintage car or tractor keeps its creator's
   speed; a faster one is slowed down.
8. **Sway (springs, dampers, lean, nod) is not touched.** It is visual only and tuned per model.
9. **Turning:**
   - Cars and trucks × 0.75 (0.15), buses × 0.6 (0.12).
   - Emergency vehicles unchanged, because their AI already doubles turning.
   - Rail, water and air unchanged.
   - Fully realistic for buses would be 0.06–0.08.
10. **Written once, on request.** Values are written from the save slot window after a confirmation. Afterwards they
    are normal AVO values. "Reset" restores the game's values, not the presets.
11. **External presets (RVM import, format version 1):** values from a mod's `AVO_Presets.xml` are taken 1:1 by
    design. Decisions 4–7 and 9 above apply only to AVO's own presets.

---

## 6. Traffic-flow measurements

**Series 2** (1 Dec 2026):
- City: vanilla city with 150,000 citizens, no DLC, no TM:PE.
- Mods: AVO or RVM, plus Loading Screen and Harmony.
- Measured in the traffic info view after 5 minutes. The game was restarted and the city reloaded for every run; two
  runs per variant.

| Variant | Start | Run 1 | Run 2 | vs. vanilla |
|---|---|---|---|---|
| Vanilla | 75 % | 72–73 % | 71–72 % | – |
| AVO "moderate" | 75 % | 69–70 % | 69–71 % | about −2 points |
| AVO "high" | 71 % | 63–64 % | 63–64 % | about −8.5 points |
| RVM 1.2.2 preset values only | 71 % | 61–62 % | 61–62 % | about −10.5 points |
| RVM 1.2.2 complete (with its driving patches) | 73 % | 59–60 % | 59–60 % | about −12.5 points |

The spread between runs was at most about 1 point, and the start values were identical in both runs.

**Series 1** (other city, AVO only, 30 Nov – 1 Dec 2026):

| Variant | Traffic flow |
|---|---|
| Vanilla | 81–83 % |
| Road vehicles with speed and turning only | 76–77 % |
| AVO "moderate" | 76–78 % |
| AVO "high" | 71–73 % |

**Conclusions:**
- Realistic top speeds alone cost about 2 points.
- Road acceleration, braking and turning cost another 4–6 points.

---

## 7. Not tested yet / open

- **Runway length:** airliners 56 / 1.0 give a ground roll of about 390 m (vanilla about 190 m).
- **Harbour throughput:** ships 8 / 0.2 / 0.3.
- **Cargo stations:** cargo trains 0.2 / 0.4.
- **Unverified:** the UN R13 minimum for M2/M3/N (about 5 m/s²) was not checked against the original text.

---

## 8. Sources

- **Q1** UN Regulation No 13-H (passenger car braking), type-0 test with engine disconnected: s ≤ 0.1 v + 0.0060 v²,
  dm ≥ 6.43 m/s².
  [EUR-Lex 42023X0401](https://eur-lex.europa.eu/legal-content/EN/TXT/PDF/?uri=CELEX%3A42023X0401),
  [UNECE R13-H Rev.3](https://unece.org/fileadmin/DAM/trans/main/wp29/wp29regs/2015/R13hr3e_.pdf)
- **Q1b** UN Regulation No 13 (M2/M3/N). The search did not clearly tie the minimum of about 5 m/s² to these
  categories; check the original text. [EUR-Lex OJ L 2026/746](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=OJ%3AL_202600746)
- **Q2** Bokare, P. S.; Maurya, A. K. (2017): Acceleration-Deceleration Behaviour of Various Vehicle Types.
  Transportation Research Procedia 25, 4733–4749.
  [ScienceDirect](https://www.sciencedirect.com/science/article/pii/S2352146517307937/pdf?md5=e064f5a5649d49cd98f125f2305716d5)
  The 2.87 m/s² peak for petrol cars comes from a mirror and was not checked against the original.
- **Q3** Lee, J. (2022): Acceleration and Deceleration Rates in Interrupted Flow Based on Empirical Digital Tachograph
  Data. Sustainability 14(18), 11165. [doi:10.3390/su141811165](https://doi.org/10.3390/su141811165)
  (data resolution ±0.28 m/s²)
- **Q4** AASHTO Green Book: deceleration 11.2 ft/s² = 3.4 m/s² for stopping sight distance. Secondary sources:
  [FHWA Speed Concepts, ch. 4](https://highways.dot.gov/safety/speed-management/speed-concepts-informational-guide/chapter-4-engineering-and-technical),
  [WSDOT Design Manual 1260](https://wsdot.wa.gov/publications/manuals/fulltext/M22-01/1260.pdf)
- **Q5** Directive 2002/85/EC (speed limitation devices): M2/M3 100 km/h, N2/N3 90 km/h; exemptions incl. fire and
  rescue (Dir. 92/6/EEC). [EUR-Lex 32002L0085](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=celex:32002L0085)
- **Q6** NFPA 1901 (2016): 0–35 mph (56 km/h) in ≤ 25 s, at least 50 mph (80 km/h).
  [Text excerpt](https://miweblink.metro-inet.us/LakeElmoPublic/0/edoc/340115/Fire%20apparatus%20standards.pdf),
  [Fire Engineering](https://www.fireengineering.com/fire-apparatus/specifying-the-small-stuff/)
- **Q7** Mercedes-Benz Citaro technical data: [Daimler Buses PDF](https://www.buildersbuses.net/public/MB-CS-2-EN-07_18.pdf);
  70–100 km/h depending on variant per the [BLS fleet](https://www.bls.ch/en/freizeit-und-ferien/charter/flotte-mercedes-benz-citaro-c2-bus)
- **Q8** Solaris, InnoTrans 2018: trolley bus top speed 70 km/h.
  [solarisbus.com](https://www.solarisbus.com/en/press/direction-no-emissions-solaris-at-the-innotrans-2018-990)
- **Q9** Regulation (EU) No 167/2013 (agricultural and forestry vehicles): sub-category "a" ≤ 40 km/h, "b" > 40 km/h.
  [EUR-Lex 32013R0167](https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=celex:32013R0167)
- **Q10** BOStrab § 36 and annex 2; VDV Technische Regeln Bremsen (TR Br).
  [§ 36 BOStrab](https://lxgesetze.de/bostrab/36), [VDV TR Br](https://www.vdv.de/technische-regeln-bremsen.pdfx).
  The table values come from an excerpt; check the official text.
- **Q11** EN 12929-1:2015: monocable gondola max 6 m/s (exceptions can be approved).
  [SEMSA](https://www.semsa.ad/en/derogations-to-the-maximum-speed-of-monocable-gondola-lifts/)
- **Q12** Lateral comfort thresholds for bus passengers: 1.5 / 1.75 / 2.0 m/s² (field study, Singapore).
  [NTU](https://dr.ntu.edu.sg/server/api/core/bitstreams/2e8e95da-ade2-4d19-b564-bb093d6c3054/content)
- **Q13** Karekla (UCL thesis): longitudinal acceleration for standing passengers ≤ 1.0–1.5 m/s².
  [UCL Discovery](https://discovery.ucl.ac.uk/1478090/1/KareklaX_E-THESIS.pdf),
  [PMC8343014](https://pmc.ncbi.nlm.nih.gov/articles/PMC8343014/)
- **Q14** Siemens Inspiro brochure and Riyadh Metro data sheet.
  [Inspiro brochure](https://assets.new.siemens.com/siemens/assets/api/uuid:a79346b3-db17-4397-bbd1-237fbe2504c8/brochure-metro-inspiro-en.pdf),
  [Riyadh data sheet](https://assets.new.siemens.com/siemens/assets/api/uuid:07c858eb-efae-4950-92f8-7f515346c0e2/siemens-mobility-riyadh-metro-project-datasheet-en.pdf)
- **Q15** Bombardier Innovia Monorail 300: 80 km/h; 1.0 m/s² acceleration and braking (one spec sheet).
  [Bombardier](https://rail.bombardier.com/en/solutions-and-technologies/urban/monorail.html),
  [Spec sheet](https://studylib.net/doc/18898080/bombardier-innovia-300-monorail-technology)
- **Q16** Stadler FLIRT (BLS): starting acceleration 1.3 m/s², 160 km/h.
  [Stadler data sheet BLS](https://www.stadlerrail.com/api/docs/x/eec07631ae/flirt-bls_en.pdf),
  [Stadler FLIRT](https://www.stadlerrail.com/en/solutions/rolling-stock/mainline-flirt)
- **Q17** Siemens Velaro D: 320 km/h. [Data sheet](https://assets.new.siemens.com/siemens/assets/api/uuid:2f82dc92-66be-40b7-be36-78bd0f1bd0b1/high-speed-train-velaro-d-data-sheet-en.pdf)
- **Q18** Train braking: teaching example for a cargo train, 0.3 m/s² (Engineers Australia, Saville 2017).
  [PDF](https://www.engineersaustralia.org.au/sites/default/files/Braking%20Systems%2026%20October%202017.pdf).
  Passenger service braking of 0.5–1.0 m/s² only from secondary sources (e.g.
  [railwaynews](https://railwaynews.net/wiki/train-braking-distance-how-long-does-a-train-take-to-stop)); weak, UIC
  544-1 / EN 14531 would be better.
- **Q19** Maersk Triple-E: optimum 19 kn, max 23–25 kn. [gCaptain](https://gcaptain.com/maersk-triple-e-detailed/)
- **Q20** A320 rotation speed 130–155 kn (depends on weight). [v1prep](https://v1prep.com/a320-v-speeds-explained.html),
  [aircraftinvestigation](https://www.aircraftinvestigation.info/airplanes/Airbus_A320neo.html) (secondary; the FCOM
  would be better)
- **Q21** Cessna 172S POH: cruise 124 KTAS (75 %, 8,500 ft), ground roll 960 ft.
  [Plane & Pilot](https://planeandpilotmag.com/2006-cessna-172s-skyhawk-sp/) (primary source would be the POH)
- **Q22** Airbus H135: fast cruise 136–139 kn. [BJT Online](https://www.bjtonline.com/aircraft/airbus-helicopters-h135-t3)
- **Q23** Zeppelin NT: max 125 km/h. [Zeppelin NT technology](https://zeppelin-nt.de/en/zeppelin-NT/technology.html)
