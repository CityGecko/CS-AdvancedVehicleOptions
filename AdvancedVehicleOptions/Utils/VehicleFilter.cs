namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// 1.11.0: filter of the vehicle list (button next to the search): all, only vehicles of the game, only Workshop
    /// vehicles - all, those that may spawn, those that may not. Kept until the game is closed.
    /// </summary>
    internal static class VehicleFilter
    {
        internal enum Mode { All, Vanilla, Workshop, WorkshopEnabled, WorkshopDisabled }

        private const int ModeCount = 5;

        internal static Mode Current = Mode.All;

        internal static bool IsActive => Current != Mode.All;

        /// <summary>Next (+1) or previous (-1) filter, round and round.</summary>
        internal static void Switch(int step)
        {
            Current = (Mode)(((int)Current + step + ModeCount) % ModeCount);
        }

        internal static string[] LabelKeys => new[] { "AVO_MOD_FI01", "AVO_MOD_FI02", "AVO_MOD_FI03", "AVO_MOD_FI04", "AVO_MOD_FI05" };

        internal static string CurrentLabel => Translations.Translate(LabelKeys[(int)Current]);

        internal static bool Matches(VehicleOptions options)
        {
            if (Current == Mode.All) return true;
            if (options?.prefab == null) return false;

            // Trailers follow their engine. Assets have a "." in their name - also local ones without a Workshop number.
            VehicleInfo vehicle = options.engineInfo ?? options.prefab;
            bool workshop = vehicle.name.Contains(".");
            if (Current == Mode.Vanilla) return !workshop;
            if (!workshop) return false;
            if (Current == Mode.Workshop) return true;

            // Vehicles of the player's own lines count as enabled: the line overview decides which of them run
            bool enabled = options.isPublicTransportGame || options.enabled;
            return enabled == (Current == Mode.WorkshopEnabled);
        }
    }
}
