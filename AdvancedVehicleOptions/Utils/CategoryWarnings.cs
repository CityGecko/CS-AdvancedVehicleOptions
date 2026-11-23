using System.Collections.Generic;
using System.Text;

using AdvancedVehicleOptionsUID.GUI;

namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// Problems per AVO category, for the warning marker in the category dropdown and its tooltip:
    /// a category without any enabled vehicle (CheckServiceValidity) and game vehicle classes emptied by AVO
    /// (VehicleClassCheck) - assigned to the categories of their vehicles. Same texts as the check on game load.
    /// </summary>
    internal static class CategoryWarnings
    {
        private sealed class Problems
        {
            internal bool noVehicle;
            internal readonly List<VehicleClassKey> emptyClasses = new List<VehicleClassKey>();
        }

        private static readonly Dictionary<VehicleOptions.Category, Problems> s_problems = new Dictionary<VehicleOptions.Category, Problems>();
        private static List<VehicleClassKey> s_allEmptyClasses = new List<VehicleClassKey>();

        /// <summary>Recomputes all problems (after enabling/disabling vehicles, import, reset).</summary>
        internal static void Refresh()
        {
            s_problems.Clear();
            s_allEmptyClasses = new List<VehicleClassKey>();

            VehicleOptions[] options = AdvancedVehicleOptions.config?.options;
            if (options == null) return;

            // Categories without any enabled vehicle - same range as the check on game load
            for (int i = 0; i < (int)VehicleOptions.Category.Natural; i++)
            {
                VehicleOptions.Category category = (VehicleOptions.Category)i;
                if (!IsAvailable(category)) continue;
                if (!AdvancedVehicleOptions.CheckServiceValidity(category)) Get(category).noVehicle = true;
            }

            // Game vehicle classes emptied by AVO, assigned to the categories of their vehicles
            s_allEmptyClasses = VehicleClassCheck.GetClassesEmptiedByAVO();
            foreach (VehicleClassKey key in s_allEmptyClasses)
            {
                HashSet<VehicleOptions.Category> categories = new HashSet<VehicleOptions.Category>();
                foreach (VehicleOptions o in options)
                {
                    if (o == null || o.isTrailer || o.prefab?.m_class == null) continue;
                    if (o.prefab.m_vehicleType != key.vehicleType || !VehicleClassCheck.SameClass(o.prefab.m_class, key.itemClass)) continue;
                    categories.Add(o.category);
                }

                foreach (VehicleOptions.Category category in categories) Get(category).emptyClasses.Add(key);
            }
        }

        internal static bool HasAnyProblem => s_problems.Count > 0;

        internal static bool HasProblem(VehicleOptions.Category category) => s_problems.ContainsKey(category);

        /// <summary>Text for one category (tooltip of the warning marker), empty if there is no problem.</summary>
        internal static string GetText(VehicleOptions.Category category)
        {
            if (!s_problems.TryGetValue(category, out Problems problems)) return string.Empty;

            StringBuilder text = new StringBuilder();
            if (problems.noVehicle)
            {
                text.Append(Translations.Translate("AVO_MOD_AV02")).Append("\n\n> ").Append(UIMainPanel.categoryList[(int)category + 1]);
            }
            AppendEmptyClasses(text, problems.emptyClasses);
            return text.ToString();
        }

        /// <summary>Text for all categories - the check on game load and the tooltip for "All vehicles".</summary>
        internal static string GetAllText()
        {
            StringBuilder text = new StringBuilder();

            StringBuilder noVehicle = new StringBuilder();
            foreach (KeyValuePair<VehicleOptions.Category, Problems> entry in s_problems)
            {
                if (entry.Value.noVehicle) noVehicle.Append("\n> ").Append(UIMainPanel.categoryList[(int)entry.Key + 1]);
            }
            if (noVehicle.Length > 0) text.Append(Translations.Translate("AVO_MOD_AV02")).Append("\n").Append(noVehicle);

            AppendEmptyClasses(text, s_allEmptyClasses);
            return text.ToString();
        }

        private static void AppendEmptyClasses(StringBuilder text, List<VehicleClassKey> classes)
        {
            if (classes.Count == 0) return;
            if (text.Length > 0) text.Append("\n\n");
            text.Append(Translations.Translate("AVO_MOD_OP55")).Append("\n\n").Append(VehicleClassCheck.GetEmptyClassMessage(classes));
        }

        /// <summary>Category exists in this game (DLC / mods), see UIMainPanel.CategoryAvailability.</summary>
        internal static bool IsAvailable(VehicleOptions.Category category)
        {
            return UIMainPanel.CategoryAvailability(UIMainPanel.categoryList[(int)category + 1]);
        }

        private static Problems Get(VehicleOptions.Category category)
        {
            if (!s_problems.TryGetValue(category, out Problems problems))
            {
                problems = new Problems();
                s_problems[category] = problems;
            }
            return problems;
        }
    }
}
