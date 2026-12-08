using System.Collections.Generic;
using System.Linq;
using ColossalFramework.Plugins;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    public class IPTCompatibilityPatch
    {
        // Versions with a vehicle editor (maximum speed and capacity): Improved Public Transport 2, its r6.0.0 preview,
        // Improved Public Transport 3 and 4.
        private static readonly ulong[] IPTWorkshopIDs = { 928128676UL, 2802148604UL, 3690061052UL, 3773802930UL };

        // Improved Public Transport Essentials never changes vehicle values - no warning colours in AVO.
        private const ulong IPTEssentialsWorkshopID = 3714961481UL;

        public static bool IsIPTActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => IPTWorkshopIDs.Contains(plugin.publishedFileID.AsUInt64));
        }

        public static bool IsIPTEssentialsActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => plugin.publishedFileID.AsUInt64 == IPTEssentialsWorkshopID);
        }
        
        public static List<string> AVOFields = new List<string>
        {
            "m_maxSpeed",
			"m_enabled",
			"m_capacity"
            
            
        };
    }
}