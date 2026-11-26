using System.Collections.Generic;
using System.Linq;
using ColossalFramework.Plugins;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    public class NoBigTruckCompatibilityPatch
    {
        // Workshop ids of No Big Truck: original (MacSergey) and its beta.
        // TODO 1.10: add the workshop id of No Big Truck Revisited (CityGecko) once it is uploaded.
        private static readonly ulong[] StableIds = { 2069057130 };
        private static readonly ulong[] BetaIds = { 2513186434 };

        // Assembly (dll) name shared by all No Big Truck builds (original, Will's build, Revisited, local copies).
        private const string AssemblyName = "NoBigTruck";

        // DO NOT RENAME (namespace, class, method): No Big Truck patches
        // "AdvancedVehicleOptionsUID.Compatibility.NoBigTruckCompatibilityPatch.IsNBTActive" with a prefix that
        // returns true. The checks below are a fallback in case its patch did not apply.
        public static bool IsNBTActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => StableIds.Contains(plugin.publishedFileID.AsUInt64)
                    || (!BetaIds.Contains(plugin.publishedFileID.AsUInt64) && HasNBTAssembly(plugin)));
        }

        public static bool IsNBTBetaActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => BetaIds.Contains(plugin.publishedFileID.AsUInt64));
        }

        private static bool HasNBTAssembly(PluginManager.PluginInfo plugin)
        {
            try
            {
                return plugin.GetAssemblies().Any(a => a.GetName().Name == AssemblyName);
            }
            catch
            {
                return false;
            }
        }

        public static List<string> AVOFields = new List<string>
        {
            "m_isLargeVehicle",
        };
    }
}
