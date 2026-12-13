## Note on AI assistance
Since version 1.9.14, parts of the code were developed with the help of an AI coding assistant (Claude Code by Anthropic). All changes were reviewed and tested in-game by the maintainer, who decides what is included in a release. Commits with AI contributions are marked with a `Co-Authored-By: Claude` line.

# CS-AdvancedVehicleOptions 1.11.0
Trucks can deliver for another industry, plus a filter for the vehicle list. Compatible with Cities: Skylines 1.21.2-f5. Settings, vehicle configuration files and savegames from 1.10.0 are kept; a city saved with 1.11.0 still loads in 1.10.0 (the trucks then deliver for their own industry again).
Thanks to Wakamiya Eve for the revised Chinese (Simplified) translation.

**Trucks for another industry**
* Some Workshop trucks were set up by their creator for the wrong industry, e.g. a goods truck that delivers for farming. Switch on "Allow assigning trucks to another industry" in the mod options (General - Behavior), then click the symbol in the truck's options and choose the industry: Industry - Generic, Farming, Forestry, Ore or Oil, and with the Industries DLC Animal Products and Luxury Products.
* Its trailers follow, the vehicle list moves with the truck, and the choice is saved with the city. If the asset creator changes the asset's own industry later, AVO drops the assignment.
* AVO asks before the last truck of an industry is moved away.
* "Default Values", "Reset Category" and "Reset All" return reassigned trucks and the stand size of planes only when you tick the box in the question (off by default).
* Switching the option off only hides the symbol; assignments stay active.
* "Large Vehicle" (No Big Truck) is shown for all industry trucks, not only for generic industry.

**Vehicle list**
* Filter button next to the category: All, Vanilla, Workshop, Workshop: on, Workshop: off. Trailers follow their engine. Selecting a hidden vehicle (e.g. with the AVO button in a vehicle info panel) switches the filter back to All; resetting with a filter on mentions that hidden vehicles are reset too.
* The category list has a scrollbar.
* The search (X) is aligned with the text.

**Trailers**
* "Synchronize Engine with Trailer" also for buses, trolleybuses, trams, metros and monorails, not only for trains.
* While the synchronization is remembered, the driving values of the trailers are locked and a yellow hint says so.

**Smaller changes**
* "Remove Driving" and "Remove Parked" show the number of vehicles in the city in their tooltip.
* Save slots: "Rename" is only enabled when the name was changed.
* Mod Compatibility tab: each supported mod has a link to its Workshop page (opens Steam, otherwise the browser). Improved Public Transport has one link per version (IPT2, IPT3, IPT4). New line for Additional Freight Transporters.
* The AVO window title shows the mod version without the game patch (the mod list keeps it).
* Clean-up: unused code and texts removed.

**Translations**
* All new texts in all 23 languages (machine translated except English, German and Chinese (Simplified) - corrections are welcome on Crowdin).

AI Disclaimer: With release of Advanced Vehicle Options 1.11.0, parts of this mod have been co-authored by Anthropic Claude. All commits are reviewed, confirmed and tested by myself on my own machine/in my local environment.

# CS-AdvancedVehicleOptions 1.10.0
A new AVO window and new ways to manage your vehicle settings. Compatible with Cities: Skylines 1.21.2-f5. Settings, vehicle configuration files and savegame data from 1.9.x are kept.
Thanks to Algernon for AlgernonCommons (MIT), on which the new window is built.

**New window**
* The options are arranged in groups (Driving, Capacity, Colors, Spawning & Compatibility) with more room; long texts wrap instead of being cut off.
* Category and search have their own rows, so long category names fit in every language. The window remembers its position and is placed correctly on wide screens (21:9).
* Keyboard: arrow keys select a vehicle, Space switches spawning on or off, Escape closes the window. In the search: Escape clears it, Enter moves to the list, (X) clears it.
* Hint when the vehicle list is empty, with "Clear search" and the number of matches in other categories.
* Trailers are listed right below their engine, indented with a connecting line (can be switched off in the mod options). A warning sign marks a trailer whose driving values differ from its engine after a change (tooltip and options area name the differing values).
* Option "Order of categories": AVO standard or alphabetical in your language.
* Warning sign at the category for categories without an enabled vehicle and for emptied vehicle classes.
* Status line in the preview: vehicle found with its speed and the speed limit (doubled on an emergency run), stopped or parked; vehicles outside the city area are mentioned.
* AVO button in the game's vehicle info panels: opens AVO with exactly this vehicle.
* A change of language takes effect immediately, without a restart. Trailers are named in your language, e.g. "(Trailer)".
* Buttons grow with their text in long translations; the text only gets smaller if a row is full.

**Import / Export: save slots and presets**
* One button "Import / Export" opens the save slots: slot 1 "Standard" (used by the game and the autosave, as before) and four named slots to load, save, rename and delete. "Open folder" shows the files, e.g. to share a configuration.
* Realistic values: built-in AVO presets with two difficulties. Moderate gives road vehicles a realistic maximum speed only; high also changes acceleration, braking and turning, which lowers the traffic flow. Rail, ships and planes get realistic values in both. Workshop assets are only slowed down, never sped up. Can be limited to the current category.
* Presets provided by other mods: a mod can ship an "AVO_Presets.xml" next to its dll (first: Realistic Vehicle Motion). It appears as its own entry with version, date and author, and is only loaded on your click. A newer revision is pointed out.
* Mod API for other mods: they can open the save slot window with their own entry highlighted (AdvancedVehicleOptionsUID.ExternalApi).
* "Remove Driving" and "Remove Parked" ask first and show how many vehicles are affected (can be switched off in the mod options); "Default Values" asks if the vehicle has changed values.
* The button "Reset ..." asks whether to reset all vehicles or only the current category ("Reset Category", greyed out under "All Vehicles"), and with autosave on it now also overwrites slot 1, like every other change - the old values no longer come back with the next start.

**Mod options**
* Three tabs: General, Mod Compatibility and Utilities. The Mod Compatibility tab shows which supported mods are active (Improved Public Transport, Transport Lines Manager, No Big Truck, Realistic Vehicle Motion); options for inactive mods are hidden without leaving a gap.
* Window "What's new" once after an update, with the game version and the build date.

**Fixes**
* The info button next to the capacity field opens the user guide (it did nothing before).
* Synchronized trailers: the last change of the engine is now also saved for its trailers in the vehicle configuration file.
* Clicking into the maximum speed field without changing the number no longer alters the exact speed by rounding.
* Improved Public Transport 3 and 4 are recognized like Improved Public Transport 2 (warning colours). Improved Public Transport Essentials is shown as active; it does not change vehicle values, so there are no warnings.
* Removed: support for Vehicle Color Expander (no longer in the Workshop) and Asset Color Expander (last updated in 2021). AVO always shows its colour fields now.
* Trailers of trucks, trains and other vehicles no longer show their own "Allow this vehicle to spawn" - they spawn with their engine, as noted now. Passenger trains get an info button: local trains are chosen per line (opens the Transport Line Overview), intercity trains use the spawn setting.

**No Big Truck**
* "Large Vehicle" is available for all delivery vehicles (Industry - Generic), not only for those with a trailer.
* Notice in the main menu when the original No Big Truck is used instead of No Big Truck Revisited, with a button to its Workshop page and "Don't show again".

**Translations**
* All new texts are available in all 23 languages (machine translated except English and German - corrections are welcome on Crowdin).
* The language files use the AlgernonCommons format (en-EN.csv). A language chosen in 1.9.x is kept.

AI Disclaimer: With release of Advanced Vehicle Options 1.10.0, parts of this mod have been co-authored by Anthropic Claude. All commits are reviewed, confirmed and tested by myself on my own machine/in my local environment.

# CS-AdvancedVehicleOptions 1.9.16
Compatible with Cities: Skylines 1.21.2-f5 and the DLC "Mansions & Manors" (its new cars appear under "Citizen - Cars").
Thanks to xingweixie for the detailed analysis and fixes in pull request #48, to roberto-naharro for the analysis in issue #49, and to Algernon, T1a2l and Will for testing.
* New languages: English (UK), Danish, Finnish, Hungarian, Indonesian, Romanian, Thai, Ukrainian, Vietnamese and Chinese (Traditional) - AVO now has 23 languages. The new ones are machine translated; corrections are welcome on Crowdin.
* No Big Truck: AVO now also recognises No Big Truck Revisited and local copies of No Big Truck, and the option "No Big Trucks: Classify Generic Industry vehicles as Large Vehicle" is no longer greyed out while No Big Truck is active.
* Only real bicycles are listed under "Citizen - Bicycle". A car with a High Residential vehicle class (e.g. an asset) is now listed under "Citizen - Cars".
* The AVO window and the AVO message windows are centred correctly on ultrawide screens (21:9, 32:9) and with UI scaling.
* Fixed the load check "validate services": it tested the DLC of the wrong category, so empty categories could be reported wrongly or missed when some DLCs are not active.
* Fixed an error in the log every time the language was changed in the AVO mod options.
* Translations: completed texts that were only partly translated, and the Portuguese language name.
* Fixed the "NullReferenceException" some players got after disabling vehicles such as the "Personal Electric Transport Ride": when all vehicles of a vehicle class (e.g. all electric cars) are disabled, tourists arriving by car could crash the game's vehicle selection. AVO now catches this case, the tourist simply travels without a car, and the log explains the reason.
* New question when you disable the last vehicle of a vehicle class (e.g. the last electric car), even if the AVO category still has other vehicles: it names the affected vehicles and lets you keep the vehicle enabled. The same text is shown for such classes when a game is loaded (option "validate services"), and they are always listed in the log. See the wiki FAQ "Last vehicle of its kind - vehicle classes".
* Fixed changing the capacity of public transport vehicles (issue #49): vehicles without seats (e.g. created while the game's citizen unit pool was full) now get their seats instead of leaking them, vehicles that are not on the road yet are updated as well, and a full unit pool is now reported in the log instead of failing silently.
* The AVO hotkey and the toolbar button now always agree whether the AVO panel is open.
* Vehicle colours set in AVO work again for passenger trains (and metros) that are not on a player line, e.g. trains of outside connections. Trains on your own lines keep their line colour; trains whose colours were not changed in AVO look as before. Not active together with Vehicle Color Expander / Asset Color Expander.
* New message windows in the AVO style for Import, Export, Reset and the vehicle class warning: longer texts can be scrolled, and Import/Export messages offer a "Copy text" button (e.g. for the path of the configuration file).
* Fixed the hotkey not opening AVO while "Hide the In-Game toolbar button" is enabled - the option now only hides the toolbar button, as described in its tooltip.
* Fixed the confirmation text of the Import dialog (it showed the category selection tooltip), translated into all supported languages.
* Fixed vehicle colours changing slightly (by one step per colour channel) after export/import, and the preview showing the wrong colour after typing a hex value.
* Fixed leftovers when the AVO panel is rebuilt (e.g. when toggling "Hide GUI button"): the toolbar integration is now fully cleaned up, so no duplicate tabs or hidden placeholder panels pile up anymore.
* The AVO hotkey (default Shift+Alt+O) is now checked on the game's main thread and also works while the game is paused.
* If the AVO data stored in a savegame cannot be read (e.g. two copies of AVO enabled at the same time), AVO now logs a clear message and continues with default values instead of raising an error on every load.
* Build: the project now builds with any current .NET SDK without installing the .NET Framework 3.5 targeting pack.

AI Disclaimer: With release of Advanced Vehicle Options 1.9.16, parts of this mod have been co-authored by Anthropic Claude. All commits are reviewed, confirmed and tested by myself on my own machine/in my local environment.

# CS-AdvancedVehicleOptions 1.9.15
* Fixed an issue where district and campus policies (e.g. at universities) could no longer be selected while AVO was active.
* Fixed the position of the AVO button in the main toolbar: it now always stays at the end, so the game's own toolbar tabs are no longer shifted.

# CS-AdvancedVehicleOptions 1.9.14
* Updated the translation framework created by Algernon to recent version, which fixed an issue with the automated language detection. This will resolve an issue, where the "use game language" selection delivered back invalid values and not properly loading the existing language file.
* Updated all language files, so they are compatible with the updated translation framework.
* Added logic to translate the Mod Option panel once a new language is selected inside the Mod Option panel.
* Fixed a bug, which did not translate the vehicle names when changing the language of the game (to do: change the language of AVO on-the-fly, when user changes language during a session).
* Fixed a locale language issue with the value fields, which prevented to us dot or comma as decimal, depending on your country settings.

# CS-AdvancedVehicleOptions 1.9.13.2
* Enhanced Harmony patch to allow changes during Race Events for race cars and bicycles
* Adressed a reported validation issue raised by Speedy
* Updated entries Chinese language translation contributed by Wakamiya Eve.

# CS-AdvancedVehicleOptions 1.9.13.1
* Fixed/adding ability to take over the Race Cars and Bicycles properties properly - thanks again to t1a2l.
* Change of asset properties - Race Cars and Race Bicycles have bogus properties, AVO intially corrects them now. Values can be any time overriden. If 125 km/h is entered for Race Cars, the value will be corrected again. No such effect on the Bicycles.
* Fixed the Russion Language File not showing due to wrong "en" entry in the language file
* Small wording change in Chinese Language file contributed by Wakamiya Eve.

Please note:
Racedays DLC: the race vehicles do good around 100 km/h, but above they will act weird. The standard value is 125 km/h. Due to this, AVO will set them automatically to the data, which are usually used in the race. This is a speed of 75 km/h. You can override this value, but the high you go, the more crazy the vehicles will drive. If you use 125 km/h, AVO will set the speed back to 75 km/h. The Race Bicycles are now doing 50 km/h instead like the City Bikes around 31 km/h. You can change to any speed, the faster the worse they act. Any change will be only applied, if a new event is started. You cannot change speed during an ongoing race event. This is due to game design.
 
# CS-AdvancedVehicleOptions 1.9.13
Tested & Updated for Raceday DLC - special thanks to t1a2l for enabling the Raceday functionality
* Fix added for missing DLCs: If you do not own a specific DLC, the category will now longer show in AVO, so no more empty lists and lockups.
* Added categories to support the Raceday DLC. For convenience reasons, the Race Bicycles have a separate category next to the Racecars and Parade vehicles.
* Added Harmony support as some code lines were requiring functionality of the Harmony lib. AVO flags this now as requirement. (however, I assume most users have already some mod which uses Harmony, so potentially no impact)
* Added the native support for the freight barge, freight helicopter and prison helicopter mod by T1a2l.
* Integrated the XML Bulk Editor created by Testicle some weeks ago. Cick to the mod option panel and check the corresponding section to start the XML editor from the mod. The required HTML file is included in the mod distribution via workshop.
* Updated all language translation files as best as I could using ChatGPT. All supplied language files are now completely translated. If you see something which reads weird or is wrong, please update in Crowdln or report with correct wording in the language comment section.

# CS-AdvancedVehicleOptions 1.9.12
Tested & Updated for Hotel&Resorts DLC
* Fixed - Fix for freezing the game at startup (no longer modal windows, when having a window prompt - especially upon start, when the mod informed user, that a specific service does not have a vehicle assigned)
* Fixed - Hotkey was not remembered, now it is
* Change - Importing the configuration will ask now for confirmation

# CS-AdvancedVehicleOptions 1.9.11
Tested & Updated for Hubs&Transports DLC
* Fixed - Minor code fix, e.g. trailer information for public transport is now shown correct, all special capacities have now an indicator*
* Change - Added a notification for vehicles, when it will be required to set the service building vehicle selector to "Random" with linking to the Wiki instructions
* New Italian translation is now available

# CS-AdvancedVehicleOptions 1.9.10
Tested & updated for Financial Districts DLC
* New - New Section for Bank Service / Cash Delivery Van vehicles

# CS-AdvancedVehicleOptions 1.9.9
Service Release only, no new features, tested & updated for Roads & Vehicles DLC
* Bug Fix for Modal Windows supplied by MacSergey

# CS-AdvancedVehicleOptions 1.9.8
* New - Stand Size selection for passenger planes. All passenger planes can now be re-configured to use Small/Medium/Large stands. Be patient, it will take several minutes until the change is applied, as the setting will be active only for new spawned planes. Existing planes in transit will use the already calculated travel path and will ignore the change. At one point in time re-configured planes will dock to the selected stands. Non Airport-DLC users will not see this option. The selection can be reverted anytime to Default value, settings will be stored in the vehicle config.xml and savegame. Note: Service Vehicle Selector (SVS2) will not show the Passenger Planes in the new selected Stand Type sizes.
* New - Engine/Trailer synchronization for trains. Trains and theirs trailers can now be synchronized when data options are changed on the engine. Data values supported: Speed, Acceleration, Braking, Turning, Springs, Dampers, Lean and Nod. Choose in Mod Options, if AVO shall remember the setting or if it is one-time change only. Engine/trailer sync is done, as long the checkbox in the mainwindow is ticked.
* Change - New logic to sort trucks/busses/service vehicles and their trailers. C:S has not supported bus trailers upto Airport-DLC. Asset Creators used truck trailer templates, with result that AVO sorts e.g. a bus vehicle to the "Bus" section and the bus trailer to "Industrial Farming" - as the bus trailer template was a "farming trailer". To overcome AVO had a comprehenive list in the past checking SteamIDs. This list is removed and AVO now sorts the trailer depending on the engine classification (eg. Public transport Bus or Fire Service). This will make all vehicle trailers sort 100% correct along with the engine vehicle. Works for all road vehicles.

# CS-AdvancedVehicleOptions 1.9.7
* Fixed - More Vehicle compatibility issue which leads to a simulation freeze by infinite loop
* New - Support for Airports DLCs new Aircraft types
* New - Aircrafts will show the required parking stand type
* New - Hotkey for GUI (ALT+SHIFT+O)
* New - Autosave for Vehicle data to XML (save to XML on each change in any data field), added button in Mod Options
* New - Added button in the Mod Options for easy access to AVO config files (vehicles, settings)
* New - Multilanguage support with algernon's Translation Framework with support for Crowdin (EN and DE language available) 
* Change - New configuration settings file (XML format, new storage path)
* Change - Renamed vehicle settings file 
* Change - Tooltips and label descriptions overhaul

# CS-AdvancedVehicleOptions 1.9.6
* Fixed - incorporated bug fixes by Kryzchu124

# CS-AdvancedVehicleOptions 1.9.5
* Updated Bus Trailer List with +80 more vehicles
* Compability towards NoBigTuck Beta testing (looks for Steam ID)

# CS-AdvancedVehicleOptions 1.9.4

Passenger Helicopter Fix:
The Passenger Helicopter accepts again changes to the passenger capacity (was "read only" before)

# CS-AdvancedVehicleOptions 1.9.3

Vehicle Configuration:
* New - Button for Reset full configuration / all customized settings.
* Enhanced - Export now reports back, where the configuration file is located.
* Fixed - Savegames created with older versions of AVO will no longer fail with error message when loading the vehicle configuration

Vehicle Settings
* Changed - Section for Configuration now called "Actions for Vehicle Configuration".
* Changed - Section "Remove Vehicles" now called "Actions For + Vehicle Type".
* Changed - "Restore Default" is now "Default Values" for a vehicle type. Moved down to Remove Driving & Parked section.
* Changed - Capacity description label will be adapted to what kind of vehicle it is, eg. Public transport will show Passenger while Industry shows Cargo and Postal Service reflects Mail.
* New - Option for display speed units Miles per Hour or Kilometer per Hour.
* Fixed - Full support for Fishing Industry.
* Enhanced - Support for enhanced vehicle properties (eg. pumping rate, travel distance, criminal rate, fishing rate and more).
* Changed - AVO will no longer allow to disable "Bus trailers" from the trailer itself. Reason for that is that the bus trailer is a re-assigned industrial vehicle. However, disabling the main vehicle will disable also the trailer.

Vehicle Locator & Remover
* Enhanced - When pressing SHIFT on the location tag, AVO will directly zoom to the next available vehicle. If SHIFT is not pressed, it will only center to the next available vehicle.
* New - Remove the previously located vehicle.

Mod Compatibility
* Change - AVO will no longer block setting changes, if Improved Public Transport or Transport Lines Manager are present. Instead it will color shared fields in red to warn the user, that this may result in compatibility issues.
* Change - Settings for warnings (triggered by Improved Public Transport and Transport Lines Manager) activate/deactivate the red color coding in shared data fields.
* Removed - Checkbox Options for Improved Public Transport and Transport Lines Manager have been removed.

Vehicle Spawning
* New - Button for accessing directly the Cities Skylines Transport Line Overview panel instead informing the user that "Spawning is controlled by Cities Skylines, IPT or TLM". User can now directly open the Line Overview and change the desired vehicle.
* New - Small help button sending the user to a new section for Spawning Explanation.

Mod Option Panel
* Changed - Compatibility settings in the Mod Option Panel will be only displayed, if the related mod is installed and active (Vehicle Color Extender, IsBigVehicle).

Experimental Mod Support
* New - Mod support NoBigTruck created by MacSergey using the "IsLargeVehicle" flag. You need the mod NoBigTruck installed to make this work. If a vehicle is flagged as "Large Vehicle" the IsBigTruck mod should not send this vehicle to small buildings. Please contact MacSergey for any issues, AVO only sets the flag. Subscribe to the NoBigTruck mod [here](https://steamcommunity.com/sharedfiles/filedetails/?id=2069057130).

Trailer Reference List
* References updated 

# CS-AdvancedVehicleOptions 1.9.2

Change the Mod Option Panel
- Compatibility : If TLM is present and active, disable some vehicle parameters; can be turned off, default setting: ON
- Compatibility : If IPT is present and active, disable some vehicle parameters; can be turned off, default setting: ON

Note: Disabling the option will make the values for editing available, however, the Spawn Control for Bus, Trolley Bus, Metro, Tram and Monorail is still under control of the game, TLM or IPT. The vehicles must be configured in the respective transport line managers.

Lean Modifier and Nod Mulltiplier are not saved if zero or negative value. Now remembers and loads values properly (eg. for trains or helicopters).

Trolley Bus to show next to Bus and Intercity Bus

# CS-AdvancedVehicleOptions 1.9.1
This version is 1.9.1, tested in a limited environment only. Adds compatibility patches to the game (vehicle spawning), ITP/TLM (vehicle spawning, vehicle parameters), Vehicle Color Expander (coloring parameters).

Adds compatibility patches to the game (vehicle spawning), ITP/TLM (vehicle spawning, vehicle parameters), Vehicle Color Expander (coloring parameters).

Adds compatibility for game controlled vehicle spawning (Hide Spawn option for game controlled vehicles (eg bus); if vehicle spawning is controlled by game, the vehicle will always be turned on (even if it was disabled before)

New Options are visible in the Mod Option panel of Cities Skylines.
 - Game Balancing : Hide capacity value for vehicles without passenger/cargo capacity; can be turned off, default setting: ON
 - Compatibility : If Color Vehicle Expander is present and active, disable Coloring; cannot be turned off, default setting: ON
 - Compatibility : If TLM is present and active, disable some vehicle parameters; cannot be turned off, default setting: ON
 - Compatibility : If IPT is present and active, disable some vehicle parameters; cannot be turned off, default setting: ON

New Category for Intercity Bus

Support for categorizing properly Bus trailers. SteamID config file 09-Apr-2020 for 1.9.1.

Hiding GUI works again

Added Mod Option Panel links to Wiki and Log directory 

# CS-AdvancedVehicleOptions 1.9.0

This version is 1.9.0, tested in a limited environment only. Last changes include a new logo (yeah) und the change of the namespace for the mod. This should stop annyoing messages when user are still subscribed to the original one. 

- Issue on load: Still error messages when opening an existing savegame (one time only due to exception on loading values)
- Added new vehicle categories for new DLC Sunset Harbor
- Compatibility towards More Vehicles, no more cargo train issues

# CS-AdvancedVehicleOptions

This version is 1.8.7, incorporating airatin's updates and additional changes intended to make this mod compatible with More Vechicles by @dymanoid, most importantly using ```Array16<T>::m_buffer.Length``` instead of ```Array16<T>::m_size``` to iterate over the filled length of ```VehicleManager.instance.m_vehicles``` and ```VehicleManager.instance.m_parkedVehicles``` to circumvent the use of preset vehicle limits.

# Testing

I've seen a normal frequency of functional cargo trains in multiple cities of different sizes while using this version locally with More Vehicles and many other mods (to be updated), but please test further before incorporating into the workshop version.
