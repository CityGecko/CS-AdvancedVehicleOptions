using AdvancedVehicleOptionsUID.Compatibility;
using AdvancedVehicleOptionsUID.GUI;
using ColossalFramework;
using ColossalFramework.Globalization;
using ColossalFramework.IO;
using ColossalFramework.Plugins;
using ColossalFramework.UI;
using ICities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using CitiesHarmony.API;

namespace AdvancedVehicleOptionsUID
{
    public class AVOMod : IUserMod

    {
        public static string ModName => "Advanced Vehicle Options";
        // Game version this build is made and tested for (shown in the title and in "What's New")
        public const string GameVersion = "1.21.2-f5";

        // 1.11.0: the AVO window shows only this; the mod list (Name) adds the game patch
        public const string VersionLabel = "1.11.0 Beta 2";   // beta for testers; final: "1.11.0"

        public static string Version => VersionLabel + " Patch " + GameVersion;

        /// <summary>Build time of this DLL (from AssemblyInformationalVersion "1.10.0+yyyy-MM-dd HH:mm"), or empty.</summary>
        public static string BuildTime
        {
            get
            {
                try
                {
                    object[] attributes = typeof(AVOMod).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false);
                    if (attributes.Length == 0) return string.Empty;
                    string informational = ((System.Reflection.AssemblyInformationalVersionAttribute)attributes[0]).InformationalVersion;
                    int plus = informational.IndexOf('+');
                    return plus >= 0 ? informational.Substring(plus + 1) : string.Empty;
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }

        // Reflection handle for OptionsMainPanel's private OnLocaleChanged(), used to refresh the options panel after switching AVO's own language dropdown, without needing a game restart.
        private static readonly MethodInfo OptionsPanelLocaleChanged = typeof(OptionsMainPanel).GetMethod("OnLocaleChanged", BindingFlags.NonPublic | BindingFlags.Instance);

        // Rebuilds the options panel after the language dropdown has finished its selection event.
        private static System.Collections.IEnumerator RebuildOptionsPanelNextFrame(OptionsMainPanel optionsPanel)
        {
            yield return null;
            try
            {
                if (optionsPanel != null)
                {
                    OptionsPanelLocaleChanged.Invoke(optionsPanel, null);
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception refreshing options panel after language change");
            }
        }
      
        public string Name => ModName + " " + Version;

        public AVOMod()
        {
            try
            {
                // Creating setting file (only the shell of the hotkey's SavedInputKey - the real value is ToggleKey in
                // AdvancedVehicleOptions_Settings.xml). The game creates the mod instance again (e.g. back in the main
                // menu): registering twice threw "An element with the same key already exists" and deleted the file.
                if (GameSettings.FindSettingsFileByName(AdvancedVehicleOptions.settingsFileName) == null)
                {
                    GameSettings.AddSettingsFile([new() { fileName = AdvancedVehicleOptions.settingsFileName }]);
                }
            }
            catch (Exception e)
            {
                Logging.Error("Couldn't load/create the setting file.");
                Logging.LogException(e);
            }
        }

        public string Description
        {
            get { return (Translations.Translate("AVO_DESC")); }        // The Mod Description in the Content Manager
        }

        public void OnEnabled()
        {
            // Load the settings file.
            ModSettings.Load();
            HarmonyHelper.DoOnHarmonyReady(() => Patcher.PatchAll());

            // 1.10.0: notice in the main menu if the original No Big Truck is used instead of Revisited
            Compatibility.NoBigTruckRevisitedHint.Schedule();
        }

        public void OnDisabled()
        {
            if (HarmonyHelper.IsHarmonyInstalled) Patcher.UnpatchAll();
        }

        /// <summary>
        /// 1.10.0: long check box texts (translations) wrap onto a second line instead of running out of the options
        /// page; the check box grows with its text.
        /// </summary>
        private static void WrapCheckBoxLabels(UIComponent root)
        {
            if (root == null) return;
            foreach (UICheckBox checkBox in root.GetComponentsInChildren<UICheckBox>())
            {
                UILabel label = checkBox.label;
                UIComponent group = checkBox.parent;
                if (label == null || group == null || group.width <= 0f) continue;

                float labelWidth = group.width - checkBox.relativePosition.x - label.relativePosition.x - 20f;
                if (labelWidth <= 50f) continue;

                // The box is anchored to the vertical centre - keep it level with the first line when the text wraps
                foreach (UIComponent child in checkBox.components)
                {
                    if (child == label) continue;
                    Vector3 position = child.relativePosition;
                    child.anchor = UIAnchorStyle.Left | UIAnchorStyle.Top;
                    child.relativePosition = position;
                }
                label.anchor = UIAnchorStyle.Left | UIAnchorStyle.Top;

                label.autoSize = false;
                label.wordWrap = true;
                label.autoHeight = true;
                label.width = labelWidth;
                checkBox.width = label.relativePosition.x + labelWidth;
                checkBox.height = Mathf.Max(checkBox.height, label.relativePosition.y + label.height + 2f);
            }
        }

        /// <summary>Takes an option out of its group, so the group closes up (a disabled component keeps its space).</summary>
        private static void RemoveOption(UIComponent component)
        {
            component.parent?.RemoveUIComponent(component);
            UnityEngine.Object.Destroy(component.gameObject);
        }

        /// <summary>
        /// 1.10.0: the options page in three tabs (General, Mod compatibility, Utilities). Each tab panel gets its own
        /// UIHelper, so the groups are built as before. Returns false (one page as before) if the tabs can't be built.
        /// </summary>
        private static bool AddOptionTabs(UIHelperBase helper, out UIHelperBase general, out UIHelperBase compatibility,
            out UIHelperBase utilities, out UITabContainer container)
        {
            general = compatibility = utilities = helper;
            container = null;
            try
            {
                UIComponent root = ((UIHelper)helper).self as UIComponent;
                if (root == null) return false;
                float width = Mathf.Floor(root.width - 20f);
                UITabstrip strip = AlgernonCommons.UI.UITabstrips.AddTabstrip(root, 0f, 0f, width, 40f, out container, 32f);
                float tabWidth = Mathf.Floor(width / 3f) - 2f;
                general = new UIHelper(AlgernonCommons.UI.UITabstrips.AddTextTab(strip, Translations.Translate("AVO_OPT_TAB_GEN"), 0, out _, tabWidth, true));
                compatibility = new UIHelper(AlgernonCommons.UI.UITabstrips.AddTextTab(strip, Translations.Translate("AVO_OPT_TAB_COMP"), 1, out _, tabWidth, true));
                utilities = new UIHelper(AlgernonCommons.UI.UITabstrips.AddTextTab(strip, Translations.Translate("AVO_OPT_TAB_UTIL"), 2, out _, tabWidth, true));
                strip.selectedIndex = 0;
                return true;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception building the option tabs - one page instead");
                general = compatibility = utilities = helper;
                container = null;
                return false;
            }
        }

        /// <summary>The tab pages lay out their groups themselves but do not grow: size them (and the container) to the content.</summary>
        private static void FitOptionTabs(UITabContainer container)
        {
            if (container == null) return;
            SizeOptionTabs(container);
            for (int i = 0; i < container.components.Count; i++)
            {
                // The tabstrip hides the other pages only on the first click - at the start all three were shown on top
                // of each other
                container.components[i].isVisible = i == 0;
            }

            // The groups get their final size only later (in a loaded city e.g. after the layout of the options
            // panel), so the pages were too short and the last group was cut off: size again on every change and
            // whenever the options are shown.
            foreach (UIComponent page in container.components)
            {
                foreach (UIComponent group in page.components)
                {
                    group.eventSizeChanged += (c, size) => SizeOptionTabs(container);
                }
            }
            if (container.parent != null) container.parent.eventVisibilityChanged += (c, visible) => { if (visible) SizeOptionTabs(container); };
        }

        private static bool s_sizingTabs;

        /// <summary>Container and pages as high as the tallest page (largest of: sum of the groups, lowest group edge).</summary>
        private static void SizeOptionTabs(UITabContainer container)
        {
            if (s_sizingTabs || container == null) return;
            s_sizingTabs = true;
            try
            {
                float tallest = 0f;
                foreach (UIComponent page in container.components)
                {
                    float sum = 0f, bottom = 0f;
                    UIPanel panel = page as UIPanel;
                    foreach (UIComponent child in page.components)
                    {
                        sum += child.height + (panel != null ? panel.autoLayoutPadding.vertical : 0);
                        bottom = Mathf.Max(bottom, child.relativePosition.y + child.height);
                    }
                    tallest = Mathf.Max(tallest, Mathf.Max(sum, bottom) + 10f);
                }
                if (Mathf.Abs(container.height - tallest) < 0.5f) return;
                container.height = tallest;
                foreach (UIComponent page in container.components) page.height = tallest;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception sizing the option tabs");
            }
            finally
            {
                s_sizingTabs = false;
            }
        }

        private static readonly Color32 ModActiveColor = new Color32(120, 205, 120, 255);
        private static readonly Color32 ModInactiveColor = new Color32(150, 150, 150, 255);
        private static readonly Color32 ModHoverColor = new Color32(180, 230, 255, 255);

        /// <summary>
        /// One line in the compatibility tab: a mod AVO works with and whether it is active. A click opens its Workshop
        /// page (1.11.0): the version that is active, otherwise the first of <paramref name="workshopIDs"/>.
        /// </summary>
        private static void AddModStatus(UIHelperBase group, string modName, bool active, string tooltip, params ulong[] workshopIDs)
        {
            UIComponent panel = ((UIHelper)group).self as UIComponent;
            if (panel == null) return;
            UILabel label = panel.AddUIComponent<UILabel>();
            label.text = modName + ": " + Translations.Translate(active ? "AVO_OPT_COMP_ACTIVE" : "AVO_OPT_COMP_INACTIVE");
            Color32 color = active ? ModActiveColor : ModInactiveColor;
            label.textColor = color;
            label.padding = new RectOffset(4, 0, 2, 2);

            string open = Translations.Translate("AVO_MOD_MP81");
            label.tooltip = string.IsNullOrEmpty(tooltip) ? open : tooltip + "\n\n" + open;
            label.isInteractive = true;
            label.eventMouseEnter += (c, p) => label.textColor = ModHoverColor;
            label.eventMouseLeave += (c, p) => label.textColor = color;
            label.eventClick += (c, p) => WorkshopLink.Open(WorkshopLink.ActiveOrFirst(workshopIDs));
        }

        /// <summary>A version of a mod in the compatibility tab: short name and its Workshop IDs.</summary>
        private struct ModVersion
        {
            internal string Name;
            internal ulong[] WorkshopIDs;
        }

        /// <summary>
        /// 1.11.0: a mod with several versions (Improved Public Transport 2, 3, 4) - the status, then one link per
        /// version ("| IPT2 | IPT3 | IPT4"); the active version is green. The name itself is no link.
        /// </summary>
        private static void AddModStatus(UIHelperBase group, string modName, bool active, string tooltip, ModVersion[] versions)
        {
            UIComponent panel = ((UIHelper)group).self as UIComponent;
            if (panel == null) return;

            UIPanel row = panel.AddUIComponent<UIPanel>();
            row.autoLayout = true;
            row.autoLayoutDirection = LayoutDirection.Horizontal;
            row.width = panel.width;

            UILabel label = row.AddUIComponent<UILabel>();
            label.text = modName + ": " + Translations.Translate(active ? "AVO_OPT_COMP_ACTIVE" : "AVO_OPT_COMP_INACTIVE");
            label.textColor = active ? ModActiveColor : ModInactiveColor;
            label.padding = new RectOffset(4, 0, 2, 2);
            label.tooltip = tooltip;
            float height = label.height;

            string open = Translations.Translate("AVO_MOD_MP81");
            foreach (ModVersion version in versions)
            {
                UILabel separator = row.AddUIComponent<UILabel>();
                separator.text = "|";
                separator.textColor = ModInactiveColor;
                separator.padding = new RectOffset(12, 0, 2, 2);

                ulong[] ids = version.WorkshopIDs;
                bool versionActive = ids.Any(IsWorkshopModActive);
                Color32 color = versionActive ? ModActiveColor : ModInactiveColor;

                UILabel link = row.AddUIComponent<UILabel>();
                link.text = version.Name;
                link.textColor = color;
                link.padding = new RectOffset(12, 0, 2, 2);
                link.tooltip = open;
                link.isInteractive = true;
                link.eventMouseEnter += (c, p) => link.textColor = ModHoverColor;
                link.eventMouseLeave += (c, p) => link.textColor = color;
                link.eventClick += (c, p) => WorkshopLink.Open(WorkshopLink.ActiveOrFirst(ids));
                height = Mathf.Max(height, link.height);
            }
            row.height = height;
        }

        private static bool IsWorkshopModActive(ulong workshopID)
        {
            try
            {
                return PluginManager.instance.GetPluginsInfo().Any(p => p.isEnabled && p.publishedFileID.AsUInt64 == workshopID);
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>Is a mod with this name active (Realistic Vehicle Motion has no other check in AVO)?</summary>
        private static bool IsModActive(string name)
        {
            try
            {
                return PluginManager.instance.GetPluginsInfo().Any(p => p.isEnabled
                    && ((p.userModInstance as IUserMod)?.Name ?? string.Empty).IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            try
            {
                AddOptionTabs(helper, out UIHelperBase tabGeneral, out UIHelperBase tabCompatibility, out UIHelperBase tabUtilities, out UITabContainer tabContainer);

                // 1.10.0: two groups by purpose - Display (what the window shows) and Behaviour (what AVO does);
                // debug logging is in the Support group of the Utilities tab.
                // Short title: the long version (beta, date, game patch) is shown in the mod list on the left
                UIHelperBase Group_Display = tabGeneral.AddGroup(Translations.Translate("AVO_OPT_GRP_DISPLAY") + " - " + ModName + " " + GUI.WhatsNew.CurrentVersion);

                // Checkbox for Language Option

                UIDropDown Language_DropDown = (UIDropDown)Group_Display.AddDropdown(Translations.Translate("TRN_CHOICE"), Translations.LanguageList, Translations.Index, (value) =>
                {
                    Translations.Index = value;
                    ModSettings.Save();

                    // 1.10.0: the AVO window (if a city is loaded) switches language right away, too.
                    AdvancedVehicleOptions.RebuildGUI();

                    // Force the options panel to rebuild with the new language, same as when the game's own UI language changes.
                    // Done one frame later: rebuilding here would destroy this dropdown while it is still handling
                    // its own selection event (NullReferenceException in UIDropDown.OnSelectedIndexChanged).
                    try
                    {
                        OptionsMainPanel optionsPanel = UIView.library.Get<OptionsMainPanel>("OptionsPanel");
                        if (optionsPanel != null && OptionsPanelLocaleChanged != null)
                        {
                            optionsPanel.StartCoroutine(RebuildOptionsPanelNextFrame(optionsPanel));
                        }
                    }
                    catch (Exception e)
                    {
                        Logging.LogException(e, "exception refreshing options panel after language change");
                    }
                });

                Language_DropDown.tooltip = Translations.Translate("TRN_TOOLTIP");
                Language_DropDown.autoSize = false;
                Language_DropDown.width = 350f;

                // 1.10.0: order of the categories in the AVO window
                UIDropDown CategoryOrder_DropDown = (UIDropDown)Group_Display.AddDropdown(Translations.Translate("AVO_OPT_GEN_CATORDER"),
                    new[] { Translations.Translate("AVO_OPT_GEN_CATORDER_STD"), Translations.Translate("AVO_OPT_GEN_CATORDER_ABC") },
                    AdvancedVehicleOptions.CategoryOrderAlphabetical ? 1 : 0, (value) =>
                {
                    AdvancedVehicleOptions.CategoryOrderAlphabetical = value == 1;
                    ModSettings.Save();
                    AdvancedVehicleOptions.RebuildGUI();   // the window keeps the chosen category and vehicle
                });
                CategoryOrder_DropDown.tooltip = Translations.Translate("AVO_OPT_GEN_CATORDER_TT");
                CategoryOrder_DropDown.autoSize = false;
                CategoryOrder_DropDown.width = 350f;

                // 1.10.0: trailers below their engine (indented) - off: plain alphabetical list as before
                UICheckBox GroupTrailers_Box = (UICheckBox)Group_Display.AddCheckbox(Translations.Translate("AVO_OPT_GEN_GROUPTRAILERS"), AdvancedVehicleOptions.GroupTrailers, (b) =>
                {
                    AdvancedVehicleOptions.GroupTrailers = b;
                    ModSettings.Save();
                    AdvancedVehicleOptions.RebuildGUI();
                });
                GroupTrailers_Box.tooltip = Translations.Translate("AVO_OPT_GEN_GROUPTRAILERS_TT");

                // Checkbox for SpeedUnitOption kmh vs mph	

                UICheckBox SpeedUnitOptions_Box = (UICheckBox)Group_Display.AddCheckbox(Translations.Translate("AVO_OPT_BAL_UNITS"), AdvancedVehicleOptions.SpeedUnitOption, (b) =>
                {
                    AdvancedVehicleOptions.SpeedUnitOption = b;
                    ModSettings.Save();
                    AdvancedVehicleOptions.UpdateOptionPanelInfo();
                });

                SpeedUnitOptions_Box.tooltip = Translations.Translate("AVO_OPT_BAL_UNITS_TT");

                // Checkbox for GUI Button

                UICheckBox HideButton_Box = (UICheckBox)Group_Display.AddCheckbox(Translations.Translate("AVO_OPT_GEN_GUI"), AdvancedVehicleOptions.HideGUIbutton, (b) =>
                {
                    AdvancedVehicleOptions.HideGUIbutton = b;
                    AdvancedVehicleOptions.UpdateGUI();
                    ModSettings.Save();
                });

                HideButton_Box.tooltip = Translations.Translate("AVO_OPT_GEN_GUI_TT");

                // Datafield for Hot Key

                HideButton_Box.parent.gameObject.AddComponent<OptionsKeymapping>();

                UIHelperBase Group_Behaviour = tabGeneral.AddGroup(Translations.Translate("AVO_OPT_GRP_BEHAVIOUR"));

                // Checkbox for Autosave Config

                UICheckBox AutoSaveVehicleConfig_Box = (UICheckBox)Group_Behaviour.AddCheckbox(Translations.Translate("AVO_OPT_GEN_ASAVE"), AdvancedVehicleOptions.AutoSaveVehicleConfig, (b) =>
                {
                    AdvancedVehicleOptions.AutoSaveVehicleConfig = b;
                    ModSettings.Save();
                    AdvancedVehicleOptions.UpdateOptionPanelInfo();
                });

                AutoSaveVehicleConfig_Box.tooltip = Translations.Translate("AVO_OPT_GEN_ASAVE_TT");

                // 1.10.0: question before removing driving / parked vehicles
                UICheckBox AskRemove_Box = (UICheckBox)Group_Behaviour.AddCheckbox(Translations.Translate("AVO_OPT_GEN_ASKREMOVE"), AdvancedVehicleOptions.AskBeforeRemoving, (b) =>
                {
                    AdvancedVehicleOptions.AskBeforeRemoving = b;
                    ModSettings.Save();
                });
                AskRemove_Box.tooltip = Translations.Translate("AVO_OPT_GEN_ASKREMOVE_TT");

                // 1.11.0: assign trucks to another industry (symbol in the vehicle options; assignments stay when off)
                UICheckBox TruckClass_Box = (UICheckBox)Group_Behaviour.AddCheckbox(Translations.Translate("AVO_OPT_GEN_TRUCKCLASS"), AdvancedVehicleOptions.AllowTruckClassChange, (b) =>
                {
                    AdvancedVehicleOptions.AllowTruckClassChange = b;
                    ModSettings.Save();
                    AdvancedVehicleOptions.RefreshShownVehicle();
                });
                TruckClass_Box.tooltip = Translations.Translate("AVO_OPT_GEN_TRUCKCLASS_TT");

                // Checkbox for Trailer Sync setting

                UICheckBox TrailerSync_Box = (UICheckBox)Group_Behaviour.AddCheckbox(Translations.Translate("AVO_OPT_SYNC"), AdvancedVehicleOptions.RememberSyncTrailerSetting, (b) =>
                {
                    AdvancedVehicleOptions.RememberSyncTrailerSetting = b;
                    ModSettings.Save();
                });

                TrailerSync_Box.tooltip = Translations.Translate("AVO_OPT_SYNC_TT");

                // Checkbox for validating services

                UICheckBox ValidateMissingServices_Box = (UICheckBox)Group_Behaviour.AddCheckbox(Translations.Translate("AVO_OPT_GEN_SERVICE"), AdvancedVehicleOptions.OnLoadValidateServices, (b) =>
                {
                    AdvancedVehicleOptions.OnLoadValidateServices = b;
                    ModSettings.Save();
                });

                ValidateMissingServices_Box.tooltip = Translations.Translate("AVO_OPT_GEN_SERVICE_TT");

                // Checkbox for Game Balancing	

                UICheckBox ExtendedValues_Box = (UICheckBox)Group_Behaviour.AddCheckbox(Translations.Translate("AVO_OPT_BAL_EXT"), AdvancedVehicleOptions.ShowMoreVehicleOptions, (b) =>
                {
                    AdvancedVehicleOptions.ShowMoreVehicleOptions = b;
                    ModSettings.Save();
                });

                ExtendedValues_Box.tooltip = Translations.Translate("AVO_OPT_BAL_EXT_TT");

                // Section for Compatibility

                UIHelperBase Group_Compatibility = tabCompatibility.AddGroup(Translations.Translate("AVO_OPT_COMP"));

                // Checkbox for Overriding Incompability Warnings

                UICheckBox DisplayCompatibility_Box = (UICheckBox)Group_Compatibility.AddCheckbox(Translations.Translate("AVO_OPT_COMP_MODS"), AdvancedVehicleOptions.OverrideCompatibilityWarnings, (b) =>
                {
                    AdvancedVehicleOptions.OverrideCompatibilityWarnings = b;
                    ModSettings.Save();
                });

                DisplayCompatibility_Box.tooltip = Translations.Translate("AVO_OPT_COMP_MODS_TT");

                // 1.10.0: the mods AVO works with and whether they are active; the setting for a mod follows below
                // only while it is active
                Group_Compatibility.AddSpace(6);
                AddModStatus(Group_Compatibility, "Improved Public Transport", IPTCompatibilityPatch.IsIPTActive(), Translations.Translate("AVO_OPT_COMP_MODS_TT"), new[]
                {
                    new ModVersion { Name = "IPT2", WorkshopIDs = new[] { 928128676UL, 2802148604UL } },   // with the r6.0.0 preview
                    new ModVersion { Name = "IPT3", WorkshopIDs = new[] { 3690061052UL } },
                    new ModVersion { Name = "IPT4", WorkshopIDs = new[] { 3773802930UL } },
                });
                AddModStatus(Group_Compatibility, "Improved Public Transport Essentials", IPTCompatibilityPatch.IsIPTEssentialsActive(), string.Empty, 3714961481UL);
                AddModStatus(Group_Compatibility, "Transport Lines Manager", TLMCompatibilityPatch.IsTLMActive(), Translations.Translate("AVO_OPT_COMP_MODS_TT"), 3007903394UL, 1312767991UL);
                AddModStatus(Group_Compatibility, "No Big Truck", NoBigTruckCompatibilityPatch.IsNBTActive() || NoBigTruckCompatibilityPatch.IsNBTBetaActive(), Translations.Translate("AVO_OPT_COMP_NBT_TT"), NoBigTruckRevisitedHint.RevisitedWorkshopID, 2069057130UL);
                AddModStatus(Group_Compatibility, "Realistic Vehicle Motion", IsModActive("Realistic Vehicle Motion"), Translations.Translate("AVO_OPT_COMP_RVM_TT"), 3847339014UL);
                AddModStatus(Group_Compatibility, "Additional Freight Transporters", ModUtils.GetEnabledAssembly("AdditionalFreightTransporters") != null, Translations.Translate("AVO_OPT_COMP_AFT_TT"), 3124442037UL);
                Group_Compatibility.AddSpace(6);

                // Default = True, as AVO shall color shared mod setting values in red.

                // Checkbox for No Big Trucks

                UICheckBox NoBigTrucks_Box = (UICheckBox)Group_Compatibility.AddCheckbox(Translations.Translate("AVO_OPT_COMP_NBT"), AdvancedVehicleOptions.ControlTruckDelivery, (b) =>
                {
                    AdvancedVehicleOptions.ControlTruckDelivery = b;
                    ModSettings.Save();
                });

                NoBigTrucks_Box.tooltip = Translations.Translate("AVO_OPT_COMP_NBT_TT");
                // True, if AVO shall be enabled to classify Generic Industry vehicles as Large Vehicles, so No Big Trucks can suppress the dispatch to small buildings.

                // Grey out only if NO version of No Big Truck is active (before: unless the original AND the beta
                // were active at the same time, so the option could never be changed)
                if (!NoBigTruckCompatibilityPatch.IsNBTActive() && !NoBigTruckCompatibilityPatch.IsNBTBetaActive())
                {
                    RemoveOption(NoBigTrucks_Box);   // mod not active: no check box and no gap (disabled ones kept their space)
                }

                // XML Editor Section / XML created by Steam Workshop user @Testicle https://steamcommunity.com/profiles/76561198058010907

                UIHelperBase Group_XMLEdit = tabUtilities.AddGroup(Translations.Translate("AVO_OPT_SUP_XMLEDIT"));

                UIButton XMLEditor_Button = (UIButton)Group_XMLEdit.AddButton(Translations.Translate("AVO_OPT_SUP_OPENXML"), () =>
                {
                    var plugin = CitiesSkylinesPaths.GetCurrentPlugin();
                    string AVOmodPath = plugin?.modPath;

                    string XMLEditorFile = Path.Combine(Path.Combine(AVOmodPath, "XMLEditor"), "avo-xml-editor3.html");

                    Logging.Message("Workshop XML Editor Path: " + XMLEditorFile);

                    Application.OpenURL("file:///" + XMLEditorFile);

                });
                XMLEditor_Button.textScale = 0.8f;

                // Support Section with Wiki and Output-Log	

                UIHelperBase Group_Support = tabUtilities.AddGroup(Translations.Translate("AVO_OPT_SUP"));

                // Checkbox for Debug Setting

                UICheckBox DebugMsg_Box = (UICheckBox)Group_Support.AddCheckbox(Translations.Translate("AVO_OPT_GEN_DEBUG"), Logging.detailLogging, (b) =>
                {
                    Logging.detailLogging = b;
                    ModSettings.Save();
                });

                DebugMsg_Box.tooltip = Translations.Translate("AVO_OPT_GEN_DEBUG_TT");

                UIButton Wikipedia_Button = (UIButton)Group_Support.AddButton(Translations.Translate("AVO_OPT_SUP_WIKI"), () =>
                {
                    SimulationManager.instance.SimulationPaused = true;
                    Application.OpenURL("https://github.com/CityGecko/CS-AdvancedVehicleOptions/wiki");
                });
                Wikipedia_Button.textScale = 0.8f;

                UIButton OutputLog_Button = (UIButton)Group_Support.AddButton(Translations.Translate("AVO_OPT_SUP_LOG"), () =>
                {
                    Utils.OpenInFileBrowser(Application.dataPath);
                });
                OutputLog_Button.textScale = 0.8f;

                UIButton AVOLog_Button = (UIButton)Group_Support.AddButton(Translations.Translate("AVO_OPT_SUP_SET"), () =>
                {
                    // Utils.OpenInFileBrowser(Application.streamingAssetsPath);
                    Utils.OpenInFileBrowser(DataLocation.localApplicationData);
                });
                AVOLog_Button.textScale = 0.8f;
                AVOLog_Button.tooltip = (Translations.Translate("AVO_OPT_SUP_SET_TT"));

                UIButton Crowdin_Button = (UIButton)Group_Support.AddButton(Translations.Translate("AVO_OPT_SUP_CROWDIN"), () =>
                {
                    SimulationManager.instance.SimulationPaused = true;
                    Application.OpenURL("https://crowdin.com/project/cs-advancedvehicleoptions");
                });
                Crowdin_Button.textScale = 0.8f;

                WrapCheckBoxLabels(((UIHelper)helper).self as UIComponent);
                FitOptionTabs(tabContainer);
            }
            catch (Exception e)
            {
                Logging.Error("OnSettingsUI failed");
                Logging.LogException(e);
            }
        }
    }
    public static class CitiesSkylinesPaths
    {
        public static PluginManager.PluginInfo GetCurrentPlugin()
        {
            var assembly = Assembly.GetExecutingAssembly();

            foreach (var plugin in PluginManager.instance.GetPluginsInfo())
            {
                try
                {
                    var instances = plugin.GetInstances<IUserMod>();

                    if (instances.Any(i => i.GetType().Assembly == assembly))
                    {
                        return plugin;
                    }
                }
                catch
                {
                    // manche Plugins werfen hier Exceptions → ignorieren
                }
            }

            return null;
        }
    }

    public class AdvancedVehicleOptionsLoader : LoadingExtensionBase
    {
        private static AdvancedVehicleOptions instance;

        #region LoadingExtensionBase overrides
        /// <summary>
        /// Called when the level (game, map editor, asset editor) is loaded
        /// </summary>
        public override void OnLevelLoaded(LoadMode mode)
        {
            try
            {
                // Is it an actual game ?
                if (mode != LoadMode.LoadGame && mode != LoadMode.NewGame && mode != LoadMode.NewGameFromScenario)
                {
                    DefaultOptions.Clear();
			        Logging.Error("AVO Incompatible GameMode " + mode);
                    return;
                }

                //Singleton<GuideManager>.instance.TutorialDisabled = true;

                AdvancedVehicleOptions.isGameLoaded = true;

                if (instance != null)
                {
                    GameObject.DestroyImmediate(instance.gameObject);
                }

                instance = new GameObject("AdvancedVehicleOptions").AddComponent<AdvancedVehicleOptions>();

                try
                {
                    // Note: vehicle titles no longer need a locale reload here - VehicleOptions.localizedName
                    // resolves them live on every read instead of caching them at load time (see VehicleOptions.cs),
                    // which already picks up a language switch without this. ForceReload() was tried here
                    // first but turned out to be unnecessary once that fix was in, and is a suspect for a
                    // separate "Already in the same thread" exception seen when toggling district/campus
                    // policies, so it's been removed rather than left in as a redundant no-op.
                    DefaultOptions.BuildVehicleInfoDictionary();
                    VehicleOptions.Clear();
                    Logging.Message("UIMainPanel created");
                }
                catch
                {
                    Logging.Error("Could not create UIMainPanel");

                    if (instance != null)
                        GameObject.Destroy(instance.gameObject);

                    return;
                }

                try
                {
                    var additionalFreightTransporters = ModUtils.GetEnabledAssembly("AdditionalFreightTransporters");

                    if (additionalFreightTransporters != null)
                    {
                        VehicleOptions.cargoFerryType = additionalFreightTransporters.GetType("AdditionalFreightTransporters.AI.CargoFerryAI");

                        if (VehicleOptions.cargoFerryType != null)
                        {
                            VehicleOptions.cargoFerryCapacityField = VehicleOptions.cargoFerryType.GetField("m_cargoCapacity", BindingFlags.Public | BindingFlags.Instance);
                        }

                        VehicleOptions.cargoHelicopterType = additionalFreightTransporters.GetType("AdditionalFreightTransporters.AI.CargoHelicopterAI");

                        if (VehicleOptions.cargoHelicopterType != null)
                        {
                            VehicleOptions.cargoHelicopterCapacityField = VehicleOptions.cargoHelicopterType.GetField("m_cargoCapacity", BindingFlags.Public | BindingFlags.Instance);
                        }
                    }
                }

                catch { }

                // new EnumerableActionThread(BrokenAssetsFix);
            }
            catch (Exception e)
            {
                if (instance != null)
                    GameObject.Destroy(instance.gameObject);
                Logging.LogException(e);
            }
        }

        /// <summary>
        /// Called when the level is unloaded
        /// </summary>
        public override void OnLevelUnloading()
        {
            try
            {
                Logging.Message("Restoring default values");
                DefaultOptions.RestoreAll();
                DefaultOptions.Clear();

                if (instance != null)
                    GameObject.Destroy(instance.gameObject);

                AdvancedVehicleOptions.isGameLoaded = false;
            }
            catch (Exception e)
            {
                Logging.LogException(e);
            }
        }
        #endregion
    }

    public class AdvancedVehicleOptions : MonoBehaviour
    {
        public const string settingsFileName = "AdvancedVehicleOptionsSettings";

        internal static bool AutoSaveVehicleConfig;
        internal static bool RememberSyncTrailerSetting;
        internal static bool LastSyncTrailerSetting;
        internal static bool HideGUIbutton;
        internal static bool OnLoadValidateServices;
        internal static bool SpeedUnitOption;
        internal static bool ShowMoreVehicleOptions;
        internal static bool CategoryOrderAlphabetical;
        internal static bool GroupTrailers = true;          // 1.10.0: trailers below their engine, indented
        internal static bool AskBeforeRemoving = true;      // 1.10.0: question before "Remove Driving / Parked"   // 1.10.0: category list alphabetical instead of AVO's order
        internal static bool AllowTruckClassChange;         // 1.11.0: truck class symbol in the vehicle options (default off)
        internal static bool OverrideCompatibilityWarnings;
        internal static bool ControlTruckDelivery;

        internal static bool hasAfterDarkDLC;
        internal static bool hasSnowfallDLC;
        internal static bool HasNaturalDisastersDLC;
        internal static bool hasMassTransitDLC;
        internal static bool hasParkLifeDLC;
        internal static bool hasIndustriesDLC;
        internal static bool hasSunsetHarborDLC;
        internal static bool hasAirportDLC;
        internal static bool hasFinancialDistricsDLC;
        internal static bool hasRaceDayDLC;

        internal static GUI.UIMainPanel m_mainPanel;

        private static VehicleInfo m_removeInfo;
        private static VehicleInfo m_removeParkedInfo;

        private static readonly string m_OldSettingsDir = ColossalFramework.IO.DataLocation.currentDirectory;
        private static readonly string m_OldConfigFileName = "AdvancedVehicleOptionsUID.xml";

        internal static readonly string m_UserSettingsDir = ColossalFramework.IO.DataLocation.localApplicationData;
        private static string m_VehicleConfigFileName = "AdvancedVehicleOptions_VehicleData.xml";
        internal static string m_VehicleSettingsFile = Path.Combine(m_UserSettingsDir, m_VehicleConfigFileName);

        public static bool isGameLoaded = false;
        public static Configuration config = new Configuration();

        // One-shot bookkeeping for the toggle hotkey (reset when the combo is released).
        private bool hotkeyProcessed;

        public void Start()
        {
            // 1.10.0: a change of the game's language rebuilds the AVO window right away (AVO's own language: see the
            // dropdown in the mod options). Only relevant while AVO follows the game language.
            LocaleManager.eventLocaleChanged += OnGameLocaleChanged;

            try
            {
                hasAfterDarkDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kAfterDLCAppID);
                hasSnowfallDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kWinterDLCAppID);
                HasNaturalDisastersDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kNaturalDisastersDLCAppID);
                hasMassTransitDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kMotionDLCAppID);
                hasParkLifeDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kParksDLCAppID);
                hasIndustriesDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kIndustryDLCAppID);
                hasSunsetHarborDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kUrbanDLCAppID);
                hasAirportDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kAirportDLCAppID); // Checking for Stand Type requirement: is AirportDLC installed
                hasFinancialDistricsDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kFinancialDistrictsDLCAppID);
                hasRaceDayDLC = ColossalFramework.PlatformServices.PlatformService.IsDlcInstalled(SteamHelper.kRacesAndParadesDLCAppID);
                   
                // Loading config
                AdvancedVehicleOptions.InitVehicleDataConfig();

                // Always log vehicle classes that have no enabled vehicle because of AVO settings - visible in player logs
                foreach (VehicleClassKey key in VehicleClassCheck.GetClassesEmptiedByAVO())
                {
                    Logging.KeyMessage("vehicle class ", VehicleClassCheck.GetClassLabel(key.itemClass), " / ", key.vehicleType.ToString(),
                                       " has no enabled vehicle (all disabled in AVO), the game cannot use vehicles of this class. Affected vehicles: ",
                                       VehicleClassCheck.GetVehicleNames(key), " (", VehicleClassCheck.GetClassName(key), ")");
                }

                if (AdvancedVehicleOptions.OnLoadValidateServices)
                {
                    AdvancedVehicleOptions.CheckAllServicesValidity();
                }

                m_mainPanel = GameObject.FindObjectOfType<GUI.UIMainPanel>();
                UpdateGUI();

                // 1.10.0: AVO button in the game's vehicle info panels
                GUI.VehicleInfoButtons.Create();

                // No Big Truck Revisited notice, if it was not checked in the main menu
                Compatibility.NoBigTruckRevisitedHint.CheckAfterLevelLoaded();
            }
            catch (Exception e)
            {
                Logging.Error("UI initialization failed.");
                Logging.LogException(e);

                GameObject.Destroy(gameObject);
            }
        }

        /// <summary>
        /// Toggle-hotkey polling. Runs on the Unity main thread every frame (including
        /// while paused), which is the only thread Unity guarantees Input.GetKey on.
        /// The old implementation polled from ThreadingExtensionBase.OnUpdate, i.e. the
        /// simulation thread, was armed once and never disarmed.
        /// </summary>
        private void Update()
        {
            SavedInputKey savedKey = ModSettings.ToggleSavedKey;
            if (savedKey.Key == KeyCode.None) return;

            if (!Input.GetKey(savedKey.Key))
            {
                hotkeyProcessed = false;
                return;
            }

            // Modifiers have to *exactly match* settings, e.g. "alt-O" must not trigger on "ctrl-alt-O".
            bool altPressed = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.AltGr);
            bool ctrlPressed = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            bool shiftPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            if (altPressed != savedKey.Alt || ctrlPressed != savedKey.Control || shiftPressed != savedKey.Shift)
            {
                hotkeyProcessed = false;
                return;
            }

            if (hotkeyProcessed) return;
            hotkeyProcessed = true;

            GUI.UIMainPanel panel = m_mainPanel;
            if (panel == null) return;
            panel.TogglePanel();
        }

        public void OnDestroy()
        {
            LocaleManager.eventLocaleChanged -= OnGameLocaleChanged;
            GUI.VehicleInfoButtons.Destroy();
        }

        private static void OnGameLocaleChanged()
        {
            // Index 0 = "use game language"; with a fixed AVO language nothing changes in the window.
            if (Translations.Index == 0) RebuildGUI();
        }

        /// <summary>
        /// Rebuilds the AVO window in the current language (1.10.0). Category, search text, selected vehicle and
        /// visibility are kept (UIMainPanel.s_pendingState, applied at the end of its Start).
        /// </summary>
        public static void RebuildGUI()
        {
            if (!isGameLoaded || m_mainPanel == null) return;

            // The game reports one language change several times: a window created by the first report and not started
            // yet is built in the new language anyway - destroying it before its Start broke the UI (3.12.2026, Korean)
            if (!m_mainPanel.Started)
            {
                Logging.Message("AVO window not started yet - no second rebuild");
                return;
            }

            try
            {
                // A rebuild still waiting for the new window's Start keeps its state (several events in a row)
                if (GUI.UIMainPanel.s_pendingState == null) GUI.UIMainPanel.s_pendingState = m_mainPanel.CaptureState();
                Logging.Message("rebuilding the AVO window, reopen: ", GUI.UIMainPanel.s_pendingState.visible.ToString());
                m_mainPanel.ReleaseToolbarTab();
                GameObject.Destroy(m_mainPanel.gameObject);
                m_mainPanel = null;
                UpdateGUI();
                Logging.Message("AVO window rebuilt after a language change");
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception rebuilding the AVO window after a language change");
            }
        }

        public static void UpdateGUI()
        {
            if (!isGameLoaded) return;

            // The main panel always exists while a game is loaded - "Hide GUI button" only removes its toolbar
            // tab, the panel stays reachable via the hotkey. When the option changes, the panel is rebuilt so the
            // toolbar integration is added or removed cleanly (UIMainPanel.Start / OnDestroy).
            if (m_mainPanel != null && m_mainPanel.withToolbarTab == HideGUIbutton)
            {
                GameObject.Destroy(m_mainPanel.gameObject);
                m_mainPanel = null;
            }

            if (m_mainPanel == null)
            {
                m_mainPanel = UIView.GetAView().AddUIComponent(typeof(GUI.UIMainPanel)) as GUI.UIMainPanel;
            }

        }

        /// <summary>1.11.0: shows the selected vehicle again (an option changed what its panel contains).</summary>
        internal static void RefreshShownVehicle()
        {
            GUI.UIOptionPanel panel = m_mainPanel?.m_optionPanel;
            if (panel == null || panel.m_options?.prefab == null) return;
            panel.Show(panel.m_options);
        }

        public static void UpdateOptionPanelInfo()
           
        {
             if ((m_mainPanel != null) && (m_mainPanel.isVisible == true))
            {
                if (AdvancedVehicleOptions.AutoSaveVehicleConfig == true)
                {
                    m_mainPanel.m_autosave.isVisible = AutoSaveVehicleConfig;
                }

                if (AdvancedVehicleOptions.AutoSaveVehicleConfig == false)
                {
                    m_mainPanel.m_autosave.isVisible = AutoSaveVehicleConfig;
                }

                m_mainPanel.m_optionPanel.RefreshSpeedUnit();
            }
        }

/// <summary>
/// Init the Vehicle Data Configuration (not the Mod Configuration)A
/// </summary>
public static void InitVehicleDataConfig()
        {

        // Store modded values
        DefaultOptions.StoreAllModded();

            if (config.data != null)
            {
                config.DataToOptions();

                // Remove unneeded options
                List<VehicleOptions> optionsList = new List<VehicleOptions>();

                for (uint i = 0; i < config.options.Length; i++)
                {
                    if (config.options[i] != null && config.options[i].prefab != null) optionsList.Add(config.options[i]);
                }

                config.options = optionsList.ToArray();
            }
            else if (File.Exists(m_VehicleSettingsFile))
            {
                // Import config from Standard Filename
                ImportVehicleDataConfig();
                return;
            }
            else
            {
                // If Configuration has not been found, try to find the old config file
                if (File.Exists(m_OldConfigFileName))

                {
                    Logging.Message("Old vehicle configuration file found. Importing  old values and converting to Filename: " + Path.Combine(m_OldSettingsDir, m_OldConfigFileName));

                    m_VehicleSettingsFile = m_OldConfigFileName;

                    // Import config from Old Filename and export to the new filename
                    ImportVehicleDataConfig();

                    m_VehicleSettingsFile = Path.Combine(m_UserSettingsDir, m_VehicleConfigFileName);
                    config.Serialize(m_VehicleSettingsFile);

                    Logging.Message("Old vehicle configuration file converted to new file. New Filename: " + m_VehicleSettingsFile);

                    return;
                }

                else
                {
                    // No config file has been found at all...
                    Logging.Message("No vehicle configuration found. Default values will be used.");
                }
            }

            // Checking for new vehicles
            CompileVehiclesList();

            // Checking for conflicts
            DefaultOptions.CheckForConflicts();

            // Update existing vehicles
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateCapacityUnits(null));
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateBackEngines(null));

            Logging.Message("Vehicle Configuration initialized");
            LogVehicleListSteamID();
        }


/// Import the configuration file
        public static void ImportVehicleDataConfig() => ImportVehicleDataConfig(m_VehicleSettingsFile);

        // 1.10.0: entries in the last imported file and how many of them exist in this game (save slots: message about
        // vehicles that are missing, e.g. assets of someone else that are not subscribed)
        internal static int LastImportTotal;
        internal static int LastImportFound;

        public static void ImportVehicleDataConfig(string file)
        {
            LastImportTotal = 0;
            LastImportFound = 0;

            if (!File.Exists(file))
            {
                Logging.Message("Vehicle Configuration file not found.");
                return;
            }

            config.Deserialize(file);
            LastImportTotal = config.data != null ? config.data.Length : 0;

            if (config.options == null)
            {
                Logging.Message("Vehicle Configuration empty. Default values will be used.");
            }
            else
            {
                // Remove unneeded options
                List<VehicleOptions> optionsList = new List<VehicleOptions>();

                for (uint i = 0; i < config.options.Length; i++)
                {
                    if (config.options[i] != null && config.options[i].prefab != null) optionsList.Add(config.options[i]);
                }

                config.options = optionsList.ToArray();
                LastImportFound = optionsList.Count;
            }

            // Checking for new vehicles
            CompileVehiclesList();

            // Checking for conflicts
            DefaultOptions.CheckForConflicts();

            // Update existing vehicles
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateCapacityUnits(null));
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateBackEngines(null));

            Logging.Message("Vehicle Configuration imported from Filename: " + file);
            LogVehicleListSteamID();
        }

        public static void ResetVehicleDataConfig()
        {  
            // Checking for conflicts
            DefaultOptions.CheckForConflicts();

            // Update existing vehicles
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateCapacityUnits(null));
            SimulationManager.instance.AddAction(() => VehicleOptions.UpdateBackEngines(null));

            Logging.Message("Vehicle Configuration reset");
        }

        /// <summary>
        /// Export the configuration file
        /// </summary>
        public static void ExportVehicleDataConfig(bool isManual)
        {
            // display a message for the user in the panel, if Autosave is not active and button was pressed manually

            if ((AutoSaveVehicleConfig == true) && (isManual == false))
            {
                Logging.Message("Vehicle Configuration will be auto-exported to Filename: " + m_VehicleSettingsFile);
                VehicleConfigSlots.Stamp(null);
                config.Serialize(m_VehicleSettingsFile);
            }

            if (isManual == true)
            {
                Logging.Message("Vehicle Configuration will be exported to Filename: " + m_VehicleSettingsFile);
                VehicleConfigSlots.Stamp(null);
                config.Serialize(m_VehicleSettingsFile);
                // Same window style as the other AVO messages; the path on its own line so it can be copied
                GUI.UIConfirmModal.ShowMessage("Advanced Vehicle Options", Translations.Translate("AVO_MOD_AV01").TrimEnd() + "\n\n" + m_VehicleSettingsFile);
            }
        }

        public static void CheckAllServicesValidity()
        {
            // Same check and texts as the warning marker in the category dropdown (CategoryWarnings): categories without
            // any enabled vehicle and game vehicle classes emptied by AVO. (1.10.0: the DLC availability check used the
            // previous category's name - categoryList[i] instead of categoryList[i + 1].)
            CategoryWarnings.Refresh();
            string message = CategoryWarnings.GetAllText();

            if (message != "")
            {
                // Own scrollable window (with "Copy text") - the game's ExceptionPanel cuts off longer lists
                GUI.UIConfirmModal.ShowMessage("Advanced Vehicle Options", message.Trim('\n'), warning: true);
            }
        }

        public static bool CheckServiceValidity(VehicleOptions.Category service)
        {
            if (config == null || config.options == null) return true;

            int count = 0;

            for (int i = 0; i < config.options.Length; i++)
            {
                if (config.options[i].category == service)
                {
                    if(config.options[i].enabled) return true;
                    count++;
                }
            }

            return count == 0;
        }

        /// <summary>1.10.0: number of driving or parked vehicles of a prefab (null: all), for the question before removing.</summary>
        internal static int CountVehicles(VehicleInfo prefab, bool parked)
        {
            int count = 0;
            if (parked)
            {
                VehicleParked[] buffer = VehicleManager.instance.m_parkedVehicles.m_buffer;
                for (int i = 1; i < buffer.Length; i++)
                {
                    if ((buffer[i].m_flags & (ushort)VehicleParked.Flags.Created) == 0 || buffer[i].Info == null) continue;
                    if (prefab == null || buffer[i].Info == prefab) count++;
                }
            }
            else
            {
                Vehicle[] buffer = VehicleManager.instance.m_vehicles.m_buffer;
                for (int i = 1; i < buffer.Length; i++)
                {
                    if ((buffer[i].m_flags & Vehicle.Flags.Created) == 0 || buffer[i].Info == null) continue;
                    if (prefab == null || buffer[i].Info == prefab) count++;
                }
            }
            return count;
        }

        public static void ClearVehicles(VehicleOptions options, bool parked)
        {
            if (parked)
            {
                if(options == null)
                {
                    SimulationManager.instance.AddAction(ActionRemoveParkedAll);
                    return;
                }
                
                m_removeParkedInfo = options.prefab;
                SimulationManager.instance.AddAction(ActionRemoveParked);
            }
            else
            {
                if (options == null)
                {
                    SimulationManager.instance.AddAction(ActionRemoveExistingAll);
                    return;
                }

                m_removeInfo = options.prefab;
                SimulationManager.instance.AddAction(ActionRemoveExisting);
            }
        }

        public static void ActionRemoveExisting()
        {
            VehicleInfo info = m_removeInfo;
            Array16<Vehicle> vehicles = VehicleManager.instance.m_vehicles;

            for (int i = 0; i < vehicles.m_buffer.Length; i++)
            {
                if (vehicles.m_buffer[i].Info != null)
                {
                    if (info == vehicles.m_buffer[i].Info)
                        VehicleManager.instance.ReleaseVehicle((ushort)i);
                }
            }
        }

        public static void ActionRemoveParked()
        {
            VehicleInfo info = m_removeParkedInfo;
            Array16<VehicleParked> parkedVehicles = VehicleManager.instance.m_parkedVehicles;

            for (int i = 0; i < parkedVehicles.m_buffer.Length; i++)
            {
                if (parkedVehicles.m_buffer[i].Info != null)
                {
                    if (info == parkedVehicles.m_buffer[i].Info)
                        VehicleManager.instance.ReleaseParkedVehicle((ushort)i);
                }
            }
        }

        public static void ActionRemoveExistingAll()
        {
            for (int i = 0; i < VehicleManager.instance.m_vehicles.m_buffer.Length; i++)
            {
                VehicleManager.instance.ReleaseVehicle((ushort)i);
            }
        }

        public static void ActionRemoveParkedAll()
        {
            for (int i = 0; i < VehicleManager.instance.m_parkedVehicles.m_buffer.Length; i++)
            {
                VehicleManager.instance.ReleaseParkedVehicle((ushort)i);
            }
        }

        private static int ParseVersion(string version)
        {
            if (version.IsNullOrWhiteSpace()) return 0;

			int a;
            int v = 0;
            string[] t = version.Split('.');

            for (int i = 0; i < t.Length; i++)
            {
                v *= 100;
                if (int.TryParse(t[i], out a))
                    v += a;
            }

            return v;
        }

        // <summary>
        // Check if there are new vehicles and add them to the options list
        // </summary>
        private static void CompileVehiclesList()
        {
            List<VehicleOptions> optionsList = new List<VehicleOptions>();
            if (config.options != null) optionsList.AddRange(config.options);

            for (uint i = 0; i < PrefabCollection<VehicleInfo>.PrefabCount(); i++)
            {
                VehicleInfo prefab = PrefabCollection<VehicleInfo>.GetPrefab(i);

                if (prefab == null || ContainsPrefab(prefab)) continue;

                // New vehicle
                VehicleOptions options = new VehicleOptions();
                options.SetPrefab(prefab);

                optionsList.Add(options);
            }

            if (config.options != null)
                Logging.KeyMessage("Found " + (optionsList.Count - config.options.Length) + " new vehicle(s)");
            else
                Logging.KeyMessage("Found " + optionsList.Count + " new vehicle(s)");

            config.options = optionsList.ToArray();
        }

        private static bool ContainsPrefab(VehicleInfo prefab)
        {
            if (config.options == null) return false;
            for (int i = 0; i < config.options.Length; i++)
            {
                if (config.options[i].prefab == prefab) return true;
            }
            return false;
        }

        private static void LogVehicleListSteamID()
        {
            StringBuilder steamIDs = new StringBuilder("Vehicle Steam IDs : ");

            for (int i = 0; i < config.options.Length; i++)
            {
                if (config.options[i] != null && config.options[i].name.Contains("."))
                {
                    steamIDs.Append(config.options[i].name.Substring(0, config.options[i].name.IndexOf(".")));
                    steamIDs.Append(",");
                }
            }
            steamIDs.Length--;

            Logging.KeyMessage(steamIDs.ToString());
        }

        private static bool IsAICustom(VehicleAI ai)
        {
            Type type = ai.GetType();
            return (type != typeof(AmbulanceAI) ||
                type != typeof(BusAI) ||
                type != typeof(CargoTruckAI) ||
                type != typeof(FireTruckAI) ||
                type != typeof(GarbageTruckAI) ||
                type != typeof(HearseAI) ||
                type != typeof(PassengerCarAI) ||
                type != typeof(PoliceCarAI)) ||
				type != typeof(TaxiAI) ||
				type != typeof(TramAI) ||
				type != typeof(MaintenanceTruckAI) ||
				type != typeof(WaterTruckAI) ||
				type != typeof(ParkMaintenanceVehicleAI) ||
				type != typeof(SnowTruckAI) ||
				type != typeof(CableCarAI) ||
				type != typeof(TrolleybusAI) ||
				type != typeof(PassengerFerryAI) ||
				type != typeof(PassengerBlimpAI) ||
				type != typeof(PostVanAI) ||
                type != typeof(PassengerHelicopterAI) ||
                type != typeof(BankVanAI) ;

        }

    }
}
