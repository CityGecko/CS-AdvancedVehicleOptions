using System.Collections.Generic;

namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// 1.10.0: trailers next to their engine. Groups the vehicle list (engine, then its trailers in train order) and
    /// finds trailers whose driving values differ from their engine's.
    /// </summary>
    internal static class TrailerCheck
    {
        private const float TOLERANCE = 0.001f;

        /// <summary>
        /// The sorted list with each engine's trailers right after it (in the order of the engine's train). A trailer
        /// whose engine is not in the list, or is in another category, keeps its sorted place.
        /// </summary>
        internal static VehicleOptions[] GroupTrailers(VehicleOptions[] sorted)
        {
            if (sorted == null) return null;

            var byPrefab = new Dictionary<VehicleInfo, VehicleOptions>();
            foreach (VehicleOptions options in sorted)
            {
                if (options?.prefab != null && !byPrefab.ContainsKey(options.prefab)) byPrefab.Add(options.prefab, options);
            }

            var result = new List<VehicleOptions>(sorted.Length);
            var placed = new HashSet<VehicleOptions>();
            foreach (VehicleOptions options in sorted)
            {
                if (options?.prefab == null || placed.Contains(options)) continue;
                if (HasListedEngine(options, byPrefab)) continue;   // comes with its engine

                result.Add(options);
                placed.Add(options);

                VehicleInfo.VehicleTrailer[] trailers = options.prefab.m_trailers;
                if (trailers == null) continue;
                foreach (VehicleInfo.VehicleTrailer trailer in trailers)
                {
                    if (trailer.m_info == null || !byPrefab.TryGetValue(trailer.m_info, out VehicleOptions trailerOptions)) continue;
                    if (placed.Contains(trailerOptions) || trailerOptions.engineInfo != options.prefab || trailerOptions.category != options.category) continue;
                    result.Add(trailerOptions);
                    placed.Add(trailerOptions);
                }
            }

            // Safety net: nothing gets lost
            foreach (VehicleOptions options in sorted)
            {
                if (options?.prefab != null && !placed.Contains(options)) result.Add(options);
            }
            return result.ToArray();
        }

        private static bool HasListedEngine(VehicleOptions options, Dictionary<VehicleInfo, VehicleOptions> byPrefab)
        {
            VehicleInfo engine = options.engineInfo;
            return engine != null && engine != options.prefab && byPrefab.TryGetValue(engine, out VehicleOptions engineOptions)
                && engineOptions.category == options.category;
        }

        /// <summary>
        /// Translation keys of the value groups (maximum speed, acceleration/braking/turning, springs/dampers, lean/nod)
        /// in which this trailer differs from its engine - only values that were changed on the trailer or the engine
        /// count (in the game's own values trailers often differ from their engine). Null if nothing to mark.
        /// </summary>
        internal static List<string> Differences(VehicleOptions trailer)
        {
            VehicleInfo t = trailer?.prefab;
            VehicleInfo e = trailer?.engineInfo;
            if (t == null || e == null || e == t) return null;

            float[] tNow = DefaultOptions.CurrentDriving(t);
            float[] eNow = DefaultOptions.CurrentDriving(e);
            float[] tDef = DefaultOptions.DefaultDriving(t);
            float[] eDef = DefaultOptions.DefaultDriving(e);
            if (tDef == null || eDef == null) return null;

            // value index -> group label key
            string[] groupOf = { "AVO_MOD_OP06", "AVO_MOD_OP08", "AVO_MOD_OP08", "AVO_MOD_OP08", "AVO_MOD_OP12", "AVO_MOD_OP12", "AVO_MOD_OP15", "AVO_MOD_OP15" };
            var keys = new List<string>();
            for (int i = 0; i < tNow.Length; i++)
            {
                bool changed = Differs(tNow[i], tDef[i]) || Differs(eNow[i], eDef[i]);
                if (changed && Differs(tNow[i], eNow[i]) && !keys.Contains(groupOf[i])) keys.Add(groupOf[i]);
            }
            return keys.Count > 0 ? keys : null;
        }

        /// <summary>"Differs from its engine: Maximum speed, Acceleration/Brake/Turning" (labels without the colon).</summary>
        internal static string Describe(List<string> keys)
        {
            var names = new List<string>();
            foreach (string key in keys) names.Add(Translations.Translate(key).Trim().TrimEnd(':').Trim());
            return string.Format(Translations.Translate("AVO_MOD_MP138"), string.Join(", ", names.ToArray()));
        }

        private static bool Differs(float a, float b) => System.Math.Abs(a - b) > TOLERANCE;
    }
}
