using System;
using System.Linq;
using ColossalFramework.PlatformServices;
using ColossalFramework.Plugins;
using ColossalFramework.UI;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    /// <summary>
    /// 1.10.0: once per game start, in the main menu - if the original No Big Truck (or its beta) is enabled and
    /// No Big Truck Revisited is not, a notice recommends Revisited ("Open in Steam Workshop", "Don't show again").
    /// No notice without any No Big Truck, and no version check of Revisited (the Workshop updates it).
    /// </summary>
    internal static class NoBigTruckRevisitedHint
    {
        internal const ulong RevisitedWorkshopID = 3846463309UL;
        private static readonly ulong[] OldWorkshopIDs = { 2069057130UL, 2513186434UL };

        // Set in AdvancedVehicleOptions_Settings.xml ("Don't show again")
        internal static bool Hidden = false;

        private static bool s_done;

        /// <summary>
        /// Called from OnEnabled: shows the notice once the main menu is there.
        /// </summary>
        internal static void Schedule()
        {
            if (s_done || Hidden) return;

            try
            {
                if (LoadingManager.exists && LoadingManager.instance.m_loadingComplete)
                {
                    // Enabled while a city is loaded - only in the main menu
                    return;
                }

                // Main menu already there (mod enabled later in the content manager): now; otherwise once the intro has
                // loaded (game start - mods are enabled before the main menu exists)
                if (UnityEngine.Object.FindObjectOfType<MainMenu>() != null)
                {
                    ShowIfNeeded();
                    return;
                }

                LoadingManager.instance.m_introLoaded += ShowIfNeeded;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception scheduling the No Big Truck Revisited notice");
            }
        }

        private static void ShowIfNeeded()
        {
            if (s_done || Hidden) return;
            s_done = true;

            try
            {
                if (LoadingManager.exists) LoadingManager.instance.m_introLoaded -= ShowIfNeeded;

                bool oldActive = false;
                bool revisitedActive = false;
                foreach (PluginManager.PluginInfo plugin in PluginManager.instance.GetPluginsInfo().Where(p => p.isEnabled))
                {
                    ulong id = plugin.publishedFileID.AsUInt64;
                    if (OldWorkshopIDs.Contains(id)) oldActive = true;
                    if (id == RevisitedWorkshopID) revisitedActive = true;

                    // Local copies without a Workshop ID: same dll name in all variants, Revisited by its mod name
                    if (id == PublishedFileId.invalid.AsUInt64 && IsNoBigTruck(plugin))
                    {
                        string name = (plugin.userModInstance as ICities.IUserMod)?.Name ?? string.Empty;
                        if (name.IndexOf("Revisited", StringComparison.OrdinalIgnoreCase) >= 0) revisitedActive = true;
                        else oldActive = true;
                    }
                }

                Logging.Message("No Big Truck check: original/beta ", oldActive.ToString(), ", Revisited ", revisitedActive.ToString());
                if (!oldActive || revisitedActive) return;

                GUI.UIConfirmModal.ShowNotice(
                    "Advanced Vehicle Options",
                    Translations.Translate("AVO_MOD_MP80"),
                    Translations.Translate("AVO_MOD_MP81"),
                    OpenWorkshopPage,
                    Translations.Translate("AVO_MOD_MP82"),
                    dontShowAgain =>
                    {
                        if (!dontShowAgain) return;
                        Hidden = true;
                        ModSettings.Save();
                    });
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception showing the No Big Truck Revisited notice");
            }
        }

        private static bool IsNoBigTruck(PluginManager.PluginInfo plugin)
        {
            try
            {
                return plugin.GetAssemblies().Any(a => a != null && a.GetName().Name == "NoBigTruck");
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void OpenWorkshopPage()
        {
            if (PlatformService.IsOverlayEnabled())
            {
                PlatformService.ActivateGameOverlayToWorkshopItem(new PublishedFileId(RevisitedWorkshopID));
            }
            else
            {
                Application.OpenURL("https://steamcommunity.com/sharedfiles/filedetails/?id=" + RevisitedWorkshopID);
            }
        }
    }
}
