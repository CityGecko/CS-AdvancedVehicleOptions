using System;
using System.Collections.Generic;
using System.Text;
using ColossalFramework;
using ColossalFramework.UI;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// AVO button in the game's vehicle info panels (1.10.0): opens AVO with this vehicle selected - its category,
    /// its name in the search, exactly this prefab (several vehicles can share a name). Same icon as AVO's toolbar tab.
    /// </summary>
    internal static class VehicleInfoButtons
    {
        private const string BUTTON_NAME = "AdvancedVehicleOptionsButton";
        private const float SIZE = 30f;

        private static readonly List<UIButton> s_buttons = new List<UIButton>();

        /// <summary>
        /// Adds the button to the four vehicle info panels (called when a city is loaded).
        /// </summary>
        internal static void Create()
        {
            Destroy();
            Add<CitizenVehicleWorldInfoPanel>();
            Add<CityServiceVehicleWorldInfoPanel>();
            Add<PublicTransportVehicleWorldInfoPanel>();
            Add<TouristVehicleWorldInfoPanel>();
        }

        /// <summary>
        /// Removes the buttons again (city unloaded).
        /// </summary>
        internal static void Destroy()
        {
            foreach (UIButton button in s_buttons)
            {
                if (button != null) UnityEngine.Object.Destroy(button.gameObject);
            }
            s_buttons.Clear();
        }

        private static void Add<TPanel>() where TPanel : WorldInfoPanel
        {
            try
            {
                TPanel panel = UIView.library.Get<TPanel>(typeof(TPanel).Name);
                if (panel == null || panel.component == null)
                {
                    Logging.Error("vehicle info panel ", typeof(TPanel).Name, " not found - no AVO button there");
                    return;
                }

                UIComponent root = panel.component;

                // Leftover of an earlier AVO instance (e.g. after loading another city)
                UIComponent leftover = root.Find(BUTTON_NAME);
                if (leftover != null) UnityEngine.Object.Destroy(leftover.gameObject);

                LogLayout(typeof(TPanel).Name, root);

                UIButton button = root.AddUIComponent<UIButton>();
                button.name = BUTTON_NAME;
                button.atlas = SamsamTS.UIUtils.GetAtlas("Ingame");
                StyleLikeTitleIcons(root, button);
                button.disabledColor = new Color32(100, 100, 100, 255);
                button.size = new Vector2(SIZE, SIZE);
                button.tooltip = Translations.Translate("AVO_MOD_MP78");
                Place(root, button);
                ShortenNameField(root, button);

                button.eventClick += (c, p) => OnClick();
                button.eventMouseEnter += (c, p) => Refresh(button);
                root.eventVisibilityChanged += (c, visible) =>
                {
                    if (visible) Refresh(button);
                };

                TooltipPlacement.AttachOne(button);
                s_buttons.Add(button);
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception adding the AVO button to ", typeof(TPanel).Name);
            }
        }

        /// <summary>
        /// In the title bar, left of the icons already there (location marker, routes button, other mods' buttons) -
        /// the close button sits inside the caption sprite, so only the panel's own small icons in the title area count.
        /// </summary>
        private static void Place(UIComponent root, UIButton button)
        {
            UIComponent leftmost = null;
            foreach (UIComponent child in root.components)
            {
                if (child == button || child.relativePosition.y > 20f) continue;
                if (child.width > 60f || child.height > 60f) continue;            // caption sprite, content panel
                if (child.relativePosition.x < root.width / 2) continue;           // icons on the left (vehicle type)
                if (leftmost == null || child.relativePosition.x < leftmost.relativePosition.x) leftmost = child;
            }

            if (leftmost != null)
            {
                button.relativePosition = new Vector3(
                    leftmost.relativePosition.x - SIZE - 4f,
                    leftmost.relativePosition.y + Mathf.Floor((leftmost.height - SIZE) / 2));
            }
            else
            {
                // Title bar without icons: left of the close button (about 40 px from the right edge)
                button.relativePosition = new Vector3(root.width - 40f - SIZE - 8f, 5f);
            }
        }

        /// <summary>
        /// Round background like the panel's own title icons (taken from the routes button / location marker), AVO's
        /// toolbar icon in front - the bare toolbar icon looked dark and brownish at this size.
        /// </summary>
        private static void StyleLikeTitleIcons(UIComponent root, UIButton button)
        {
            UIMultiStateButton model = root.Find<UIMultiStateButton>("ShowHideRoutesButton") ?? root.Find<UIMultiStateButton>("LocationMarker");
            if (model != null && model.atlas == button.atlas && model.backgroundSprites.Count > 0)
            {
                UIMultiStateButton.SpriteSet background = model.backgroundSprites[0];
                button.normalBgSprite = background.normal;
                button.hoveredBgSprite = background.hovered;
                button.pressedBgSprite = background.pressed;
                button.focusedBgSprite = background.normal;
                button.disabledBgSprite = background.disabled;
                Logging.Message("AVO info button background from ", model.name, ": ", background.normal, " / ", background.hovered);
            }
            else
            {
                Logging.Message("AVO info button: no title icon to copy the background from");
            }

            // The plain icon is the grey variant for light buttons; the info views use "...Focused" for the light one
            const string icon = "InfoIconTrafficCongestion";
            string light = SpriteOr(button.atlas, icon + "Focused", icon);
            Logging.Message("AVO info button icon variants: Focused ", Has(button.atlas, icon + "Focused").ToString(),
                ", Hovered ", Has(button.atlas, icon + "Hovered").ToString(), ", Pressed ", Has(button.atlas, icon + "Pressed").ToString(),
                ", Disabled ", Has(button.atlas, icon + "Disabled").ToString());
            button.normalFgSprite = light;
            button.focusedFgSprite = light;
            button.hoveredFgSprite = SpriteOr(button.atlas, icon + "Hovered", light);
            button.pressedFgSprite = SpriteOr(button.atlas, icon + "Pressed", light);
            button.disabledFgSprite = SpriteOr(button.atlas, icon + "Disabled", icon);
            button.foregroundSpriteMode = UIForegroundSpriteMode.Scale;
            button.scaleFactor = 0.8f;
        }

        private static bool Has(UITextureAtlas atlas, string sprite) => atlas != null && atlas[sprite] != null;

        private static string SpriteOr(UITextureAtlas atlas, string sprite, string fallback) => Has(atlas, sprite) ? sprite : fallback;

        /// <summary>
        /// The editable vehicle name in the title bar ends before the AVO button (it reached under the title icons).
        /// </summary>
        private static void ShortenNameField(UIComponent root, UIButton button)
        {
            UITextField name = root.Find<UITextField>("VehicleName");
            if (name == null) return;

            float nameX = name.absolutePosition.x - root.absolutePosition.x;
            float width = button.relativePosition.x - 6f - nameX;
            if (width > 80f && width < name.width)
            {
                Logging.Message("AVO info button: vehicle name field ", name.width.ToString("0"), " -> ", width.ToString("0"));
                // The field is centred by its anchors - it would shrink on both sides; keep its left edge instead
                Vector3 position = name.relativePosition;
                name.anchor = UIAnchorStyle.Left | UIAnchorStyle.Top;
                name.width = width;
                name.relativePosition = position;
            }
        }

        // Debug logging only: the panel's children, to place the button next to other mods' buttons
        private static void LogLayout(string panelName, UIComponent root)
        {
            StringBuilder text = new StringBuilder();
            foreach (UIComponent child in root.components)
            {
                text.Append(" | ").Append(child.name).Append(' ').Append(child.GetType().Name)
                    .Append(" @").Append(child.relativePosition.x.ToString("0")).Append('/').Append(child.relativePosition.y.ToString("0"))
                    .Append(' ').Append(child.width.ToString("0")).Append('x').Append(child.height.ToString("0"));
            }
            Logging.Message("info panel ", panelName, " ", root.width.ToString("0"), "x", root.height.ToString("0"), text.ToString());
        }

        /// <summary>
        /// Greyed out (with an explaining tooltip) for vehicles AVO does not list.
        /// </summary>
        private static void Refresh(UIButton button)
        {
            VehicleOptions options = AdvancedVehicleOptions.m_mainPanel?.FindOptions(GetShownPrefab());
            button.isEnabled = options != null;
            button.tooltip = Translations.Translate(options != null ? "AVO_MOD_MP78" : "AVO_MOD_MP79");
        }

        private static void OnClick()
        {
            UIMainPanel mainPanel = AdvancedVehicleOptions.m_mainPanel;
            if (mainPanel == null) return;

            VehicleInfo prefab = GetShownPrefab();
            if (!mainPanel.OpenForVehicle(prefab))
            {
                Logging.Message("AVO button: vehicle ", prefab != null ? prefab.name : "(none)", " is not in AVO's list");
            }
        }

        /// <summary>
        /// Prefab of the vehicle in the open info panel (the front vehicle for vehicles with trailers; parked vehicles too).
        /// </summary>
        private static VehicleInfo GetShownPrefab()
        {
            InstanceID id = WorldInfoPanel.GetCurrentInstanceID();
            VehicleManager manager = Singleton<VehicleManager>.instance;

            if (id.Type == InstanceType.Vehicle && id.Vehicle != 0)
            {
                ushort first = manager.m_vehicles.m_buffer[id.Vehicle].GetFirstVehicle(id.Vehicle);
                return manager.m_vehicles.m_buffer[first != 0 ? first : id.Vehicle].Info;
            }

            if (id.Type == InstanceType.ParkedVehicle && id.ParkedVehicle != 0)
            {
                return manager.m_parkedVehicles.m_buffer[id.ParkedVehicle].Info;
            }

            return null;
        }
    }
}
