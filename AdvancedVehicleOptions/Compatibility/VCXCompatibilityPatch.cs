using System.Linq;
using ColossalFramework.Plugins;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    /// <summary>
    /// 1.10.0: no support in the AVO window any more (Vehicle Color Expander is gone from the workshop, Asset Color
    /// Expander is from 2021). Only PassengerTrainColorPatch still keeps out of the way of these mods.
    /// </summary>
    public static class VCXCompatibilityPatch
    {
        // Vehicle Color Expander and its successor Asset Color Expander
        private static readonly ulong[] ColorExpanderWorkshopIDs = { 1818462177UL, 2140866327UL };

        public static bool IsAnyActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => ColorExpanderWorkshopIDs.Contains(plugin.publishedFileID.AsUInt64));
        }
    }
}
