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
            // The waiter also shows "What's New" (after this notice)
            if (s_done && GUI.WhatsNew.Done) return;

            try
            {
                if (LoadingManager.exists && LoadingManager.instance.m_loadingComplete)
                {
                    // Enabled while a city is loaded - only in the main menu
                    return;
                }

                // Not right away: at game start the mods are enabled one after the other while the main menu already
                // exists - checked here, No Big Truck was not enabled yet. A helper object waits until all are enabled.
                if (s_waiter == null)
                {
                    s_waiter = new GameObject("AVO NBT notice").AddComponent<NoticeWaiter>();
                    UnityEngine.Object.DontDestroyOnLoad(s_waiter.gameObject);
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception scheduling the No Big Truck Revisited notice");
            }
        }

        /// <summary>
        /// Called when a city is loaded: checks there if it did not happen in the main menu (e.g. a city was loaded
        /// right at game start). Once per game start in any case.
        /// </summary>
        internal static void CheckAfterLevelLoaded()
        {
            if (s_waiter != null)
            {
                UnityEngine.Object.Destroy(s_waiter.gameObject);
                s_waiter = null;
            }
            ShowIfNeeded(GUI.WhatsNew.ShowIfNeeded);
        }

        private static NoticeWaiter s_waiter;

        /// <summary>
        /// Waits until the main menu is shown and no more mods are being enabled (2 s without a new plugin), then
        /// checks once. Gives up when a city is loaded.
        /// </summary>
        private class NoticeWaiter : MonoBehaviour
        {
            private const float QUIET_SECONDS = 2f;
            private int m_pluginCount = -1;
            private float m_quietSince;

            private void Update()
            {
                if (LoadingManager.exists && (LoadingManager.instance.m_loadingComplete || LoadingManager.instance.m_currentlyLoading))
                {
                    if (LoadingManager.instance.m_loadingComplete) Finish();
                    return;
                }
                if (UnityEngine.Object.FindObjectOfType<MainMenu>() == null || UIView.GetAView() == null) return;

                int count = PluginManager.instance.GetPluginsInfo().Count(p => p.isEnabled);
                if (count != m_pluginCount)
                {
                    m_pluginCount = count;
                    m_quietSince = Time.realtimeSinceStartup;
                    return;
                }
                if (Time.realtimeSinceStartup - m_quietSince < QUIET_SECONDS) return;

                ShowIfNeeded(GUI.WhatsNew.ShowIfNeeded);
                Finish();
            }

            private void Finish()
            {
                s_waiter = null;
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Shows the notice if needed; <paramref name="next"/> runs afterwards (after the notice is closed, or right
        /// away if there is none) - so "What's New" does not open on top of it.
        /// </summary>
        private static void ShowIfNeeded(Action next)
        {
            if (s_done || Hidden)
            {
                next?.Invoke();
                return;
            }
            s_done = true;
            bool shown = false;

            try
            {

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
                        Logging.Message("No Big Truck check: local copy '", name, "' in ", plugin.modPath);
                        if (name.IndexOf("Revisited", StringComparison.OrdinalIgnoreCase) >= 0) revisitedActive = true;
                        else oldActive = true;
                    }
                }

                Logging.Message("No Big Truck check: original/beta ", oldActive.ToString(), ", Revisited ", revisitedActive.ToString());
                if (oldActive && !revisitedActive)
                {

                    GUI.UIConfirmModal.ShowNotice(
                        "Advanced Vehicle Options",
                        Translations.Translate("AVO_MOD_MP80"),
                        Translations.Translate("AVO_MOD_MP81"),
                        OpenWorkshopPage,
                        Translations.Translate("AVO_MOD_MP82"),
                        dontShowAgain =>
                        {
                            if (dontShowAgain)
                            {
                                Hidden = true;
                                ModSettings.Save();
                            }
                            next?.Invoke();
                        });
                    shown = true;
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception showing the No Big Truck Revisited notice");
            }

            if (!shown) next?.Invoke();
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
