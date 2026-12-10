using UnityEngine;
using System;
using System.Collections.Generic;
using ColossalFramework.UI;
using AlgernonCommons.UI;

using UIUtils = SamsamTS.UIUtils;

using AdvancedVehicleOptionsUID.Compatibility;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// Options area of the AVO window (bottom right): one page with groups (driving, capacity, colours,
    /// spawning/compatibility) and the vehicle actions below. 1.10.0: rebuilt from 53 fixed pixel positions to
    /// rows that are stacked at runtime - rows that do not apply to the shown vehicle take no space.
    /// What happens when a value changes is in VehicleOptionsEditor.
    /// </summary>
    public class UIOptionPanel : UIPanel
    {
        // Size of the options area (right column of the main window).
        internal const float PanelWidth = 460f;
        internal const float PanelHeight = 490f;

        // Vehicle action buttons and their label at the bottom; the main window's configuration buttons on the left
        // use the same line
        internal const float ActionButtonsY = PanelHeight - 40f;
        internal const float ActionLabelAbove = 22f;

        // Layout - everything below is derived from these values.
        private const float MARGIN = 5f;                 // outer margin of the background panel
        private const float PADDING = 15f;               // inner margin of the background panel
        private const float ACTION_HEIGHT = 70f;         // vehicle actions below the background panel
        private const float COLUMN_GAP = 20f;
        private const float TOP = 8f;                    // first group header
        private const float GROUP_GAP = 10f;             // space after each group
        private const float HEADER_HEIGHT = 22f;
        private const float LABEL_HEIGHT = 18f;          // field label above its text field / dropdown
        private const float FIELD_HEIGHT = 20f;          // SamsamTS text field
        private const float DROPDOWN_HEIGHT = 30f;       // SamsamTS dropdown
        private const float CHECKBOX_HEIGHT = 22f;
        private const float COLOR_ROW_HEIGHT = 26f;      // SamsamTS colour field
        private const float FIELD_GAP = 8f;              // between fields in one row
        private const float SMALL_FIELD = 60f;           // acceleration, braking, ...
        private const float SPEED_FIELD = 75f;
        private const float CAPACITY_FIELD = 100f;
        private const float STAND_DROPDOWN = 140f;
        private const float TRUCK_CLASS_ICON = 22f;          // 1.11.0: symbol that opens the truck class list
        private const float FACTORY_ICON_NUDGE = 3f;         // generic industry symbol sits low in its sprite
        private const float TRUCK_CLASS_ROW_HEIGHT = 32f;
        private const float LINE_OVERVIEW_GAP = 2f;          // below the Line Overview button    // room above the "Large Vehicle" checkbox
        private const int TRUCK_CLASS_LIST_WIDTH = 280;
        private const float HEX_FIELD = 80f;
        private const float GUIDE_SIZE = 16f;            // "?" user guide buttons
        private const float BUILDING_GUIDE_SIZE = 22f;
        private const float COLOR_INDENT = 20f;          // colour fields under their checkbox
        private const float LABEL_SCALE = 0.8f;
        private const float MIN_LABEL_SCALE = 0.6f;      // long translations are shrunk down to this scale

        private const float BACKGROUND_WIDTH = PanelWidth - 2 * MARGIN;
        private const float MIN_ACTION_BUTTON = 100f;    // vehicle action buttons grow for longer texts (ButtonRow)
        private const float BACKGROUND_HEIGHT = PanelHeight - ACTION_HEIGHT;
        internal const float BackgroundHeight = BACKGROUND_HEIGHT;   // the main window lines the vehicle list up with it
        private const float CONTENT_WIDTH = BACKGROUND_WIDTH - 2 * PADDING;
        private const float COLUMN_WIDTH = (CONTENT_WIDTH - COLUMN_GAP) / 2;
        private const float COLUMN2_X = COLUMN_WIDTH + COLUMN_GAP;
        private const float FIELD_ROW_HEIGHT = LABEL_HEIGHT + FIELD_HEIGHT + 6f;
        private const float DROPDOWN_ROW_HEIGHT = LABEL_HEIGHT + DROPDOWN_HEIGHT + 4f;

        private static readonly Color32 HeaderColor = new Color32(185, 221, 254, 255);
        private static readonly Color32 WarningFieldColor = new Color32(240, 130, 130, 255);
        private static readonly Color32 WarningTextColor = new Color32(255, 230, 130, 255);

        public static UITextField m_maxSpeed;
        private UITextField m_acceleration;
        private UITextField m_braking;
        private UITextField m_turning;
        private UITextField m_springs;
        private UITextField m_dampers;
        private UITextField m_leanMultiplier;
        private UITextField m_nodMultiplier;
        private UICheckBox m_useColors;
        private UIColorField m_color0;
        private UIColorField m_color1;
        private UIColorField m_color2;
        private UIColorField m_color3;
        private UITextField m_color0_hex;
        private UITextField m_color1_hex;
        private UITextField m_color2_hex;
        private UITextField m_color3_hex;
        private UICheckBox m_enabled;
        private UILabel m_parkpositionLabel;
        private UIDropDown m_parkposition_size;
        private UICheckBox m_addBackEngine;
        private UICheckBox m_syncTrailers;
        private UITextField m_capacity;
        private UITextField m_specialcapacity;
        private UIButton m_restore;
        private UIButton m_lineoverview;
        private UIButton m_userguidespawn;
        private UIButton m_trainLines;   // 1.10.0: passenger trains - local trains are chosen per line
        private UIButton m_trainLineOverview;
        private UIButton m_camperInfo;   // 1.10.0: camper trailers are hitched to tourists' cars at random
        private UILabel m_removeLabel;
        private UIButton m_clearVehicles;
        private UIButton m_clearParked;
        private PublicTransportDetailPanel _publicTransportDetailPanel;
        private UILabel capacityLabel;
        private UIButton m_userguidecapacity;
        private UILabel specialcapacityLabel;
        private UIButton m_userguidespecialcapacity;
        private UILabel trailerLabel;
        // DO NOT RENAME: No Big Truck (MacSergey, workshop 2069057130 / 2513186434) patches OnCheckChanged with a
        // Harmony postfix and injects this field by name (___m_isLargeVehicle). See docs/PLAN-1.10.0.md.
        private UICheckBox m_isLargeVehicle;
        internal UILabel kmhLabel;
        private UIButton m_userguidebuilding;

        // Groups and rows (stacked by Relayout)
        private UIPanel m_background;
        private readonly List<Group> m_groups = new List<Group>();
        private UIPanel m_rowDriving1;
        private UIPanel m_rowTrailerHint;   // 1.10.0: "differs from its engine"
        private UILabel m_trailerHint;
        private UIPanel m_rowDriving2;
        private UIPanel m_rowCapacity;
        private UIPanel m_rowStandSize;
        private UIPanel m_rowSyncTrailers;
        private UIPanel m_rowUseColors;
        private UIPanel m_rowColors1;
        private UIPanel m_rowColors2;
        private UIPanel m_rowSpawn;
        private UIPanel m_rowBackEngine;
        private UIPanel m_rowLargeVehicle;
        private UIPanel m_rowTruckClass;      // 1.11.0: truck assigned to another industry

        // 1.11.0: truck class - current class as text, a symbol opens the list (the dropdown itself stays invisible)
        private UILabel m_truckClassLabel;
        private UIButton m_truckClassButton;
        private UISprite m_truckClassIcon;    // category icon, fitted and centred like in the vehicle list
        private UIDropDown m_truckClass;
        private readonly List<string> m_truckClassNames = new List<string>();
        private readonly List<string> m_truckClassLabels = new List<string>();

        public VehicleOptions m_options = null;

        internal bool m_initialized = false;
        private int LineOverviewType = -1;
        private Color32 OldColorTextField;
        private Color32 OldColorText;
        private string OldCapacityTooltip;
        private string OldMaxSpeedTooltip;
        private string OldSpecialCapacityTooltip;

        public event PropertyChangedEventHandler<bool> eventEnableCheckChanged;

        /// <summary>A group header with its rows.</summary>
        private sealed class Group
        {
            internal UILabel Header;
            internal readonly List<UIPanel> Rows = new List<UIPanel>();
        }

        public override void Start()
        {
            base.Start();
            canFocus = true;
            isInteractive = true;
            width = PanelWidth;
            height = PanelHeight;

            SetupControls();
            OldCapacityTooltip = m_capacity.tooltip;
            OldMaxSpeedTooltip = m_maxSpeed.tooltip;
            OldSpecialCapacityTooltip = m_specialcapacity.tooltip;
            OldColorTextField = m_capacity.color;
            OldColorText = m_capacity.textColor;

            m_options = new VehicleOptions();

            // Tooltips: below the element if there is room, otherwise above; wrapped (see TooltipPlacement)
            TooltipPlacement.Attach(this);
        }

        public void Show(VehicleOptions options)
        {
            m_initialized = false;

            m_options = options;

            if (m_color0 == null) return;

            RefreshSpeedUnit();

            m_acceleration.text = options.acceleration.ToString();
            m_braking.text = options.braking.ToString();
            m_turning.text = options.turning.ToString();
            m_springs.text = options.springs.ToString();
            m_dampers.text = options.dampers.ToString();

            m_leanMultiplier.text = options.leanMultiplier.ToString();
            m_nodMultiplier.text = options.nodMultiplier.ToString();
            m_useColors.isChecked = options.useColorVariations;
            m_color0.selectedColor = options.color0;
            m_color1.selectedColor = options.color1;
            m_color2.selectedColor = options.color2;
            m_color3.selectedColor = options.color3;
            m_color0_hex.text = options.color0.ToString();
            m_color1_hex.text = options.color1.ToString();
            m_color2_hex.text = options.color2.ToString();
            m_color3_hex.text = options.color3.ToString();
            m_isLargeVehicle.isChecked = options.isLargeVehicle;

            m_enabled.isChecked = options.enabled;

            m_addBackEngine.isChecked = options.addBackEngine;
            m_maxSpeed.isInteractive = true;

            // ----- Capacity group -----
            // Cargo vehicles that are not passenger/cargo transport only show capacity with "show more vehicle options".
            bool capacityAllowed = !(options.isNonPaxCargo && options.hasCapacity && !AdvancedVehicleOptions.ShowMoreVehicleOptions);

            m_capacity.isInteractive = true;
            m_capacity.text = options.capacity.ToString();
            m_capacity.isVisible = options.hasCapacity;
            capacityLabel.isVisible = options.hasCapacity;
            m_userguidecapacity.isVisible = (!options.isPublicTransportGame && options.hasCapacity);
            m_specialcapacity.text = options.specialcapacity.ToString();
            m_specialcapacity.isVisible = options.hasSpecialCapacity;
            specialcapacityLabel.isVisible = options.hasSpecialCapacity;
            m_userguidespecialcapacity.isVisible = options.hasSpecialCapacity;

            m_capacity.color = OldColorTextField;
            m_capacity.textColor = OldColorText;
            m_capacity.tooltip = OldCapacityTooltip;
            m_specialcapacity.color = OldColorTextField;
            m_specialcapacity.textColor = OldColorText;
            m_specialcapacity.tooltip = OldSpecialCapacityTooltip;
            m_maxSpeed.color = OldColorTextField;
            m_maxSpeed.textColor = OldColorText;
            m_maxSpeed.tooltip = OldMaxSpeedTooltip;

            capacityLabel.text = options.CapacityString;
            specialcapacityLabel.text = options.SpecialCapacityString;
            FitLabel(capacityLabel, COLUMN_WIDTH);
            FitLabel(specialcapacityLabel, COLUMN_WIDTH);

            m_rowCapacity.isVisible = capacityAllowed && (options.hasCapacity || options.hasSpecialCapacity);

            UpdateTrailerHint();

            // Sync trailers (passenger, cargo and metro trains)
            m_syncTrailers.isChecked = VehicleOptionsEditor.InitialSyncTrailersSetting();
            m_rowSyncTrailers.isVisible = VehicleOptionsEditor.CanSyncTrailers(options);

            // Stand size (Airports DLC)
            bool hasStandSize = AdvancedVehicleOptions.hasAirportDLC && VehicleOptionsEditor.HasStandSize(options);
            if (hasStandSize)
            {
                int standSizeIndex = VehicleOptionsEditor.GetStandSizeIndex(options);
                if (standSizeIndex >= 0) m_parkposition_size.selectedIndex = standSizeIndex;
            }
            // Right of the capacity if that column is free, otherwise in its own row below.
            bool standInCapacityRow = hasStandSize && m_rowCapacity.isVisibleSelf && !options.hasSpecialCapacity;
            PlaceStandSize(standInCapacityRow);
            m_rowCapacity.height = standInCapacityRow ? DROPDOWN_ROW_HEIGHT : FIELD_ROW_HEIGHT;
            m_rowStandSize.isVisible = capacityAllowed && hasStandSize && !standInCapacityRow;

            // ----- Spawning / compatibility group -----
            // IPT, TLM and the game control spawning of public transport: the Line Overview button replaces "allow spawn".
            if (options.isPublicTransportGame == true)
            {
                m_enabled.Hide();
                m_userguidespawn.Show();
                trailerLabel.text = OneParagraph(Translations.Translate("AVO_MOD_OP34"));
                trailerLabel.isVisible = options.isTrailer;
                m_lineoverview.isVisible = !options.isTrailer;

                LineOverviewType = options.ReturnLineOverviewType;
            }
            else if (options.isTrailer)
            {
                // 1.10.0: trailers of trucks, trains, ... spawn with their engine - no own "allow spawn"
                m_enabled.Hide();
                m_userguidespawn.Hide();
                m_lineoverview.Hide();
                trailerLabel.text = Translations.Translate("AVO_MOD_MP148");
                trailerLabel.Show();
            }
            else
            {
                m_enabled.Show();
                trailerLabel.Hide();
                m_lineoverview.Hide();
                m_userguidespawn.Hide();
            }
            m_trainLines.isVisible = m_enabled.isVisibleSelf && options.category == VehicleOptions.Category.TransportTrain;
            m_trainLineOverview.isVisible = m_trainLines.isVisibleSelf;

            // Camper trailers belong to no engine: the game hitches them to the car of an arriving tourist at random
            // (TouristAI.GetVehicleInfo) - they keep their own "allow spawn", an "i" explains it
            m_camperInfo.isVisible = m_enabled.isVisibleSelf && options.prefab.m_vehicleAI is CarTrailerAI;

            // User guide for city service buildings that only spawn vanilla vehicles
            ItemClass.Service service = m_options.prefab.m_class.m_service;
            m_userguidebuilding.isVisible = service == ItemClass.Service.PoliceDepartment ||
                                            service == ItemClass.Service.FireDepartment ||
                                            service == ItemClass.Service.HealthCare ||
                                            service == ItemClass.Service.Garbage ||
                                            service == ItemClass.Service.Road ||
                                            service == ItemClass.Service.Water;

            // User guide buttons: right after the "allow spawn" text (its length depends on the language),
            // at the end of the row next to the Line Overview button or the trailer note.
            float guideX = m_enabled.isVisibleSelf
                ? m_enabled.label.relativePosition.x + m_enabled.label.width + FIELD_GAP
                : CONTENT_WIDTH - BUILDING_GUIDE_SIZE;
            m_userguidespawn.relativePosition = new Vector3(guideX, -2f);
            // the "i" icons centred on the checkbox text
            float textCentre = m_enabled.relativePosition.y + m_enabled.label.relativePosition.y + m_enabled.label.height / 2f;
            float infoY = Mathf.Round(textCentre - GUIDE_SIZE / 2f);
            m_trainLines.relativePosition = new Vector3(guideX, infoY);
            m_camperInfo.relativePosition = new Vector3(guideX, infoY);
            // vertically centred on the "i" (same centre line as the checkbox text)
            float iCentre = m_trainLines.relativePosition.y + m_trainLines.height / 2f;
            m_trainLineOverview.relativePosition = new Vector3(guideX + GUIDE_SIZE + FIELD_GAP,
                Mathf.Round(iCentre - m_trainLineOverview.height / 2f));
            m_userguidebuilding.relativePosition = new Vector3(guideX, -5f);

            // The trailer note has several lines (translations differ) - the row grows with it.
            // 1.11.0: the Line Overview button gets 2 px more room to the checkboxes below
            m_rowSpawn.height = trailerLabel.isVisibleSelf
                ? Mathf.Max(CHECKBOX_HEIGHT, trailerLabel.relativePosition.y + trailerLabel.height + 4f)
                : CHECKBOX_HEIGHT + (m_lineoverview.isVisibleSelf ? LINE_OVERVIEW_GAP : 0f);

            m_rowBackEngine.isVisible = options.isTrain;

            // 1.11.0: truck class (option "assign trucks to another industry" switched on)
            UpdateTruckClass();

            // Large Vehicle flag for No Big Truck: every industry truck except trailers - generic, ore, oil,
            // forestry, farming and Industries (DLC), judged by its current class (after a 1.11.0 reassignment).
            // 1.11.0: before only generic industry; No Big Truck Revisited 2.1 also limits raw materials and
            // intermediate products to zoned industry. Fishing trucks stay without the flag.
            bool largeVehicle = NoBigTruckCompatibilityPatch.IsNBTActive() == true && AdvancedVehicleOptions.ControlTruckDelivery == true
                && !options.isTrailer && options.prefab != null && options.prefab.m_vehicleAI is CargoTruckAI
                && VehicleClassChange.IsIndustryClass(options.prefab.m_class);
            m_rowLargeVehicle.isVisible = largeVehicle;
            if (largeVehicle)
            {
                Logging.Message("Vehicle " + options.localizedName + " is flagged as Large Vehicle.");
            }

            // IPT / TLM may override speed and capacity of public transport: warn with colours and tooltip
            if (AdvancedVehicleOptions.OverrideCompatibilityWarnings == true && options.isPublicTransport == true && !options.isNotPublicTransportMod == true)
            {
                if (IPTCompatibilityPatch.IsIPTActive() == true)
                {
                    MarkWarning(m_maxSpeed, "AVO_MOD_OP03");
                    MarkWarning(m_capacity, "AVO_MOD_OP03");
                    MarkWarning(m_specialcapacity, "AVO_MOD_OP03");
                }
                if (TLMCompatibilityPatch.IsTLMActive() == true)
                {
                    MarkWarning(m_capacity, "AVO_MOD_OP04");
                }
            }

            // ----- Actions -----
            string name = options.localizedName;
            if (name.Length > 40) name = name.Substring(0, 38) + "...";
            m_removeLabel.text = Translations.Translate("AVO_MOD_OP05") + name;
            FitLabel(m_removeLabel, BACKGROUND_WIDTH - 10f);

            Relayout();

            (parent as UIMainPanel).ChangePreviewColor(m_color0.selectedColor);

            m_initialized = true;
        }

        /// <summary>
        /// Shows max speed and its unit label (km/h or mph) for the current vehicle, e.g. after the unit setting changed.
        /// </summary>
        internal void RefreshSpeedUnit()
        {
            // No vehicle shown yet (empty VehicleOptions without prefab, e.g. right after the window was rebuilt)
            if (m_options == null || m_options.prefab == null || m_maxSpeed == null || kmhLabel == null) return;

            bool wasInitialized = m_initialized;
            m_initialized = false;
            m_maxSpeed.text = VehicleOptionsEditor.MaxSpeedForDisplay(m_options).ToString();
            kmhLabel.text = Translations.Translate(VehicleOptionsEditor.SpeedUnitKey);
            m_initialized = wasInitialized;
        }

        /// <summary>
        /// Switches "allow this vehicle to spawn" of the shown vehicle (Space in the vehicle list). Same path as a
        /// click on the checkbox, including the question for the last vehicle of a class. Does nothing where spawning
        /// is controlled by the game / IPT / TLM (checkbox hidden).
        /// </summary>
        internal void ToggleSpawn()
        {
            if (!m_initialized || m_options == null || m_enabled == null || !m_enabled.isVisible) return;
            m_enabled.isChecked = !m_enabled.isChecked;
        }

        /// <summary>
        /// Moves the stand size label and dropdown into the right column of the capacity row, or back into their own row.
        /// </summary>
        private void PlaceStandSize(bool inCapacityRow)
        {
            UIPanel target = inCapacityRow ? m_rowCapacity : m_rowStandSize;
            float x = inCapacityRow ? COLUMN2_X : 0f;

            if (m_parkposition_size.parent != target)
            {
                target.AttachUIComponent(m_parkpositionLabel.gameObject);
                target.AttachUIComponent(m_parkposition_size.gameObject);
            }

            m_parkpositionLabel.relativePosition = new Vector3(x, 0f);
            m_parkposition_size.relativePosition = new Vector3(x, LABEL_HEIGHT);
            FitLabel(m_parkpositionLabel, inCapacityRow ? COLUMN_WIDTH : CONTENT_WIDTH);
        }

        private static void MarkWarning(UITextField field, string tooltipKey)
        {
            field.color = WarningFieldColor;
            field.textColor = WarningTextColor;
            field.tooltip = field.tooltip + Translations.Translate(tooltipKey);
        }

        /// <summary>
        /// Shrinks a label (down to <see cref="MIN_LABEL_SCALE"/>) so long translations fit into the given width.
        /// </summary>
        private static void FitLabel(UILabel label, float maxWidth)
        {
            label.textScale = LABEL_SCALE;
            UILabels.ResizeLabel(label, maxWidth, MIN_LABEL_SCALE);
        }

        /// <summary>
        /// Stacks the visible rows of each group; a group whose rows are all hidden is hidden with its header.
        /// </summary>
        private void Relayout()
        {
            float y = TOP;
            foreach (Group group in m_groups)
            {
                bool anyRow = false;
                foreach (UIPanel row in group.Rows)
                {
                    if (row.isVisibleSelf) { anyRow = true; break; }   // own flag: the whole panel may still be hidden
                }

                group.Header.isVisible = anyRow;
                if (!anyRow) continue;

                group.Header.relativePosition = new Vector3(PADDING, y);
                y += HEADER_HEIGHT;

                foreach (UIPanel row in group.Rows)
                {
                    if (!row.isVisibleSelf) continue;
                    row.relativePosition = new Vector3(PADDING, y);
                    y += row.height;
                }

                y += GROUP_GAP;
            }

            // The gap after the last group is not content (it made a full area look 10 px too high, 3.12.2026)
            float content = y - GROUP_GAP;
            if (content > BACKGROUND_HEIGHT)
            {
                Logging.Error("options area content (", content.ToString(), ") is higher than the area (", BACKGROUND_HEIGHT.ToString(), ")");
            }
        }

        /// <summary>Hint row "differs from its engine" for the shown vehicle (hidden for engines and matching trailers).</summary>
        private void UpdateTrailerHint()
        {
            System.Collections.Generic.List<string> keys = m_options != null && m_options.isTrailer ? TrailerCheck.Differences(m_options) : null;

            // 1.11.0: wagon that follows its engine - driving values locked, the hint says why
            bool followsEngine = keys == null && VehicleOptionsEditor.FollowsEngine(m_options);
            foreach (UITextField field in new[] { m_maxSpeed, m_acceleration, m_braking, m_turning, m_springs, m_dampers, m_leanMultiplier, m_nodMultiplier })
                field.isEnabled = !followsEngine;

            m_rowTrailerHint.isVisible = keys != null || followsEngine;
            m_trailerHint.tooltip = string.Empty;
            if (followsEngine)
            {
                m_trailerHint.text = Translations.Translate("AVO_MOD_FI09");
                m_rowTrailerHint.height = m_trailerHint.height + 4f;
            }
            if (keys == null) return;

            // 1.11.0: how to align the values is the tooltip - in the text it made the hint up to four lines high and
            // pushed the options area over its bottom edge
            m_trailerHint.text = TrailerCheck.Describe(keys);
            VehicleInfo engine = m_options.engineInfo;
            if (engine != null && VehicleOptionsEditor.TrailerSyncApplies(engine))
                m_trailerHint.tooltip = Translations.Translate("AVO_MOD_MP139");
            m_rowTrailerHint.height = m_trailerHint.height + 4f;
        }

        /// <summary>After a value change (here or on the engine): update the hint and the layout.</summary>
        internal void RefreshTrailerHint()
        {
            if (m_options == null || m_trailerHint == null) return;
            bool wasVisible = m_rowTrailerHint.isVisibleSelf;
            float oldHeight = m_rowTrailerHint.height;
            UpdateTrailerHint();
            if (wasVisible != m_rowTrailerHint.isVisibleSelf || oldHeight != m_rowTrailerHint.height) Relayout();
        }

        private UIPanel AddRow(Group group, float rowHeight)
        {
            UIPanel row = m_background.AddUIComponent<UIPanel>();
            row.size = new Vector2(CONTENT_WIDTH, rowHeight);
            group.Rows.Add(row);
            return row;
        }

        private Group AddGroup(string titleKey)
        {
            UILabel header = m_background.AddUIComponent<UILabel>();
            header.text = Translations.Translate(titleKey);
            header.textColor = HeaderColor;
            FitLabel(header, CONTENT_WIDTH);

            Group group = new Group { Header = header };
            m_groups.Add(group);
            return group;
        }

        private static UILabel AddFieldLabel(UIComponent row, string textKey, float x, float maxWidth)
        {
            UILabel label = row.AddUIComponent<UILabel>();
            label.text = Translations.Translate(textKey);
            label.relativePosition = new Vector3(x, 0f);
            FitLabel(label, maxWidth);
            return label;
        }

        private static UITextField AddTextField(UIComponent row, float x, float y, float fieldWidth, string tooltipKey, bool numericalOnly)
        {
            UITextField field = UIUtils.CreateTextField(row);
            field.numericalOnly = numericalOnly;
            field.width = fieldWidth;
            if (tooltipKey != null) field.tooltip = Translations.Translate(tooltipKey);
            field.relativePosition = new Vector3(x, y);
            return field;
        }

        private static UICheckBox AddCheckBox(UIComponent row, string textKey, string tooltipKey, float maxWidth)
        {
            UICheckBox checkBox = UIUtils.CreateCheckBox(row);
            // A checkbox is one line high: a line break from the translation would cut off the rest
            checkBox.text = Translations.Translate(textKey).Replace("\r", string.Empty).Replace('\n', ' ');
            checkBox.width = maxWidth;
            checkBox.tooltip = Translations.Translate(tooltipKey);
            checkBox.relativePosition = Vector3.zero;
            FitLabel(checkBox.label, maxWidth - 22f);
            return checkBox;
        }

        /// <summary>
        /// 1.10.0: old texts with hard line breaks from the narrow layout (e.g. the bus trailer note) - joined into one
        /// paragraph, so the label wraps them to its width.
        /// </summary>
        private static string OneParagraph(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            string joined = text.Replace("\r", string.Empty).Replace("\n", " ");
            while (joined.Contains("  ")) joined = joined.Replace("  ", " ");
            return joined.Trim();
        }

        private static UIButton AddGuideButton(UIComponent row, string sprite, float size, string tooltipKey, float x, float y)
        {
            UIButton button = UIUtils.CreateButton(row);
            button.Hide();
            button.normalBgSprite = sprite;
            button.hoveredBgSprite = sprite + "Hovered";
            button.size = new Vector2(size, size);
            button.tooltip = Translations.Translate(tooltipKey);
            button.relativePosition = new Vector3(x, y);
            return button;
        }

        private void AddColorPair(UIComponent row, float x, string name, out UIColorField colorField, out UITextField hexField)
        {
            colorField = UIUtils.CreateColorField(row);
            colorField.name = name;
            colorField.popupTopmostRoot = false;
            colorField.relativePosition = new Vector3(x, 0f);

            hexField = UIUtils.CreateTextField(row);
            hexField.maxLength = 6;
            hexField.width = HEX_FIELD;
            hexField.relativePosition = new Vector3(x + colorField.width + FIELD_GAP, Mathf.Floor((COLOR_ROW_HEIGHT - FIELD_HEIGHT) / 2));
        }

        // ---------------------------------------------------------------------------------------
        // Truck class (1.11.0)
        // ---------------------------------------------------------------------------------------

        private void SetupTruckClass()
        {
            m_truckClassLabel = m_rowTruckClass.AddUIComponent<UILabel>();
            m_truckClassLabel.textScale = LABEL_SCALE;
            m_truckClassLabel.tooltip = Translations.Translate("AVO_MOD_TC02");

            // The list: a dropdown without background and text, exactly behind the symbol - the game opens its list
            // below (or above, if there is no room) and returns the choice as usual.
            m_truckClass = UIUtils.CreateDropDown(m_rowTruckClass);
            m_truckClass.size = new Vector2(TRUCK_CLASS_ICON, TRUCK_CLASS_ICON);
            m_truckClass.normalBgSprite = string.Empty;
            m_truckClass.hoveredBgSprite = string.Empty;
            m_truckClass.focusedBgSprite = string.Empty;
            m_truckClass.disabledBgSprite = string.Empty;
            m_truckClass.textColor = new Color32(0, 0, 0, 0);
            m_truckClass.listWidth = TRUCK_CLASS_LIST_WIDTH;
            m_truckClass.listPosition = UIDropDown.PopupListPosition.Automatic;

            // The dropdown's own arrow button is replaced by the symbol
            if (m_truckClass.triggerButton != null)
            {
                m_truckClass.triggerButton.Hide();
                m_truckClass.triggerButton.isEnabled = false;
            }

            m_truckClassButton = UIUtils.CreateButton(m_rowTruckClass);
            m_truckClassButton.size = new Vector2(TRUCK_CLASS_ICON, TRUCK_CLASS_ICON);
            m_truckClassButton.normalBgSprite = string.Empty;
            m_truckClassButton.hoveredBgSprite = "ButtonMenuHovered";
            m_truckClassButton.pressedBgSprite = "ButtonMenuPressed";
            m_truckClassButton.tooltip = Translations.Translate("AVO_MOD_TC02");

            // The game's category icons have different sizes and proportions: as an own sprite, fitted into the
            // symbol and centred (the same way as in the vehicle list), they all sit at the same place.
            m_truckClassIcon = m_truckClassButton.AddUIComponent<UISprite>();
            m_truckClassIcon.isInteractive = false;
            m_truckClass.triggerButton = m_truckClassButton;

            m_truckClass.eventSelectedIndexChanged += (c, index) =>
            {
                if (!m_initialized || m_options == null) return;
                if (index < 0 || index >= m_truckClassNames.Count) return;

                VehicleOptions options = m_options;
                string className = m_truckClassNames[index];

                Action move = () =>
                {
                    m_initialized = false;
                    bool changed = VehicleOptionsEditor.SetTruckClass(options, className);

                    // The vehicle moves to the category of its new industry: the list follows it.
                    if (changed) (parent as UIMainPanel)?.VehicleClassChanged(options);
                    if (m_options != null) Show(m_options);
                };

                // Last vehicle of its category / vehicle class: ask first, as when the last vehicle is disabled ("No":
                // nothing changes, the list shows the industry again)
                string problem = VehicleOptionsEditor.BuildLastVehicleMoveMessage(options);
                if (problem == null)
                {
                    move();
                    return;
                }
                UIConfirmModal.ShowQuestion(Translations.Translate("AVO_MOD_OP55"), problem + "\n\n" + Translations.Translate("AVO_MOD_TC11"), yes =>
                {
                    if (yes) move();
                    else if (m_options == options) Show(options);
                }, warning: true);
            };
        }

        private static float MeasureText(string text, float textScale)
        {
            UILabel probe = UIView.GetAView().AddUIComponent(typeof(UILabel)) as UILabel;
            probe.textScale = textScale;
            probe.autoSize = true;
            probe.text = text;
            float width = probe.width;
            Destroy(probe.gameObject);
            return width;
        }

        private void UpdateTruckClass()
        {
            bool visible = VehicleOptionsEditor.HasTruckClass(m_options);
            m_rowTruckClass.isVisible = visible;
            if (!visible) return;

            VehicleOptionsEditor.GetTruckClassItems(m_options, m_truckClassNames, m_truckClassLabels);
            m_truckClass.items = m_truckClassLabels.ToArray();
            // as wide as the longest entry (e.g. Russian "Industry - Animal Products" needs more than 280 px)
            float longest = 0f;
            foreach (string item in m_truckClassLabels) longest = Mathf.Max(longest, MeasureText(item, m_truckClass.textScale));
            m_truckClass.listWidth = Mathf.Max(TRUCK_CLASS_LIST_WIDTH, Mathf.CeilToInt(longest + m_truckClass.itemPadding.horizontal + 16f));
            m_truckClass.listHeight = m_truckClassLabels.Count * m_truckClass.itemHeight + 10;
            m_truckClass.selectedIndex = m_truckClassNames.IndexOf(m_options.prefab.m_class?.name);

            m_truckClassIcon.spriteName = UIMainPanel.vehicleIconList[(int)m_options.category];
            if (m_truckClassIcon.spriteInfo != null) UIUtils.ResizeIcon(m_truckClassIcon, new Vector2(TRUCK_CLASS_ICON - 2f, TRUCK_CLASS_ICON - 2f));
            // The factory symbol of generic industry has its picture in the lower part of the sprite - a little higher
            float nudge = m_options.category == VehicleOptions.Category.IndustryGeneric ? FACTORY_ICON_NUDGE : 0f;
            m_truckClassIcon.relativePosition = new Vector3(Mathf.Floor((TRUCK_CLASS_ICON - m_truckClassIcon.width) / 2f),
                Mathf.Floor((TRUCK_CLASS_ICON - m_truckClassIcon.height) / 2f) - nudge);

            // Text, then the symbol on the same centre line, with a little room above and below
            float iconY = Mathf.Round((TRUCK_CLASS_ROW_HEIGHT - TRUCK_CLASS_ICON) / 2f);
            m_truckClassLabel.text = Translations.Translate("AVO_MOD_TC01") + VehicleOptionsEditor.TruckClassName(m_options);
            FitLabel(m_truckClassLabel, CONTENT_WIDTH - TRUCK_CLASS_ICON - FIELD_GAP);
            m_truckClassLabel.relativePosition = new Vector3(0f, Mathf.Round(iconY + (TRUCK_CLASS_ICON - m_truckClassLabel.height) / 2f));

            float iconX = m_truckClassLabel.width + FIELD_GAP;
            m_truckClass.relativePosition = new Vector3(iconX, iconY);
            m_truckClassButton.relativePosition = new Vector3(iconX, iconY);
            m_truckClassButton.BringToFront();
        }

        private void SetupControls()
        {
            m_background = AddUIComponent<UIPanel>();
            m_background.gameObject.AddComponent<UICustomControl>();
            m_background.backgroundSprite = "UnlockingPanel";
            m_background.size = new Vector2(BACKGROUND_WIDTH, BACKGROUND_HEIGHT);
            m_background.relativePosition = new Vector3(MARGIN, 0f);

            float fieldY = LABEL_HEIGHT;

            // ===== Driving =====
            Group driving = AddGroup("AVO_MOD_GRP01");

            // 1.10.0: hint above the values when this trailer differs from its engine (only then visible)
            m_rowTrailerHint = AddRow(driving, 20f);
            m_trailerHint = m_rowTrailerHint.AddUIComponent<UILabel>();
            m_trailerHint.textScale = 0.75f;
            m_trailerHint.textColor = WarningTextColor;
            m_trailerHint.autoSize = false;
            m_trailerHint.wordWrap = true;
            m_trailerHint.autoHeight = true;
            m_trailerHint.width = CONTENT_WIDTH;
            m_trailerHint.relativePosition = Vector3.zero;
            m_rowTrailerHint.isVisible = false;

            m_rowDriving1 = AddRow(driving, FIELD_ROW_HEIGHT);

            // Max Speed (whole numbers only - no decimal separator involved, so no locale mismatch here)
            AddFieldLabel(m_rowDriving1, "AVO_MOD_OP06", 0f, COLUMN_WIDTH);
            m_maxSpeed = AddTextField(m_rowDriving1, 0f, fieldY, SPEED_FIELD, "AVO_MOD_OP07", true);

            kmhLabel = m_rowDriving1.AddUIComponent<UILabel>();
            kmhLabel.text = "km/h";
            kmhLabel.textScale = LABEL_SCALE;
            kmhLabel.relativePosition = new Vector3(SPEED_FIELD + FIELD_GAP, fieldY + 3f);

            // Acceleration / Braking / Turning
            AddFieldLabel(m_rowDriving1, "AVO_MOD_OP08", COLUMN2_X, COLUMN_WIDTH);
            m_acceleration = AddTextField(m_rowDriving1, COLUMN2_X, fieldY, SMALL_FIELD, "AVO_MOD_OP09", false);
            m_braking = AddTextField(m_rowDriving1, COLUMN2_X + SMALL_FIELD + FIELD_GAP, fieldY, SMALL_FIELD, "AVO_MOD_OP10", false);
            m_turning = AddTextField(m_rowDriving1, COLUMN2_X + 2 * (SMALL_FIELD + FIELD_GAP), fieldY, SMALL_FIELD, "AVO_MOD_OP11", false);

            m_rowDriving2 = AddRow(driving, FIELD_ROW_HEIGHT);

            // Springs / Dampers
            AddFieldLabel(m_rowDriving2, "AVO_MOD_OP12", 0f, COLUMN_WIDTH);
            m_springs = AddTextField(m_rowDriving2, 0f, fieldY, SMALL_FIELD, "AVO_MOD_OP13", false);
            m_dampers = AddTextField(m_rowDriving2, SMALL_FIELD + FIELD_GAP, fieldY, SMALL_FIELD, "AVO_MOD_OP14", false);

            // Lean / Nod Multiplier
            AddFieldLabel(m_rowDriving2, "AVO_MOD_OP15", COLUMN2_X, COLUMN_WIDTH);
            m_leanMultiplier = AddTextField(m_rowDriving2, COLUMN2_X, fieldY, SMALL_FIELD, "AVO_MOD_OP16", false);
            m_nodMultiplier = AddTextField(m_rowDriving2, COLUMN2_X + SMALL_FIELD + FIELD_GAP, fieldY, SMALL_FIELD, "AVO_MOD_OP17", false);

            // ===== Capacity =====
            Group capacity = AddGroup("AVO_MOD_GRP02");

            m_rowCapacity = AddRow(capacity, FIELD_ROW_HEIGHT);

            capacityLabel = AddFieldLabel(m_rowCapacity, "AVO_MOD_CAPA", 0f, COLUMN_WIDTH);
            m_capacity = AddTextField(m_rowCapacity, 0f, fieldY, CAPACITY_FIELD, "AVO_MOD_OP27", true);
            m_capacity.maxLength = 8;
            m_userguidecapacity = AddGuideButton(m_rowCapacity, "EconomyMoreInfo", GUIDE_SIZE, "AVO_MOD_OP30", CAPACITY_FIELD + 5f, fieldY + 2f);

            specialcapacityLabel = AddFieldLabel(m_rowCapacity, "AVO_MOD_OP28", COLUMN2_X, COLUMN_WIDTH);
            specialcapacityLabel.Hide();
            m_specialcapacity = AddTextField(m_rowCapacity, COLUMN2_X, fieldY, CAPACITY_FIELD, "AVO_MOD_OP29", true);
            m_specialcapacity.Hide();
            m_specialcapacity.maxLength = 8;
            m_userguidespecialcapacity = AddGuideButton(m_rowCapacity, "EconomyMoreInfo", GUIDE_SIZE, "AVO_MOD_OP30", COLUMN2_X + CAPACITY_FIELD + 5f, fieldY + 2f);

            // Plane stand size (Airports DLC)
            m_rowStandSize = AddRow(capacity, DROPDOWN_ROW_HEIGHT);
            m_rowStandSize.isVisible = false;

            m_parkpositionLabel = AddFieldLabel(m_rowStandSize, "AVO_MOD_OP43", 0f, CONTENT_WIDTH);

            m_parkposition_size = UIUtils.CreateDropDown(m_rowStandSize);
            m_parkposition_size.width = STAND_DROPDOWN;
            m_parkposition_size.tooltip = Translations.Translate("AVO_MOD_OP50");
            foreach (string key in VehicleOptionsEditor.StandSizeKeys)
            {
                m_parkposition_size.AddItem(Translations.Translate(key));
            }
            m_parkposition_size.selectedIndex = 0;
            m_parkposition_size.relativePosition = new Vector3(0f, LABEL_HEIGHT);

            // ===== Colours =====
            Group colors = AddGroup("AVO_MOD_GRP03");

            m_rowUseColors = AddRow(colors, CHECKBOX_HEIGHT);
            m_useColors = AddCheckBox(m_rowUseColors, "AVO_MOD_OP18", "AVO_MOD_OP19", CONTENT_WIDTH);
            m_useColors.isChecked = true;

            m_rowColors1 = AddRow(colors, COLOR_ROW_HEIGHT);
            AddColorPair(m_rowColors1, COLOR_INDENT, "AVO-color0", out m_color0, out m_color0_hex);
            AddColorPair(m_rowColors1, COLUMN2_X, "AVO-color2", out m_color2, out m_color2_hex);

            m_rowColors2 = AddRow(colors, COLOR_ROW_HEIGHT);
            AddColorPair(m_rowColors2, COLOR_INDENT, "AVO-color1", out m_color1, out m_color1_hex);
            AddColorPair(m_rowColors2, COLUMN2_X, "AVO-color3", out m_color3, out m_color3_hex);

            // ===== Spawning / compatibility =====
            Group spawning = AddGroup("AVO_MOD_GRP04");

            // One of: "allow spawn" checkbox, Line Overview button (IPT/TLM/game controlled) or trailer note.
            // The user guide buttons sit at the right end of the row.
            m_rowSpawn = AddRow(spawning, CHECKBOX_HEIGHT);
            float spawnWidth = CONTENT_WIDTH - BUILDING_GUIDE_SIZE - FIELD_GAP;

            m_enabled = AddCheckBox(m_rowSpawn, "AVO_MOD_OP21", "AVO_MOD_OP22", spawnWidth);
            m_enabled.isChecked = true;

            m_lineoverview = UIUtils.CreateButton(m_rowSpawn);
            m_lineoverview.Hide();
            m_lineoverview.textScale = LABEL_SCALE;
            m_lineoverview.height = 18;
            m_lineoverview.textVerticalAlignment = UIVerticalAlignment.Bottom;
            m_lineoverview.text = Translations.Translate("AVO_MOD_OP31");
            m_lineoverview.width = spawnWidth;
            m_lineoverview.tooltip = Translations.Translate("AVO_MOD_OP32");
            m_lineoverview.relativePosition = Vector3.zero;

            // Flowing text: long lines wrap within the row width; line breaks from the translation are kept
            // (wanted ones stay, unwanted ones are removed in Crowdin).
            trailerLabel = m_rowSpawn.AddUIComponent<UILabel>();
            trailerLabel.Hide();
            trailerLabel.textScale = LABEL_SCALE;
            trailerLabel.autoSize = false;
            trailerLabel.autoHeight = true;
            trailerLabel.wordWrap = true;
            trailerLabel.width = spawnWidth;
            trailerLabel.text = OneParagraph(Translations.Translate("AVO_MOD_OP34"));
            trailerLabel.relativePosition = new Vector3(0f, 2f);

            m_userguidespawn = AddGuideButton(m_rowSpawn, "EconomyMoreInfo", GUIDE_SIZE, "AVO_MOD_OP33", CONTENT_WIDTH - GUIDE_SIZE, 1f);
            m_userguidebuilding = AddGuideButton(m_rowSpawn, "InfoIconLevel", BUILDING_GUIDE_SIZE, "AVO_MOD_OP51", CONTENT_WIDTH - BUILDING_GUIDE_SIZE, -2f);
            m_camperInfo = AddGuideButton(m_rowSpawn, "EconomyMoreInfo", GUIDE_SIZE, "AVO_MOD_MP151", CONTENT_WIDTH - GUIDE_SIZE, -2f);

            // 1.10.0: passenger trains - "i" after "allow spawn": local trains run on the player's lines (vehicles chosen
            // in the Transport Line Overview, opened on click), intercity trains use this setting
            m_trainLines = AddGuideButton(m_rowSpawn, "EconomyMoreInfo", GUIDE_SIZE, "AVO_MOD_MP149", CONTENT_WIDTH - GUIDE_SIZE, 1f);
            m_trainLines.eventClick += (c, p) =>
            {
                LineOverviewType = 4;   // trains tab
                OnlineoverviewClicked(c, p);
            };

            // ... and a "Line Overview" button right after it, like for buses and trams
            m_trainLineOverview = UIUtils.CreateButton(m_rowSpawn);
            m_trainLineOverview.Hide();
            m_trainLineOverview.textScale = LABEL_SCALE;
            m_trainLineOverview.height = 18;
            m_trainLineOverview.textVerticalAlignment = UIVerticalAlignment.Bottom;
            m_trainLineOverview.text = Translations.Translate("AVO_MOD_MP150");
            m_trainLineOverview.width = Mathf.Ceil(ButtonRow.TextWidth(m_trainLineOverview) + 16f);
            m_trainLineOverview.tooltip = Translations.Translate("AVO_MOD_OP32");
            m_trainLineOverview.eventClick += (c, p) =>
            {
                LineOverviewType = 4;   // trains tab
                OnlineoverviewClicked(c, p);
            };

            m_rowBackEngine = AddRow(spawning, CHECKBOX_HEIGHT);
            m_addBackEngine = AddCheckBox(m_rowBackEngine, "AVO_MOD_OP23", "AVO_MOD_OP24", CONTENT_WIDTH);
            m_addBackEngine.isChecked = false;

            // Sync Trailer setting (1.10.0: here instead of the capacity group - it is about the train's cars)
            m_rowSyncTrailers = AddRow(spawning, CHECKBOX_HEIGHT);
            m_syncTrailers = AddCheckBox(m_rowSyncTrailers, "AVO_MOD_OP48", "AVO_MOD_OP49", CONTENT_WIDTH);

            // 1.11.0: truck class - text with the current industry, the symbol after it opens the list of industries
            m_rowTruckClass = AddRow(spawning, TRUCK_CLASS_ROW_HEIGHT);
            m_rowTruckClass.isVisible = false;
            SetupTruckClass();

            // LargeVehicle Setting for No Big Truck
            m_rowLargeVehicle = AddRow(spawning, CHECKBOX_HEIGHT);
            m_isLargeVehicle = AddCheckBox(m_rowLargeVehicle, "AVO_MOD_OP25", "AVO_MOD_OP26", CONTENT_WIDTH);

            // ===== Vehicle actions (below the background panel) =====
            float buttonY = ActionButtonsY;

            m_removeLabel = AddUIComponent<UILabel>();
            m_removeLabel.text = Translations.Translate("AVO_MOD_OP37");
            m_removeLabel.relativePosition = new Vector3(MARGIN + 5f, buttonY - ActionLabelAbove);
            FitLabel(m_removeLabel, BACKGROUND_WIDTH - 10f);

            m_clearVehicles = AddActionButton("AVO_MOD_OP38", "AVO_MOD_OP39", MARGIN, buttonY, MIN_ACTION_BUTTON);
            m_clearParked = AddActionButton("AVO_MOD_OP40", "AVO_MOD_OP41", MARGIN, buttonY, MIN_ACTION_BUTTON);
            m_restore = AddActionButton("AVO_MOD_OP35", "AVO_MOD_OP36", MARGIN, buttonY, MIN_ACTION_BUTTON);

            // Each button as wide as its text needs, the free room shared out over the full width (long translations);
            // smaller text only if the three do not fit side by side
            ButtonRow.Layout(new[] { m_clearVehicles, m_clearParked, m_restore }, MARGIN, MARGIN + BACKGROUND_WIDTH, FIELD_GAP, true);

            m_background.BringToFront();
            Relayout();

            // Event handlers
            m_maxSpeed.eventTextSubmitted += OnMaxSpeedSubmitted;
            m_acceleration.eventTextSubmitted += OnAccelerationSubmitted;
            m_braking.eventTextSubmitted += OnBrakingSubmitted;
            m_turning.eventTextSubmitted += OnTurningSubmitted;
            m_springs.eventTextSubmitted += OnSpringsSubmitted;
            m_dampers.eventTextSubmitted += OnDampersSubmitted;
            m_leanMultiplier.eventTextSubmitted += OnleanMultiplierSubmitted;
            m_nodMultiplier.eventTextSubmitted += OnnodMultiplierSubmitted;

            m_useColors.eventCheckChanged += OnCheckChanged;

            MouseEventHandler mousehandler = (c, p) => { if (m_initialized) (parent as UIMainPanel).ChangePreviewColor((c as UIColorField).selectedColor); };

            m_color0.eventMouseEnter += mousehandler;
            m_color1.eventMouseEnter += mousehandler;
            m_color2.eventMouseEnter += mousehandler;
            m_color3.eventMouseEnter += mousehandler;

            m_color0_hex.eventMouseEnter += (c, p) => { if (m_initialized) (parent as UIMainPanel).ChangePreviewColor(m_color0.selectedColor); };
            m_color1_hex.eventMouseEnter += (c, p) => { if (m_initialized) (parent as UIMainPanel).ChangePreviewColor(m_color1.selectedColor); };
            m_color2_hex.eventMouseEnter += (c, p) => { if (m_initialized) (parent as UIMainPanel).ChangePreviewColor(m_color2.selectedColor); };
            m_color3_hex.eventMouseEnter += (c, p) => { if (m_initialized) (parent as UIMainPanel).ChangePreviewColor(m_color3.selectedColor); };

            m_color0.eventSelectedColorChanged += OnColorChanged;
            m_color1.eventSelectedColorChanged += OnColorChanged;
            m_color2.eventSelectedColorChanged += OnColorChanged;
            m_color3.eventSelectedColorChanged += OnColorChanged;

            m_color0_hex.eventTextSubmitted += OnColorHexSubmitted;
            m_color1_hex.eventTextSubmitted += OnColorHexSubmitted;
            m_color2_hex.eventTextSubmitted += OnColorHexSubmitted;
            m_color3_hex.eventTextSubmitted += OnColorHexSubmitted;

            m_enabled.eventCheckChanged += OnCheckChanged;
            m_syncTrailers.eventCheckChanged += OnCheckChanged;
            m_addBackEngine.eventCheckChanged += OnCheckChanged;
            m_isLargeVehicle.eventCheckChanged += OnCheckChanged;

            m_capacity.eventTextSubmitted += OnCapacitySubmitted;
            m_specialcapacity.eventTextSubmitted += OnSpecialCapacitySubmitted;

            m_restore.eventClick += (c, p) =>
            {
                if (m_options == null) return;
                VehicleOptions options = m_options;
                // restoreClass: a truck assigned to another industry goes back to its own (else it keeps the other)
                Action<bool> restore = restoreClass =>
                {
                    if (m_options != options) return;   // another vehicle chosen meanwhile
                    m_initialized = false;
                    VehicleOptions.Category categoryBefore = m_options.category;
                    bool enabledChanged = VehicleOptionsEditor.RestoreDefaults(m_options, restoreClass);

                    // 1.11.0: a reassigned truck is back in its own industry - the list follows it there
                    if (m_options.category != categoryBefore) (parent as UIMainPanel)?.VehicleClassChanged(m_options);
                    Show(m_options);

                    if (enabledChanged)
                        eventEnableCheckChanged(this, m_options.enabled);
                };

                // 1.10.0: ask only if this vehicle has changed values (with autosave they are gone for good)
                List<string> changed = DefaultOptions.ChangedGroups(options);
                if (changed != null && changed.Count == 0)
                {
                    restore(false);
                    return;
                }
                var names = new List<string>();
                if (changed != null) foreach (string key in changed) names.Add(Translations.Translate(key));
                string question = string.Format(Translations.Translate("AVO_MOD_MP147"), options.localizedName, string.Join(", ", names.ToArray()));

                // 1.11.0: truck in another industry / plane at another stand size - going back is a choice (check box,
                // off): a truck's industry usually corrects an asset made from the wrong template
                string checkText = VehicleOptionsEditor.OwnClassCheckText(options);
                if (checkText != null)
                {
                    UIConfirmModal.ShowQuestionWithCheckBox(Translations.Translate("AVO_MOD_OP35"), question, checkText,
                        (yes, backToOwn) => { if (yes) restore(backToOwn); });
                    return;
                }

                UIConfirmModal.ShowQuestion(Translations.Translate("AVO_MOD_OP35"), question,
                    yes => { if (yes) restore(false); }, showCopy: false);
            };

            m_parkposition_size.eventSelectedIndexChanged += (c, t) =>
            {
                if (!m_initialized || m_options == null) return;
                m_initialized = false;

                if (AdvancedVehicleOptions.hasAirportDLC)
                {
                    int index = m_parkposition_size.selectedIndex;
                    m_parkpositionLabel.text = Translations.Translate("AVO_MOD_OP43") + ' ' + m_parkposition_size.selectedValue;
                    if (index >= 0 && index < VehicleOptionsEditor.StandSizeKeys.Length)
                        m_parkpositionLabel.text = Translations.Translate("AVO_MOD_OP43") + Translations.Translate(VehicleOptionsEditor.StandSizeKeys[index]);
                    FitLabel(m_parkpositionLabel, m_parkposition_size.parent == m_rowCapacity ? COLUMN_WIDTH : CONTENT_WIDTH);
                }

                VehicleOptionsEditor.SetStandSize(m_options, m_parkposition_size.selectedIndex);
                m_initialized = true;
            };

            // 1.11.0: current number of vehicles already in the tooltip (counted when the mouse gets there)
            m_clearVehicles.eventMouseEnter += (c, p) => ShowCountInTooltip(m_clearVehicles, "AVO_MOD_OP39", false);
            m_clearParked.eventMouseEnter += (c, p) => ShowCountInTooltip(m_clearParked, "AVO_MOD_OP41", true);

            m_clearVehicles.eventClick += OnClearVehicleClicked;
            m_clearParked.eventClick += OnClearVehicleClicked;
            m_lineoverview.eventClick += OnlineoverviewClicked;
            m_userguidespawn.eventClick += OnUserGuideSpawnClicked;
            m_userguidespecialcapacity.eventClick += OnUserGuideSpecialCapacityClicked;
            m_userguidecapacity.eventClick += OnUserGuideSpecialCapacityClicked;   // 1.10.0: had no click action (its tooltip promises the user guide)
            m_userguidebuilding.eventClick += OnUserGuideBuildingClicked;
        }

        private UIButton AddActionButton(string textKey, string tooltipKey, float x, float y, float buttonWidth)
        {
            UIButton button = UIUtils.CreateButton(this);
            button.text = Translations.Translate(textKey);
            button.width = buttonWidth;
            button.tooltip = Translations.Translate(tooltipKey);
            button.relativePosition = new Vector3(x, y);
            return button;
        }

        // DO NOT RENAME (class, method, parameter "component"): No Big Truck patches
        // "AdvancedVehicleOptionsUID.GUI.UIOptionPanel.OnCheckChanged" with a postfix that clears its vehicle cache
        // when component == m_isLargeVehicle. The Large Vehicle checkbox must keep raising this method.
        protected void OnCheckChanged(UIComponent component, bool state)
        {
            if (!m_initialized || m_options == null) return;
            m_initialized = false;

            if (component == m_enabled)
            {
                VehicleOptionsEditor.SetEnabled(m_options, state, OnEnabledChanged);
            }
            else if (component == m_addBackEngine)
            {
                VehicleOptionsEditor.SetAddBackEngine(m_options, state);
            }
            else if (component == m_useColors)
            {
                bool changed = m_options.useColorVariations != state;
                VehicleOptionsEditor.SetUseColorVariations(m_options, state);
                if (changed) (parent as UIMainPanel).ChangePreviewColor(m_color0.selectedColor);
            }
            else if (component == m_isLargeVehicle)
            {
                VehicleOptionsEditor.SetLargeVehicle(m_options, state);
            }
            else if (component == m_syncTrailers)
            {
                VehicleOptionsEditor.SetSyncTrailersSetting(m_options, m_syncTrailers.isChecked);
            }

            m_initialized = true;
        }

        /// <summary>
        /// Spawn state of a vehicle changed (also when it was taken back after the "last vehicle" question):
        /// update the checkbox if that vehicle is shown, and tell the main panel (vehicle list).
        /// </summary>
        private void OnEnabledChanged(VehicleOptions changed, bool state)
        {
            if (m_options != null && (m_options == changed || m_options.engine == changed) && m_enabled.isChecked != state)
            {
                bool wasInitialized = m_initialized;
                m_initialized = false;
                m_enabled.isChecked = state;
                m_initialized = wasInitialized;
            }

            eventEnableCheckChanged(this, state);
        }

        protected void OnMaxSpeedSubmitted(UIComponent component, string text)
        {
            if (!m_initialized || m_options == null) return;
            if (!VehicleOptionsEditor.TryParseUserFloat(text, out float value)) return;

            // The field shows a rounded speed and also submits when it only loses the focus: the same number again
            // is no change and must not replace the exact value (20 became 20.08 in mph)
            if (value == VehicleOptionsEditor.MaxSpeedForDisplay(m_options)) return;
            m_initialized = false;

            VehicleOptionsEditor.SetMaxSpeedFromDisplay(m_options, value, m_syncTrailers.isChecked);
            m_initialized = true;
        }

        /// <summary>
        /// Common handler for the driving value text fields (acceleration, braking, turning, springs, dampers, lean, nod).
        /// </summary>
        private void OnDrivingValueSubmitted(string text, Action<VehicleOptions, float> setter)
        {
            if (!m_initialized || m_options == null) return;
            if (!VehicleOptionsEditor.TryParseUserFloat(text, out float value)) return;
            m_initialized = false;

            VehicleOptionsEditor.SetDrivingValue(m_options, o => setter(o, value), m_syncTrailers.isChecked);
            m_initialized = true;
        }

        protected void OnAccelerationSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.acceleration = v);

        protected void OnBrakingSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.braking = v);

        protected void OnTurningSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.turning = v);

        protected void OnSpringsSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.springs = v);

        protected void OnDampersSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.dampers = v);

        protected void OnleanMultiplierSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.leanMultiplier = v);

        protected void OnnodMultiplierSubmitted(UIComponent component, string text) => OnDrivingValueSubmitted(text, (o, v) => o.nodMultiplier = v);

        protected void OnCapacitySubmitted(UIComponent component, string text)
        {
            if (!m_initialized || m_options == null) return;
            m_initialized = false;

            VehicleOptionsEditor.SetCapacity(m_options, int.Parse(text));
            m_initialized = true;
        }

        protected void OnSpecialCapacitySubmitted(UIComponent component, string text)
        {
            if (!m_initialized || m_options == null) return;
            m_initialized = false;

            VehicleOptionsEditor.SetSpecialCapacity(m_options, int.Parse(text));
            m_initialized = true;
        }

        protected void OnColorChanged(UIComponent component, Color color)
        {
            if (!m_initialized || m_options == null) return;
            m_initialized = false;

            (parent as UIMainPanel).ChangePreviewColor(color);

            VehicleOptionsEditor.SetColors(m_options, m_color0.selectedColor, m_color1.selectedColor, m_color2.selectedColor, m_color3.selectedColor);
            ShowHexColors();

            m_initialized = true;
        }

        protected void OnColorHexSubmitted(UIComponent component, string text)
        {
            if (!m_initialized || m_options == null) return;
            m_initialized = false;

            // Invalid colour: show the stored values again
            if (!VehicleOptionsEditor.TrySetHexColors(m_options, text, m_color0_hex.text, m_color1_hex.text, m_color2_hex.text, m_color3_hex.text))
            {
                ShowHexColors();
                m_initialized = true;
                return;
            }

            ShowHexColors();

            m_color0.selectedColor = m_options.color0;
            m_color1.selectedColor = m_options.color1;
            m_color2.selectedColor = m_options.color2;
            m_color3.selectedColor = m_options.color3;

            // Preview the colour that was just typed in (previously "color", i.e. this panel's own tint).
            UIColorField edited = component == m_color1_hex ? m_color1 : component == m_color2_hex ? m_color2 : component == m_color3_hex ? m_color3 : m_color0;
            (parent as UIMainPanel).ChangePreviewColor(edited.selectedColor);

            m_initialized = true;
        }

        private void ShowHexColors()
        {
            m_color0_hex.text = m_options.color0.ToString();
            m_color1_hex.text = m_options.color1.ToString();
            m_color2_hex.text = m_options.color2.ToString();
            m_color3_hex.text = m_options.color3.ToString();
        }

        private void ShowCountInTooltip(UIButton button, string tooltipKey, bool parked)
        {
            if (m_options?.prefab == null) return;
            button.tooltip = Translations.Translate(tooltipKey) + "\n\n" +
                string.Format(Translations.Translate("AVO_MOD_FI10"), AdvancedVehicleOptions.CountVehicles(m_options.prefab, parked));
        }

        protected void OnClearVehicleClicked(UIComponent component, UIMouseEventParameter p)
        {
            if (m_options == null) return;

            bool allVehicles = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool parked = component == m_clearParked;
            VehicleOptions options = m_options;

            // 1.10.0: question with the number of vehicles (can be switched off in the mod options)
            int count = AdvancedVehicleOptions.CountVehicles(allVehicles ? null : options.prefab, parked);
            if (count == 0)
            {
                UIConfirmModal.ShowMessage("Advanced Vehicle Options", Translations.Translate(parked ? "AVO_MOD_MP146" : "AVO_MOD_MP145"), showCopy: false);
                return;
            }
            if (!AdvancedVehicleOptions.AskBeforeRemoving)
            {
                VehicleOptionsEditor.RemoveVehicles(options, parked, allVehicles);
                return;
            }
            string key = allVehicles ? (parked ? "AVO_MOD_MP144" : "AVO_MOD_MP143") : (parked ? "AVO_MOD_MP142" : "AVO_MOD_MP141");
            UIConfirmModal.ShowQuestion(Translations.Translate(parked ? "AVO_MOD_OP40" : "AVO_MOD_OP38"),
                string.Format(Translations.Translate(key), count, options.localizedName),
                yes => { if (yes) VehicleOptionsEditor.RemoveVehicles(options, parked, allVehicles); }, showCopy: false, warning: true);
        }

        protected void OnlineoverviewClicked(UIComponent component, UIMouseEventParameter p)
        {
            this._publicTransportDetailPanel = GameObject.Find("(Library) PublicTransportDetailPanel").GetComponent<PublicTransportDetailPanel>();

            if (this._publicTransportDetailPanel.component.isVisible == true)
            {
                UIView.library.Hide("PublicTransportDetailPanel");
            }
            else
            {
                PublicTransportDetailPanel publicTransportDetailPanel = UIView.library.Show<PublicTransportDetailPanel>("PublicTransportDetailPanel", bringToFront: true, onlyWhenInvisible: true);
                if (LineOverviewType != -1)
                {
                    publicTransportDetailPanel.SetActiveTab(LineOverviewType);
                }
            }
        }

        protected void OnUserGuideSpawnClicked(UIComponent component, UIMouseEventParameter p)
        {
            SimulationManager.instance.SimulationPaused = true;
            Application.OpenURL("https://github.com/CityGecko/CS-AdvancedVehicleOptions/wiki/02.06-Vehicle-Spawning");
        }

        protected void OnUserGuideSpecialCapacityClicked(UIComponent component, UIMouseEventParameter p)
        {
            SimulationManager.instance.SimulationPaused = true;
            Application.OpenURL("https://github.com/CityGecko/CS-AdvancedVehicleOptions/wiki/02.05-Vehicle-Settings");
        }

        protected void OnUserGuideBuildingClicked(UIComponent component, UIMouseEventParameter p)
        {
            SimulationManager.instance.SimulationPaused = true;
            Application.OpenURL("https://github.com/CityGecko/CS-AdvancedVehicleOptions/wiki/00-FAQ-and-Troubleshooting#04-city-service-buildings-only-spawn-vanilla-vehicles");
        }
    }
}
