using System;
using System.Collections.Generic;
using System.IO;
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

                UIButton button = root.AddUIComponent<InfoButton>();
                button.name = BUTTON_NAME;
                button.atlas = SamsamTS.UIUtils.GetAtlas("Ingame");
                ExportSprites(button.atlas);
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
                    if (!visible) return;
                    StyleLikeTitleIcons(root, button);   // routes button state is known only once the panel is shown
                    Refresh(button);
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
            const string icon = "InfoIconTrafficCongestion";
            UIMultiStateButton model = root.Find<UIMultiStateButton>("ShowHideRoutesButton");

            if (model == null || model.atlas != button.atlas || model.backgroundSprites.Count == 0)
            {
                Logging.Message("AVO info button: routes button not found - plain icon");
                button.normalBgSprite = "InfoIconBaseNormal";
                button.hoveredBgSprite = "InfoIconBaseHovered";
                button.pressedBgSprite = "InfoIconBasePressed";
                button.normalFgSprite = button.hoveredFgSprite = button.pressedFgSprite = button.focusedFgSprite = icon;
            }
            else
            {
                // Same look as the routes button next to it, in the state it shows (the game's "Traffic Routes" info
                // view icon on its round background): its sprites, with "TrafficRoutes" -> "TrafficCongestion"
                for (int i = 0; i < model.backgroundSprites.Count; i++)
                {
                    UIMultiStateButton.SpriteSet bg = model.backgroundSprites[i];
                    UIMultiStateButton.SpriteSet fg = i < model.foregroundSprites.Count ? model.foregroundSprites[i] : null;
                    Logging.Message("AVO info button: routes button state ", i.ToString(), " bg ", bg.normal, "/", bg.hovered, "/", bg.pressed,
                        " fg ", fg?.normal, "/", fg?.hovered, "/", fg?.pressed);
                }

                // State 1 ("Focused" sprites) is how the routes button is shown in the panel; activeStateIndex is still 0
                // when the panel becomes visible, so it is not used
                int state = model.backgroundSprites.Count > 1 ? 1 : 0;
                UIMultiStateButton.SpriteSet background = model.backgroundSprites[state];
                button.normalBgSprite = background.normal;
                button.focusedBgSprite = background.normal;
                button.hoveredBgSprite = background.hovered;
                button.pressedBgSprite = background.pressed;
                button.disabledBgSprite = background.disabled;

                UIMultiStateButton.SpriteSet foreground = state < model.foregroundSprites.Count ? model.foregroundSprites[state] : null;
                string normal = Map(button.atlas, foreground?.normal, icon);
                button.normalFgSprite = normal;
                button.focusedFgSprite = normal;
                button.hoveredFgSprite = Map(button.atlas, foreground?.hovered, normal);
                button.pressedFgSprite = Map(button.atlas, foreground?.pressed, normal);
                button.disabledFgSprite = Map(button.atlas, foreground?.disabled, icon);
                Logging.Message("AVO info button: state ", state.ToString(), " -> bg ", button.normalBgSprite, " fg ", button.normalFgSprite,
                    " / ", button.hoveredFgSprite);
            }

            button.canFocus = false;   // otherwise it keeps a different look after a click
            button.foregroundSpriteMode = UIForegroundSpriteMode.Scale;
            button.scaleFactor = 1f;
        }

        // Routes sprite name -> the same variant of the congestion icon, if the atlas has it
        private static string Map(UITextureAtlas atlas, string routesSprite, string fallback)
        {
            if (string.IsNullOrEmpty(routesSprite)) return fallback;
            string sprite = routesSprite.Replace("TrafficRoutes", "TrafficCongestion");
            return sprite != routesSprite && Has(atlas, sprite) ? sprite : fallback;
        }

        private static bool s_spritesExported;

        /// <summary>
        /// Debug logging only, once per game start: writes the sprites involved as PNG files
        /// (%LOCALAPPDATA%\Colossal Order\Cities_Skylines\AVO-Sprites) to see what each variant looks like.
        /// </summary>
        private static void ExportSprites(UITextureAtlas atlas)
        {
            if (!Logging.detailLogging || s_spritesExported || atlas == null || atlas.texture == null) return;
            s_spritesExported = true;

            List<string> names = new List<string>();
            foreach (string state in new[] { "Normal", "Hovered", "Pressed", "Focused", "Disabled" }) names.Add("InfoIconBase" + state);
            foreach (string icon in new[] { "InfoIconTrafficCongestion", "InfoIconTrafficRoutes" })
            {
                foreach (string state in new[] { "", "Focused", "Hovered", "Pressed", "Disabled" }) names.Add(icon + state);
            }
            foreach (string state in new[] { "Normal", "Hovered", "Pressed", "Focused" }) names.Add("ToolbarIconGroup6" + state);

            RenderTexture previous = RenderTexture.active;
            RenderTexture copy = null;
            try
            {
                string dir = Path.Combine(ColossalFramework.IO.DataLocation.localApplicationData, "AVO-Sprites");
                Directory.CreateDirectory(dir);

                Texture2D texture = atlas.texture;
                copy = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(texture, copy);
                RenderTexture.active = copy;

                // Whole atlas as one image plus the sprite regions (UV, origin bottom left) - cut out afterwards
                Texture2D whole = new Texture2D(texture.width, texture.height, TextureFormat.ARGB32, false);
                whole.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
                whole.Apply();
                File.WriteAllBytes(Path.Combine(dir, "atlas-Ingame.png"), whole.EncodeToPNG());
                UnityEngine.Object.Destroy(whole);

                StringBuilder regions = new StringBuilder();
                regions.Append("atlas ").Append(texture.width).Append(' ').Append(texture.height).Append('\n');
                foreach (string name in names)
                {
                    UITextureAtlas.SpriteInfo sprite = atlas[name];
                    if (sprite == null) continue;
                    Rect r = sprite.region;
                    regions.Append(name).Append(' ').Append(r.x.ToString("R")).Append(' ').Append(r.y.ToString("R"))
                        .Append(' ').Append(r.width.ToString("R")).Append(' ').Append(r.height.ToString("R")).Append('\n');
                }
                foreach (UITextureAtlas.SpriteInfo sprite in atlas.sprites)
                {
                    if (sprite.name.StartsWith("InfoIcon") || sprite.name.StartsWith("Toolbar") || sprite.name.StartsWith("LocationMarker"))
                    {
                        Rect r = sprite.region;
                        regions.Append("all ").Append(sprite.name).Append(' ').Append(r.x.ToString("R")).Append(' ').Append(r.y.ToString("R"))
                            .Append(' ').Append(r.width.ToString("R")).Append(' ').Append(r.height.ToString("R")).Append('\n');
                    }
                }
                File.WriteAllText(Path.Combine(dir, "regions.txt"), regions.ToString());

                Logging.Message("sprite export: ", names.Count.ToString(), " sprites to ", dir);
            }
            catch (Exception e)
            {
                Logging.LogException(e, "sprite export failed");
            }
            finally
            {
                RenderTexture.active = previous;
                if (copy != null) RenderTexture.ReleaseTemporary(copy);
            }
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
        internal static void Refresh(UIButton button)
        {
            VehicleOptions options = AdvancedVehicleOptions.m_mainPanel?.FindOptions(GetShownPrefab());
            bool listed = options != null;
            if (button.isEnabled != listed)
            {
                button.isEnabled = listed;
                Logging.Message("AVO info button ", listed ? "enabled" : "greyed out", " for ", GetShownPrefab()?.name ?? "(no vehicle)");
            }
            string tooltip = Translations.Translate(listed ? "AVO_MOD_MP78" : "AVO_MOD_MP79");
            if (button.tooltip != tooltip) button.tooltip = tooltip;   // re-setting it every check would redraw a shown tooltip
        }

        private static void OnClick()
        {
            UIMainPanel mainPanel = AdvancedVehicleOptions.m_mainPanel;
            if (mainPanel == null) return;

            VehicleInfo prefab = GetShownPrefab(out InstanceID instance);
            if (!mainPanel.OpenForVehicle(prefab, instance))
            {
                Logging.Message("AVO button: vehicle ", prefab != null ? prefab.name : "(none)", " is not in AVO's list");
            }
        }

        /// <summary>
        /// Prefab of the vehicle in the open info panel (the front vehicle for vehicles with trailers; parked vehicles too).
        /// </summary>
        private static VehicleInfo GetShownPrefab() => GetShownPrefab(out _);

        private static VehicleInfo GetShownPrefab(out InstanceID instance)
        {
            InstanceID id = WorldInfoPanel.GetCurrentInstanceID();
            VehicleManager manager = Singleton<VehicleManager>.instance;
            instance = InstanceID.Empty;

            if (id.Type == InstanceType.Vehicle && id.Vehicle != 0)
            {
                ushort first = manager.m_vehicles.m_buffer[id.Vehicle].GetFirstVehicle(id.Vehicle);
                if (first == 0) first = id.Vehicle;
                instance.Vehicle = first;
                return manager.m_vehicles.m_buffer[first].Info;
            }

            if (id.Type == InstanceType.ParkedVehicle && id.ParkedVehicle != 0)
            {
                instance.ParkedVehicle = id.ParkedVehicle;
                return manager.m_parkedVehicles.m_buffer[id.ParkedVehicle].Info;
            }

            return null;
        }
    }
    /// <summary>
    /// The button checks its vehicle while the panel is open: when the panel becomes visible the game has not set the
    /// new vehicle yet (the button was greyed out until the mouse moved over it), and the shown vehicle can change.
    /// </summary>
    internal class InfoButton : UIButton
    {
        private const float CHECK_SECONDS = 0.25f;
        private float m_nextCheck;

        public override void Update()
        {
            base.Update();
            if (!isVisible || Time.unscaledTime < m_nextCheck) return;
            m_nextCheck = Time.unscaledTime + CHECK_SECONDS;
            VehicleInfoButtons.Refresh(this);
        }
    }
}
