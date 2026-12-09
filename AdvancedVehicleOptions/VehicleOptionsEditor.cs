using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

using AdvancedVehicleOptionsUID.GUI;

namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// What happens when a vehicle value is changed in AVO's window: setting the prefab values,
    /// follow-up updates (transfer vehicles, capacity units, back engines, trailers), autosave/export
    /// and the question when the last vehicle of a class is disabled.
    /// Kept apart from the window (GUI/UIOptionPanel.cs) so the window only reads and shows values.
    /// </summary>
    internal static class VehicleOptionsEditor
    {
        /// <summary>Game speed units to km/h.</summary>
        internal const float MaxSpeedToKmhConversionFactor = 6.25f;

        /// <summary>km per mile.</summary>
        internal const float MphFactor = 1.609344f;

        // ---------------------------------------------------------------------------------------
        // Conversion / parsing
        // ---------------------------------------------------------------------------------------

        /// <summary>Max speed as shown in the window (km/h or mph, depending on the AVO setting).</summary>
        internal static int MaxSpeedForDisplay(VehicleOptions options)
        {
            if (!AdvancedVehicleOptions.SpeedUnitOption)
                return Mathf.RoundToInt(options.maxSpeed * MaxSpeedToKmhConversionFactor);

            return Mathf.RoundToInt((options.maxSpeed / MphFactor) * MaxSpeedToKmhConversionFactor);
        }

        /// <summary>
        /// A vehicle's current speed (game units, as VehicleInfo.m_maxSpeed) as text in the AVO unit, e.g. "87 km/h".
        /// </summary>
        internal static string SpeedText(float gameSpeed)
        {
            float kmh = gameSpeed * MaxSpeedToKmhConversionFactor;
            int value = Mathf.RoundToInt(AdvancedVehicleOptions.SpeedUnitOption ? kmh / MphFactor : kmh);
            return value + " " + Translations.Translate(SpeedUnitKey);
        }

        /// <summary>Translation key of the speed unit label (km/h or mph).</summary>
        internal static string SpeedUnitKey => AdvancedVehicleOptions.SpeedUnitOption ? "AVO_MOD_OP02" : "AVO_MOD_OP01";

        /// <summary>
        /// Parses a user-entered decimal number, accepting both '.' and ',' as the decimal separator
        /// regardless of the player's Windows regional settings (float.Parse alone only accepts
        /// whichever separator the current system culture expects, silently failing for the other).
        /// </summary>
        internal static bool TryParseUserFloat(string text, out float result)
        {
            return float.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        // ---------------------------------------------------------------------------------------
        // Driving values
        // ---------------------------------------------------------------------------------------

        /// <summary>Sets max speed from the value shown in the window (km/h or mph).</summary>
        internal static void SetMaxSpeedFromDisplay(VehicleOptions options, float displayValue, bool syncTrailers)
        {
            SetDrivingValue(options, o =>
            {
                if (!AdvancedVehicleOptions.SpeedUnitOption)
                    o.maxSpeed = displayValue / MaxSpeedToKmhConversionFactor;
                else
                    o.maxSpeed = (displayValue * MphFactor) / MaxSpeedToKmhConversionFactor;
            }, syncTrailers);
        }

        /// <summary>
        /// Sets one driving value (acceleration, braking, turning, springs, dampers, lean, nod),
        /// saves and, if wanted, copies the engine's driving values to its trailers.
        /// </summary>
        internal static void SetDrivingValue(VehicleOptions options, Action<VehicleOptions> setter, bool syncTrailers)
        {
            setter(options);
            // Trailers first: Save() writes the file and refreshes the "differs from its engine" markers
            if (syncTrailers) SyncTrailersToEngine(options);
            Save();
        }

        /// <summary>
        /// Copies the engine's driving values to all its trailers (see <see cref="TrailerSyncApplies"/>).
        /// </summary>
        internal static void SyncTrailersToEngine(VehicleOptions options)
        {
            if (TrailerSyncApplies(options.prefab))
            {
                {
                    for (uint i = 0; i < options.prefab.m_trailers.Length; i++)
                    {
                        VehicleInfo trailer = options.prefab.m_trailers[i].m_info;
                        if (trailer == null) continue;
                        trailer.m_maxSpeed = options.prefab.m_maxSpeed;
                        trailer.m_acceleration = options.prefab.m_acceleration;
                        trailer.m_braking = options.prefab.m_braking;
                        trailer.m_turning = options.prefab.m_turning;
                        trailer.m_springs = options.prefab.m_springs;
                        trailer.m_dampers = options.prefab.m_dampers;
                        trailer.m_leanMultiplier = options.prefab.m_leanMultiplier;
                        trailer.m_nodMultiplier = options.prefab.m_nodMultiplier;
                    }
                }
            }
        }

        /// <summary>Whether the "sync trailers" option applies to this vehicle.</summary>
        internal static bool CanSyncTrailers(VehicleOptions options)
        {
            return TrailerSyncApplies(options?.prefab);
        }

        /// <summary>
        /// One rule for the checkbox, the synchronization and the locked wagon values: an engine with trailers -
        /// passenger and cargo trains, and (1.11.0) trams, metros, monorails and buses / trolleybuses with trailers.
        /// Before 1.11.0 only trains were synchronized, although metros, trams and monorails showed the checkbox.
        /// </summary>
        internal static bool TrailerSyncApplies(VehicleInfo engine)
        {
            if (engine?.m_trailers == null || engine.m_trailers.Length == 0 || engine.m_class == null) return false;

            switch (engine.m_vehicleType)
            {
                case VehicleInfo.VehicleType.Train:
                    return IsTrailerSyncLevel(engine.m_class.m_level);
                case VehicleInfo.VehicleType.Tram:
                case VehicleInfo.VehicleType.Metro:
                case VehicleInfo.VehicleType.Monorail:
                case VehicleInfo.VehicleType.Trolleybus:   // own vehicle type, not Car
                    return true;
                case VehicleInfo.VehicleType.Car:
                    return engine.m_class.m_subService == ItemClass.SubService.PublicTransportBus
                        || engine.m_class.m_subService == ItemClass.SubService.PublicTransportTrolleybus;
                default:
                    return false;
            }
        }

        private static bool IsTrailerSyncLevel(ItemClass.Level level)
        {
            return level == ItemClass.Level.Level1 || level == ItemClass.Level.Level2 || level == ItemClass.Level.Level4;
        }

        /// <summary>Stores the state of the "sync trailers" checkbox, if AVO is set to remember it.</summary>
        internal static void SetSyncTrailersSetting(VehicleOptions options, bool state)
        {
            if (state)
            {
                SyncTrailersToEngine(options);
            }

            if (AdvancedVehicleOptions.RememberSyncTrailerSetting)
            {
                AdvancedVehicleOptions.LastSyncTrailerSetting = state;
                ModSettings.Save();
            }

            Save();
        }

        /// <summary>
        /// 1.11.0: wagon whose driving values follow its engine - the synchronization is remembered as on, and the wagon
        /// already has the engine's values. A change here would be overwritten with the next change of the engine.
        /// </summary>
        internal static bool FollowsEngine(VehicleOptions options)
        {
            if (!AdvancedVehicleOptions.RememberSyncTrailerSetting || !AdvancedVehicleOptions.LastSyncTrailerSetting) return false;

            VehicleInfo wagon = options?.prefab;
            VehicleInfo engine = options?.engineInfo;
            if (wagon == null || engine == null || engine == wagon) return false;
            if (!TrailerSyncApplies(engine)) return false;

            float[] wagonValues = DefaultOptions.CurrentDriving(wagon);
            float[] engineValues = DefaultOptions.CurrentDriving(engine);
            for (int i = 0; i < wagonValues.Length; i++)
            {
                if (Mathf.Abs(wagonValues[i] - engineValues[i]) > 0.001f) return false;
            }
            return true;
        }

        /// <summary>State the "sync trailers" checkbox starts with when a vehicle is shown.</summary>
        internal static bool InitialSyncTrailersSetting()
        {
            if (AdvancedVehicleOptions.RememberSyncTrailerSetting)
                return AdvancedVehicleOptions.LastSyncTrailerSetting;

            AdvancedVehicleOptions.LastSyncTrailerSetting = false;
            return false;
        }

        // ---------------------------------------------------------------------------------------
        // Capacity
        // ---------------------------------------------------------------------------------------

        internal static void SetCapacity(VehicleOptions options, int value)
        {
            options.capacity = value;
            QueueCapacityUpdate(options);
            Save();
        }

        internal static void SetSpecialCapacity(VehicleOptions options, int value)
        {
            options.specialcapacity = value;
            QueueCapacityUpdate(options);
            Save();
        }

        private static void QueueCapacityUpdate(VehicleOptions options)
        {
            VehicleInfo prefab = options.prefab;
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateCapacityUnits(prefab));
        }

        // ---------------------------------------------------------------------------------------
        // Colours
        // ---------------------------------------------------------------------------------------

        internal static void SetUseColorVariations(VehicleOptions options, bool state)
        {
            options.useColorVariations = state;
            Save();
        }

        internal static void SetColors(VehicleOptions options, Color color0, Color color1, Color color2, Color color3)
        {
            options.color0 = color0;
            options.color1 = color1;
            options.color2 = color2;
            options.color3 = color3;
            Save();
        }

        /// <summary>
        /// Sets the four colours from hex texts. Returns false (and changes nothing) if
        /// <paramref name="enteredText"/> is not a valid colour.
        /// </summary>
        internal static bool TrySetHexColors(VehicleOptions options, string enteredText, string hex0, string hex1, string hex2, string hex3)
        {
            if (enteredText != "000000" && new HexaColor(enteredText).ToString() == "000000")
                return false;

            options.color0 = new HexaColor(hex0);
            options.color1 = new HexaColor(hex1);
            options.color2 = new HexaColor(hex2);
            options.color3 = new HexaColor(hex3);
            Save();
            return true;
        }

        // ---------------------------------------------------------------------------------------
        // Spawning / engines / large vehicle
        // ---------------------------------------------------------------------------------------

        internal static void SetAddBackEngine(VehicleOptions options, bool state)
        {
            if (options.addBackEngine != state)
            {
                options.addBackEngine = state;
                VehicleInfo enginePrefab = options.prefab;
                SimulationManager.instance.AddAction(() => VehicleOptions.UpdateBackEngines(enginePrefab));
            }

            Save();
        }

        internal static void SetLargeVehicle(VehicleOptions options, bool state)
        {
            options.isLargeVehicle = state;
            Save();
        }

        /// <summary>
        /// Allows or forbids spawning. A trailer is switched together with its engine.
        /// When the last vehicle of its AVO category or of its game vehicle class is disabled, asks first
        /// and takes the change back on "No".
        /// </summary>
        /// <param name="options">The vehicle shown in the window.</param>
        /// <param name="state">New state.</param>
        /// <param name="enabledChanged">Called with the changed vehicle and its new state (also after taking it back).</param>
        internal static void SetEnabled(VehicleOptions options, bool state, Action<VehicleOptions, bool> enabledChanged)
        {
            VehicleOptions changed = options.isTrailer ? options.engine : options;

            if (changed != null && changed.enabled != state)
            {
                changed.enabled = state;
                VehicleOptions.UpdateTransfertVehicles();
                enabledChanged(changed, state);

                if (!state)
                {
                    string problem = BuildLastVehicleMessage(options, changed);
                    if (problem != null)
                    {
                        UIConfirmModal.ShowQuestion(Translations.Translate("AVO_MOD_OP55"), problem + "\n\n" + Translations.Translate("AVO_MOD_OP54"), yes =>
                        {
                            if (yes) return;   // "Yes": keep the vehicle disabled

                            changed.enabled = true;
                            VehicleOptions.UpdateTransfertVehicles();
                            enabledChanged(changed, true);
                            AdvancedVehicleOptions.ExportVehicleDataConfig(false);
                        }, warning: true);
                    }
                }
            }

            Save();
        }

        /// <summary>
        /// Text for disabling the last vehicle of an AVO category and/or of a game vehicle class, or null if neither.
        /// </summary>
        internal static string BuildLastVehicleMessage(VehicleOptions shown, VehicleOptions changed)
        {
            string message = null;

            if (!AdvancedVehicleOptions.CheckServiceValidity(shown.category))
            {
                message = UIMainPanel.categoryList[(int)shown.category + 1] + Translations.Translate("AVO_MOD_OP42");
            }

            // The AVO category may still have vehicles while the game's vehicle class of this vehicle is empty -
            // the game picks vehicles by class (Service / SubService / Level) and, for some services, vehicle type.
            ItemClass itemClass = changed.prefab?.m_class;
            if (itemClass != null && !VehicleClassCheck.HasUsableVehicle(itemClass, changed.prefab.m_vehicleType))
            {
                VehicleClassKey key = new VehicleClassKey(itemClass, changed.prefab.m_vehicleType);
                Logging.KeyMessage("vehicle class ", VehicleClassCheck.GetClassLabel(itemClass), " / ", key.vehicleType.ToString(), " has no enabled vehicle anymore");
                string classMessage = VehicleClassCheck.GetEmptyClassMessage(key);
                message = message == null ? classMessage : message + "\n\n" + classMessage;
            }

            return message;
        }

        // ---------------------------------------------------------------------------------------
        // Airport stand size (Airports DLC)
        // ---------------------------------------------------------------------------------------

        /// <summary>Whether the stand size selection applies to this vehicle.</summary>
        internal static bool HasStandSize(VehicleOptions options)
        {
            return AdvancedVehicleOptions.hasAirportDLC
                && options.prefab.m_vehicleType == VehicleInfo.VehicleType.Plane
                && options.prefab.m_class.m_level != ItemClass.Level.Level4
                && options.prefab.m_class.m_level != ItemClass.Level.Level5;
        }

        /// <summary>Index in the stand size dropdown for the vehicle's current class, or -1 if none matches.</summary>
        internal static int GetStandSizeIndex(VehicleOptions options)
        {
            switch (options.prefab.m_class.name)
            {
                case "Airplane Vehicle Small": return 0;
                case "Airplane Vehicle": return 1;
                case "Airplane Vehicle Large": return 2;
                case "Airplane Cargo Vehicle": return 3;
                default: return -1;
            }
        }

        private static readonly string[] StandSizeClasses = { "Airplane Vehicle Small", "Airplane Vehicle", "Airplane Vehicle Large" };

        /// <summary>Translation keys of the stand sizes, same order as <see cref="StandSizeClasses"/>.</summary>
        internal static readonly string[] StandSizeKeys = { "AVO_MOD_OP44", "AVO_MOD_OP45", "AVO_MOD_OP46" };

        /// <summary>
        /// Changes the airplane's item class to the chosen stand size. Returns false if the index is not a stand size.
        /// </summary>
        internal static bool SetStandSize(VehicleOptions options, int index)
        {
            bool changed = false;

            if (AdvancedVehicleOptions.hasAirportDLC)
            {
                Logging.Message("Current ItemClass: " + options.prefab.m_class.name);

                if (index >= 0 && index < StandSizeClasses.Length)
                {
                    string className = StandSizeClasses[index];
                    VehicleClassChange.SetClass(options.prefab, ItemClassCollection.FindClass(className));   // 1.11.0: remembered, undone for the next city
                    Logging.Message("Found the required template ItemClass: " + ItemClassCollection.FindClass(className));
                    VehicleOptions.UpdateTransfertVehicles();
                    changed = true;
                }

                Logging.Message("Active Airplane ItemClass: " + options.prefab.m_class.name + " for " + options.prefab.name + " on " + options.prefab.m_class.m_level);
            }

            Save();
            return changed;
        }

        // ---------------------------------------------------------------------------------------
        // Truck class (1.11.0)
        // ---------------------------------------------------------------------------------------

        /// <summary>Whether the truck class symbol is shown for this vehicle (option switched on, an industry truck).</summary>
        internal static bool HasTruckClass(VehicleOptions options)
        {
            return AdvancedVehicleOptions.AllowTruckClassChange && VehicleClassChange.IsTruck(options);
        }

        /// <summary>
        /// Entries of the truck class list: the class names (the truck's own class first if it is no target) and
        /// their shown names; the own class is marked "(Original)".
        /// </summary>
        internal static void GetTruckClassItems(VehicleOptions options, List<string> classNames, List<string> labels)
        {
            classNames.Clear();
            labels.Clear();

            string original = VehicleClassChange.GetOriginalName(options.prefab);
            string originalMark = " " + Translations.Translate("AVO_MOD_TC05");
            List<VehicleClassChange.Target> targets = VehicleClassChange.AvailableTargets();

            bool originalIsTarget = false;
            foreach (VehicleClassChange.Target target in targets)
                if (target.ClassName == original) originalIsTarget = true;

            if (!originalIsTarget)
            {
                classNames.Add(original);
                labels.Add(OriginalCategoryName(options) + originalMark);
            }

            foreach (VehicleClassChange.Target target in targets)
            {
                classNames.Add(target.ClassName);
                labels.Add(Translations.Translate(target.LabelKey) + (target.ClassName == original ? originalMark : string.Empty));
            }
        }

        /// <summary>
        /// Text of the check box in the "Default Values" question: truck back to its own industry, plane back to its
        /// own stand size; null if the vehicle has its own class.
        /// </summary>
        internal static string OwnClassCheckText(VehicleOptions options)
        {
            if (VehicleClassChange.IsReassigned(options))
                return string.Format(Translations.Translate("AVO_MOD_TC06"), OriginalCategoryName(options));

            if (VehicleClassChange.IsStandSizeChanged(options))
            {
                int index = Array.IndexOf(StandSizeClasses, VehicleClassChange.GetOriginalName(options.prefab));
                string size = index >= 0 ? Translations.Translate(StandSizeKeys[index]) : VehicleClassChange.GetOriginalName(options.prefab);
                return string.Format(Translations.Translate("AVO_MOD_TC08"), size);
            }

            return null;
        }

        /// <summary>Shown name of the truck's current class.</summary>
        internal static string TruckClassName(VehicleOptions options)
        {
            string current = options.prefab.m_class?.name;
            foreach (VehicleClassChange.Target target in VehicleClassChange.AvailableTargets())
                if (target.ClassName == current) return Translations.Translate(target.LabelKey);
            return CategoryName(options.category);
        }

        // Category of the truck's own class (its current category if it still has that class)
        private static string OriginalCategoryName(VehicleOptions options)
        {
            if (!VehicleClassChange.IsReassigned(options)) return CategoryName(options.category);

            // Same mapping as VehicleOptions.category for the industry classes (that getter must not be used with a
            // swapped class: it re-syncs the trailers' class)
            ItemClass original = VehicleClassChange.GetOriginal(options.prefab);
            if (original == null) return CategoryName(options.category);
            if (original.m_service == ItemClass.Service.PlayerIndustry) return CategoryName(VehicleOptions.Category.IndustryPlayer);
            switch (original.m_subService)
            {
                case ItemClass.SubService.IndustrialFarming: return CategoryName(VehicleOptions.Category.Farming);
                case ItemClass.SubService.IndustrialForestry: return CategoryName(VehicleOptions.Category.Forestry);
                case ItemClass.SubService.IndustrialOre: return CategoryName(VehicleOptions.Category.Ore);
                case ItemClass.SubService.IndustrialOil: return CategoryName(VehicleOptions.Category.Oil);
                default: return CategoryName(VehicleOptions.Category.IndustryGeneric);
            }
        }

        private static string CategoryName(VehicleOptions.Category category)
        {
            int i = (int)category + 1;
            return Translations.Translate("AVO_MOD_CAT" + (i < 10 ? "0" : string.Empty) + i);
        }

        /// <summary>
        /// Before a truck moves to another industry: text if it is the last vehicle of its AVO category and/or of the
        /// game's vehicle class that can spawn (as when the last vehicle is disabled), otherwise null. A truck that may
        /// not spawn changes nothing.
        /// </summary>
        internal static string BuildLastVehicleMoveMessage(VehicleOptions options)
        {
            VehicleInfo prefab = options?.prefab;
            if (prefab == null || !options.enabled) return null;

            string message = null;

            // Another vehicle of the category that may spawn (this truck and its trailers left out)
            VehicleOptions.Category category = options.category;
            bool categoryHasVehicle = false;
            foreach (VehicleOptions o in AdvancedVehicleOptions.config.options)
            {
                if (o?.prefab == null || !o.enabled || o.category != category) continue;
                if (VehicleClassCheck.IsSameVehicle(o.prefab, prefab)) continue;
                categoryHasVehicle = true;
                break;
            }
            if (!categoryHasVehicle) message = CategoryName(category) + Translations.Translate("AVO_MOD_OP42");

            ItemClass itemClass = prefab.m_class;
            if (itemClass != null && !VehicleClassCheck.HasUsableVehicle(itemClass, prefab.m_vehicleType, prefab))
            {
                VehicleClassKey key = new VehicleClassKey(itemClass, prefab.m_vehicleType);
                Logging.KeyMessage("vehicle class ", VehicleClassCheck.GetClassLabel(itemClass), " / ", key.vehicleType.ToString(), " would have no enabled vehicle (truck moving)");
                string classMessage = VehicleClassCheck.GetEmptyClassMessage(key);
                message = message == null ? classMessage : message + "\n\n" + classMessage;
            }

            return message;
        }

        /// <summary>Assigns the truck (and its trailers) to the class. Returns false if nothing changed.</summary>
        internal static bool SetTruckClass(VehicleOptions options, string className)
        {
            if (options?.prefab == null || options.prefab.m_class?.name == className) return false;
            if (!VehicleClassChange.SetTruckClass(options, className)) return false;

            VehicleOptions.UpdateTransfertVehicles();
            Save();
            return true;
        }

        // ---------------------------------------------------------------------------------------
        // Restore / remove
        // ---------------------------------------------------------------------------------------

        /// <summary>
        /// Restores the vehicle's default values. A truck in another industry / a plane at another stand size keeps it
        /// unless <paramref name="restoreClass"/> (1.11.0). Returns true if its spawn state changed.
        /// </summary>
        internal static bool RestoreDefaults(VehicleOptions options, bool restoreClass)
        {
            bool isEnabled = options.enabled;
            var keep = restoreClass
                ? new List<KeyValuePair<VehicleOptions, string>>()
                : VehicleClassChange.CaptureClassChanges(new[] { options });
            DefaultOptions.Restore(options.prefab);
            VehicleClassChange.Reapply(keep);
            VehicleOptions.UpdateTransfertVehicles();

            VehicleInfo restoredPrefab = options.prefab;
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateBackEngines(restoredPrefab));
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateCapacityUnits(restoredPrefab));

            // 1.11.0: autosave (if on) like every other change - otherwise the vehicle file kept e.g. the truck's
            // other industry and it came back with the next start
            Save();

            return options.enabled != isEnabled;
        }

        /// <summary>Removes the vehicle's (or, with <paramref name="allVehicles"/>, all) driving or parked vehicles.</summary>
        internal static void RemoveVehicles(VehicleOptions options, bool parked, bool allVehicles)
        {
            AdvancedVehicleOptions.ClearVehicles(allVehicles ? null : options, parked);
        }

        // ---------------------------------------------------------------------------------------

        /// <summary>Autosave of the vehicle data file (if switched on in the AVO settings).</summary>
        private static void Save()
        {
            AdvancedVehicleOptions.ExportVehicleDataConfig(false);
            AdvancedVehicleOptions.m_mainPanel?.RefreshTrailerMarkers();   // 1.10.0: trailer differs from its engine?
        }
    }
}
