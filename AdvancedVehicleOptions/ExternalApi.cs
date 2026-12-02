namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// 1.10.0: entry points for other mods, called by reflection (no reference to AVO needed). First user: Realistic
    /// Vehicle Motion, a button in its options opens AVO's save slot window with its preset entry highlighted.
    /// Nothing is loaded by this - the player loads the presets there with "Load" (and a question).
    ///
    /// DO NOT RENAME: other mods look up "AdvancedVehicleOptionsUID.ExternalApi" and these method names.
    /// </summary>
    public static class ExternalApi
    {
        /// <summary>Version of this API; raised when methods are added.</summary>
        public const int Version = 1;

        /// <summary>True when the window can be opened: a city is loaded (not in the main menu or the editors).</summary>
        public static bool IsAvailable()
        {
            return AdvancedVehicleOptions.isGameLoaded && AdvancedVehicleOptions.m_mainPanel != null;
        }

        /// <summary>
        /// Opens the AVO window and on top of it the save slot window, with the entry of the mod presets highlighted.
        /// When called from the game options, these are closed first. Returns false when not available.
        /// </summary>
        public static bool OpenPresetWindow()
        {
            if (!IsAvailable()) return false;
            Logging.Message("preset window requested by another mod");
            AdvancedVehicleOptions.m_mainPanel.RequestPresetWindow();
            return true;
        }
    }
}
