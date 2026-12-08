using System.Collections.Generic;
using System.Linq;
using ColossalFramework.Plugins;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    public class VCXCompatibilityPatch
    {
        /// <summary>One of the two is enough: Asset Color Expander replaces Vehicle Color Expander, they never run together.</summary>
        public static bool IsAnyActive() => IsVCXActive() || IsACXActive();

        public static bool IsVCXActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => plugin.publishedFileID.AsUInt64 == 1818462177);
        }

        public static bool IsACXActive()
        {
            return PluginManager.instance.GetPluginsInfo().Where(x => x.isEnabled)
                .Any(plugin => plugin.publishedFileID.AsUInt64 == 2140866327);
        }
        
        public static List<string> AVOFields = new List<string>
        {
            "m_useColorVariations",
            
            
        };
    }
}