using System.Collections.Generic;

namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// 1.11.0: changes the item class of a vehicle - trucks assigned to another industry (e.g. a goods truck the asset
    /// creator built on a farming template) and the airport stand size of planes.
    ///
    /// The game picks trucks by class (VehicleManager.GetRandomVehicleInfo with Service / SubService / Level), the
    /// truck AI itself does not care: CargoTruckAI carries whatever the transfer asks for. A truck therefore delivers
    /// for another industry as soon as its prefab has that industry's class. The targets are the classes of the base
    /// game's own trucks, so a reassigned truck behaves exactly like those.
    ///
    /// The class is an object shared by all vehicles (and buildings) of that class: it is always replaced on the
    /// prefab, never renamed. Prefabs keep a changed class when another city is loaded in the same session, so every
    /// change is remembered and undone before the next city stores its default values.
    /// </summary>
    internal static class VehicleClassChange
    {
        internal struct Target
        {
            internal readonly string ClassName;
            internal readonly string LabelKey;
            internal readonly bool IndustriesDLC;

            internal Target(string className, string labelKey, bool industriesDLC)
            {
                ClassName = className;
                LabelKey = labelKey;
                IndustriesDLC = industriesDLC;
            }
        }

        /// <summary>Classes a truck can be assigned to (the classes of the base game's trucks of these industries).</summary>
        internal static readonly Target[] Targets =
        {
            new Target("Industrial - Level1", "AVO_MOD_CAT08", false),      // goods (zoned industry, warehouses, outside)
            new Target("Farming - Processing", "AVO_MOD_CAT04", false),
            new Target("Forestry - Processing", "AVO_MOD_CAT03", false),
            new Target("Ore - Processing", "AVO_MOD_CAT05", false),
            new Target("Oil - Processing", "AVO_MOD_CAT06", false),
            new Target("Player Farming", "AVO_MOD_TC03", true),             // Industries: animal products
            new Target("Warehouses 2", "AVO_MOD_TC04", true),               // Industries: luxury products
        };

        private struct Original
        {
            internal ItemClass itemClass;
            internal string name;
        }

        // Class of each prefab before AVO changed anything, for the whole game session (prefab name -> class)
        private static readonly Dictionary<string, Original> s_original = new Dictionary<string, Original>();

        // Prefabs whose class AVO changed in this session (undone before the next city is loaded)
        private static readonly HashSet<string> s_changed = new HashSet<string>();

        /// <summary>
        /// Called when a city is loaded, before the default values are stored: undoes the class changes of the last
        /// city and remembers the original class of every prefab not seen before.
        /// </summary>
        internal static void PrepareForNewCity()
        {
            foreach (string name in s_changed)
            {
                VehicleInfo prefab = PrefabCollection<VehicleInfo>.FindLoaded(name);
                if (prefab == null) continue;
                ItemClass original = GetOriginal(prefab);
                if (original != null && prefab.m_class != original)
                {
                    Logging.Message("Class of ", prefab.name, " restored for the new city: ", prefab.m_class?.name, " -> ", original.name);
                    prefab.m_class = original;
                }
            }
            s_changed.Clear();

            for (uint i = 0; i < PrefabCollection<VehicleInfo>.PrefabCount(); i++)
                Remember(PrefabCollection<VehicleInfo>.GetPrefab(i));
        }

        private static void Remember(VehicleInfo prefab)
        {
            if (prefab == null || prefab.m_class == null || s_original.ContainsKey(prefab.name)) return;
            s_original[prefab.name] = new Original { itemClass = prefab.m_class, name = prefab.m_class.name };
        }

        /// <summary>The class the prefab had before AVO changed it (its current class if unknown).</summary>
        internal static ItemClass GetOriginal(VehicleInfo prefab)
        {
            if (prefab == null) return null;
            if (!s_original.TryGetValue(prefab.name, out Original original)) return prefab.m_class;
            if (original.itemClass != null) return original.itemClass;
            return ItemClassCollection.FindClass(original.name) ?? prefab.m_class;
        }

        internal static string GetOriginalName(VehicleInfo prefab)
        {
            if (prefab == null) return null;
            if (s_original.TryGetValue(prefab.name, out Original original)) return original.name;
            return prefab.m_class?.name;
        }

        /// <summary>Gives the prefab and its trailers the class (trailers always run with the class of their engine).</summary>
        internal static void SetClass(VehicleInfo prefab, ItemClass itemClass)
        {
            if (prefab == null || itemClass == null) return;

            Remember(prefab);
            if (prefab.m_class != itemClass)
            {
                Logging.Message("Class of ", prefab.name, " changed: ", prefab.m_class?.name, " -> ", itemClass.name);
                prefab.m_class = itemClass;
            }
            s_changed.Add(prefab.name);

            if (prefab.m_trailers == null) return;
            for (int i = 0; i < prefab.m_trailers.Length; i++)
            {
                VehicleInfo trailer = prefab.m_trailers[i].m_info;
                if (trailer == null || trailer == prefab) continue;
                Remember(trailer);
                trailer.m_class = itemClass;
                s_changed.Add(trailer.name);
            }
        }

        /// <summary>Gives the prefab and its trailers back their original class ("Default Values").</summary>
        internal static void RestoreOriginal(VehicleInfo prefab)
        {
            if (prefab == null) return;

            ItemClass original = GetOriginal(prefab);
            if (original != null && prefab.m_class != original)
            {
                Logging.Message("Class of ", prefab.name, " restored: ", prefab.m_class?.name, " -> ", original.name);
                prefab.m_class = original;
            }

            if (prefab.m_trailers == null) return;
            for (int i = 0; i < prefab.m_trailers.Length; i++)
            {
                VehicleInfo trailer = prefab.m_trailers[i].m_info;
                if (trailer == null || trailer == prefab) continue;
                ItemClass trailerOriginal = GetOriginal(trailer);
                if (trailerOriginal != null) trailer.m_class = trailerOriginal;
            }
        }

        // ---------------------------------------------------------------------------------------
        // Trucks
        // ---------------------------------------------------------------------------------------

        /// <summary>Whether a class belongs to the industries whose trucks can be reassigned.</summary>
        internal static bool IsIndustryClass(ItemClass itemClass)
        {
            if (itemClass == null) return false;
            if (itemClass.m_service == ItemClass.Service.PlayerIndustry) return true;
            if (itemClass.m_service != ItemClass.Service.Industrial) return false;

            switch (itemClass.m_subService)
            {
                case ItemClass.SubService.IndustrialGeneric:
                case ItemClass.SubService.IndustrialFarming:
                case ItemClass.SubService.IndustrialForestry:
                case ItemClass.SubService.IndustrialOre:
                case ItemClass.SubService.IndustrialOil:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Whether the vehicle is a truck that can be assigned to another industry: an engine (trailers follow it) with
        /// the game's cargo truck AI whose original class is one of the industries.
        /// </summary>
        internal static bool IsTruck(VehicleOptions options)
        {
            VehicleInfo prefab = options?.prefab;
            return prefab != null
                && !options.isTrailer
                && prefab.m_vehicleType == VehicleInfo.VehicleType.Car
                && prefab.m_vehicleAI is CargoTruckAI
                && IsIndustryClass(GetOriginal(prefab));
        }

        /// <summary>Targets offered in this game (Industries targets only with the DLC, only classes that exist).</summary>
        internal static List<Target> AvailableTargets()
        {
            var list = new List<Target>();
            foreach (Target target in Targets)
            {
                if (target.IndustriesDLC && !AdvancedVehicleOptions.hasIndustriesDLC) continue;
                if (ItemClassCollection.FindClass(target.ClassName) == null) continue;
                list.Add(target);
            }
            return list;
        }

        private static bool IsTarget(string className)
        {
            foreach (Target target in AvailableTargets())
                if (target.ClassName == className) return true;
            return false;
        }

        /// <summary>Whether the truck runs with another class than its own.</summary>
        internal static bool IsReassigned(VehicleOptions options)
        {
            VehicleInfo prefab = options?.prefab;
            return IsTruck(options) && prefab.m_class != null && prefab.m_class.name != GetOriginalName(prefab);
        }

        /// <summary>Original class name of a reassigned truck (stored next to its new class), otherwise null.</summary>
        internal static string ReassignedFrom(VehicleOptions options)
        {
            return IsReassigned(options) ? GetOriginalName(options.prefab) : null;
        }

        /// <summary>Assigns the truck to the class (its original class: back to normal).</summary>
        internal static bool SetTruckClass(VehicleOptions options, string className)
        {
            if (!IsTruck(options)) return false;
            VehicleInfo prefab = options.prefab;

            if (className == GetOriginalName(prefab))
            {
                RestoreOriginal(prefab);
                return true;
            }

            ItemClass itemClass = IsTarget(className) ? ItemClassCollection.FindClass(className) : null;
            if (itemClass == null)
            {
                Logging.Message("Truck class not available: ", className, " (", prefab.name, ")");
                return false;
            }

            SetClass(prefab, itemClass);
            return true;
        }

        // ---------------------------------------------------------------------------------------
        // Planes: stand size (Airports DLC)
        // ---------------------------------------------------------------------------------------

        private static bool IsStandSizeClass(string className)
        {
            return className == "Airplane Vehicle Small" || className == "Airplane Vehicle" || className == "Airplane Vehicle Large";
        }

        /// <summary>Whether the plane stands at another stand size than its own.</summary>
        internal static bool IsStandSizeChanged(VehicleOptions options)
        {
            VehicleInfo prefab = options?.prefab;
            return prefab != null
                && !options.isTrailer
                && AdvancedVehicleOptions.hasAirportDLC
                && prefab.m_vehicleType == VehicleInfo.VehicleType.Plane
                && prefab.m_class != null
                && IsStandSizeClass(GetOriginalName(prefab))
                && prefab.m_class.name != GetOriginalName(prefab);
        }

        // ---------------------------------------------------------------------------------------
        // Keeping class changes when values are reset
        // ---------------------------------------------------------------------------------------

        /// <summary>Truck in another industry or plane at another stand size.</summary>
        internal static bool IsClassChanged(VehicleOptions options)
        {
            return IsReassigned(options) || IsStandSizeChanged(options);
        }

        /// <summary>
        /// "Default Values" and "Reset" keep a truck's industry and a plane's stand size unless the check box says
        /// otherwise (a truck's industry usually corrects an asset made from the wrong template): remembers them
        /// before the reset ...
        /// </summary>
        internal static List<KeyValuePair<VehicleOptions, string>> CaptureClassChanges(IEnumerable<VehicleOptions> list)
        {
            var result = new List<KeyValuePair<VehicleOptions, string>>();
            if (list == null) return result;
            foreach (VehicleOptions options in list)
            {
                if (IsClassChanged(options)) result.Add(new KeyValuePair<VehicleOptions, string>(options, options.prefab.m_class.name));
            }
            return result;
        }

        /// <summary>... and gives them the class again afterwards (trailers with them).</summary>
        internal static void Reapply(List<KeyValuePair<VehicleOptions, string>> changes)
        {
            foreach (KeyValuePair<VehicleOptions, string> entry in changes)
            {
                if (IsTruck(entry.Key)) SetTruckClass(entry.Key, entry.Value);
                else SetClass(entry.Key.prefab, ItemClassCollection.FindClass(entry.Value));
            }
        }

        /// <summary>
        /// Loading a save or a vehicle file: the class stored for a truck, guarded by the original class stored with it.
        /// If the truck's own class no longer matches (the asset creator changed it in an update), the assignment is
        /// dropped - AVO must not turn the creator's fix back. Without a stored original the truck runs with its own
        /// class.
        /// </summary>
        internal static void ApplyStored(VehicleOptions options, string className, string originalClassName)
        {
            if (!IsTruck(options)) return;
            VehicleInfo prefab = options.prefab;

            if (string.IsNullOrEmpty(originalClassName) || string.IsNullOrEmpty(className))
            {
                if (IsReassigned(options)) RestoreOriginal(prefab);
                return;
            }

            if (originalClassName != GetOriginalName(prefab))
            {
                Logging.Message("Truck class assignment of ", prefab.name, " dropped: its own class is now ",
                    GetOriginalName(prefab), " instead of ", originalClassName);
                if (IsReassigned(options)) RestoreOriginal(prefab);
                return;
            }

            SetTruckClass(options, className);
        }
    }
}
