using System;
using System.Linq;
using ColossalFramework.PlatformServices;
using ColossalFramework.Plugins;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    /// <summary>1.11.0: Workshop pages of other mods - in the Steam overlay, or in the browser if it is off.</summary>
    internal static class WorkshopLink
    {
        internal static void Open(ulong workshopID)
        {
            try
            {
                if (PlatformService.IsOverlayEnabled())
                    PlatformService.ActivateGameOverlayToWorkshopItem(new PublishedFileId(workshopID));
                else
                    Application.OpenURL("https://steamcommunity.com/sharedfiles/filedetails/?id=" + workshopID);
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception opening a Workshop page");
            }
        }

        /// <summary>The first ID whose mod is active, otherwise the first one (the version to recommend).</summary>
        internal static ulong ActiveOrFirst(params ulong[] workshopIDs)
        {
            try
            {
                foreach (ulong id in workshopIDs)
                {
                    if (PluginManager.instance.GetPluginsInfo().Any(p => p.isEnabled && p.publishedFileID.AsUInt64 == id)) return id;
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception looking for an active mod");
            }
            return workshopIDs[0];
        }
    }
}
