using System;
using System.Collections.Generic;
using System.Linq;
using ColossalFramework;
using ColossalFramework.UI;
using UnityEngine;

using UIUtils = SamsamTS.UIUtils;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// Save slots of the vehicle configuration (1.10.0, opened by Import and Export): slot 1 "Standard" and four named
    /// archive slots, each with Load / Save / Rename / Delete; "Open folder" shows the files (to share them).
    /// Same style as the other AVO windows (blue title bar, modal, Escape closes).
    /// </summary>
    public class UISlotWindow : UIPanel
    {
        private const float WIDTH = 780f;
        private const float MARGIN = 12f;
        private const float ROW_HEIGHT = 58f;
        private const float NAME_WIDTH = 250f;
        private const float BUTTON_WIDTH = 104f;
        private const float BUTTON_GAP = 6f;

        private static readonly Color32 TitleColor = new Color32(110, 110, 110, 255);

        private sealed class Row
        {
            internal int Slot;
            internal UITextField Name;
            internal UILabel FixedName;
            internal UILabel Info;
            internal UIButton Load;
            internal UIButton Save;
            internal UIButton Rename;
            internal UIButton Delete;
            internal VehicleConfigSlots.SlotInfo State;
        }

        private readonly List<Row> m_rows = new List<Row>();
        private bool m_closed;

        private static UISlotWindow s_instance;

        // Set by Open before Start runs
        private static bool s_openedByMod;
        private static string s_callerPath;

        /// <summary>
        /// Opens the window (only once at a time). <paramref name="openedByMod"/>: opened by another mod (ExternalApi) -
        /// the preset entry of <paramref name="callerPath"/> (its mod folder) is highlighted; without a folder the
        /// first mod preset entry.
        /// </summary>
        public static void Open(bool openedByMod = false, string callerPath = null)
        {
            if (s_instance != null) return;
            s_openedByMod = openedByMod;
            s_callerPath = callerPath;
            s_instance = UIView.GetAView().AddUIComponent(typeof(UISlotWindow)) as UISlotWindow;
        }

        public override void Start()
        {
            base.Start();

            backgroundSprite = "UnlockingPanel2";
            canFocus = true;
            isInteractive = true;
            width = WIDTH;

            UITitleBar titleBar = AddUIComponent<UITitleBar>();
            titleBar.iconSprite = "InfoIconTrafficCongestion";
            titleBar.title = Translations.Translate("AVO_MOD_MP86");
            titleBar.closeButton.eventClick += (c, p) => Close();
            titleBar.backgroundSprite = "ListItemHighlight";
            titleBar.color = TitleColor;

            float y = 52f;
            for (int slot = 1; slot <= VehicleConfigSlots.Count; slot++)
            {
                m_rows.Add(AddRow(slot, y));
                y += ROW_HEIGHT;
            }

            // Presets provided by other mods (e.g. Realistic Vehicle Motion), one entry per active mod with the file -
            // placed before AVO's own realistic values. Opened by a mod: its entry is highlighted.
            List<Compatibility.ModPresets.PresetFile> files = Compatibility.ModPresets.FindAll();
            Compatibility.ModPresets.PresetFile highlighted = null;
            if (s_openedByMod && files.Count > 0)
            {
                highlighted = string.IsNullOrEmpty(s_callerPath)
                    ? files[0]
                    : files.FirstOrDefault(f => Compatibility.ModPresets.SamePath(f.ModPath, s_callerPath));
                if (highlighted == null) Logging.Message("the calling mod has no ", Compatibility.ModPresets.FileName, " - no entry highlighted");
            }
            foreach (Compatibility.ModPresets.PresetFile file in files)
            {
                y += AddModPresetRow(y, file, file == highlighted);
            }

            // Built-in entry: realistic driving values (load only)
            y += AddRealisticRow(y, false);
            y += AddRealisticRow(y, true);

            // Bottom: open the folder (left), close (right)
            y += 4f;
            UIButton folder = CreateButton(Translations.Translate("AVO_MOD_MP94"), 180f);
            folder.relativePosition = new Vector3(MARGIN, y);
            folder.tooltip = Translations.Translate("AVO_MOD_MP102");
            folder.eventClick += (c, p) => ColossalFramework.Utils.OpenInFileBrowser(VehicleConfigSlots.Folder);

            UIButton close = CreateButton(Translations.Translate("AVO_MOD_MP95"), 120f);
            close.relativePosition = new Vector3(WIDTH - MARGIN - close.width, y);
            close.eventClick += (c, p) => Close();

            height = y + 30f + MARGIN;
            Vector2 screen = GetUIView().GetScreenResolution();
            relativePosition = new Vector3(Mathf.Floor((screen.x - width) / 2), Mathf.Floor((screen.y - height) / 2));

            RefreshRows();

            UIView.PushModal(this);
            Show(true);
            Focus();

            TooltipPlacement.Attach(this);
        }

        private Row AddRow(int slot, float y)
        {
            Row row = new Row { Slot = slot };

            UILabel number = AddUIComponent<UILabel>();
            number.text = slot.ToString();
            number.textScale = 1.3f;
            number.relativePosition = new Vector3(MARGIN, y + 2f);

            float nameX = MARGIN + 28f;
            if (slot == 1)
            {
                row.FixedName = AddUIComponent<UILabel>();
                row.FixedName.text = Translations.Translate("AVO_MOD_MP87");
                row.FixedName.textScale = 1f;
                row.FixedName.relativePosition = new Vector3(nameX + 4f, y + 5f);
                row.FixedName.tooltip = Translations.Translate("AVO_MOD_MP103");
            }
            else
            {
                row.Name = UIUtils.CreateTextField(this);
                row.Name.size = new Vector2(NAME_WIDTH, 26f);
                row.Name.horizontalAlignment = UIHorizontalAlignment.Left;
                row.Name.maxLength = VehicleConfigSlots.MaxNameLength;
                row.Name.relativePosition = new Vector3(nameX, y);
                row.Name.tooltip = Translations.Translate("AVO_MOD_MP100");
            }

            row.Info = AddUIComponent<UILabel>();
            row.Info.textScale = 0.7f;
            row.Info.textColor = new Color32(185, 185, 185, 255);
            row.Info.relativePosition = new Vector3(nameX + 4f, y + 31f);

            float x = WIDTH - MARGIN - 4 * BUTTON_WIDTH - 3 * BUTTON_GAP;
            row.Load = CreateButton(Translations.Translate("AVO_MOD_MP90"), BUTTON_WIDTH);
            row.Load.relativePosition = new Vector3(x, y);
            row.Load.eventClick += (c, p) => OnLoad(row);

            row.Save = CreateButton(Translations.Translate("AVO_MOD_MP91"), BUTTON_WIDTH);
            row.Save.relativePosition = new Vector3(x + (BUTTON_WIDTH + BUTTON_GAP), y);
            row.Save.eventClick += (c, p) => OnSave(row);

            if (slot != 1)
            {
                row.Rename = CreateButton(Translations.Translate("AVO_MOD_MP92"), BUTTON_WIDTH);
                row.Rename.relativePosition = new Vector3(x + 2 * (BUTTON_WIDTH + BUTTON_GAP), y);
                row.Rename.eventClick += (c, p) => OnRename(row);
                // 1.11.0: only for a changed name (Escape restores the text without eventTextChanged)
                row.Name.eventTextChanged += (c, t) => UpdateRename(row);
                row.Name.eventTextCancelled += (c, t) => UpdateRename(row);
                row.Name.eventLostFocus += (c, p) => UpdateRename(row);

                row.Delete = CreateButton(Translations.Translate("AVO_MOD_MP93"), BUTTON_WIDTH);
                row.Delete.relativePosition = new Vector3(x + 3 * (BUTTON_WIDTH + BUTTON_GAP), y);
                row.Delete.eventClick += (c, p) => OnDelete(row);
            }

            // Thin separator under the row
            UISprite line = AddUIComponent<UISprite>();
            line.spriteName = "ContentManagerItemBackground";
            line.color = new Color32(90, 90, 90, 255);
            line.size = new Vector2(WIDTH - 2 * MARGIN, 1f);
            line.relativePosition = new Vector3(MARGIN, y + ROW_HEIGHT - 8f);

            return row;
        }

        private static readonly Color32 ModerateColor = new Color32(255, 205, 40, 255);   // yellow
        private static readonly Color32 HighColor = new Color32(255, 105, 45, 255);       // red-orange

        /// <summary>
        /// Built-in entry: "Realistic values", "Load" in the same column as for the slots, the difficulty behind it
        /// (yellow / red-orange), the description wrapped over the full width below. Returns the height of the row.
        /// </summary>
        private float AddRealisticRow(float y, bool hard)
        {
            UISprite icon = AddUIComponent<UISprite>();
            icon.spriteName = "InfoIconTrafficCongestion";
            icon.size = new Vector2(24f, 24f);
            icon.relativePosition = new Vector3(MARGIN - 4f, y + 2f);

            float x = WIDTH - MARGIN - 4 * BUTTON_WIDTH - 3 * BUTTON_GAP;
            UIButton load = CreateButton(Translations.Translate("AVO_MOD_MP90"), BUTTON_WIDTH);
            load.relativePosition = new Vector3(x, y);
            load.eventClick += (c, p) => OnLoadRealistic(hard);

            float nameX = MARGIN + 32f;
            UILabel name = AddUIComponent<UILabel>();
            name.text = Translations.Translate("AVO_MOD_MP116");
            name.textScale = 1f;
            name.autoSize = true;
            float nameRoom = x - 12f - nameX;
            if (name.width > nameRoom) name.textScale = Mathf.Max(0.75f, nameRoom / name.width);   // long translations
            name.relativePosition = new Vector3(nameX, y + 5f);

            UILabel difficulty = AddUIComponent<UILabel>();
            difficulty.text = Translations.Translate(hard ? "AVO_MOD_MP118" : "AVO_MOD_MP117");
            difficulty.textScale = 0.9f;
            difficulty.textColor = hard ? HighColor : ModerateColor;
            difficulty.relativePosition = new Vector3(x + BUTTON_WIDTH + 12f, y + 6f);

            UILabel info = AddUIComponent<UILabel>();
            info.textScale = 0.7f;
            info.textColor = new Color32(185, 185, 185, 255);
            info.autoSize = false;
            info.wordWrap = true;
            info.autoHeight = true;
            info.width = WIDTH - MARGIN - nameX;
            info.text = Translations.Translate(hard ? "AVO_MOD_MP114" : "AVO_MOD_MP105");
            info.relativePosition = new Vector3(nameX, y + 31f);

            return Mathf.Max(ROW_HEIGHT, 31f + info.height + 10f);
        }

        private static readonly Color32 MaintainerColor = new Color32(255, 255, 255, 255);   // white (the difficulty colours stay for AVO's own entries)

        private sealed class ModPresetRow
        {
            internal Compatibility.ModPresets.PresetFile File;
            internal bool Highlighted;      // entry of the mod that opened the window
            internal UIButton Load;
            internal UILabel Status;
        }

        private readonly List<ModPresetRow> m_modPresetRows = new List<ModPresetRow>();

        /// <summary>
        /// Entry for the preset file of another mod: its name, "Load", "Provided by mod maintainer" behind it, below
        /// version, creation date and author from the file, and the last loaded revision or a hint on a newer one.
        /// </summary>
        private float AddModPresetRow(float y, Compatibility.ModPresets.PresetFile file, bool highlighted)
        {
            ModPresetRow row = new ModPresetRow { File = file, Highlighted = highlighted };
            m_modPresetRows.Add(row);

            // Opened from this mod: frame the entry so it is found at once
            UISlicedSprite highlight = null;
            if (highlighted)
            {
                highlight = AddUIComponent<UISlicedSprite>();
                // Same blue as the selected vehicle in the list ("selected")
                highlight.spriteName = "ListItemHighlight";
                highlight.color = new Color32(255, 255, 255, 255);
                highlight.opacity = 0.55f;
                highlight.relativePosition = new Vector3(MARGIN - 8f, y - 6f);
            }

            UISprite icon = AddUIComponent<UISprite>();
            icon.spriteName = "InfoIconTrafficCongestion";
            icon.size = new Vector2(24f, 24f);
            icon.relativePosition = new Vector3(MARGIN - 4f, y + 2f);

            float x = WIDTH - MARGIN - 4 * BUTTON_WIDTH - 3 * BUTTON_GAP;
            row.Load = CreateButton(Translations.Translate("AVO_MOD_MP90"), BUTTON_WIDTH);
            row.Load.relativePosition = new Vector3(x, y);
            row.Load.eventClick += (c, p) => OnLoadModPresets(row);

            float nameX = MARGIN + 32f;
            UILabel name = AddUIComponent<UILabel>();
            name.text = file.Source;
            name.textScale = 1f;
            name.autoSize = true;
            float nameRoom = x - 12f - nameX;
            if (name.width > nameRoom) name.textScale = Mathf.Max(0.75f, nameRoom / name.width);
            name.relativePosition = new Vector3(nameX, y + 5f);

            UILabel provided = AddUIComponent<UILabel>();
            provided.text = Translations.Translate("AVO_MOD_MP119");
            provided.textScale = 0.9f;
            provided.textColor = MaintainerColor;
            provided.relativePosition = new Vector3(x + BUTTON_WIDTH + 12f, y + 6f);

            // Version, created, author (each only if the file has it)
            List<string> parts = new List<string>();
            if (!string.IsNullOrEmpty(file.SourceVersion)) parts.Add(string.Format(Translations.Translate("AVO_MOD_MP120"), file.SourceVersion));
            if (file.Revision > 0) parts.Add(string.Format(Translations.Translate("AVO_MOD_MP121"), file.Revision));
            if (!string.IsNullOrEmpty(file.Generated)) parts.Add(string.Format(Translations.Translate("AVO_MOD_MP122"), file.Generated));
            if (!string.IsNullOrEmpty(file.Author)) parts.Add(string.Format(Translations.Translate("AVO_MOD_MP123"), file.Author));

            UILabel info = AddUIComponent<UILabel>();
            info.textScale = 0.7f;
            info.textColor = new Color32(185, 185, 185, 255);
            info.autoSize = false;
            info.wordWrap = true;
            info.autoHeight = true;
            info.width = WIDTH - MARGIN - nameX;
            info.text = file.Error != null ? Translations.Translate("AVO_MOD_MP129") : string.Join(", ", parts.ToArray());
            info.tooltip = file.Path;
            info.relativePosition = new Vector3(nameX, y + 31f);

            row.Status = AddUIComponent<UILabel>();
            row.Status.textScale = 0.7f;
            row.Status.relativePosition = new Vector3(nameX, y + 31f + info.height + 3f);
            RefreshModPresetRow(row);

            float rowHeight = 31f + info.height + 3f + 14f + 10f;

            UISprite line = AddUIComponent<UISprite>();
            line.spriteName = "ContentManagerItemBackground";
            line.color = new Color32(90, 90, 90, 255);
            line.size = new Vector2(WIDTH - 2 * MARGIN, 1f);
            line.relativePosition = new Vector3(MARGIN, y + rowHeight - 6f);

            if (highlight != null)
            {
                highlight.size = new Vector2(WIDTH - 2 * MARGIN + 16f, rowHeight + 2f);
                highlight.SendToBack();
            }

            return rowHeight + 4f;
        }

        private void RefreshModPresetRow(ModPresetRow row)
        {
            Compatibility.ModPresets.PresetFile file = row.File;
            Compatibility.ModPresetLoadedState last = file.LastLoaded;

            row.Load.isEnabled = file.Error == null;
            if (file.Error != null)
            {
                row.Status.text = file.Error;
                row.Status.textColor = HighColor;
            }
            else if (file.IsNewer)
            {
                row.Status.text = string.Format(Translations.Translate("AVO_MOD_MP125"), file.Revision, file.Generated ?? "?");
                row.Status.textColor = ModerateColor;
            }
            else if (last != null)
            {
                row.Status.text = string.Format(Translations.Translate("AVO_MOD_MP124"), last.Revision,
                    string.IsNullOrEmpty(last.Generated) ? "?" : last.Generated);
                row.Status.textColor = new Color32(185, 185, 185, 255);
            }
            else
            {
                row.Status.text = Translations.Translate("AVO_MOD_MP126");
                row.Status.textColor = new Color32(185, 185, 185, 255);
            }
        }

        private void OnLoadModPresets(ModPresetRow row)
        {
            Compatibility.ModPresets.PresetFile file = row.File;
            if (file == null || file.Error != null) return;

            UIMainPanel mainPanel = AdvancedVehicleOptions.m_mainPanel;
            VehicleOptions.Category? category = mainPanel?.SelectedCategory;

            Action<bool, bool> apply = (yes, onlyCategory) =>
            {
                if (!yes) return;
                try
                {
                    int changed = Compatibility.ModPresets.Apply(file, AdvancedVehicleOptions.config.options, onlyCategory ? category : null, out int skipped);
                    ModSettings.Save();   // remember revision and date

                    // Result goes to slot 1, like loading a slot
                    VehicleConfigSlots.Stamp(null);
                    AdvancedVehicleOptions.config.Serialize(VehicleConfigSlots.GetPath(1));
                    if (mainPanel != null) mainPanel.optionList = AdvancedVehicleOptions.config.options;

                    string done = onlyCategory && category.HasValue
                        ? string.Format(Translations.Translate("AVO_MOD_MP128"), file.Source, changed, mainPanel.SelectedCategoryName)
                        : string.Format(Translations.Translate("AVO_MOD_MP127"), file.Source, changed);
                    if (skipped > 0) done += "\n\n" + string.Format(Translations.Translate("AVO_MOD_MP131"), skipped);

                    // Opened by this mod (ExternalApi) and its presets loaded: OK closes AVO, back to that mod
                    bool returnToCaller = s_openedByMod && row.Highlighted;
                    UIConfirmModal.ShowMessage("Advanced Vehicle Options", done, showCopy: false, modal: true, closed: () =>
                    {
                        if (!returnToCaller) return;
                        Close();
                        AdvancedVehicleOptions.m_mainPanel?.ReturnToCaller();
                    });
                }
                catch (Exception e)
                {
                    Logging.LogException(e, "exception applying mod presets from ", file.Path);
                    UIConfirmModal.ShowMessage("Advanced Vehicle Options", Translations.Translate("AVO_MOD_MP129") + "\n\n" + e.Message, showCopy: false, modal: true, warning: true);
                }
                RefreshModPresetRow(row);
                RefreshRows();
            };

            string title = string.Format(Translations.Translate("AVO_MOD_MP130"), file.Source);
            string question = string.Format(Translations.Translate("AVO_MOD_MP132"), file.Source,
                file.SourceVersion ?? "?", file.Generated ?? "?", file.Author ?? "?") + "\n\n" + file.Path;
            if (category.HasValue)
            {
                UIConfirmModal.ShowQuestionWithCheckBox(title, question,
                    string.Format(Translations.Translate("AVO_MOD_MP107"), mainPanel.SelectedCategoryName), apply);
            }
            else
            {
                UIConfirmModal.ShowQuestion(title, question, yes => apply(yes, false), showCopy: false);
            }
        }

        private void OnLoadRealistic(bool hard)
        {
            UIMainPanel mainPanel = AdvancedVehicleOptions.m_mainPanel;
            VehicleOptions.Category? category = mainPanel?.SelectedCategory;

            Action<bool, bool> apply = (yes, onlyCategory) =>
            {
                if (!yes) return;
                try
                {
                    int changed = RealisticValues.Apply(AdvancedVehicleOptions.config.options, onlyCategory ? category : null, hard);

                    // Result goes to slot 1, like loading a slot
                    VehicleConfigSlots.Stamp(null);
                    AdvancedVehicleOptions.config.Serialize(VehicleConfigSlots.GetPath(1));
                    if (mainPanel != null) mainPanel.optionList = AdvancedVehicleOptions.config.options;

                    string done = onlyCategory && category.HasValue
                        ? string.Format(Translations.Translate("AVO_MOD_MP111"), changed, mainPanel.SelectedCategoryName)
                        : string.Format(Translations.Translate("AVO_MOD_MP108"), changed);
                    UIConfirmModal.ShowMessage("Advanced Vehicle Options", done, showCopy: false, modal: true);
                }
                catch (Exception e)
                {
                    Logging.LogException(e, "exception applying realistic values");
                }
                RefreshRows();
            };

            string question = Translations.Translate(hard ? "AVO_MOD_MP115" : "AVO_MOD_MP106");
            string title = Translations.Translate(hard ? "AVO_MOD_MP113" : "AVO_MOD_MP104");
            if (category.HasValue)
            {
                UIConfirmModal.ShowQuestionWithCheckBox(title, question,
                    string.Format(Translations.Translate("AVO_MOD_MP107"), mainPanel.SelectedCategoryName), apply, hard);
            }
            else
            {
                // "All vehicles" chosen: no category to limit to
                UIConfirmModal.ShowQuestion(title, question, yes => apply(yes, false), showCopy: false, warning: hard);
            }
        }

        private UIButton CreateButton(string text, float width)
        {
            UIButton button = UIUtils.CreateButton(this);
            button.text = text;
            button.textScale = 0.75f;
            button.size = new Vector2(width, 28f);
            // Visibly greyed out when not possible (e.g. Load on an empty slot)
            button.disabledBgSprite = "ButtonMenuDisabled";
            button.disabledTextColor = new Color32(110, 110, 110, 255);
            return button;
        }

        private void RefreshRows()
        {
            foreach (Row row in m_rows)
            {
                row.State = VehicleConfigSlots.Read(row.Slot);
                bool exists = row.State.Exists;

                if (row.Name != null && !row.Name.hasFocus)
                {
                    row.Name.text = exists ? (row.State.Name ?? string.Empty) : string.Empty;
                }

                // AVO version only if the file has it (files saved before 1.10.0 do not)
                row.Info.text = exists
                    ? string.Format(Translations.Translate("AVO_MOD_MP89"), row.State.Vehicles, row.State.Saved)
                        + (string.IsNullOrEmpty(row.State.AvoVersion) ? string.Empty : ", AVO " + row.State.AvoVersion)
                    : Translations.Translate("AVO_MOD_MP88");

                row.Load.isEnabled = exists;
                UpdateRename(row);
                if (row.Delete != null) row.Delete.isEnabled = exists;
            }
        }

        /// <summary>1.11.0: "Rename" only if the name in the field differs from the stored one.</summary>
        private void UpdateRename(Row row)
        {
            if (row.Rename == null) return;
            row.Rename.isEnabled = row.State != null && row.State.Exists && DisplayName(row) != StoredName(row);
        }

        private string DisplayName(Row row)
        {
            if (row.Slot == 1) return Translations.Translate("AVO_MOD_MP87");
            string name = row.Name.text.Trim();
            return name.Length > 0 ? name : string.Format(Translations.Translate("AVO_MOD_MP101"), row.Slot);
        }

        private string StoredName(Row row)
        {
            if (row.Slot == 1) return Translations.Translate("AVO_MOD_MP87");
            return !string.IsNullOrEmpty(row.State?.Name) ? row.State.Name : string.Format(Translations.Translate("AVO_MOD_MP101"), row.Slot);
        }

        private void OnLoad(Row row)
        {
            string question = row.Slot == 1
                ? Translations.Translate("AVO_MOD_MP63") + "\n\n" + VehicleConfigSlots.GetPath(1)
                : string.Format(Translations.Translate("AVO_MOD_MP96"), row.Slot, StoredName(row)) + "\n\n" + VehicleConfigSlots.GetPath(row.Slot);

            UIConfirmModal.ShowQuestion(Translations.Translate("AVO_MOD_MP47"), question, yes =>
            {
                if (!yes) return;
                try
                {
                    VehicleConfigSlots.Load(row.Slot);
                    if (AdvancedVehicleOptions.m_mainPanel != null)
                        AdvancedVehicleOptions.m_mainPanel.optionList = AdvancedVehicleOptions.config.options;

                    int missing = AdvancedVehicleOptions.LastImportTotal - AdvancedVehicleOptions.LastImportFound;
                    if (missing > 0)
                    {
                        UIConfirmModal.ShowMessage("Advanced Vehicle Options",
                            string.Format(Translations.Translate("AVO_MOD_MP99"), missing, AdvancedVehicleOptions.LastImportTotal),
                            showCopy: false, modal: true);
                    }
                }
                catch (Exception e)
                {
                    Logging.LogException(e, "exception loading save slot ", row.Slot.ToString());
                }
                RefreshRows();
            }, showCopy: false);
        }

        private void OnSave(Row row)
        {
            Action save = () =>
            {
                try
                {
                    VehicleConfigSlots.Save(row.Slot, DisplayName(row));
                }
                catch (Exception e)
                {
                    Logging.LogException(e, "exception saving save slot ", row.Slot.ToString());
                }
                RefreshRows();
            };

            if (row.Slot != 1 && row.State != null && row.State.Exists)
            {
                UIConfirmModal.ShowQuestion(Translations.Translate("AVO_MOD_MP49"),
                    string.Format(Translations.Translate("AVO_MOD_MP97"), row.Slot, StoredName(row)),
                    yes => { if (yes) save(); }, showCopy: false);
            }
            else
            {
                save();
            }
        }

        private void OnRename(Row row)
        {
            VehicleConfigSlots.Rename(row.Slot, DisplayName(row));
            row.Name.Unfocus();
            RefreshRows();
        }

        private void OnDelete(Row row)
        {
            UIConfirmModal.ShowQuestion(Translations.Translate("AVO_MOD_MP93"),
                string.Format(Translations.Translate("AVO_MOD_MP98"), row.Slot, StoredName(row)) + "\n\n" + VehicleConfigSlots.GetPath(row.Slot),
                yes =>
                {
                    if (yes) VehicleConfigSlots.Delete(row.Slot);
                    RefreshRows();
                }, showCopy: false, warning: true);
        }

        protected override void OnKeyDown(UIKeyEventParameter p)
        {
            if (p.keycode == KeyCode.Escape)
            {
                p.Use();
                Close();
                return;
            }
            base.OnKeyDown(p);
        }

        private void Close()
        {
            if (m_closed) return;
            m_closed = true;

            if (UIView.GetModalComponent() == this) UIView.PopModal();

            // The blur of the questions shown from here (UIConfirmModal) stays while this window is modal - take it
            // away now, as UIConfirmModal does when it closes last (otherwise the AVO window stays blurred for a while)
            if (!UIView.HasModalInput() && UIView.GetAView().panelsLibraryModalEffect is UIComponent modalEffect && modalEffect.isVisible)
            {
                ValueAnimator.Cancel("ModalEffect67419");
                ValueAnimator.Animate("ModalEffect67419", val => modalEffect.opacity = val,
                    new AnimatedFloat(modalEffect.opacity, 0f, 0.2f, EasingType.CubicEaseOut), () => modalEffect.Hide());
            }

            Hide();
            s_instance = null;
            Destroy(gameObject);
        }

        public override void OnDestroy()
        {
            if (s_instance == this) s_instance = null;
            base.OnDestroy();
        }
    }
}
