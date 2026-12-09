using AlgernonCommons.UI;
using ColossalFramework;
using ColossalFramework.Globalization;
using ColossalFramework.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UIUtils = SamsamTS.UIUtils;

namespace AdvancedVehicleOptionsUID.GUI
{
    public class UIMainPanel : UIPanel
    {
        internal UITitleBar m_title;
        internal UIDropDown m_category;
        internal UITextField m_search;
        internal UIList m_vehicleList;

        // Keyboard in the vehicle list: arrow keys select the next/previous vehicle, Space switches spawning (see UIListKeyCatcher).
        private UIListKeyCatcher m_keyCatcher;
        private UIButton m_clearSearch;
        private bool m_closeRequested;

        // State of the followed vehicle in the preview (location button)
        private UILabel m_followStatus;
        private ushort m_followParkedID;
        private float m_nextFollowUpdate;
        private float m_followStatusTimeout;
        private const float FOLLOW_UPDATE_SECONDS = 0.25f;
        private const float FOLLOW_MESSAGE_SECONDS = 4f;
        private const float FOLLOW_STATUS_HEIGHT = 24f;
        private const float FOLLOW_STATUS_LINE = 17f;
        private const float CLEAR_SEARCH_SIZE = 18f;
        private const float CLEAR_SEARCH_TEXT_LIFT = 2f;   // 1.11.0: visible middle of the text above the middle of its line
        internal UIButton m_import;
        internal UILabel m_autosave;
        internal UIButton m_resetall;
        internal UITextureSprite m_preview;
        internal UISprite m_followVehicle;
        internal UISprite m_removeVehicle;
        internal UIOptionPanel m_optionPanel;

        internal List<string> englishCategory = new List<string>();

        // Category dropdown: translated names and the AVO category per entry (null = "All vehicles"), warning marker
        private readonly List<string> m_categoryNames = new List<string>();
        private readonly List<VehicleOptions.Category?> m_categoryOfItem = new List<VehicleOptions.Category?>();
        private UISprite m_categoryWarning;
        private const float CATEGORY_WARNING_SIZE = 24f;
        // Yellow-orange marker (markup is switched on for the dropdown and its popup list)
        private const string CATEGORY_WARNING_PREFIX = "<color #FFB000>(!)</color> ";

        internal UIButton m_button;

        // Decided once when the panel is created: with "Hide GUI button" the panel still exists (so the
        // hotkey can open it, as the option's tooltip promises), it is just not integrated into the toolbar.
        // Changing the option rebuilds the panel (AdvancedVehicleOptions.UpdateGUI).
        private readonly bool m_withToolbarTab = !AdvancedVehicleOptions.HideGUIbutton;
        internal bool withToolbarTab => m_withToolbarTab;

        // Shared game state touched by the toolbar-tab integration; every field here is
        // undone again in OnDestroy so panel recreation cannot accumulate drift.
        private UITabstrip m_toolStrip;
        private UIPanel m_tsPlaceholder;
        private bool m_objectIndexBumped;

        public ushort FollowVehicleInstanceID;

        internal VehicleOptions[] m_optionsList;
        internal PreviewRenderer m_previewRenderer;
        internal Color m_previewColor;
        internal CameraController m_cameraController;
        internal uint m_seekStart = 0;

        // Window size (1.10.0: larger than the former 710 / 470 / 390). Only movable, not resizable.
        private const float HEIGHT = 860f;
        private const float WIDTHLEFT = 520f;           // measured 3.12.2026: widest category name ~290 px (Ukrainian), widest vehicle name 250 px
        private const float WIDTHRIGHT = 460f;

        // Layout
        private const float MARGIN = 5f;
        private const float TITLE_HEIGHT = 40f;          // top of the content below the title bar
        private const float TOOLBAR_HEIGHT = 35f;        // one row above the list: category dropdown, then search field

        // Camera distance of the preview, relative to the vehicle size (larger = vehicle appears smaller).
        // 1.10.0: 4 instead of 3 (vehicle at 75 % of its former size) - it filled the larger preview too much.
        private const float DEFAULT_PREVIEW_ZOOM = 4f;

        // Stored window position (AdvancedVehicleOptions_Settings.xml, PanelX / PanelY); negative = centre.
        internal static float SavedPositionX = -1f;
        internal static float SavedPositionY = -1f;

        // False until Start() has placed the window: hiding it during setup must not store a position.
        private bool m_positionReady;


        public static readonly string[] categoryList = CategoryEnumToArray();


        public static readonly string[] vehicleIconList = {
                                                            "IconCitizenVehicle", "IconCitizenBicycleVehicle", "IconPolicyForest",
                                                            "IconPolicyFarming", "IconPolicyOre", "IconPolicyOil", "SubBarIndustryFishing",
                                                            "IconPolicyNone", "SubBarIndustryUniqueFactory", "ToolbarIconPolice", "IconPolicyDoubleSentences",
                                                            "InfoIconFireSafety", "ToolbarIconFireDepartmentHovered", "ToolbarIconHealthcare", "ToolbarIconHealthcareHovered",
                                                            "InfoIconGarbage", "InfoIconGarbage", "InfoIconMaintenance", "SubBarPublicTransportPost",
                                                            "SubBarPoliceBank", "SubBarPublicTransportBus", "SubBarPublicTransportBus", "SubBarPublicTransportTrolleybus",
                                                            "SubBarPublicTransportTaxi", "SubBarPublicTransportMetro", "SubBarPublicTransportTram", "SubBarPublicTransportMonorail",
                                                            "SubBarPublicTransportCableCar", "SubBarPublicTransportTrain", "SubBarPublicTransportTrain", "IconCargoShip",
                                                            "SubBarPublicTransportShip", "IconPolicyPreferFerries", "IconPolicyPreferFerries", "SubBarPublicTransportPlane",
                                                            "SubBarPublicTransportPlane", "IconPolicyHelicopterPriority", "IconPolicyHelicopterPriority","IconPolicyEducationalBlimps",
                                                            "IconPolicyAirplaneTours", "SubBarPublicTransportTours", "SubBarBeautificationRacesAndParades", "SubBarBeautificationRacesAndParades",
                                                            "ToolbarIconMonuments", "SubBarFireDepartmentDisaster"
                                                          };

        public UIOptionPanel optionPanel
        {
            get { return m_optionPanel; }
        }

        public VehicleOptions[] optionList
        {
            get { return m_optionsList; }
            set
            {
                m_optionsList = value;
                Array.Sort(m_optionsList);
                // 1.10.0: trailers right after their engine (indented in the list)
                if (AdvancedVehicleOptions.GroupTrailers) m_optionsList = TrailerCheck.GroupTrailers(m_optionsList);

                PopulateList();
                RefreshCategoryWarnings();   // start, import, reset
            }
        }

        public override void Start()
        {
            try
            {
                UIView view = GetUIView();

                name = "AdvancedVehicleOptions";
                backgroundSprite = "UnlockingPanel2";
                isVisible = false;
                canFocus = true;
                isInteractive = true;
                width = WIDTHLEFT + WIDTHRIGHT;
                height = HEIGHT;
                // Real UI area (aspect ratio and UI scaling included) - fixedWidth is always 1920, which put the
                // window left of the centre on 21:9 screens and pushed it back when moved further right.
                Vector2 screen = view.GetScreenResolution();
                if (SavedPositionX >= 0f && SavedPositionY >= 0f)
                    relativePosition = new Vector3(SavedPositionX, SavedPositionY);
                else
                    relativePosition = new Vector3(Mathf.Floor((screen.x - width) / 2), Mathf.Floor((screen.y - height) / 2));
                KeepOnScreen();
                m_positionReady = true;

                // Get camera controller
                GameObject go = GameObject.FindGameObjectWithTag("MainCamera");
                if (go != null)
                {
                    m_cameraController = go.GetComponent<CameraController>();
                }

                // Setting up UI
                SetupControls();

                // Adding main button - integrated into the main toolstrip as a tab, as before.
                // Injecting a foreign tab requires compensating tweaks (tab-index shift,
                // container placeholder, adviser suppression). The original mod applied them
                // once and never undid them, so every panel recreation stacked another copy
                // and desynced toolbar routing. Each tweak is now tracked and reverted in
                // OnDestroy, and stale leftovers are cleaned up here.
                UITabstrip toolStrip = m_withToolbarTab ? view.FindUIComponent<UITabstrip>("MainToolstrip") : null;
                if (!m_withToolbarTab)
                {
                    Logging.Message("Toolbar button hidden by option; panel is reachable via hotkey.");
                    m_button = null;
                }
                else if (toolStrip == null)
                {
                    Logging.Error("Main toolstrip not found; AVO button not created (hotkey still works).");
                    m_button = null;
                }
                else
                {
                    // Self-healing guard: a tab left over from a previous panel instance
                    // would otherwise be duplicated, shifting MainToolbar.m_ObjectIndex twice.
                    List<GameObject> leftovers = new List<GameObject>();
                    foreach (UIButton child in toolStrip.GetComponentsInChildren<UIButton>(true))
                    {
                        if (child != null && child.name == AVOMod.ModName) leftovers.Add(child.gameObject);
                    }
                    foreach (GameObject leftover in leftovers) GameObject.Destroy(leftover);

                    m_toolStrip = toolStrip;

                    m_button = AddUIComponent<UIButton>();

                    m_button.normalBgSprite = "InfoIconTrafficCongestion";
                    m_button.focusedFgSprite = "ToolbarIconGroup6Focused";
                    m_button.hoveredFgSprite = "ToolbarIconGroup6Hovered";

                    m_button.size = new Vector2(43f, 47f);
				    m_button.name = AVOMod.ModName;
                    m_button.tooltip = "Modify various vehicle properties";
                    m_button.relativePosition = new Vector3(0, 5);

                    // GUI Button is pressed in game
                    m_button.eventButtonStateChanged += OnButtonStateChanged;

                    UIComponent tab = toolStrip.AddTab("Advanced Vehicle Options", m_button.gameObject, null, null);

                    // Remove the tutorial adviser popup the game automatically attaches to toolbar tabs - AVO has no adviser text registered for it, so it would otherwise show raw untranslated locale keys.
                    TutorialUITag tutorialTag = tab.GetComponent<TutorialUITag>();
                    if (tutorialTag != null)
                    {
                        Destroy(tutorialTag);
                    }

                    tutorialTag = m_button.GetComponent<TutorialUITag>();
                    if (tutorialTag != null)
                    {
                        Destroy(tutorialTag);
                    }

                    // Compensate for the extra tab so the game's tool routing stays aligned.
                    FieldInfo m_ObjectIndex = typeof(MainToolbar).GetField("m_ObjectIndex", BindingFlags.Instance | BindingFlags.NonPublic);
                    m_ObjectIndex.SetValue(ToolsModifierControl.mainToolbar, (int)m_ObjectIndex.GetValue(ToolsModifierControl.mainToolbar) + 1);
                    m_objectIndexBumped = true;

                    m_title.closeButton.eventClick += OnTitleCloseClicked;

                    Locale locale = (Locale)typeof(LocaleManager).GetField("m_Locale", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(LocaleManager.instance);
                    Locale.Key key = new Locale.Key
                    {
                        m_Identifier = "TUTORIAL_ADVISER_TITLE",
                        m_Key = m_button.name
                    };
                    if (!locale.Exists(key))
                    {
                        locale.AddLocalizedString(key, m_button.name);
                    }
                    key = new Locale.Key
                    {
                        m_Identifier = "TUTORIAL_ADVISER",
                        m_Key = m_button.name
                    };
                    if (!locale.Exists(key))
                    {
                        locale.AddLocalizedString(key, "");
                    }

                    // Selecting our tab makes the game look up a TSContainer child by index;
                    // add an invisible placeholder so real tools keep their slots.
                    m_tsPlaceholder = view.FindUIComponent<UITabContainer>("TSContainer").AddUIComponent<UIPanel>();
                    m_tsPlaceholder.color = new Color32(0, 0, 0, 0);
                }

                optionList = AdvancedVehicleOptions.config.options;

                // Window rebuilt (language change): same category, search, vehicle and visibility as before - applied
                // in Update, because the option panel builds its controls in its own Start (after this one).
                m_restoreState = s_pendingState;
                s_pendingState = null;

                // All tooltips of the window: below the element if there is room, wrapped (options area: its own Start)
                TooltipPlacement.Attach(this);

                Logging.Message("UI initialized.");
                Started = true;
            }
            catch (Exception e)
            {
                Logging.Error("UI initialization failed.");
                Logging.LogException(e);

                if (m_button != null) Destroy(m_button.gameObject);

                Destroy(gameObject);
            }
        }

		// Hide the GUI Button from Mainpanel
        /// <summary>Start has run (controls exist). A rebuild before that is not needed - the window is built in the new language anyway.</summary>
        internal bool Started { get; private set; }

        public override void OnDestroy()
        {
            // No UIView lookups during teardown (see below), so the position is stored without clamping.
            try
            {
                StorePosition(clamp: false);
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception storing the window position");
            }

            base.OnDestroy();

            Logging.Message("Destroying UIMainPanel");

            // Undo everything Start() did to shared game state. Every step is defensive:
            // an exception here used to leave the compensation tweaks applied forever, and
            // the next panel instance stacked ANOTHER copy on top (cumulative toolbar
            // corruption). Uses only cached references - no UIView lookups, which are not
            // safe during teardown.
            try
            {
                if (m_title != null && m_title.closeButton != null)
                {
                    m_title.closeButton.eventClick -= OnTitleCloseClicked;
                }

                if (m_tsPlaceholder != null)
                {
                    GameObject.Destroy(m_tsPlaceholder.gameObject);
                    m_tsPlaceholder = null;
                }

                if (m_objectIndexBumped && ToolsModifierControl.mainToolbar != null)
                {
                    FieldInfo m_ObjectIndex = typeof(MainToolbar).GetField("m_ObjectIndex", BindingFlags.Instance | BindingFlags.NonPublic);
                    m_ObjectIndex.SetValue(ToolsModifierControl.mainToolbar, (int)m_ObjectIndex.GetValue(ToolsModifierControl.mainToolbar) - 1);
                    m_objectIndexBumped = false;
                }
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception reverting toolbar integration");
            }

            if (m_button != null) GameObject.Destroy(m_button.gameObject);
            if (m_optionPanel != null) GameObject.Destroy(m_optionPanel.gameObject);   // null if destroyed before Start

            m_toolStrip = null;
        }

        private void OnButtonStateChanged(UIComponent c, UIButton.ButtonState s)
        {
            if (s == UIButton.ButtonState.Focused)
            {
                // Focusing a toolbar tab makes the game show its own tutorial adviser popup for it; AVO has no adviser content for this, so close it immediately.
                TutorialAdvisorPanel.instance?.Hide();

                if (!isVisible)
                {
                    // Never on top of the game options (e.g. tab selection carried over while the window is rebuilt
                    // after a language change) - it opens once the options are closed
                    if (IsGameOptionsVisible())
                    {
                        Logging.Message("toolbar tab selected while the game options are open - window opens later");
                        m_reopenAfterOptions = true;
                        return;
                    }

                    isVisible = true;
                    ShowContent();
                }
            }
            else
            {
                isVisible = false;
                if (m_button != null) m_button.Unfocus();
            }
        }

        private void OnTitleCloseClicked(UIComponent component, UIMouseEventParameter param)
        {
            // The title bar itself hides the panel (UITitleBar). Deselect AVO's toolbar tab too, but only if it is
            // actually selected - simulating a click on the toolstrip's own close button while no tab was open
            // reached the game's toolbar logic for no reason.
            if (IsToolbarTabSelected()) m_toolStrip.selectedIndex = -1;
        }

        // Index of AVO's tab in the main toolstrip, or -1 (no tab, e.g. "Hide GUI button").
        private int GetToolbarTabIndex()
        {
            if (m_toolStrip == null || m_button == null) return -1;
            for (int i = 0; i < m_toolStrip.tabCount; i++)
            {
                if (m_toolStrip.tabs[i] == m_button) return i;
            }
            return -1;
        }

        private bool IsToolbarTabSelected()
        {
            int index = GetToolbarTabIndex();
            return index >= 0 && m_toolStrip.selectedIndex == index;
        }

        /// <summary>
        /// Toggle the main panel visibility; used by the hotkey. With a toolbar tab, the tab selection is driven
        /// as well, so panel and tab never disagree (before, a hotkey-opened panel left the tab unselected: the
        /// next tab click seemingly did nothing and closing went through the toolstrip's close button).
        /// </summary>
        internal void TogglePanel()
        {
            int tabIndex = GetToolbarTabIndex();

            if (isVisible)
            {
                if (IsToolbarTabSelected()) m_toolStrip.selectedIndex = -1;   // -> OnButtonStateChanged hides the panel
                isVisible = false;
                return;
            }

            if (tabIndex >= 0)
            {
                m_toolStrip.selectedIndex = tabIndex;                         // -> OnButtonStateChanged shows the panel
                if (isVisible) return;
            }

            isVisible = true;
            ShowContent();
        }

        /// <summary>
        /// Refreshes list and options when the window is opened (toolbar button or hotkey).
        /// </summary>
        private void ShowContent()
        {
            m_vehicleList.Refresh();
            if (m_vehicleList.SelectedItem is VehicleOptions selected)
            {
                m_optionPanel.Show(selected);
                if (m_followVehicle != null) m_followVehicle.isVisible = true;
                m_preview.parent.isVisible = true;
            }
            AdvancedVehicleOptions.UpdateOptionPanelInfo();

            // The list has the keyboard right away (arrow keys, Space, Escape) - no click needed first.
            m_keyCatcher?.Focus();
        }

        /// <summary>
        /// Stores the window position when it is closed, so it opens at the same place next time.
        /// </summary>
        protected override void OnVisibilityChanged()
        {
            base.OnVisibilityChanged();
            if (!isVisible)
            {
                StorePosition();
                if (m_keyCatcher != null && m_keyCatcher.hasFocus) m_keyCatcher.Unfocus();   // keyboard back to the game
            }
        }

        /// <summary>
        /// Escape in the vehicle list closes the window - one frame later, so the key press is over while the list
        /// still has the keyboard and the game does not also react to it (e.g. open the pause menu).
        /// </summary>
        public override void Update()
        {
            base.Update();

            if (m_restoreState != null)
            {
                PanelState state = m_restoreState;
                m_restoreState = null;
                try
                {
                    SelectVehicle(Math.Max(0, m_categoryOfItem.IndexOf(state.categoryValue)), state.search, state.prefab);
                    m_reopenAfterOptions = state.visible;
                }
                catch (Exception e)
                {
                    Logging.LogException(e, "exception restoring the AVO window after a language change");
                }
            }

            // Reopen only when the game's options are closed again - the rebuilt window is the newest UI element and
            // would otherwise be drawn on top of the options.
            if (m_reopenAfterOptions && !IsGameOptionsVisible())
            {
                m_reopenAfterOptions = false;
                if (!isVisible) TogglePanel();
            }

            // Requested by another mod (ExternalApi): once the game options are closed, open this window and the
            // save slots with the mod presets highlighted
            if (m_presetWindowRequested && !IsGameOptionsVisible())
            {
                m_presetWindowRequested = false;
                if (!isVisible) TogglePanel();
                // The caller may have its own window (e.g. RVM's panel) - it stays open, AVO goes on top of it and
                // after the presets were loaded the player is back there
                BringToFront();
                UISlotWindow.Open(true, m_callerPath);
            }

            if (m_closeRequested)
            {
                m_closeRequested = false;
                CloseWindow();
            }

            if (m_returnToCallerRequested)
            {
                m_returnToCallerRequested = false;
                DoReturnToCaller();
            }

            if (!isVisible || m_followStatus == null || !m_followStatus.isVisible) return;

            float now = Time.realtimeSinceStartup;
            if (m_followStatusTimeout > 0f)
            {
                // One-off message ("not found", "no longer exists") disappears after a few seconds
                if (now >= m_followStatusTimeout) m_followStatus.isVisible = false;
            }
            else if (now >= m_nextFollowUpdate)
            {
                // Live speed of the followed vehicle
                m_nextFollowUpdate = now + FOLLOW_UPDATE_SECONDS;
                UpdateFollowStatus();
            }
        }

        /// <summary>
        /// Closes the window the same way as the close button in the title bar (deselects AVO's toolbar tab too).
        /// </summary>
        private void CloseWindow()
        {
            if (!isVisible) return;
            if (IsToolbarTabSelected()) m_toolStrip.selectedIndex = -1;   // -> OnButtonStateChanged hides the panel
            isVisible = false;
        }

        /// <summary>
        /// Clears the search (Escape in the search field or its (X) button) and gives the keyboard to the vehicle list.
        /// </summary>
        private void ClearSearch()
        {
            // Escape makes the text field restore its text internally WITHOUT eventTextChanged - the list would stay
            // filtered by what was typed. So the list is rebuilt here whenever setting the text raises no event.
            bool raisesTextChanged = !string.IsNullOrEmpty(m_search.text);
            m_search.text = string.Empty;   // -> eventTextChanged rebuilds the list (if the text changes)
            if (!raisesTextChanged) PopulateList();
            m_clearSearch.isVisible = false;

            m_keyCatcher.Focus();
        }

        /// <summary>
        /// What the window shows - kept when it is rebuilt (language change, 1.10.0).
        /// </summary>
        internal sealed class PanelState
        {
            internal int category;
            internal VehicleOptions.Category? categoryValue;   // the category itself - its index changes with the order option
            internal string search;
            internal VehicleInfo prefab;
            internal bool visible;
        }

        // Set before the window is rebuilt, applied once at the end of Start.
        internal static PanelState s_pendingState;

        // Taken over from s_pendingState in Start, applied in the first Update
        private PanelState m_restoreState;
        private bool m_reopenAfterOptions;
        private bool m_presetWindowRequested;
        private string m_callerPath;   // mod folder of the caller, or null (then the first mod preset entry is highlighted)

        // What was open when another mod opened the preset window - reopened after its presets were loaded
        private bool m_callerOptions;
        private bool m_callerPauseMenu;
        private bool m_returnToCallerRequested;

        /// <summary>
        /// After the presets of the calling mod were loaded (OK of the message): close AVO and reopen the pause menu
        /// and the game options as they were - the player is back at that mod's options (next Update).
        /// </summary>
        internal void ReturnToCaller()
        {
            m_returnToCallerRequested = true;
        }

        private void DoReturnToCaller()
        {
            CloseWindow();
            try
            {
                if (m_callerPauseMenu) UIView.library.ShowModal("PauseMenu");
                if (m_callerOptions) UIView.library.ShowModal("OptionsPanel");
                Logging.Message("preset window closed, back to the calling mod's options");
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception reopening the game options after the preset window");
            }
            m_callerOptions = false;
            m_callerPauseMenu = false;
        }

        /// <summary>
        /// ExternalApi: open the save slot window with the mod presets highlighted. A button of another mod usually
        /// sits in the game options - they are closed (with the pause menu), the windows open in the next Update.
        /// </summary>
        internal void RequestPresetWindow(string callerPath)
        {
            m_presetWindowRequested = true;
            m_callerPath = callerPath;
            m_callerOptions = false;
            m_callerPauseMenu = false;
            try
            {
                if (UIView.library?.Get("OptionsPanel") is UIComponent options && options.isVisible)
                {
                    m_callerOptions = true;
                    UIView.library.Hide("OptionsPanel");
                }
                if (UIView.library?.Get("PauseMenu") is UIComponent pauseMenu && pauseMenu.isVisible)
                {
                    m_callerPauseMenu = true;
                    UIView.library.Hide("PauseMenu");
                }
            }
            catch (Exception e)
            {
                // The windows then open when the player closes the options
                Logging.LogException(e, "exception closing the game options for the preset window");
            }
        }

        private static bool IsGameOptionsVisible()
        {
            // Options, and the pause menu they are usually opened from
            UIComponent options = UIView.library?.Get("OptionsPanel");
            UIComponent pauseMenu = UIView.library?.Get("PauseMenu");
            return (options != null && options.isVisible) || (pauseMenu != null && pauseMenu.isVisible);
        }

        /// <summary>
        /// Before the window is rebuilt: the toolbar tab must not stay selected, otherwise the new tab takes over the
        /// selection and opens the new window at once - on top of the game options.
        /// </summary>
        internal void ReleaseToolbarTab()
        {
            if (IsToolbarTabSelected()) m_toolStrip.selectedIndex = -1;
        }

        internal PanelState CaptureState()
        {
            // Rebuilt again before this window applied its own pending state (the game reports one language change
            // several times): pass that state on instead of this window's unfinished one.
            if (m_restoreState != null) return m_restoreState;
            if (m_reopenAfterOptions && !isVisible)
            {
                PanelState state = CaptureCurrentState();
                state.visible = true;
                return state;
            }
            return CaptureCurrentState();
        }

        private PanelState CaptureCurrentState()
        {
            return new PanelState
            {
                category = m_category != null ? m_category.selectedIndex : 0,
                categoryValue = SelectedCategory,
                search = m_search != null ? m_search.text : string.Empty,
                prefab = (m_vehicleList?.SelectedItem as VehicleOptions)?.prefab,
                visible = isVisible,
            };
        }

        /// <summary>
        /// Shows the given category and search text and selects the vehicle, scrolled into view. If the vehicle is not
        /// in that list, the list switches to all categories without search.
        /// </summary>
        internal void SelectVehicle(int category, string search, VehicleInfo prefab)
        {
            if (category >= 0 && category < m_category.items.Length && category != m_category.selectedIndex)
                m_category.selectedIndex = category;            // -> PopulateList
            string text = search ?? string.Empty;
            if (m_search.text != text) m_search.text = text;    // -> PopulateList

            if (prefab == null) return;

            int index = IndexOfPrefab(prefab);
            if (index < 0 && VehicleFilter.IsActive)
            {
                // 1.11.0: hidden by the filter - show all vehicles again
                VehicleFilter.Current = VehicleFilter.Mode.All;
                UpdateFilterButton();
                PopulateList();
                index = IndexOfPrefab(prefab);
            }
            if (index < 0 && (m_category.selectedIndex != 0 || m_search.text != string.Empty))
            {
                m_search.text = string.Empty;
                m_category.selectedIndex = 0;
                index = IndexOfPrefab(prefab);
            }
            if (index >= 0) SelectInList(prefab);
        }

        /// <summary>
        /// 1.11.0: a truck was assigned to another industry - the list switches to its new category (the search text
        /// stays) and keeps it selected; the category warnings are checked again (the old category may be empty now).
        /// </summary>
        internal void VehicleClassChanged(VehicleOptions options)
        {
            if (options?.prefab == null) return;

            int category = m_categoryOfItem.IndexOf(options.category);
            if (category < 0) category = 0;
            SelectVehicle(category, m_search.text, options.prefab);
            RefreshTrailerMarkers();
            RefreshCategoryWarnings();
        }

        // Search text was set by the AVO button in a vehicle info panel (first Escape clears it)
        private bool m_searchFromInfoPanel;

        /// <summary>
        /// Opens the window for a vehicle (AVO button in the game's vehicle info panels): its category, its name in the
        /// search, exactly this prefab selected (several vehicles can have the same name), the list has the keyboard.
        /// </summary>
        internal bool OpenForVehicle(VehicleInfo prefab, InstanceID instance)
        {
            VehicleOptions options = FindOptions(prefab);
            if (options == null) return false;

            int category = m_categoryOfItem.IndexOf(options.category);
            SelectVehicle(category, options.localizedName, prefab);
            m_searchFromInfoPanel = true;

            if (!isVisible) TogglePanel();

            // Status line for exactly the clicked vehicle (as after the location button, but the camera stays)
            if ((instance.Type == InstanceType.Vehicle && instance.Vehicle != 0) ||
                (instance.Type == InstanceType.ParkedVehicle && instance.ParkedVehicle != 0))
            {
                FollowVehicleInstanceID = instance.Type == InstanceType.Vehicle ? instance.Vehicle : (ushort)0;
                m_followParkedID = instance.Type == InstanceType.ParkedVehicle ? instance.ParkedVehicle : (ushort)0;
                m_removeVehicle.Show();
                UpdateFollowStatus();
            }

            m_keyCatcher?.Focus();
            return true;
        }

        /// <summary>Category chosen in the dropdown (null: all vehicles) and its shown name.</summary>
        internal VehicleOptions.Category? SelectedCategory =>
            m_category != null && m_category.selectedIndex >= 0 && m_category.selectedIndex < m_categoryOfItem.Count
                ? m_categoryOfItem[m_category.selectedIndex] : null;

        internal string SelectedCategoryName =>
            m_category != null && m_category.selectedIndex >= 0 && m_category.selectedIndex < m_categoryNames.Count
                ? m_categoryNames[m_category.selectedIndex] : string.Empty;

        internal VehicleOptions FindOptions(VehicleInfo prefab)
        {
            if (prefab == null || m_optionsList == null) return null;
            for (int i = 0; i < m_optionsList.Length; i++)
            {
                if (m_optionsList[i] != null && m_optionsList[i].prefab == prefab) return m_optionsList[i];
            }
            return null;
        }

        private int IndexOfPrefab(VehicleInfo prefab)
        {
            FastList<object> data = m_vehicleList.Data;
            if (data == null) return -1;
            for (int i = 0; i < data.m_size; i++)
            {
                if (data.m_buffer[i] is VehicleOptions options && options.prefab == prefab) return i;
            }
            return -1;
        }

        /// <summary>
        /// Selects the next (+1) or previous (-1) vehicle (arrow keys); stops at the start and end of the list and
        /// scrolls one row at a time so the selection stays visible.
        /// </summary>
        private void MoveSelection(int delta)
        {
            FastList<object> data = m_vehicleList.Data;
            if (data == null || data.m_size == 0) return;

            int index = Mathf.Clamp(m_vehicleList.SelectedIndex + delta, 0, data.m_size - 1);
            if (index == m_vehicleList.SelectedIndex) return;

            int visibleRows = Mathf.Max(1, m_vehicleList.RowCount);
            if (index < m_vehicleList.CurrentPosition)
                m_vehicleList.CurrentPosition = index;
            else if (index >= m_vehicleList.CurrentPosition + visibleRows)
                m_vehicleList.CurrentPosition = index - visibleRows + 1;

            m_vehicleList.SelectedIndex = index;   // -> OnSelectedItemChanged shows the vehicle
        }

        /// <summary>
        /// Keeps the window completely on screen (e.g. after a change of resolution or UI scaling).
        /// </summary>
        private void KeepOnScreen()
        {
            UIView view = GetUIView();
            if (view == null) return;

            Vector2 screen = view.GetScreenResolution();
            float maxX = Mathf.Max(0f, screen.x - width);
            float maxY = Mathf.Max(0f, screen.y - height);
            relativePosition = new Vector3(Mathf.Floor(Mathf.Clamp(relativePosition.x, 0f, maxX)), Mathf.Floor(Mathf.Clamp(relativePosition.y, 0f, maxY)));
        }

        private void StorePosition(bool clamp = true)
        {
            if (!m_positionReady) return;   // not placed yet (Start() hides the window before placing it)

            if (clamp) KeepOnScreen();
            float x = relativePosition.x, y = relativePosition.y;
            if (x == SavedPositionX && y == SavedPositionY) return;

            SavedPositionX = x;
            SavedPositionY = y;
            ModSettings.Save();
        }

        public static string[] CategoryEnumToArray()
        {
           return  Enum.GetValues(typeof(VehicleOptions.Category))
                    .Cast<VehicleOptions.Category>()
                    .OrderBy(c => (int)c) // add the enum values in order the none is first
                    .Select(c => c.ToString())
                    .ToArray();
        }

        public static bool CategoryAvailability(string category)
        {
            switch (category)
            {
                case "Bicycle":
                case "TransportTaxi":
                case "Prison":
                    if (!AdvancedVehicleOptions.hasAfterDarkDLC)
                        return false;
                    break;

                case "TransportTram" when !AdvancedVehicleOptions.hasSnowfallDLC:
                    return false;

                case "Disaster":
                case "Natural":
                    if (!AdvancedVehicleOptions.HasNaturalDisastersDLC)
                        return false;
                    break;

                case "TransportMonorail":
                case "TransportCableCar":
                case "TransportFerry":
                case "TransportBlimp":
                    if (!AdvancedVehicleOptions.hasMassTransitDLC)
                        return false;
                    break;

                case "TransportTours" when !AdvancedVehicleOptions.hasParkLifeDLC:
                    return false;

                case "IndustryPlayer":
                case "PostalService":
                    if (!AdvancedVehicleOptions.hasIndustriesDLC)
                        return false;
                    break;

                case "Maintenance" when !AdvancedVehicleOptions.hasSnowfallDLC && !AdvancedVehicleOptions.hasParkLifeDLC:
                    return false;

                case "CargoPlane" when !AdvancedVehicleOptions.hasIndustriesDLC && !AdvancedVehicleOptions.hasAirportDLC:
                    return false;

                case "BankService" when !AdvancedVehicleOptions.hasFinancialDistricsDLC:
                    return false;

                case "RaceDayCars" when !AdvancedVehicleOptions.hasRaceDayDLC:
                    return false;

                case "RaceDayBicycles" when !AdvancedVehicleOptions.hasRaceDayDLC:
                    return false;

                case "Fishing":
                case "LocalAirTraffic":
                case "TransportTrolleyBus":
                case "TransportHelicopter":
                case "TransportIntercityBus":
                case "WasteTransfer":
                    if (!AdvancedVehicleOptions.hasSunsetHarborDLC)
                        return false;
                    break;

                case "CargoFerry" when !AdvancedVehicleOptions.hasMassTransitDLC || ModUtils.GetEnabledAssembly("AdditionalFreightTransporters") == null:
                    return false;

                case "CargoHelicopter" when !AdvancedVehicleOptions.hasSunsetHarborDLC || ModUtils.GetEnabledAssembly("AdditionalFreightTransporters") == null:
                    return false;
            }
            return true;
        }


        /// <summary>After a value change: trailer markers in the list and the hint in the options area.</summary>
        internal void RefreshTrailerMarkers()
        {
            try
            {
                m_vehicleList?.Refresh();
                m_optionPanel?.RefreshTrailerHint();
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception refreshing the trailer markers");
            }
        }

        private const float LIST_SCROLLBAR_WIDTH = 14f;

        /// <summary>1.11.0: scrollbar for the open category list, if it does not fit. Destroyed with the list.</summary>
        private static void AddListScrollbar(UIListBox list)
        {
            try
            {
                float content = list.items.Length * list.itemHeight;
                float visible = list.height - list.listPadding.vertical;
                if (content <= visible) return;

                list.width -= LIST_SCROLLBAR_WIDTH;

                UIScrollbar scrollbar = list.AddUIComponent<UIScrollbar>();
                scrollbar.orientation = UIOrientation.Vertical;
                scrollbar.size = new Vector2(LIST_SCROLLBAR_WIDTH, list.height);
                scrollbar.relativePosition = new Vector3(list.width, 0f);
                scrollbar.incrementAmount = list.itemHeight;

                UISlicedSprite track = scrollbar.AddUIComponent<UISlicedSprite>();
                track.relativePosition = Vector2.zero;
                track.size = scrollbar.size;
                track.fillDirection = UIFillDirection.Vertical;
                track.spriteName = "ScrollbarTrack";
                scrollbar.trackObject = track;

                UISlicedSprite thumb = track.AddUIComponent<UISlicedSprite>();
                thumb.relativePosition = Vector2.zero;
                thumb.width = LIST_SCROLLBAR_WIDTH - 4f;
                thumb.minimumSize = new Vector2(LIST_SCROLLBAR_WIDTH - 4f, 30f);
                thumb.fillDirection = UIFillDirection.Vertical;
                thumb.spriteName = "ScrollbarThumb";
                scrollbar.thumbObject = thumb;

                scrollbar.minValue = 0f;
                scrollbar.maxValue = content;
                scrollbar.scrollSize = visible;

                list.scrollbar = scrollbar;   // scrolls the list to its top
                list.EnsureVisible(Mathf.Max(0, list.selectedIndex));
                scrollbar.value = list.scrollPosition;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception adding the scrollbar of the category list");
            }
        }

        // ----- Filter next to the search (1.11.0) -----
        private UIButton m_filter;

        private const float FILTER_MIN_WIDTH = 90f;
        private const float FILTER_MAX_WIDTH = 170f;
        private static readonly Color32 FilterActiveColor = new Color32(255, 205, 40, 255);

        /// <summary>Creates the filter button, as wide as its longest text (smaller text if that is too much).</summary>
        private void SetupFilter()
        {
            m_filter = UIUtils.CreateButton(this);
            m_filter.height = 30f;
            m_filter.tooltip = Translations.Translate("AVO_MOD_FI06");
            m_filter.buttonsMask = UIMouseButton.Left | UIMouseButton.Right;

            float textWidth = 0f;
            foreach (string key in VehicleFilter.LabelKeys)
                textWidth = Mathf.Max(textWidth, MeasureText(Translations.Translate(key), m_filter.textScale));
            float room = FILTER_MAX_WIDTH - 16f;
            if (textWidth > room)
            {
                m_filter.textScale *= room / textWidth;
                textWidth = room;
            }
            m_filter.width = Mathf.Ceil(Mathf.Max(FILTER_MIN_WIDTH, textWidth + 16f));

            m_filter.eventClick += (c, p) =>
            {
                VehicleInfo selected = (m_vehicleList.SelectedItem as VehicleOptions)?.prefab;
                VehicleFilter.Switch((p.buttons & UIMouseButton.Right) != 0 ? -1 : 1);
                UpdateFilterButton();
                PopulateList();
                SelectInList(selected);   // stays selected if the new list has it
                m_keyCatcher?.Focus();
            };
            UpdateFilterButton();
        }

        private void UpdateFilterButton()
        {
            if (m_filter == null) return;
            m_filter.text = VehicleFilter.CurrentLabel;
            Color32 color = VehicleFilter.IsActive ? FilterActiveColor : new Color32(255, 255, 255, 255);
            m_filter.textColor = color;
            m_filter.hoveredTextColor = color;
            m_filter.pressedTextColor = color;
            m_filter.focusedTextColor = color;
        }

        private bool SelectInList(VehicleInfo prefab)
        {
            int index = prefab != null ? IndexOfPrefab(prefab) : -1;
            if (index < 0) return false;
            m_vehicleList.CurrentPosition = Mathf.Max(0, index - Mathf.Max(1, m_vehicleList.RowCount) / 2);
            m_vehicleList.SelectedIndex = index;   // -> OnSelectedItemChanged shows the vehicle
            return true;
        }

        private static string CategoryKey(int i) => "AVO_MOD_CAT" + (i < 10 ? "0" : string.Empty) + i;

        internal void SetupControls()
        {
            float offset = TITLE_HEIGHT;

            // Title Bar (movable via its drag handle)
            m_title = AddUIComponent<UITitleBar>();
            m_title.iconSprite = "InfoIconTrafficCongestion";
            m_title.title = AVOMod.ModName + " " + AVOMod.VersionLabel;   // 1.11.0: without the game patch

            // Category DropDown
            UILabel categoryLabel = AddUIComponent<UILabel>();
            categoryLabel.textScale = 0.8f;
            categoryLabel.padding = new RectOffset(0, 0, 8, 0);
            categoryLabel.text = Translations.Translate("AVO_MOD_MP61");
            categoryLabel.relativePosition = new Vector3(2 * MARGIN, offset);

            m_category = UIUtils.CreateDropDown(this);

            // Available categories in AVO's order; 1.10.0: optionally alphabetical by the translated name ("All Vehicles"
            // stays first)
            var available = new List<int>();
            for (int i = 0; i < categoryList.Length; i++)
            {
                if (CategoryAvailability(categoryList[i])) available.Add(i);
            }
            if (AdvancedVehicleOptions.CategoryOrderAlphabetical && available.Count > 2)
            {
                List<int> rest = available.GetRange(1, available.Count - 1);
                rest.Sort((a, b) => string.Compare(Translations.Translate(CategoryKey(a)), Translations.Translate(CategoryKey(b)), StringComparison.CurrentCultureIgnoreCase));
                available = new List<int> { available[0] };
                available.AddRange(rest);
            }

            foreach (int i in available)
            {
                string name = CategoryKey(i);
                englishCategory.Add(i == 0 ? "All" : categoryList[i]);
                m_category.AddItem(Translations.Translate(name));
                m_categoryNames.Add(Translations.Translate(name));
                m_categoryOfItem.Add(i == 0 ? (VehicleOptions.Category?)null : (VehicleOptions.Category)(i - 1));
            }

            m_category.selectedIndex = 0;
            m_category.tooltip = Translations.Translate("AVO_MOD_MP62");

            // Colour markup for the warning marker: the dropdown itself, and its popup list (which the game creates on
            // opening without passing the setting on)
            m_category.processMarkup = true;
            m_category.eventDropdownOpen += (UIDropDown dropdown, UIListBox popup, ref bool overridden) =>
            {
                if (popup == null) return;
                popup.processMarkup = true;
                AddListScrollbar(popup);
            };

            m_category.eventSelectedIndexChanged += (c, t) =>
            {
                m_category.enabled = false;
                PopulateList();
                m_category.enabled = true;
                UpdateCategoryWarningIcon();
            };

            // Warning marker right of the dropdown: shown when the chosen category has a problem; the tooltip says which.
            m_categoryWarning = AddUIComponent<UISprite>();
            m_categoryWarning.spriteName = "IconWarning";
            if (m_categoryWarning.spriteInfo == null)
            {
                Logging.Error("sprite IconWarning not found - category warning uses NotificationIconNotHappy");
                m_categoryWarning.spriteName = "NotificationIconNotHappy";
            }
            m_categoryWarning.size = new Vector2(CATEGORY_WARNING_SIZE, CATEGORY_WARNING_SIZE);
            m_categoryWarning.isVisible = false;

            // Search (own row below the category; long category names in all languages need the dropdown's width)
            m_search = UIUtils.CreateTextField(this);
            m_search.height = 30f;
            m_search.padding = new RectOffset(6, 6, 6, 6);
            m_search.tooltip = Translations.Translate("AVO_MOD_MP45");
            // No tooltip while typing (it would cover the top of the list)
            m_search.eventGotFocus += (c, p) =>
            {
                m_search.tooltip = string.Empty;
                UIComponent box = m_search.tooltipBox;   // RefreshTooltip would leave an empty box - hide it instead
                if (box != null && box.isVisible) box.Hide();
            };
            m_search.eventLostFocus += (c, p) => m_search.tooltip = Translations.Translate("AVO_MOD_MP45");

            // (X) in front of the search field: clears the search and gives the keyboard to the list (same as Escape)
            m_clearSearch = AddUIComponent<UIButton>();
            m_clearSearch.normalBgSprite = "buttonclose";
            m_clearSearch.hoveredBgSprite = "buttonclosehover";
            m_clearSearch.pressedBgSprite = "buttonclosepressed";
            m_clearSearch.size = new Vector2(CLEAR_SEARCH_SIZE, CLEAR_SEARCH_SIZE);
            m_clearSearch.tooltip = Translations.Translate("AVO_MOD_MP64");
            m_clearSearch.isVisible = false;
            m_clearSearch.eventClick += (c, p) => ClearSearch();

            m_search.eventTextChanged += (c, t) =>
            {
                if (m_search.hasFocus) m_searchFromInfoPanel = false;   // typed by the user
                m_clearSearch.isVisible = !string.IsNullOrEmpty(t);
                PopulateList();
            };

            // Escape in the search field: clear the search and continue in the list
            m_search.eventTextCancelled += (c, t) => ClearSearch();

            // Enter in the search field: keep the filter and continue in the list - if it found something
            m_search.eventTextSubmitted += (c, t) =>
            {
                if (m_vehicleList.Data != null && m_vehicleList.Data.m_size > 0) m_keyCatcher.Focus();
            };

            UILabel searchLabel = AddUIComponent<UILabel>();
            searchLabel.textScale = 0.8f;
            searchLabel.padding = new RectOffset(0, 0, 8, 0);
            searchLabel.text = Translations.Translate("AVO_MOD_MP60");

            // Grid of two rows above the list:  label | icon column | field up to the list's right edge
            //   "Category" | warning marker | dropdown
            //   "Search"   | (X)            | search field | filter (1.11.0)
            // The dropdown gets the whole width - the longest category name (Ukrainian, ~290 px, measured 3.12.2026)
            // fits without shrinking; dropdown, search field and list end at the same right edge.
            float searchY = offset + TOOLBAR_HEIGHT;
            float iconColumn = Mathf.Max(CATEGORY_WARNING_SIZE, CLEAR_SEARCH_SIZE);
            float iconX = 2 * MARGIN + Mathf.Max(categoryLabel.width, searchLabel.width) + 2 * MARGIN;
            float fieldX = iconX + iconColumn + MARGIN;
            float rightEdge = WIDTHLEFT;   // right edge of the vehicle list

            m_category.width = rightEdge - fieldX;
            m_category.relativePosition = new Vector3(fieldX, offset);
            m_categoryWarning.relativePosition = new Vector3(iconX + Mathf.Floor((iconColumn - CATEGORY_WARNING_SIZE) / 2),
                offset + Mathf.Floor((m_category.height - CATEGORY_WARNING_SIZE) / 2));

            searchLabel.relativePosition = new Vector3(2 * MARGIN, searchY);
            SetupFilter();
            m_filter.relativePosition = new Vector3(rightEdge - m_filter.width, searchY);
            m_search.width = m_category.width - m_filter.width - MARGIN;
            m_search.horizontalAlignment = UIHorizontalAlignment.Left;
            m_search.relativePosition = new Vector3(fieldX, searchY);
            // 1.11.0: in the middle between "Search" and the field (the icon column is as wide as the larger warning
            // sign, so the (X) sat nearer to the field), vertically on the centre of the text "Search" (below its top
            // padding) - the eye compares it with the text, not with the box of the field. The line height of the font
            // includes room for descenders below the letters, so the visible middle is a little higher.
            float searchLabelEnd = searchLabel.relativePosition.x + searchLabel.width;
            float searchTextCentre = searchY + searchLabel.padding.top + (searchLabel.height - searchLabel.padding.vertical) / 2 - CLEAR_SEARCH_TEXT_LIFT;
            m_clearSearch.relativePosition = new Vector3(Mathf.Round((searchLabelEnd + fieldX - CLEAR_SEARCH_SIZE) / 2),
                Mathf.Round(searchTextCentre - CLEAR_SEARCH_SIZE / 2));

            // Vehicle list (AlgernonCommons UIList): ends flush with the option area on the right (its background), and
            // its height is a whole number of rows so the last row is never cut off.
            float listTop = searchY + TOOLBAR_HEIGHT;
            float optionAreaBottom = HEIGHT - UIOptionPanel.PanelHeight + UIOptionPanel.BackgroundHeight;
            float listHeight = Mathf.Floor((optionAreaBottom - listTop) / UIVehicleRow.Height) * UIVehicleRow.Height;
            m_vehicleList = UIList.AddUIList<UIVehicleRow>(this, MARGIN, listTop, WIDTHLEFT - MARGIN, listHeight, UIVehicleRow.Height);
            m_vehicleList.BackgroundSprite = "UnlockingPanel";

            // Keyboard for the list (taken by a click into the list)
            m_keyCatcher = AddUIComponent<UIListKeyCatcher>();
            m_keyCatcher.relativePosition = new Vector3(MARGIN, listTop);
            m_keyCatcher.eventMoveSelection += MoveSelection;
            m_keyCatcher.eventToggleSpawn += () => m_optionPanel.ToggleSpawn();
            m_keyCatcher.eventClose += () =>
            {
                // Opened from a vehicle's info panel: the first Escape only clears the search (name of that vehicle)
                if (m_searchFromInfoPanel && !string.IsNullOrEmpty(m_search.text))
                {
                    m_searchFromInfoPanel = false;
                    ClearSearch();
                    return;
                }
                m_closeRequested = true;   // closed in the next frame, see Update()
            };
            m_vehicleList.eventClick += (c, p) =>
            {
                if (!m_keyCatcher.hasFocus) m_keyCatcher.Focus();
            };

            // Configuration file buttons - on the same line as the vehicle actions of the option panel (bottom right)
            float actionsY = HEIGHT - UIOptionPanel.PanelHeight + UIOptionPanel.ActionButtonsY;
            UILabel configLabel = this.AddUIComponent<UILabel>();
            configLabel.text = Translations.Translate("AVO_MOD_MP46");
            configLabel.textScale = 0.8f;
            configLabel.relativePosition = new Vector3(16, actionsY - UIOptionPanel.ActionLabelAbove);

            // 1.10.0: one button for the save slots (Import and Export opened the same window)
            m_import = UIUtils.CreateButton(this);
            m_import.text = Translations.Translate("AVO_MOD_MP109");
            m_import.width = 130;   // minimum - grows for longer texts, see ButtonRow below
            m_import.tooltip = Translations.Translate("AVO_MOD_MP110");
            m_import.relativePosition = new Vector3(10, actionsY);

            m_resetall = UIUtils.CreateButton(this);
            m_resetall.text = Translations.Translate("AVO_MOD_MP140");   // "Reset ..." - asks All or Category
            m_resetall.width = 80;
            m_resetall.tooltip = Translations.Translate("AVO_MOD_MP52");
            m_resetall.relativePosition = new Vector3(180, actionsY);

            m_autosave = AddUIComponent<UILabel>();
            m_autosave.textScale = 0.6f;
            m_autosave.text = Translations.Translate("AVO_MOD_MP53");
            m_autosave.relativePosition = new Vector3(275, actionsY);
            m_autosave.autoSize = true;
            m_autosave.textAlignment = UIHorizontalAlignment.Center;
            m_autosave.textColor = Color.green;
            m_autosave.tooltip = Translations.Translate("AVO_MOD_MP54");
            m_autosave.isVisible = AdvancedVehicleOptions.AutoSaveVehicleConfig;

            // Buttons as wide as their texts need (long translations), the autosave note right after them; it gets
            // smaller only if it would not fit up to the list's right edge
            float buttonsRight = ButtonRow.Layout(new[] { m_import, m_resetall }, 10f, WIDTHLEFT - 150f, 5f, false);
            float noteX = buttonsRight + 10f;
            if (noteX + m_autosave.width > WIDTHLEFT)
            {
                m_autosave.textScale = Mathf.Max(0.45f, m_autosave.textScale * (WIDTHLEFT - noteX) / m_autosave.width);
            }
            m_autosave.relativePosition = new Vector3(noteX, actionsY + Mathf.Floor((m_import.height - m_autosave.height) / 2));

            // Option panel (bottom right)
            float optionPanelY = HEIGHT - UIOptionPanel.PanelHeight;

            // Preview: all the space above the option panel
            UIPanel panel = AddUIComponent<UIPanel>();
            panel.backgroundSprite = "GenericPanel";
            panel.width = WIDTHRIGHT - 2 * MARGIN;
            panel.height = optionPanelY - offset - MARGIN;
            panel.relativePosition = new Vector3(WIDTHLEFT + MARGIN, offset);

            m_preview = panel.AddUIComponent<UITextureSprite>();
            m_preview.size = panel.size;
            m_preview.relativePosition = Vector3.zero;

            m_previewRenderer = gameObject.AddComponent<PreviewRenderer>();
            m_previewRenderer.size = m_preview.size * 2; // Twice the size for anti-aliasing

            m_preview.texture = m_previewRenderer.texture;

            // State of the vehicle found with the location button, bottom left in the preview
            m_followStatus = panel.AddUIComponent<UILabel>();
            m_followStatus.textScale = 0.85f;
            m_followStatus.autoSize = false;
            m_followStatus.width = panel.width - 4 * MARGIN;
            m_followStatus.height = 24f;
            m_followStatus.verticalAlignment = UIVerticalAlignment.Middle;
            m_followStatus.padding = new RectOffset(8, 8, 3, 3);
            m_followStatus.backgroundSprite = "GenericPanel";
            m_followStatus.color = new Color32(20, 20, 20, 200);
            m_followStatus.textColor = new Color32(255, 255, 255, 255);
            m_followStatus.relativePosition = new Vector3(2 * MARGIN, panel.height - m_followStatus.height - 2 * MARGIN);
            m_followStatus.isInteractive = true;   // for its tooltip (vehicles outside the city area)
            m_followStatus.isVisible = false;

            // Follow a vehicle
            if (m_cameraController != null)
            {
                m_followVehicle = AddUIComponent<UISprite>();
                m_followVehicle.spriteName = "LocationMarkerFocused";
                m_followVehicle.width = m_followVehicle.spriteInfo.width;
                m_followVehicle.height = m_followVehicle.spriteInfo.height;
                m_followVehicle.tooltip = Translations.Translate("AVO_MOD_MP55");
                m_followVehicle.relativePosition = new Vector3(panel.relativePosition.x + panel.width - m_followVehicle.width - 5, panel.relativePosition.y + 5);

                m_followVehicle.eventClick += (c, p) => FollowNextVehicle();
            }

			//Remove the followed vehicle
			{
				m_removeVehicle = AddUIComponent<UISprite>();
                m_removeVehicle.Hide();
                m_removeVehicle.spriteName = "IconPolicyOldTown";
                m_removeVehicle.width = m_removeVehicle.spriteInfo.width -12;
                m_removeVehicle.height = m_removeVehicle.spriteInfo.height -12;
                m_removeVehicle.tooltip = Translations.Translate("AVO_MOD_MP56");
                m_removeVehicle.relativePosition = new Vector3(panel.relativePosition.x + panel.width - m_removeVehicle.width - 33, panel.relativePosition.y + 7);

                m_removeVehicle.eventClick += (c, p) => RemoveThisVehicle();
            }

            // Option panel (fills the right column; centred if it is ever narrower)
            m_optionPanel = AddUIComponent<UIOptionPanel>();
            m_optionPanel.relativePosition = new Vector3(WIDTHLEFT + Mathf.Floor((WIDTHRIGHT - UIOptionPanel.PanelWidth) / 2), optionPanelY);

            // Hint in the right column when the list is empty (1.10.0) - instead of an empty area
            SetupEmptyInfo(panel.relativePosition.y);

            // Event handlers
            m_vehicleList.EventSelectionChanged += OnSelectedItemChanged;
            m_optionPanel.eventEnableCheckChanged += OnEnableStateChanged;

            // 1.10.0: Import and Export open the save slots (slot 1 "Standard" = the file used so far)
            m_import.eventClick += (c, t) => UISlotWindow.Open();

            // 1.10.0: "Reset All" or only the current category; the category choice is greyed out under "All Vehicles"
            m_resetall.eventClick += (c, t) =>
            {
                VehicleOptions.Category? category = SelectedCategory;
                string categoryName = SelectedCategoryName;
                string message = Translations.Translate("AVO_MOD_MP58");
                if (category.HasValue) message += "\n\n" + string.Format(Translations.Translate("AVO_MOD_MP135"), categoryName);
                // 1.11.0: the filter only changes what the list shows
                if (VehicleFilter.IsActive) message += "\n\n" + Translations.Translate("AVO_MOD_FI08");

                // 1.11.0: trucks in another industry and planes at another stand size keep it - they go back only with
                // the check box (off), which is shown if there are such vehicles
                Action<int, bool> reset = (choice, trucksBack) =>
                {
                    if (choice == 0) return;

                    if (choice == 2 && category.HasValue)
                    {
                        // 1.11.0: trucks assigned to another industry keep it (only the other values are reset)
                        var inCategory = new List<VehicleOptions>();
                        foreach (VehicleOptions options in AdvancedVehicleOptions.config.options)
                        {
                            if (options?.prefab != null && options.category == category.Value) inCategory.Add(options);
                        }
                        var reassigned = trucksBack
                            ? new List<KeyValuePair<VehicleOptions, string>>()
                            : VehicleClassChange.CaptureClassChanges(inCategory);

                        int count = 0;
                        foreach (VehicleOptions options in inCategory)
                        {
                            DefaultOptions.Restore(options.prefab);
                            count++;
                        }
                        VehicleClassChange.Reapply(reassigned);
                        VehicleOptions.UpdateTransfertVehicles();
                        Logging.Message("category ", category.Value.ToString(), " reset to the game's values (", count.ToString(), " vehicles)");
                    }
                    else
                    {
                        DefaultOptions.RestoreAll(keepClassChanges: !trucksBack);
                    }
                    AdvancedVehicleOptions.ResetVehicleDataConfig();
                    optionList = AdvancedVehicleOptions.config.options;

                    // Autosave (if on) like every other change - before, slot 1 kept the old values and they came
                    // back with the next start
                    AdvancedVehicleOptions.ExportVehicleDataConfig(false);

                    UIConfirmModal.ShowMessage("Advanced Vehicle Options", choice == 2
                        ? string.Format(Translations.Translate("AVO_MOD_MP136"), categoryName)
                        : Translations.Translate("AVO_MOD_MP59"), showCopy: false);
                };

                string title = Translations.Translate("AVO_MOD_MP57");
                string choice1 = Translations.Translate("AVO_MOD_MP51");
                string choice2 = Translations.Translate("AVO_MOD_MP133");
                string disabledTooltip = Translations.Translate("AVO_MOD_MP137");
                bool trucks = false, planes = false;
                foreach (VehicleOptions options in AdvancedVehicleOptions.config.options)
                {
                    if (VehicleClassChange.IsReassigned(options)) trucks = true;
                    else if (VehicleClassChange.IsStandSizeChanged(options)) planes = true;
                }
                if (trucks || planes)
                    UIConfirmModal.ShowChoiceWithCheckBox(title, message, choice1, choice2, category.HasValue, disabledTooltip,
                        Translations.Translate(trucks && planes ? "AVO_MOD_TC10" : trucks ? "AVO_MOD_TC07" : "AVO_MOD_TC09"), reset);
                else
                    UIConfirmModal.ShowChoice(title, message, choice1, choice2, category.HasValue, disabledTooltip,
                        choice => reset(choice, false));
            };

            panel.eventMouseDown += (c, p) =>
            {
                eventMouseMove += RotateCamera;
                if (m_optionPanel.m_options != null && m_optionPanel.m_options.useColorVariations)
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab, m_previewColor);
                else
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab);

            };

            panel.eventMouseUp += (c, p) =>
            {
                eventMouseMove -= RotateCamera;
                if (m_optionPanel.m_options != null && m_optionPanel.m_options.useColorVariations)
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab, m_previewColor);
                else
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab);
            };

            panel.eventMouseWheel += (c, p) =>
            {
                m_previewRenderer.zoom -= Mathf.Sign(p.wheelDelta) * 0.25f;
                if (m_optionPanel.m_options != null && m_optionPanel.m_options.useColorVariations)
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab, m_previewColor);
                else
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab);
            };
        }

        private void RotateCamera(UIComponent c, UIMouseEventParameter p)
        {
            m_previewRenderer.cameraRotation -= p.moveDelta.x / m_preview.width * 360f;
            if (m_optionPanel.m_options != null && m_optionPanel.m_options.useColorVariations)
                m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab, m_previewColor);
            else
                m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab);
        }

        private void PopulateList()
        {
            // UIList only reacts to a new data object, so a fresh list is built each time.
            FastList<object> data = new FastList<object>();
            for (int i = 0; i < m_optionsList.Length; i++)
            {
                if (m_optionsList[i] != null &&
                    VehicleFilter.Matches(m_optionsList[i]) &&
                    (m_category.selectedIndex == 0 || m_optionsList[i].category.ToString() == englishCategory[m_category.selectedIndex]) &&
                    (String.IsNullOrEmpty(m_search.text.Trim()) || m_optionsList[i].localizedName.ToLower().Contains(m_search.text.Trim().ToLower())))
                {
                    data.Add(m_optionsList[i]);
                }
            }

            m_vehicleList.Data = data;
            m_vehicleList.CurrentPosition = 0;
            if (data.m_size > 0) m_vehicleList.SelectedIndex = 0;

            m_optionPanel.isVisible = data.m_size > 0;
            m_preview.parent.isVisible = m_optionPanel.isVisible;
            if (m_followVehicle != null) m_followVehicle.isVisible = m_optionPanel.isVisible;
            if (data.m_size == 0 && m_removeVehicle != null) m_removeVehicle.Hide();
            UpdateEmptyInfo(data.m_size == 0);
            Logging.Message("Populating List");
            //AdvancedVehicleOptions.UpdateOptionPanelInfo();
        }

        // ----- Hint for an empty list (1.10.0) -----
        private UIPanel m_emptyInfo;
        private UILabel m_emptyTitle;
        private UILabel m_emptyHint;
        private UIButton m_emptyClearSearch;
        private UILabel m_emptyOtherMatches;

        private const float EMPTY_INFO_PADDING = 30f;

        private void SetupEmptyInfo(float top)
        {
            m_emptyInfo = AddUIComponent<UIPanel>();
            m_emptyInfo.backgroundSprite = "GenericPanel";
            m_emptyInfo.color = new Color32(160, 160, 160, 255);
            m_emptyInfo.width = WIDTHRIGHT - 2 * MARGIN;
            m_emptyInfo.height = HEIGHT - top - BOTTOM_MARGIN_EMPTY_INFO;
            m_emptyInfo.relativePosition = new Vector3(WIDTHLEFT + MARGIN, top);
            m_emptyInfo.isVisible = false;

            float textWidth = m_emptyInfo.width - 2 * EMPTY_INFO_PADDING;

            m_emptyTitle = m_emptyInfo.AddUIComponent<UILabel>();
            m_emptyTitle.textScale = 1.1f;
            m_emptyTitle.autoSize = false;
            m_emptyTitle.autoHeight = true;
            m_emptyTitle.wordWrap = true;
            m_emptyTitle.width = textWidth;
            m_emptyTitle.textAlignment = UIHorizontalAlignment.Center;

            m_emptyHint = m_emptyInfo.AddUIComponent<UILabel>();
            m_emptyHint.textScale = 0.85f;
            m_emptyHint.autoSize = false;
            m_emptyHint.autoHeight = true;
            m_emptyHint.wordWrap = true;
            m_emptyHint.width = textWidth;
            m_emptyHint.textAlignment = UIHorizontalAlignment.Center;
            m_emptyHint.textColor = new Color32(200, 200, 200, 255);

            m_emptyClearSearch = UIUtils.CreateButton(m_emptyInfo);
            m_emptyClearSearch.text = Translations.Translate("AVO_MOD_MP64");
            m_emptyClearSearch.width = Mathf.Max(140f, MeasureText(m_emptyClearSearch.text, m_emptyClearSearch.textScale) + 30f);
            m_emptyClearSearch.eventClick += (c, p) => ClearSearch();

            // Link-style text: switches to "All" and keeps the search text
            m_emptyOtherMatches = m_emptyInfo.AddUIComponent<UILabel>();
            m_emptyOtherMatches.textScale = 0.85f;
            m_emptyOtherMatches.autoSize = false;
            m_emptyOtherMatches.autoHeight = true;
            m_emptyOtherMatches.wordWrap = true;
            m_emptyOtherMatches.width = textWidth;
            m_emptyOtherMatches.textAlignment = UIHorizontalAlignment.Center;
            m_emptyOtherMatches.textColor = new Color32(120, 200, 255, 255);
            m_emptyOtherMatches.isInteractive = true;
            m_emptyOtherMatches.eventMouseEnter += (c, p) => m_emptyOtherMatches.textColor = new Color32(180, 230, 255, 255);
            m_emptyOtherMatches.eventMouseLeave += (c, p) => m_emptyOtherMatches.textColor = new Color32(120, 200, 255, 255);
            m_emptyOtherMatches.eventClick += (c, p) =>
            {
                m_category.selectedIndex = 0;   // -> PopulateList with the same search text
                m_keyCatcher?.Focus();
            };
        }

        // The hint ends where the option panel ends (bottom of the right column)
        private const float BOTTOM_MARGIN_EMPTY_INFO = MARGIN;

        /// <summary>
        /// Shows or hides the hint for an empty list: no match for the search (with "Clear search" and the number of
        /// matches in all categories) or an empty category.
        /// </summary>
        private void UpdateEmptyInfo(bool empty)
        {
            if (m_emptyInfo == null) return;
            m_emptyInfo.isVisible = empty;
            if (!empty) return;

            string search = m_search.text.Trim();
            bool searching = search != string.Empty;

            if (searching)
            {
                m_emptyTitle.text = string.Format(Translations.Translate("AVO_MOD_MP73"), search);
                m_emptyHint.text = Translations.Translate("AVO_MOD_MP74");
            }
            else
            {
                m_emptyTitle.text = Translations.Translate("AVO_MOD_MP75");
                m_emptyHint.text = string.Empty;
            }
            if (VehicleFilter.IsActive)
                m_emptyHint.text = (m_emptyHint.text + "\n" + string.Format(Translations.Translate("AVO_MOD_FI07"), VehicleFilter.CurrentLabel)).Trim();

            int otherMatches = searching && m_category.selectedIndex != 0 ? CountMatchesInAllCategories(search) : 0;
            m_emptyClearSearch.isVisible = searching;
            m_emptyOtherMatches.isVisible = otherMatches > 0;
            if (otherMatches > 0) m_emptyOtherMatches.text = string.Format(Translations.Translate("AVO_MOD_MP76"), otherMatches);

            // Stacked and centred vertically
            List<UIComponent> items = new List<UIComponent> { m_emptyTitle };
            if (m_emptyHint.text != string.Empty) items.Add(m_emptyHint);
            if (m_emptyClearSearch.isVisible) items.Add(m_emptyClearSearch);
            if (m_emptyOtherMatches.isVisible) items.Add(m_emptyOtherMatches);
            m_emptyHint.isVisible = m_emptyHint.text != string.Empty;

            const float gap = 16f;
            float total = -gap;
            foreach (UIComponent item in items) total += item.height + gap;
            float y = Mathf.Max(EMPTY_INFO_PADDING, Mathf.Floor((m_emptyInfo.height - total) / 2) - 40f);
            foreach (UIComponent item in items)
            {
                item.relativePosition = new Vector3(Mathf.Floor((m_emptyInfo.width - item.width) / 2), y);
                y += item.height + gap;
            }
        }

        private int CountMatchesInAllCategories(string search)
        {
            string lower = search.ToLower();
            int count = 0;
            for (int i = 0; i < m_optionsList.Length; i++)
            {
                if (m_optionsList[i] != null && VehicleFilter.Matches(m_optionsList[i]) && m_optionsList[i].localizedName.ToLower().Contains(lower)) count++;
            }
            return count;
        }

        private static float MeasureText(string text, float textScale)
        {
            UILabel probe = UIView.GetAView().AddUIComponent(typeof(UILabel)) as UILabel;
            probe.textScale = textScale;
            probe.autoSize = true;
            probe.text = text;
            float width = probe.width;
            UnityEngine.Object.Destroy(probe.gameObject);
            return width;
        }

        private void RemoveThisVehicle()
        {
            Logging.Message("Current vehicle instance [for Removing]: " + FollowVehicleInstanceID + " / parked " + m_followParkedID);

            if (FollowVehicleInstanceID != 0)
            {
                ushort id = FollowVehicleInstanceID;
                SimulationManager.instance.AddAction(() => VehicleManager.instance.ReleaseVehicle(id));
            }
            else if (m_followParkedID != 0)
            {
                ushort id = m_followParkedID;
                SimulationManager.instance.AddAction(() => VehicleManager.instance.ReleaseParkedVehicle(id));
            }
            else return;

            m_removeVehicle.Hide();
            StopFollowStatus();
        }

        /// <summary>
        /// Jumps to the next vehicle of the shown type - driving vehicles first, then parked ones (1.10.0: parked
        /// vehicles are found too) - and shows its state in the preview. Vehicles outside the city area are skipped
        /// (the camera cannot go there).
        /// </summary>
        private void FollowNextVehicle()
        {
            VehicleInfo prefab = m_optionPanel.m_options?.prefab;
            if (prefab == null) return;

            Array16<Vehicle> vehicles = VehicleManager.instance.m_vehicles;
            Array16<VehicleParked> parked = VehicleManager.instance.m_parkedVehicles;
            uint total = vehicles.m_size + parked.m_size;

            FollowVehicleInstanceID = 0;
            m_followParkedID = 0;
            m_removeVehicle.Hide();

            // Vehicles of this type outside the city area (the camera cannot go there): tooltip of the status line
            int outside = CountOutsideCityArea(prefab, vehicles, parked);
            m_followStatus.tooltip = outside > 0 ? string.Format(Translations.Translate("AVO_MOD_MP71"), outside) : string.Empty;

            // One index space: [0, vehicles) driving, [vehicles, vehicles + parked) parked; continue after the last hit
            for (uint n = 1; n <= total; n++)
            {
                uint i = (m_seekStart + n) % total;
                InstanceID instanceID = default(InstanceID);

                if (i < vehicles.m_size)
                {
                    if (vehicles.m_buffer[i].Info != prefab || (vehicles.m_buffer[i].m_flags & Vehicle.Flags.Spawned) == 0) continue;
                    instanceID.Vehicle = (ushort)i;
                }
                else
                {
                    ushort p = (ushort)(i - vehicles.m_size);
                    if (parked.m_buffer[p].Info != prefab || (parked.m_buffer[p].m_flags & (ushort)VehicleParked.Flags.Created) == 0) continue;
                    instanceID.ParkedVehicle = p;
                }

                if (instanceID.IsEmpty || !InstanceManager.IsValid(instanceID)) continue;
                if (!InstanceManager.GetPosition(instanceID, out Vector3 targetPosition, out Quaternion quaternion, out Vector3 vector)) continue;

                Vector3 pos = targetPosition;
                GameAreaManager.instance.ClampPoint(ref targetPosition);
                if (targetPosition != pos) continue;

                m_cameraController.SetTarget(instanceID, ToolsModifierControl.cameraController.transform.position, Input.GetKey(KeyCode.LeftShift) | Input.GetKey(KeyCode.RightShift));

                FollowVehicleInstanceID = instanceID.Vehicle;
                m_followParkedID = instanceID.ParkedVehicle;
                Logging.Message("Identified vehicle instance [to Follow]: " + FollowVehicleInstanceID + " / parked " + m_followParkedID);

                m_removeVehicle.Show();
                m_seekStart = i;
                UpdateFollowStatus();
                return;
            }

            m_seekStart = 0;
            ShowFollowStatus(Translations.Translate("AVO_MOD_MP69"));
            m_followStatusTimeout = Time.realtimeSinceStartup + FOLLOW_MESSAGE_SECONDS;
        }

        /// <summary>Number of driving and parked vehicles of this type outside the city area.</summary>
        private static int CountOutsideCityArea(VehicleInfo prefab, Array16<Vehicle> vehicles, Array16<VehicleParked> parked)
        {
            int count = 0;

            for (uint i = 1; i < vehicles.m_size; i++)
            {
                if (vehicles.m_buffer[i].Info != prefab || (vehicles.m_buffer[i].m_flags & Vehicle.Flags.Spawned) == 0) continue;
                InstanceID id = default(InstanceID);
                id.Vehicle = (ushort)i;
                if (IsOutsideCityArea(id)) count++;
            }

            for (uint p = 1; p < parked.m_size; p++)
            {
                if (parked.m_buffer[p].Info != prefab || (parked.m_buffer[p].m_flags & (ushort)VehicleParked.Flags.Created) == 0) continue;
                InstanceID id = default(InstanceID);
                id.ParkedVehicle = (ushort)p;
                if (IsOutsideCityArea(id)) count++;
            }

            return count;
        }

        private static bool IsOutsideCityArea(InstanceID id)
        {
            if (!InstanceManager.IsValid(id)) return false;
            if (!InstanceManager.GetPosition(id, out Vector3 position, out Quaternion rotation, out Vector3 size)) return false;
            Vector3 clamped = position;
            GameAreaManager.instance.ClampPoint(ref clamped);
            return clamped != position;
        }

        /// <summary>State of the followed vehicle in the preview: driving at x km/h, stopped, parking, parked.</summary>
        private void UpdateFollowStatus()
        {
            VehicleInfo prefab = m_optionPanel.m_options?.prefab;

            if (FollowVehicleInstanceID != 0)
            {
                Vehicle vehicle = VehicleManager.instance.m_vehicles.m_buffer[FollowVehicleInstanceID];
                if ((vehicle.m_flags & Vehicle.Flags.Created) == 0 || vehicle.Info != prefab)
                {
                    VehicleGone();
                    return;
                }

                float speed = vehicle.GetLastFrameVelocity().magnitude;
                string text;
                if ((vehicle.m_flags & Vehicle.Flags.Parking) != 0) text = Translations.Translate("AVO_MOD_MP68");
                else if (speed * VehicleOptionsEditor.MaxSpeedToKmhConversionFactor < 1f) text = Translations.Translate("AVO_MOD_MP66");
                else
                {
                    // With the speed limit of the current lane (the game drives at most 8 x lane limit, see
                    // VehicleAI.CalculateTargetSpeed) - so players see why a car stays below its maximum speed.
                    float limit = GetLaneSpeedLimit(FollowVehicleInstanceID);
                    text = limit > 0f
                        ? string.Format(Translations.Translate("AVO_MOD_MP72"), VehicleOptionsEditor.SpeedText(speed), VehicleOptionsEditor.SpeedText(limit * 8f))
                        : string.Format(Translations.Translate("AVO_MOD_MP65"), VehicleOptionsEditor.SpeedText(speed));

                    // Emergency run (siren): police, ambulance and fire trucks drive up to twice the lane limit
                    // (Police/Ambulance/FireTruckAI.CalculateTargetSpeed: 16 x instead of 8 x speed limit) - second line
                    if ((vehicle.m_flags & Vehicle.Flags.Emergency2) != 0 && limit > 0f)
                    {
                        text += "\n" + string.Format(Translations.Translate("AVO_MOD_MP112"), VehicleOptionsEditor.SpeedText(limit * 16f));
                    }
                }
                ShowFollowStatus(text);
            }
            else if (m_followParkedID != 0)
            {
                VehicleParked vehicle = VehicleManager.instance.m_parkedVehicles.m_buffer[m_followParkedID];
                if ((vehicle.m_flags & (ushort)VehicleParked.Flags.Created) == 0 || vehicle.Info != prefab)
                {
                    VehicleGone();
                    return;
                }
                ShowFollowStatus(Translations.Translate("AVO_MOD_MP67"));
            }
        }

        /// <summary>
        /// Speed limit of the lane the vehicle is on (game value, 1.0 = 50 km/h), or 0 if unknown. Trailers use the
        /// leading vehicle's path. Speed limit mods (e.g. TM:PE) are not taken into account.
        /// </summary>
        private static float GetLaneSpeedLimit(ushort vehicleID)
        {
            try
            {
                Vehicle[] buffer = VehicleManager.instance.m_vehicles.m_buffer;
                ushort first = buffer[vehicleID].GetFirstVehicle(vehicleID);
                uint path = buffer[first].m_path;
                if (path == 0) return 0f;

                if (!PathManager.instance.m_pathUnits.m_buffer[path].GetPosition(buffer[first].m_pathPositionIndex >> 1, out PathUnit.Position position)) return 0f;

                NetInfo info = NetManager.instance.m_segments.m_buffer[position.m_segment].Info;
                if (info?.m_lanes == null || position.m_lane >= info.m_lanes.Length) return 0f;
                return info.m_lanes[position.m_lane].m_speedLimit;
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception reading the lane speed limit");
                return 0f;
            }
        }

        private void VehicleGone()
        {
            FollowVehicleInstanceID = 0;
            m_followParkedID = 0;
            m_removeVehicle.Hide();
            ShowFollowStatus(Translations.Translate("AVO_MOD_MP70"));
            m_followStatusTimeout = Time.realtimeSinceStartup + FOLLOW_MESSAGE_SECONDS;
        }

        private void ShowFollowStatus(string text)
        {
            if (m_followStatus == null) return;
            m_followStatus.text = text;

            // One or two lines (emergency run), growing upwards from the bottom of the preview
            int lines = text.Split('\n').Length;
            float height = FOLLOW_STATUS_HEIGHT + (lines - 1) * FOLLOW_STATUS_LINE;
            if (m_followStatus.height != height)
            {
                m_followStatus.height = height;
                m_followStatus.relativePosition = new Vector3(m_followStatus.relativePosition.x, m_followStatus.parent.height - height - 2 * MARGIN);
            }
            m_followStatus.isVisible = true;
            m_followStatusTimeout = 0f;
        }

        private void StopFollowStatus()
        {
            FollowVehicleInstanceID = 0;
            m_followParkedID = 0;
            if (m_followStatus != null) m_followStatus.isVisible = false;
        }

        protected void OnSelectedItemChanged(UIComponent component, object selected)
        {
            // null = selection cleared (e.g. new list contents)
            if (!(selected is VehicleOptions options)) return;

            m_seekStart = 0;

            m_removeVehicle.Hide();
            StopFollowStatus();
            m_optionPanel.Show(options);
            m_preview.parent.isVisible = true;
            if (m_followVehicle != null) m_followVehicle.isVisible = true;

            m_previewColor = options.color0;
            m_previewColor.a = 0; // Fixes the wrong lighting on one half of the vehicle
            m_previewRenderer.cameraRotation = -60;// 120f;
            m_previewRenderer.zoom = DEFAULT_PREVIEW_ZOOM;
            if (options.useColorVariations)
                m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab, m_previewColor);
            else
                m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab);
        }

        protected void OnEnableStateChanged(UIComponent component, bool state)
        {
            m_vehicleList.Refresh();
            RefreshCategoryWarnings();
        }

        /// <summary>
        /// Recomputes the category problems and marks the dropdown entries ("(!) " before the name) and the warning icon.
        /// Called on window start, after import / reset and when a vehicle is enabled or disabled.
        /// </summary>
        internal void RefreshCategoryWarnings()
        {
            if (m_category == null) return;

            CategoryWarnings.Refresh();

            string[] items = m_category.items;
            for (int i = 0; i < items.Length && i < m_categoryNames.Count; i++)
            {
                items[i] = (CategoryHasProblem(i) ? CATEGORY_WARNING_PREFIX : string.Empty) + m_categoryNames[i];
            }
            m_category.Invalidate();

            UpdateCategoryWarningIcon();
        }

        private bool CategoryHasProblem(int itemIndex)
        {
            VehicleOptions.Category? category = itemIndex < m_categoryOfItem.Count ? m_categoryOfItem[itemIndex] : null;
            return category.HasValue ? CategoryWarnings.HasProblem(category.Value) : CategoryWarnings.HasAnyProblem;
        }

        private void UpdateCategoryWarningIcon()
        {
            if (m_categoryWarning == null) return;

            int index = m_category.selectedIndex;
            bool problem = index >= 0 && CategoryHasProblem(index);
            m_categoryWarning.isVisible = problem;
            if (!problem) return;

            VehicleOptions.Category? category = index < m_categoryOfItem.Count ? m_categoryOfItem[index] : null;
            string text = category.HasValue ? CategoryWarnings.GetText(category.Value) : CategoryWarnings.GetAllText();
            m_categoryWarning.tooltip = text;   // wrapped by TooltipPlacement
        }

        public void ChangePreviewColor(Color color)
        {
            if (m_optionPanel.m_options != null)
            {
                if (m_optionPanel.m_options.useColorVariations && m_previewColor != color)
                {
                    m_previewColor = color;
                    m_previewColor.a = 0; // Fixes the wrong lighting on one half of the vehicle
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab, m_previewColor);
                }
                else
                {
                    m_previewRenderer.RenderVehicle(m_optionPanel.m_options.prefab);
                }
            }
        }
    }

}
