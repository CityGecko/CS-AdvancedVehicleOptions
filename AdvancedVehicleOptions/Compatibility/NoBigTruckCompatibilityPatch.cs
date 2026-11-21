using System.Collections.Generic;
using System.Linq;
using ColossalFramework.Plugins;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    public class NoBigTruckCompatibilityPatch
    {
        // DO NOT RENAME (namespace, class, method): No Big Truck patches
        // "AdvancedVehicleOptionsUID.Compatibility.NoBigTruckCompatibilityPatch.IsNBTActive" with a prefix that
        // returns true. So a running No Big Truck is detected even without a workshop id (local copy, --noWorkshop);
        // the id check below only matters if its patch did not apply.
        public static bool IsNBTActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => plugin.publishedFileID.AsUInt64 == 2069057130);
        }

        public static bool IsNBTBetaActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => plugin.publishedFileID.AsUInt64 == 2513186434);
        }

        public static List<string> AVOFields = new List<string>
        {
            "m_isLargeVehicle",
        };
    }
}