**Title:** Vehicle presets 1.2.2: traffic-flow measurement and a few categorisation findings

Hi Ra6mt,

as promised, here are the results of our comparison between RVM 1.2.2's vehicle presets and AVO's upcoming "Realistic
values" presets (AVO 1.10.0). We hope they are useful to you. Happy to discuss or help with anything below.

## Summary

- **Traffic flow:** RVM's presets cost noticeably more traffic flow than vanilla. Its own driving patches cost
  another ~2 points instead of compensating.
- **Values that don't fit the vehicle:** most of the larger effects come from vehicles that end up with unsuitable
  values, not from the "realistic" numbers themselves. The vehicle type is not checked, and categories without their
  own preset get a car default.
- **Small changes with a big effect:** checking the vehicle type and leaving special vehicles alone would fix most of
  it.

## Measurement

- **City:** vanilla city with 150,000 citizens, no DLC, no TM:PE.
- **Mods:** only AVO *or* RVM, plus Loading Screen and Harmony.
- **Method:** traffic info view after 5 minutes. The game was restarted and the city reloaded before every run. Two
  runs per variant; spread at most about 1 point.

| Variant | Traffic flow | vs. vanilla |
|---|---|---|
| Vanilla | ~72 % | – |
| AVO "moderate" (realistic top speeds, vanilla acceleration/braking on roads) | ~70 % | −2 |
| AVO "high" (all realistic values) | ~63.5 % | −8.5 |
| RVM 1.2.2 preset values only (loaded via AVO, RVM not active) | ~61.5 % | −10.5 |
| RVM 1.2.2 complete (RVM active, AVO not loaded) | ~59.5 % | −12.5 |

Why it happens, from the game code:
- **Road braking is what blocks junctions.** The AI plans stops and reserves lane space with the braking value
  (`0.5·v²/braking`). Lower braking means longer reservations, so junctions stay blocked longer.
- **Truck turning matters too.** RVM's truck turning of 0.05 makes trucks crawl through bends: about 19 km/h in a
  20 m bend instead of 37 km/h.

## Findings in the preset logic

1. **Vehicle type is not checked.** Every vehicle of a category gets the category preset:
   - police, fire, medical and disaster helicopters get the road emergency preset, including lean/nod 0.4 instead
     of −1, so they lean the other way
   - fish trucks get the fishing boat preset (3.2 = 20 km/h)
   - scooters and e-scooters get car values (lean −3 → 0.5)
2. **Default preset for everything else.** Citizen, bank, tours, monument, natural, blimp, light aircraft, rockets,
   balloons and meteors get 20 / 0.5 / 0.9. Examples:
   - parade floats (Race service) get the race car preset: 0.9 → 12, i.e. 5.6 → 75 km/h
   - ChirpX crawler 1 → 20
   - rocket and meteors 100 → 20
   - balloons 5 → 20
3. **Braking below acceleration.** Passenger trains (0.3 < 0.4) and cargo trains (0.2 < 0.3). The game decelerates
   with `max(acceleration, braking)` but plans with the low braking value, so trains slow down earlier than they need
   to.
4. **One speed per category.** All passenger trains get 24, so the bullet train drops from 225 to 150 km/h. All
   ferries get 17.6.
5. **Visual sway is overwritten** on 130 vehicles. Vanilla tunes it per model, e.g. articulated buses use lean 0.001
   so the trailer doesn't wobble; the preset sets 0.15.
6. **Workshop assets** get the preset speed in both directions, so slow vintage vehicles and tractors become faster.
7. **Bicycles:** speed, acceleration and braking have no effect on bicycles; they move with the citizen's walking
   speed.

## Suggestions

- Use (category, vehicle type) as the lookup key, and skip types that don't match (helicopters, boats, two-wheelers).
- Give no preset to categories without a suitable one (race/parade, monuments, natural, balloons, bicycles), instead
  of a default.
- Keep braking ≥ acceleration.
- Keep the per-model speeds of passenger trains and ferries, or only cap them.
- Leave springs, dampers, lean and nod at their vanilla values.
- For Workshop assets, use the preset speed only as an upper limit.

For reference, AVO 1.10.0 follows the rules above. Its "moderate" variant gives road vehicles realistic top speeds
only, because realistic road acceleration and braking cost most of the flow.

The full comparison (values per category in game units and real units, sources, selection logic, measurements) is in
the attached Excel file.

Best regards,
Tim (AVO)
