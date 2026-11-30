using System;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// "What's New" (1.10.0): once after an update to a new version - in the main menu after the No Big Truck notice,
    /// or when a city is loaded if that came first. The version seen is kept in AdvancedVehicleOptions_Settings.xml.
    /// </summary>
    internal static class WhatsNew
    {
        // Version whose news are shown; raise it (and the texts) with the next release that has news
        internal const string CurrentVersion = "1.10.0";

        // Set from AdvancedVehicleOptions_Settings.xml (LastWhatsNewVersion)
        internal static string LastSeenVersion = string.Empty;

        private static bool s_shownThisSession;

        internal static bool Done => s_shownThisSession || LastSeenVersion == CurrentVersion;

        internal static void ShowIfNeeded()
        {
            if (Done) return;
            s_shownThisSession = true;

            try
            {
                Logging.Message("What's New ", CurrentVersion, " (last seen: '", LastSeenVersion, "')");
                UIConfirmModal.ShowMessage(
                    string.Format(Translations.Translate("AVO_MOD_MP83"), CurrentVersion),
                    Translations.Translate("AVO_MOD_MP84"),
                    showCopy: false,
                    modal: true);

                LastSeenVersion = CurrentVersion;
                ModSettings.Save();
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception showing What's New");
            }
        }
    }
}
