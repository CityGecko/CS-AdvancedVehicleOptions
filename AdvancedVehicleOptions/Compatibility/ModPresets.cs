using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using ColossalFramework.Plugins;

namespace AdvancedVehicleOptionsUID.Compatibility
{
    /// <summary>
    /// 1.10.0: vehicle presets provided by another mod's maintainer (first: Realistic Vehicle Motion). The mod puts
    /// "AVO_Presets.xml" next to its dll; AVO only reads it on the player's click (never automatically - that would
    /// overwrite the player's own changes) and writes the result to slot 1. AVO contains no values of that mod.
    ///
    /// Format version 1 (agreed with the RVM maintainer):
    ///   &lt;AvoPresets formatVersion="1" source="..." sourceVersion="..." presetRevision="1" generated="2026-12-01[ 14:30]" author="..."&gt;
    ///     &lt;Preset category="&lt;VehicleOptions.Category&gt;" [vehicleType="&lt;VehicleInfo.VehicleType&gt;"] [fields] /&gt;
    ///     &lt;Vehicle name="&lt;prefab name&gt;" [fields] /&gt;
    ///   &lt;/AvoPresets&gt;
    /// Fields (all optional, game units, invariant culture): maxSpeed acceleration braking turning springs dampers
    /// leanMultiplier nodMultiplier. Missing fields / categories stay unchanged. Precedence: Vehicle, then Preset with
    /// vehicleType, then Preset without. Values are taken 1:1 (no braking >= acceleration rule, Workshop assets get
    /// them too). Invalid lines are skipped and logged; a broken file or a higher formatVersion aborts.
    /// </summary>
    /// <summary>Remembered per mod (by source name) after its last import: "last loaded" and the "new presets" hint.</summary>
    public sealed class ModPresetLoadedState
    {
        [System.Xml.Serialization.XmlAttribute("source")] public string Source;
        [System.Xml.Serialization.XmlAttribute("revision")] public int Revision;
        [System.Xml.Serialization.XmlAttribute("generated")] public string Generated;
    }

    internal static class ModPresets
    {
        internal const string FileName = "AVO_Presets.xml";
        internal const int SupportedFormatVersion = 1;

        // Stored in the settings file (element ModPresetsLoaded)
        internal static readonly List<ModPresetLoadedState> Loaded = new List<ModPresetLoadedState>();

        internal static ModPresetLoadedState GetLoaded(string source)
        {
            return Loaded.FirstOrDefault(s => string.Equals(s.Source, source, StringComparison.OrdinalIgnoreCase));
        }

        private sealed class Fields
        {
            internal float? MaxSpeed, Acceleration, Braking, Turning, Springs, Dampers, Lean, Nod;

            internal bool Any => MaxSpeed.HasValue || Acceleration.HasValue || Braking.HasValue || Turning.HasValue
                || Springs.HasValue || Dampers.HasValue || Lean.HasValue || Nod.HasValue;
        }

        /// <summary>Header of a preset file found in an active mod.</summary>
        internal sealed class PresetFile
        {
            internal string Path;
            internal string Source;
            internal string SourceVersion;
            internal string Author;
            internal string Generated;
            internal int Revision;          // 0 = not given
            internal int FormatVersion;
            internal string Error;          // set when the file can't be used
            internal string ModPath;        // folder of the active mod the file belongs to (the caller passes this)
            internal string ModName;

            internal ModPresetLoadedState LastLoaded => GetLoaded(Source);
            internal bool IsNewer => Revision > 0 && LastLoaded != null && Revision > LastLoaded.Revision;
        }

        /// <summary>Same folder? (separators and case do not matter)</summary>
        internal static bool SamePath(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            try
            {
                return string.Equals(Path.GetFullPath(a).TrimEnd('\\', '/'), Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Name of the mod in this folder (for the log), or null.</summary>
        internal static string ModNameOf(string modPath)
        {
            try
            {
                PluginManager.PluginInfo plugin = PluginManager.instance.GetPluginsInfo().FirstOrDefault(p => SamePath(p.modPath, modPath));
                if (plugin == null) return null;
                return (plugin.userModInstance as ICities.IUserMod)?.Name ?? plugin.name;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// The preset files of all active mods (one entry per mod). Only active mods count, so an entry disappears
        /// when its mod is disabled; no fixed path (Workshop folder, local copy).
        /// </summary>
        internal static List<PresetFile> FindAll()
        {
            List<PresetFile> found = new List<PresetFile>();
            try
            {
                List<PluginManager.PluginInfo> plugins = PluginManager.instance.GetPluginsInfo().Where(p => !string.IsNullOrEmpty(p.modPath)).ToList();
                foreach (PluginManager.PluginInfo plugin in plugins.Where(p => p.isEnabled))
                {
                    PresetFile file = FindFor(plugin, plugins);
                    if (file == null || found.Any(f => SamePath(f.Path, file.Path))) continue;
                    file.ModPath = plugin.modPath;
                    file.ModName = (plugin.userModInstance as ICities.IUserMod)?.Name ?? plugin.name;
                    if (file.Source == null) file.Source = file.ModName;
                    found.Add(file);
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception looking for mod preset files");
            }
            if (found.Count == 0) Logging.Message("no ", FileName, " found in the folders of the active mods");
            return found;
        }

        /// <summary>
        /// The preset file of one active mod: in its own folder, or - local copy (e.g. Addons\Mods\RVM) without the
        /// file - in another copy of the same mod (same dll name), e.g. the Workshop subscription disabled meanwhile.
        /// </summary>
        private static PresetFile FindFor(PluginManager.PluginInfo plugin, List<PluginManager.PluginInfo> plugins)
        {
            string path = Path.Combine(plugin.modPath, FileName);
            if (File.Exists(path)) return ReadHeader(path);

            HashSet<string> dlls = DllNames(plugin.modPath);
            if (dlls.Count == 0) return null;
            foreach (PluginManager.PluginInfo other in plugins)
            {
                if (other == plugin) continue;
                string otherPath = Path.Combine(other.modPath, FileName);
                if (File.Exists(otherPath) && DllNames(other.modPath).Overlaps(dlls))
                {
                    Logging.Message("preset file of active mod in ", plugin.modPath, " taken from ", other.modPath);
                    return ReadHeader(otherPath);
                }
            }
            return null;
        }

        private static HashSet<string> DllNames(string folder)
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (string dll in Directory.GetFiles(folder, "*.dll"))
                {
                    string name = Path.GetFileName(dll);
                    if (!name.StartsWith("CitiesHarmony", StringComparison.OrdinalIgnoreCase) && !name.StartsWith("0Harmony", StringComparison.OrdinalIgnoreCase))
                        names.Add(name);
                }
            }
            catch (Exception)
            {
                // unreadable folder: no match
            }
            return names;
        }

        private static PresetFile ReadHeader(string path)
        {
            PresetFile file = new PresetFile { Path = path };
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                XmlElement root = doc.DocumentElement;
                if (root == null || root.Name != "AvoPresets")
                {
                    file.Error = "root element is not AvoPresets";
                    return file;
                }

                file.Source = Attr(root, "source");   // missing: the mod's name (FindAll)
                file.SourceVersion = Attr(root, "sourceVersion");
                file.Author = Attr(root, "author");
                file.Generated = Attr(root, "generated");   // display only; an odd value is shown as it is
                int.TryParse(Attr(root, "formatVersion") ?? "1", NumberStyles.Integer, CultureInfo.InvariantCulture, out file.FormatVersion);
                if (!int.TryParse(Attr(root, "presetRevision"), NumberStyles.Integer, CultureInfo.InvariantCulture, out file.Revision) || file.Revision < 0)
                    file.Revision = 0;   // invalid revision: import works, just no hint

                if (file.FormatVersion > SupportedFormatVersion)
                    file.Error = "format version " + file.FormatVersion;
            }
            catch (Exception e)
            {
                file.Error = e.Message;
                Logging.Message("preset file ", path, " can't be read: ", e.Message);
            }
            return file;
        }

        /// <summary>
        /// Applies the file to all vehicles (or one category). Returns the number of vehicles changed; skipped lines
        /// of the file are counted in <paramref name="skipped"/>. Remembers revision and date on success.
        /// </summary>
        internal static int Apply(PresetFile file, VehicleOptions[] options, VehicleOptions.Category? onlyCategory, out int skipped)
        {
            skipped = 0;
            if (file == null || options == null || file.Error != null) return 0;

            XmlDocument doc = new XmlDocument();
            doc.Load(file.Path);

            var byCategory = new Dictionary<VehicleOptions.Category, Fields>();
            var byType = new Dictionary<KeyValuePair<VehicleOptions.Category, VehicleInfo.VehicleType>, Fields>();
            var byName = new Dictionary<string, Fields>();

            foreach (XmlNode node in doc.DocumentElement.ChildNodes)
            {
                if (!(node is XmlElement line)) continue;
                try
                {
                    Fields fields = ReadFields(line);
                    if (line.Name == "Preset")
                    {
                        VehicleOptions.Category category = (VehicleOptions.Category)Enum.Parse(typeof(VehicleOptions.Category), Attr(line, "category"));
                        string type = Attr(line, "vehicleType");
                        if (type == null) byCategory[category] = fields;
                        else byType[new KeyValuePair<VehicleOptions.Category, VehicleInfo.VehicleType>(category,
                            (VehicleInfo.VehicleType)Enum.Parse(typeof(VehicleInfo.VehicleType), type))] = fields;
                    }
                    else if (line.Name == "Vehicle")
                    {
                        string name = Attr(line, "name");
                        if (string.IsNullOrEmpty(name)) throw new FormatException("no name");
                        byName[name] = fields;
                    }
                    else
                    {
                        throw new FormatException("unknown element");
                    }
                }
                catch (Exception e)
                {
                    skipped++;
                    Logging.Message("preset file: line skipped (", e.Message, "): ", line.OuterXml);
                }
            }

            int changed = 0;
            foreach (VehicleOptions vehicle in options)
            {
                if (vehicle == null || vehicle.prefab == null) continue;
                if (onlyCategory.HasValue && vehicle.category != onlyCategory.Value) continue;

                if (!byName.TryGetValue(vehicle.prefab.name, out Fields f)
                    && !byType.TryGetValue(new KeyValuePair<VehicleOptions.Category, VehicleInfo.VehicleType>(vehicle.category, vehicle.prefab.m_vehicleType), out f)
                    && !byCategory.TryGetValue(vehicle.category, out f))
                    continue;
                if (!f.Any) continue;

                // The setters ignore values <= 0 (lean / nod may be 0)
                if (f.MaxSpeed.HasValue) vehicle.maxSpeed = f.MaxSpeed.Value;
                if (f.Acceleration.HasValue) vehicle.acceleration = f.Acceleration.Value;
                if (f.Braking.HasValue) vehicle.braking = f.Braking.Value;
                if (f.Turning.HasValue) vehicle.turning = f.Turning.Value;
                if (f.Springs.HasValue) vehicle.springs = f.Springs.Value;
                if (f.Dampers.HasValue) vehicle.dampers = f.Dampers.Value;
                if (f.Lean.HasValue) vehicle.leanMultiplier = f.Lean.Value;
                if (f.Nod.HasValue) vehicle.nodMultiplier = f.Nod.Value;
                changed++;
            }

            ModPresetLoadedState state = GetLoaded(file.Source);
            if (state == null) Loaded.Add(state = new ModPresetLoadedState { Source = file.Source });
            state.Revision = file.Revision;
            state.Generated = file.Generated ?? string.Empty;

            Logging.Message("presets of ", file.Source, " ", file.SourceVersion ?? "?", " (revision ", file.Revision.ToString(), ") applied to ",
                changed.ToString(), " vehicles", onlyCategory.HasValue ? " of category " + onlyCategory.Value : string.Empty,
                ", ", skipped.ToString(), " lines skipped");
            return changed;
        }

        private static Fields ReadFields(XmlElement line)
        {
            return new Fields
            {
                MaxSpeed = Number(line, "maxSpeed"),
                Acceleration = Number(line, "acceleration"),
                Braking = Number(line, "braking"),
                Turning = Number(line, "turning"),
                Springs = Number(line, "springs"),
                Dampers = Number(line, "dampers"),
                Lean = Number(line, "leanMultiplier"),
                Nod = Number(line, "nodMultiplier"),
            };
        }

        private static float? Number(XmlElement line, string name)
        {
            string text = Attr(line, name);
            if (text == null) return null;
            if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) || float.IsNaN(value) || float.IsInfinity(value))
                throw new FormatException(name + "=\"" + text + "\"");
            return value;
        }

        private static string Attr(XmlElement element, string name)
        {
            XmlAttribute attribute = element.Attributes[name];
            if (attribute == null) return null;
            string value = attribute.Value.Trim();
            return value.Length > 0 ? value : null;
        }
    }
}
