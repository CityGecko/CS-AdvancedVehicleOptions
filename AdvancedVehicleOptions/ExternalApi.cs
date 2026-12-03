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
        /// Opens the AVO window and on top of it the save slot window, with the entry of the mod presets highlighted
        /// (the first one found - use the overload with the mod folder when several mods ship presets). When called
        /// from the game options, these are closed first. Returns false when not available.
        /// </summary>
        public static bool OpenPresetWindow()
        {
            return OpenPresetWindow(null);
        }

        /// <summary>
        /// Like <see cref="OpenPresetWindow()"/>, but highlights the preset entry of the calling mod:
        /// <paramref name="modPath"/> is the caller's own mod folder (PluginInfo.modPath), so AVO knows who called.
        /// </summary>
        public static bool OpenPresetWindow(string modPath)
        {
            string caller = string.IsNullOrEmpty(modPath)
                ? "a mod (no folder given)"
                : "'" + (Compatibility.ModPresets.ModNameOf(modPath) ?? "unknown mod") + "' (" + modPath + ")";
            if (!IsAvailable())
            {
                Logging.Message("preset window requested by ", caller, " - not available (no city loaded)");
                return false;
            }
            Logging.Message("preset window requested by ", caller);
            AdvancedVehicleOptions.m_mainPanel.RequestPresetWindow(modPath);
            return true;
        }
    }
}
