using System;
using System.IO;
using System.Xml;

namespace AdvancedVehicleOptionsUID
{
    /// <summary>
    /// Save slots for the vehicle configuration (1.10.0). Slot 1 "Standard" is the file AVO always used
    /// (AdvancedVehicleOptions_VehicleData.xml): the working set - autosave writes it, it matches the savegame.
    /// Slots 2-5 (AdvancedVehicleOptions_VehicleData_2.xml ... _5.xml) are archives: written only on request, never in
    /// the savegame. Loading one copies it into slot 1. Name, save time and AVO version are attributes of the file's
    /// root element, so a shared file shows its name to the receiver too.
    /// </summary>
    internal static class VehicleConfigSlots
    {
        internal const int Count = 5;
        internal const int MaxNameLength = 40;

        internal sealed class SlotInfo
        {
            internal int Slot;
            internal bool Exists;
            internal string Name;
            internal string Saved;
            internal string AvoVersion;
            internal int Vehicles;
        }

        internal static string Folder => AdvancedVehicleOptions.m_UserSettingsDir;

        internal static string GetPath(int slot)
        {
            return slot == 1
                ? AdvancedVehicleOptions.m_VehicleSettingsFile
                : Path.Combine(Folder, "AdvancedVehicleOptions_VehicleData_" + slot + ".xml");
        }

        internal static string FileName(int slot) => Path.GetFileName(GetPath(slot));

        /// <summary>
        /// Name, time and AVO version from the root element, and the number of vehicles - without loading the vehicles.
        /// </summary>
        internal static SlotInfo Read(int slot)
        {
            SlotInfo info = new SlotInfo { Slot = slot };
            string path = GetPath(slot);
            if (!File.Exists(path)) return info;

            info.Exists = true;
            try
            {
                using (XmlReader reader = XmlReader.Create(path))
                {
                    reader.MoveToContent();
                    info.Name = reader.GetAttribute("description");
                    info.Saved = reader.GetAttribute("saved");
                    info.AvoVersion = reader.GetAttribute("avoVersion");
                    while (reader.ReadToFollowing("VehicleOptions")) info.Vehicles++;
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "could not read save slot ", path);
            }

            if (info.Saved == null)
            {
                try { info.Saved = File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm"); }
                catch (Exception) { info.Saved = string.Empty; }
            }
            return info;
        }

        /// <summary>
        /// Name, time and AVO version for the next file written from the configuration (null name: slot 1).
        /// </summary>
        internal static void Stamp(string name)
        {
            Configuration config = AdvancedVehicleOptions.config;
            config.description = string.IsNullOrEmpty(name) ? null : name;
            config.saved = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            config.avoVersion = typeof(AVOMod).Assembly.GetName().Version.ToString(3);
        }

        /// <summary>
        /// Writes the current vehicle settings to a slot 2-5 under the given name (slot 1: normal export).
        /// </summary>
        internal static void Save(int slot, string name)
        {
            if (slot == 1)
            {
                AdvancedVehicleOptions.ExportVehicleDataConfig(true);
                return;
            }

            Stamp(name);
            AdvancedVehicleOptions.config.Serialize(GetPath(slot));
            Stamp(null);
            Logging.Message("vehicle configuration saved to slot ", slot.ToString(), " '", name, "'");
        }

        /// <summary>
        /// Loads a slot into the game. Slots 2-5 are then written to slot 1 at once (the new standard); the slot
        /// itself stays unchanged. The caller refreshes the window (optionList).
        /// </summary>
        internal static void Load(int slot)
        {
            DefaultOptions.RestoreAll();
            AdvancedVehicleOptions.ImportVehicleDataConfig(GetPath(slot));

            if (slot != 1)
            {
                Stamp(null);
                AdvancedVehicleOptions.config.Serialize(GetPath(1));
                Logging.Message("vehicle configuration of slot ", slot.ToString(), " loaded and written to slot 1");
            }
        }

        /// <summary>
        /// Changes the name stored in the file of a slot 2-5.
        /// </summary>
        internal static bool Rename(int slot, string name)
        {
            if (slot == 1) return false;
            try
            {
                string path = GetPath(slot);
                XmlDocument document = new XmlDocument();
                document.Load(path);
                document.DocumentElement.SetAttribute("description", name);
                document.Save(path);
                return true;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "could not rename save slot ", slot.ToString());
                return false;
            }
        }

        /// <summary>
        /// Deletes the file of a slot 2-5 for good (asked before).
        /// </summary>
        internal static bool Delete(int slot)
        {
            if (slot == 1) return false;
            try
            {
                File.Delete(GetPath(slot));
                Logging.Message("save slot ", slot.ToString(), " deleted");
                return true;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "could not delete save slot ", slot.ToString());
                return false;
            }
        }
    }
}
