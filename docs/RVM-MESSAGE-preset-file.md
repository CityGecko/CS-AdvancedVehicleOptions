**Subject:** Idea: ship your vehicle presets as a file that AVO can import

Hi Ra6mt,

here's an idea that would let RVM and AVO work together without either mod touching the other's code.

**The idea**
- **You** keep full control of your vehicle presets and tune them whenever you like.
- **RVM ships them as a small data file** in its Workshop folder, next to the DLL. When you update the mod on the
  Workshop, the file updates with it.
- **AVO 1.10 gets an import button**, e.g. "Load presets from Realistic Vehicle Motion". If RVM is subscribed and
  enabled, AVO finds the file and offers it. When the player confirms, AVO writes your values into the vehicles.
- **After that, AVO manages the values** as usual: players can adjust them per vehicle, save them in slots and reset
  them to vanilla. RVM then only needs to read the vehicle values (`VehicleInfo.m_maxSpeed` etc.). It doesn't have to
  write them, and there is no conflict about who sets them.

**What we need from you**
- **One file** named `AVO_Presets.xml`, in the root of your mod folder (the folder with your DLL).
- **AVO finds the file through the game's plugin manager**, so it works wherever the mod is installed (Workshop or
  local) and only while RVM is enabled. No fixed paths needed.

**Format** (plain XML, game units as in `VehicleInfo`; speed × 6.25 = km/h):

```xml
<?xml version="1.0" encoding="utf-8"?>
<AvoPresets formatVersion="1" source="Realistic Vehicle Motion" sourceVersion="1.2.2" presetRevision="1" generated="2026-12-01 14:30" author="Ra6mt">
  <!-- one line per category; vehicleType is optional (missing = all types in that category) -->
  <Preset category="TransportBus" maxSpeed="20" acceleration="0.5" braking="0.6" turning="0.15" />
  <Preset category="Police" vehicleType="Car" maxSpeed="24" acceleration="0.7" braking="0.8" />
  <Preset category="Police" vehicleType="Helicopter" maxSpeed="30" />
  <!-- optional: values for one specific vehicle (prefab name), these win over the category line -->
  <Vehicle name="mp10_Bullet Train Engine" maxSpeed="36" />
</AvoPresets>
```

Rules:
- **`category`** uses AVO's category names. They are the same names you already use in RVM: `Citizen`, `Bicycle`,
  `Forestry`, `Farming`, `Ore`, `Oil`, `Fishing`, `IndustryGeneric`, `IndustryPlayer`, `Police`, `Prison`,
  `FireSafety`, `Disaster`, `Healthcare`, `Deathcare`, `Garbage`, `WasteTransfer`, `Maintenance`, `PostalService`,
  `BankService`, `TransportBus`, `TransportIntercityBus`, `TransportTrolleyBus`, `TransportTaxi`, `TransportMetro`,
  `TransportTram`, `TransportMonorail`, `TransportCableCar`, `CargoTrain`, `TransportTrain`, `CargoShip`,
  `TransportShip`, `CargoFerry`, `TransportFerry`, `CargoPlane`, `TransportPlane`, `CargoHelicopter`,
  `TransportHelicopter`, `TransportBlimp`, `LocalAirTraffic`, `TransportTours`, `RaceDayCars`, `RaceDayBicycles`,
  `Monument`, `Natural`.
- **`vehicleType`** is optional. It uses the `VehicleInfo.VehicleType` names (`Car`, `Helicopter`, `Ship`, `Train`,
  `Plane`, `Balloon`, `Rocket`, …). With it, a police helicopter can get different values than a police car.
- **Values:** all attributes are optional. Any of `maxSpeed`, `acceleration`, `braking`, `turning`, `springs`,
  `dampers`, `leanMultiplier`, `nodMultiplier` can be given. A value you leave out is not touched, and a category you
  leave out is not touched either.
- **What AVO doesn't change:** capacity, colours, spawn settings and other AVO options stay as they are. AVO asks the
  player before importing.
- **`formatVersion`:** please keep it at `1`. If we ever change the format, we'll raise it and stay compatible with 1.
- **`sourceVersion`:** your RVM version. AVO shows it in the import dialog, so players can see which preset version
  they load.

**Starting point**
I've attached `AVO_Presets.xml` with your current 1.2.2 presets, 1:1 in this format: one line per category, the fields
your masks write, no vehicle-type split. You can drop it into your mod folder as is, or adjust it first. For example,
add `vehicleType="Helicopter"` lines so helicopters don't get the road emergency values.

I've also attached a ready-made prompt for your AI assistant (`RVM-AI-PROMPT-preset-file.md`). Give it to the
assistant together with your source code, and it can create and maintain the file from `GetPreset` / `GetMask`.

Let me know what you think. If you'd like a different file name or another field, just say so; it's easy to adjust
before AVO 1.10 is released.

Best regards,
Tim (AVO)
