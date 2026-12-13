using System;
using System.Text;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// "What's New" (1.11.0): once after an update to a new version - in the main menu after the No Big Truck notice,
    /// or when a city is loaded if that came first. The version seen is kept in AdvancedVehicleOptions_Settings.xml.
    /// </summary>
    internal static class WhatsNew
    {
        // Version whose news are shown; raise it (and the texts) with the next release that has news
        internal const string CurrentVersion = "1.11.0";

        // Previous news, shown below if they were not seen yet (update from 1.9 or earlier)
        private const string PreviousVersion = "1.10.0";

        // Set from AdvancedVehicleOptions_Settings.xml (LastWhatsNewVersion)
        internal static string LastSeenVersion = string.Empty;

        private static bool s_shownThisSession;

        internal static bool Done => s_shownThisSession || LastSeenVersion == CurrentVersion;

        /// <summary>
        /// Game version and build time on top, then the news as a list: the translation has one item per line
        /// starting with "- "; shown with bullets and an empty line between the items.
        /// </summary>
        private static string BuildText()
        {
            string header = string.Format(Translations.Translate("AVO_MOD_MP85"), AVOMod.GameVersion, AVOMod.BuildTime);

            string text = header + "\n\n" + BuildItems("AVO_MOD_MP152");
            if (LastSeenVersion != PreviousVersion)
            {
                text += "\n\n\n" + string.Format(Translations.Translate("AVO_MOD_MP83"), PreviousVersion) + "\n\n" + BuildItems("AVO_MOD_MP84");
            }

            return text;
        }

        /// <summary>
        /// News items of a translation key as a list with bullets and an empty line between the items.
        /// </summary>
        private static string BuildItems(string key)
        {
            StringBuilder items = new StringBuilder();
            foreach (string line in Translations.Translate(key).Replace("\r", string.Empty).Split('\n'))
            {
                string item = line.Trim();
                if (item.Length == 0) continue;
                if (item.StartsWith("- ")) item = item.Substring(2);
                if (items.Length > 0) items.Append("\n\n");
                items.Append("•  ").Append(item);
            }

            return items.ToString();
        }

        internal static void ShowIfNeeded()
        {
            if (Done) return;
            s_shownThisSession = true;

            try
            {
                Logging.Message("What's New ", CurrentVersion, " (last seen: '", LastSeenVersion, "')");
                UIConfirmModal.ShowMessage(
                    string.Format(Translations.Translate("AVO_MOD_MP83"), CurrentVersion),
                    BuildText(),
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
