**Title:** Proposal: ship RVM's vehicle presets as `AVO_Presets.xml` so AVO can import them

Hi Ra6mt,

this issue explains a way for RVM and AVO to share vehicle values: RVM provides its presets as a data file, and AVO
imports them on request. The import is already built in the AVO 1.10 development version, and the file format is
**version 1**. Feedback is very welcome before AVO 1.10 is released.

## Why

Today both mods write the same vehicle values (`VehicleInfo.m_maxSpeed`, `m_acceleration`, …), so whichever runs last
wins. With a preset file:

- **You** keep full control of RVM's presets and can tune them whenever you like.
- **AVO** stays the one place where vehicle values are stored, edited per vehicle, saved in slots and reset.
- **RVM's driving patches** only read the values from `VehicleInfo`. They don't need to write them, and there is no
  overwrite race at load time.
- **Players** can use both mods together without picking a data source.

## How it works (player's view)

1. The player subscribes to RVM and AVO.
2. AVO's save slot window shows an extra row for RVM, above AVO's own "Realistic values". The row only appears while
   an enabled mod has `AVO_Presets.xml` next to its DLL. It shows:
   - the name from `source` and the green label **"Provided by mod maintainer"**
   - a **Load** button
   - version, revision, creation date/time and author from the file
3. When the player clicks Load, AVO asks for confirmation. Only driving values are changed; capacity, colours and spawn
   settings stay.
4. AVO writes the values into all matching vehicles and trailers and saves them as the current configuration (slot 1).
5. From then on the values behave like any other AVO values. The player can change them per vehicle, store them in a
   slot, or reset them to the game's values.

AVO **never imports automatically**, because that would overwrite the player's own changes. Below the row it shows the
state:
- **"Last loaded: revision 3, 2026-12-01 14:30"** after an import.
- In yellow, **"New presets available (revision 4, 2026-12-15 09:00)"** when the file has a higher `presetRevision`
  than the one imported last.
- If nothing has been loaded yet, a note that presets are only loaded on click.

When RVM updates its presets on the Workshop, the file updates with the mod, and the player decides whether to import
again.

## What RVM needs to do

1. **Add one file** named `AVO_Presets.xml` to the root of the mod folder, next to `Realistic Vehicle Motion.dll`.
   - After the Workshop upload it must be at `steamapps\workshop\content\255710\3847339014\AVO_Presets.xml`.
   - For local installs it goes in the same folder as the DLL.
2. **Keep it in sync** with `VehicleCategorizer.GetPreset` / `GetMask`. Whenever a value changes, raise
   `presetRevision` by 1 and set `generated` to the date (and time) of the change.
3. **No code change is required in RVM.** If you like, RVM can stop writing the vehicle values while AVO is present,
   but that is your choice.

AVO finds the file through the game's `PluginManager`: an enabled plugin whose folder contains `AVO_Presets.xml`. No
fixed paths are involved.

## File format (version 1)

```xml
<?xml version="1.0" encoding="utf-8"?>
<AvoPresets formatVersion="1" source="Realistic Vehicle Motion" sourceVersion="1.2.2"
            presetRevision="1" generated="2026-12-01 14:30" author="Ra6mt">
  <Preset category="TransportBus" maxSpeed="20" acceleration="0.5" braking="0.6" turning="0.15"
          springs="0.9" dampers="0.5" leanMultiplier="0.15" nodMultiplier="0.1" />
  <Preset category="Police" vehicleType="Car" maxSpeed="24" acceleration="0.7" braking="0.8" />
  <Preset category="Police" vehicleType="Helicopter" maxSpeed="30" />
  <Vehicle name="mp10_Bullet Train Engine" maxSpeed="36" />
</AvoPresets>
```

| Element / attribute | Meaning |
|---|---|
| `AvoPresets@formatVersion` | `1`. AVO refuses files with a higher version |
| `AvoPresets@source` | Display name, e.g. `Realistic Vehicle Motion` |
| `AvoPresets@sourceVersion` | Your mod version, shown in the row and in the confirmation |
| `AvoPresets@presetRevision` | Whole number. Raise it by 1 whenever at least one value in the file changes, and only then. AVO uses it to tell the player that new presets are available |
| `AvoPresets@generated` | Date of the last value change: `YYYY-MM-DD` or `YYYY-MM-DD HH:mm`. Shown exactly as written |
| `AvoPresets@author` | Optional. Your name, e.g. `Ra6mt`; shown in the row and in the confirmation |
| `Preset@category` | AVO category name (list below) |
| `Preset@vehicleType` | Optional. `VehicleInfo.VehicleType` name (`Car`, `Helicopter`, `Ship`, `Train`, `Plane`, `Balloon`, `Rocket`, `Meteor`, `Vortex`, `Blimp`, …) |
| `Vehicle@name` | Optional. Values for one prefab, by its name |
| `maxSpeed`, `acceleration`, `braking`, `turning`, `springs`, `dampers`, `leanMultiplier`, `nodMultiplier` | Optional values in game units, as in `VehicleInfo` (speed × 6.25 = km/h) |

**Rules:**
- **Leaving things out is fine:** a value you leave out is not changed, and a category you leave out is not changed.
- **Which line wins:**
  1. `<Vehicle>`
  2. `<Preset>` with `vehicleType`
  3. `<Preset>` without `vehicleType`
- **Numbers:** dot as decimal separator, no units.
- **Valid values:** `leanMultiplier` and `nodMultiplier` may be 0 (or negative). All other values must be greater
  than 0.

**Categories:** these are AVO's names, the same as RVM's `VCategory` names:
`Citizen`, `Bicycle`, `Forestry`, `Farming`, `Ore`, `Oil`, `Fishing`, `IndustryGeneric`, `IndustryPlayer`, `Police`,
`Prison`, `FireSafety`, `Disaster`, `Healthcare`, `Deathcare`, `Garbage`, `WasteTransfer`, `Maintenance`,
`PostalService`, `BankService`, `TransportBus`, `TransportIntercityBus`, `TransportTrolleyBus`, `TransportTaxi`,
`TransportMetro`, `TransportTram`, `TransportMonorail`, `TransportCableCar`, `CargoTrain`, `TransportTrain`,
`CargoShip`, `TransportShip`, `CargoFerry`, `TransportFerry`, `CargoPlane`, `TransportPlane`, `CargoHelicopter`,
`TransportHelicopter`, `TransportBlimp`, `LocalAirTraffic`, `TransportTours`, `RaceDayCars`, `RaceDayBicycles`,
`Monument`, `Natural`.

RVM's extra categories don't exist in AVO, so they go in as vehicle-type lines:

| RVM category | Line in the file |
|---|---|
| `Rocket` | `category="Monument" vehicleType="Rocket"` |
| `Balloon` | `category="TransportTours" vehicleType="Balloon"` and `category="Citizen" vehicleType="Balloon"` |
| `Meteor` | `category="Natural" vehicleType="Meteor"` and `category="Natural" vehicleType="Vortex"` |

## What AVO does with the file

- **Takes your values 1:1.** AVO does not adjust them; for example, braking below acceleration stays as written.
  Workshop assets of a category get the values too.
- **Writes only the values in the file.** Capacity, colours, spawn settings and other AVO options are not touched.
- **Covers every vehicle of a category,** including trailers, as long as no more specific line overrides it.
- **Asks first and saves the result:** AVO confirms with the player before writing and saves the result as the current
  configuration (slot 1).
- **"Reset" / "Reset all"** in AVO restore the game's values, not the imported ones. The player can import again at
  any time.
- **Remembers the import:** AVO stores the imported `presetRevision` and `generated`. If `presetRevision` is missing or
  not a whole number, the import still works; there is just no "new presets" hint.
- **Skips invalid lines and logs them:** unknown category or vehicle type, a number that can't be read, a value out of
  range, or an unknown element. The import continues, and the result message says how many lines were skipped.
- **Refuses the whole file** if the XML is broken, the root element is not `AvoPresets`, or `formatVersion` is higher
  than 1.

## Optional: a button in RVM that opens AVO's preset window

AVO 1.10 also has a small public API, so RVM can offer a button that takes the player straight to the preset row in
AVO. It is described in a separate issue, together with a ready-made helper and instructions for an AI assistant.

## Attachments

- **`AVO_Presets.xml`:** RVM 1.2.2's current presets in this format, 1:1 (one line per category, only the fields your
  masks write, plus the vehicle-type lines above). It is ready to use; please check `generated` and `author`.
- **`RVM-AI-PROMPT-preset-file.md`:** a prompt for an AI assistant. Together with RVM's source code, it creates and
  maintains the file from `GetPreset` / `GetMask`.

## Status

- **AVO side:** the import is built in the AVO 1.10 development version and will ship with AVO 1.10.
- **Format:** version 1. If you need a different file name, another field or another lookup key, please say so here,
  and we'll adjust it before release.

Thanks, and best regards,
Tim (AVO)
