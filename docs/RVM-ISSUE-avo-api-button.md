**Title:** Optional: a button in RVM that opens AVO's preset window (AVO 1.10 API)

Hi Ra6mt,

this is a follow-up to the issue about `AVO_Presets.xml`. AVO 1.10 has a small public API, so RVM can offer a button
such as "Load presets in Advanced Vehicle Options", ideally in RVM's own in-game window (or in its mod options). One
click takes the player straight to the place in AVO where RVM's presets are loaded. This is optional; the preset file
works without it.

## What the button does (player's view)

1. In a loaded city, the player clicks the button in RVM's window.
2. AVO's window opens in front of RVM's window, with "Import / Export" on top and the "Realistic Vehicle Motion" entry
   highlighted. RVM's window stays open.
3. The player clicks "Load" there and confirms. AVO reports how many vehicles got the presets.
4. After OK, AVO closes completely, and the player is back in RVM's window.

**If the button is in RVM's mod options instead:**
- AVO closes the game's options and pause menu first.
- After loading and OK, AVO opens them again, so the player is back in RVM's options.

**If the player closes AVO without loading** ("Close"), AVO stays open as a normal AVO window.

The button itself never loads anything; the player always decides in AVO.

## The API

Public static class `AdvancedVehicleOptionsUID.ExternalApi` in AVO 1.10.0 and newer:

| Member | Meaning |
|---|---|
| `const int Version = 1` | API version |
| `bool IsAvailable()` | AVO is enabled and a city is loaded |
| `bool OpenPresetWindow(string modPath)` | Opens AVO's window in front, with "Import / Export" on top. `modPath` is the caller's own mod folder: AVO highlights that mod's entry and names the caller in its log. Closes the game's options and pause menu if they are open (and reopens them after a load). Returns `false` when that isn't possible (main menu, AVO missing or older than 1.10.0) |
| `bool OpenPresetWindow()` | Same without a caller (first preset entry highlighted) |

## How to add it to RVM

Everything you need is in the attached `AVO-RvmProbe.zip`:

- **`BUILD_AI.md`:** step-by-step instructions written for an AI coding assistant. Give it this file together with
  `AvoLink.cs`, `RvmProbeMod.cs` and RVM's source. It covers the task, the steps, the rules and a test.
- **`source/AvoLink.cs`:** a ready-made helper with `AvoLink.IsAvailable()` and `AvoLink.OpenPresetWindow()`. It finds
  RVM's own mod folder and passes it to AVO, so AVO knows who called – if several mods ship presets, each gets its own
  entry and RVM's is the highlighted one. It is
  public domain (CC0): use it however you like, with no copyright, no notice and no conditions. Just change the
  namespace.
- **`source/RvmProbeMod.cs`:** an example with a button, a status hint and a text link in the mod options.
- **`mod/AVO-RvmProbe.dll`:** the compiled test mod, if you want to try the API in game before adding it to RVM.

## Rules

- **RVM's window must not be modal,** otherwise it blocks AVO's window behind it.
- **Reflection only:** no reference to AVO's DLL. `AvoLink` calls the API through the game's `PluginManager`, so RVM
  keeps working without AVO.
- **Load nothing yourself:** the only call is `OpenPresetWindow()`.
- **Keep the button clickable:** show a short hint when `OpenPresetWindow()` returns `false`, e.g. "Advanced Vehicle
  Options 1.10.0+ is not active, or no city is loaded." Don't grey the button out based on `IsAvailable()`: the mod
  load order decides when AVO is ready, so an early check can show the wrong state.
- **Calls only on click,** never every frame.
- **Exceptions:** catch them around the call (`AvoLink` already does).
- **No Harmony patches on AVO** are needed or wanted.

## Test

1. Main menu: click the button (in the options). Expected: the hint appears, nothing else happens.
2. In a loaded city, click the button in RVM's window. Expected: RVM's window stays open, and AVO's window opens in front
   with "Import / Export" on top and the "Realistic Vehicle Motion" entry highlighted in blue.
3. Click "Load" there and confirm, then OK. Expected: AVO reports how many vehicles got the presets, closes, and you
   are back in RVM's window.
4. Same from the mod options (Esc → Options → RVM). Expected: options and pause menu close, AVO opens; after loading
   and OK, the options open again.
5. Open AVO with the button and close it with "Close" without loading. Expected: AVO stays open as a normal window.

## Status

- **AVO side:** the API is built and tested in game in the AVO 1.10 development version and will ship with AVO 1.10.
- **Versioning:** the class and method names stay stable; if the API ever changes, `Version` goes up.

Thanks, and best regards,
Tim (AVO)
