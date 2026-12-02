# Prompt for an AI assistant: create `AVO_Presets.xml` for Realistic Vehicle Motion

Copy everything below the line into your AI assistant, together with the RVM source code (at least
`VehicleCategorizer.cs`, `VehiclePreset.cs`, `TuningMask.cs` and the project file).

---

You are working on the Cities: Skylines 1 mod "Realistic Vehicle Motion" (RVM). Your task is to create a data file
`AVO_Presets.xml` that contains RVM's vehicle presets, so that the mod Advanced Vehicle Options (AVO) 1.10 can import
them. Do not change any C# logic. The only change to the project is to make sure the file is shipped in the mod folder.

## 1. Where the data comes from

- `VehicleCategorizer.GetPreset(VCategory)` returns a `VehiclePreset` per category. Its fields map as follows:
  - `speed` → `maxSpeed`
  - `accel` → `acceleration`
  - `braking` → `braking`
  - `turning` → `turning`
  - `springs` → `springs`
  - `dampers` → `dampers`
  - `lean` → `leanMultiplier`
  - `nod` → `nodMultiplier`
- `VehicleCategorizer.GetMask(VCategory)` returns which fields RVM really writes for that category:
  - `RoadFull` = all 8 fields
  - `Rail` = maxSpeed, acceleration, braking, turning, springs, dampers
  - `Propulsion` = maxSpeed, acceleration, braking
- Categories that fall to the `default:` branch of `GetPreset` get the `Default` preset. Write them explicitly too,
  each with the fields of its own mask.

## 2. File format (must be followed exactly)

```xml
<?xml version="1.0" encoding="utf-8"?>
<AvoPresets formatVersion="1" source="Realistic Vehicle Motion" sourceVersion="X.Y.Z"
            presetRevision="1" generated="YYYY-MM-DD HH:mm" author="Ra6mt">
  <Preset category="TransportBus" maxSpeed="20" acceleration="0.5" braking="0.6" turning="0.15"
          springs="0.9" dampers="0.5" leanMultiplier="0.15" nodMultiplier="0.1" />
  ...
</AvoPresets>
```

Rules:
- **Root element:** `AvoPresets` with these attributes:
  - `formatVersion="1"` (always 1)
  - `source="Realistic Vehicle Motion"`
  - `sourceVersion` = the current RVM version from `AssemblyInfo` / the changelog
  - `presetRevision` = a whole number, starting at 1. Raise it by exactly 1 whenever at least one value in the file
    changes compared with the previous release, and only then (not for a version bump without value changes).
  - `generated` = date of the last value change, format `YYYY-MM-DD HH:mm` (or `YYYY-MM-DD`). AVO shows it exactly
    as written
  - `author` = the maintainer's name, e.g. `Ra6mt` (optional; AVO shows it to the player)
- **One `<Preset>` element per category.** `category` must be one of these exact names (AVO's names; they match RVM's
  `VCategory` names): `Citizen`, `Bicycle`, `Forestry`, `Farming`, `Ore`, `Oil`, `Fishing`, `IndustryGeneric`,
  `IndustryPlayer`, `Police`, `Prison`, `FireSafety`, `Disaster`, `Healthcare`, `Deathcare`, `Garbage`,
  `WasteTransfer`, `Maintenance`, `PostalService`, `BankService`, `TransportBus`, `TransportIntercityBus`,
  `TransportTrolleyBus`, `TransportTaxi`, `TransportMetro`, `TransportTram`, `TransportMonorail`, `TransportCableCar`,
  `CargoTrain`, `TransportTrain`, `CargoShip`, `TransportShip`, `CargoFerry`, `TransportFerry`, `CargoPlane`,
  `TransportPlane`, `CargoHelicopter`, `TransportHelicopter`, `TransportBlimp`, `LocalAirTraffic`, `TransportTours`,
  `RaceDayCars`, `RaceDayBicycles`, `Monument`, `Natural`.
- **RVM-only categories** `Rocket`, `Balloon` and `Meteor` do not exist in AVO. Write them as a vehicle-type line in
  the category the vehicle belongs to:
  - `Rocket` → `category="Monument" vehicleType="Rocket"`
  - `Balloon` → `category="TransportTours" vehicleType="Balloon"` and `category="Citizen" vehicleType="Balloon"` (the Chirpy birthday balloon has no item class, so AVO counts it as Citizen)
  - `Meteor` → `category="Natural" vehicleType="Meteor"` and `category="Natural" vehicleType="Vortex"`
- **`vehicleType`** is optional. If it is present, it must be a `VehicleInfo.VehicleType` enum name (`Car`,
  `Helicopter`, `Ship`, `Train`, `Plane`, `Balloon`, `Rocket`, `Meteor`, `Vortex`, `Blimp`, …). A line with
  `vehicleType` wins over the line of the same category without it.
- **Only the masked fields:** write only the fields that the category's mask includes. Leave the others out. A field
  that is left out is not changed by AVO.
- **Valid values:** `leanMultiplier` and `nodMultiplier` may be 0 or negative; all other values must be greater than 0.
  AVO takes the values 1:1 (it does not adjust braking below acceleration) and skips invalid lines.
- **Numbers:** invariant culture, a dot as decimal separator, no units, game units exactly as in the code (speed is
  game units, not km/h).
- **Optional per-vehicle lines** (`<Vehicle name="prefab name" maxSpeed="…" />`) may follow the presets. They are only
  needed if RVM has values for single prefabs; leave them out otherwise.
- **No comments with values, no extra elements, no other attributes.** UTF-8, no BOM required.

## 3. Shipping the file

- Put `AVO_Presets.xml` in the project and copy it to the build output root, next to `Realistic Vehicle Motion.dll`.
  For example, in the `.csproj`:
  `<None Include="AVO_Presets.xml"><CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory></None>`.
  Also make sure it is in the folder that gets uploaded to the Steam Workshop.
- After the upload, the file must sit directly in the Workshop item folder, e.g.
  `steamapps\workshop\content\255710\3847339014\AVO_Presets.xml`.

## 4. Keeping it in sync

- Whenever a value in `GetPreset` or a mask in `GetMask` changes, update `AVO_Presets.xml` in the same commit: raise
  `presetRevision` by 1, set `generated` to the current date and time and update `sourceVersion`.
- If only the mod version changes and no value changes, update `sourceVersion` only. Leave `presetRevision` and
  `generated` as they are. AVO uses the revision to tell players that new presets are available, so it must only
  change with the values.
- Optional, better: add a unit test or a small editor/debug command that generates the file from `GetPreset` /
  `GetMask`, so the two can never drift apart.

## 5. Check before you finish

- [ ] Every `VCategory` that `GetPreset` handles (including the `default:` branch) has a line in the file.
- [ ] Every line has only the fields of its mask.
- [ ] The values match `GetPreset` exactly; compare them one by one.
- [ ] `presetRevision` was raised by 1 if, and only if, values changed; `generated` matches.
- [ ] The file is well-formed XML (open it in a browser or validate it).
- [ ] The file is in the build output next to the DLL, and in the Workshop upload folder.

Output: the complete `AVO_Presets.xml`, the `.csproj` change, and a short list of what you checked.
