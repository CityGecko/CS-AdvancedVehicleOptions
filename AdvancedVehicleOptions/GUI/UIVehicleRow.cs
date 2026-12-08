using AlgernonCommons.UI;
using ColossalFramework.PlatformServices;
using ColossalFramework.UI;
using UnityEngine;

using UIUtils = SamsamTS.UIUtils;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// One row of the vehicle list (AlgernonCommons UIList): category icon, "not allowed" marker, name, Workshop icon.
    /// Replaces the former UIVehicleItem / UIFastList.
    /// </summary>
    public class UIVehicleRow : UIListRow
    {
        /// <summary>Row height in the vehicle list.</summary>
        internal const float Height = 40f;

        private const float IconSize = 32f;
        private const float IconX = 10f;
        private const float NameX = 55f;
        private const float SteamIconSize = 25f;
        private const float ScrollbarSpace = 20f;
        private const float TrailerIndent = 29f;       // 1.10.0: trailers indented under their engine (icon right after the arrow)
        private const float TrailerIconSize = 26f;
        private const float WarningSize = 20f;          // 1.10.0: trailer differs from its engine
        private static readonly Color32 ConnectorColor = new Color32(140, 140, 140, 255);

        private static readonly Color32 EnabledTextColor = new Color32(255, 255, 255, 255);
        private static readonly Color32 DisabledTextColor = new Color32(128, 128, 128, 255);

        private UISprite m_icon;
        private UISprite m_disabled;
        private UILabel m_name;
        private UISprite m_steamIcon;
        private UISprite m_trailerWarning;
        private UISprite m_connectorDown;   // "└" in front of a trailer
        private UISprite m_connectorRight;
        private UITextureSprite m_connectorArrow;  // small white triangle at the end of the line (drawn here)

        private static Texture2D s_triangle;

        /// <summary>A small triangle pointing right (5 x 9 px: columns 9, 7, 5, 3, 1 px high - even steps), drawn once - the game's arrow sprites have empty
        /// borders and did not sit on the line.</summary>
        private static Texture2D Triangle
        {
            get
            {
                if (s_triangle != null) return s_triangle;
                const int w = 5, h = 9;
                s_triangle = new Texture2D(w, h, TextureFormat.ARGB32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                for (int x = 0; x < w; x++)
                {
                    int half = 4 - x;   // full height on the left, one pixel on the right
                    for (int y = 0; y < h; y++)
                        s_triangle.SetPixel(x, y, Mathf.Abs(y - 4) <= half ? Color.white : Color.clear);
                }
                s_triangle.Apply();
                return s_triangle;
            }
        }

        private VehicleOptions m_options;

        public override float RowHeight => Height;

        public override void Display(object data, int rowIndex)
        {
            m_options = data as VehicleOptions;
            if (m_options == null) return;

            if (m_icon == null) SetupControls();

            // Trailers: indented, smaller icon, a "└" line from the engine above
            bool trailer = m_options.isTrailer && AdvancedVehicleOptions.GroupTrailers;
            float indent = trailer ? TrailerIndent : 0f;
            float iconSize = trailer ? TrailerIconSize : IconSize;

            m_icon.spriteName = UIMainPanel.vehicleIconList[(int)m_options.category];
            m_icon.size = m_icon.spriteInfo.pixelSize;
            UIUtils.ResizeIcon(m_icon, new Vector2(iconSize, iconSize));
            m_icon.relativePosition = new Vector3(IconX + indent + Mathf.Floor((IconSize - m_icon.width) / 2), Mathf.Floor((height - m_icon.height) / 2));
            m_disabled.relativePosition = new Vector3(IconX + indent, Mathf.Floor((height - m_disabled.height) / 2));

            m_connectorDown.isVisible = trailer;
            m_connectorRight.isVisible = trailer;
            m_connectorArrow.isVisible = trailer;
            if (trailer)
            {
                // thin "└" (1 px wide lines from the borderless EmptySprite) ending in a small white arrow
                // vertical line centred under the engine's icon (the icon is centred in its IconSize box)
                float lineX = IconX + Mathf.Floor(IconSize / 2);
                float middle = Mathf.Floor(height / 2);
                m_connectorDown.size = new Vector2(1f, middle + 1f);
                m_connectorDown.relativePosition = new Vector3(lineX, 0f);
                m_connectorRight.size = new Vector2(6f, 1f);
                m_connectorRight.relativePosition = new Vector3(lineX, middle);
                m_connectorArrow.size = new Vector2(5f, 9f);
                m_connectorArrow.relativePosition = new Vector3(lineX + 6f, middle - 4f);   // centred on the 1 px line, 5 px before the icon
            }
            else
            {
                indent = 0f;
            }
            // (icon and name were placed with the indent above; for a non-grouped trailer it stays 0)

            // Trailer whose driving values differ from its engine's: warning sign left of the Workshop icon
            System.Collections.Generic.List<string> differences = trailer ? TrailerCheck.Differences(m_options) : null;
            m_trailerWarning.isVisible = differences != null;
            if (differences != null) m_trailerWarning.tooltip = TrailerCheck.Describe(differences);
            m_trailerWarning.relativePosition = new Vector3(width - SteamIconSize - ScrollbarSpace - WarningSize - 4f, Mathf.Floor((height - WarningSize) / 2));

            m_name.text = m_options.localizedName;
            m_name.relativePosition = new Vector3(NameX + indent, 0f);
            m_name.width = width - NameX - indent - SteamIconSize - WarningSize - ScrollbarSpace - 14f;

            // Public transport vehicles whose spawning is controlled by the game are always allowed
            if (m_options.isPublicTransportGame && !m_options.enabled)
                m_options.enabled = true;

            m_disabled.isVisible = !m_options.enabled;

            m_steamIcon.tooltip = m_options.steamID;
            m_steamIcon.isVisible = m_options.steamID != null;
            m_steamIcon.relativePosition = new Vector3(width - SteamIconSize - ScrollbarSpace, Mathf.Floor((height - SteamIconSize) / 2));

            Deselect(rowIndex);
        }

        public override void Select()
        {
            m_selected = true;
            base.Select();
            if (m_name != null) m_name.textColor = EnabledTextColor;
        }

        public override void Deselect(int rowIndex)
        {
            m_selected = false;
            m_rowIndex = rowIndex;
            base.Deselect(rowIndex);
            if (m_name != null && m_options != null) m_name.textColor = m_options.enabled ? EnabledTextColor : DisabledTextColor;

            if (m_hovered && m_options != null) ShowHover();
        }

        // Mouse hover: same highlight as the selection, but darker (the selection itself keeps its colour).
        protected override void OnMouseEnter(UIMouseEventParameter p)
        {
            base.OnMouseEnter(p);
            m_hovered = true;
            if (!m_selected && m_options != null) ShowHover();
        }

        protected override void OnMouseLeave(UIMouseEventParameter p)
        {
            base.OnMouseLeave(p);
            m_hovered = false;
            if (!m_selected && m_options != null) Deselect(m_rowIndex);
        }

        private void ShowHover()
        {
            BackgroundSpriteName = SelectedSpriteName;
            BackgroundColor = HoverColor;
        }

        private static readonly Color32 HoverColor = new Color32(110, 110, 110, 255);

        private bool m_selected;
        private bool m_hovered;
        private int m_rowIndex;

        private void SetupControls()
        {
            // Icons and name do not take the mouse, so the row itself sees hover (enter/leave) without flicker.
            m_icon = AddUIComponent<UISprite>();
            m_icon.isInteractive = false;

            m_disabled = AddUIComponent<UISprite>();
            m_disabled.isInteractive = false;
            m_disabled.spriteName = "Niet";
            m_disabled.size = m_disabled.spriteInfo.pixelSize;
            UIUtils.ResizeIcon(m_disabled, new Vector2(IconSize, IconSize));
            m_disabled.relativePosition = new Vector3(IconX, Mathf.Floor((height - m_disabled.height) / 2));

            m_name = AddUIComponent<UILabel>();
            m_name.textScale = 0.8f;
            m_name.autoSize = false;
            m_name.height = height;
            m_name.verticalAlignment = UIVerticalAlignment.Middle;
            m_name.clipChildren = true;
            m_name.relativePosition = new Vector3(NameX, 0f);
            m_name.isInteractive = false;

            m_connectorDown = AddUIComponent<UISprite>();
            m_connectorDown.spriteName = "EmptySprite";   // borderless: can be 1 px thin
            m_connectorDown.color = ConnectorColor;
            m_connectorDown.isInteractive = false;
            m_connectorRight = AddUIComponent<UISprite>();
            m_connectorRight.spriteName = "EmptySprite";
            m_connectorRight.color = ConnectorColor;
            m_connectorRight.isInteractive = false;
            m_connectorArrow = AddUIComponent<UITextureSprite>();
            m_connectorArrow.texture = Triangle;
            m_connectorArrow.color = ConnectorColor;   // grey like the line
            m_connectorArrow.isInteractive = false;

            m_trailerWarning = AddUIComponent<UISprite>();
            m_trailerWarning.spriteName = "IconWarning";
            if (m_trailerWarning.spriteInfo == null) m_trailerWarning.spriteName = "NotificationIconNotHappy";
            m_trailerWarning.size = new Vector2(WarningSize, WarningSize);
            m_trailerWarning.isVisible = false;
            TooltipPlacement.AttachOne(m_trailerWarning);

            m_steamIcon = AddUIComponent<UISprite>();
            m_steamIcon.spriteName = "SteamWorkshop";
            m_steamIcon.isVisible = false;
            TooltipPlacement.AttachOne(m_steamIcon);   // rows are created by the list later than the window's Attach
            UIUtils.ResizeIcon(m_steamIcon, new Vector2(SteamIconSize, SteamIconSize));

            if (PlatformService.IsOverlayEnabled())
            {
                m_steamIcon.eventClick += (c, p) =>
                {
                    p.Use();
                    if (m_options?.steamID != null)
                        PlatformService.ActivateGameOverlayToWorkshopItem(new PublishedFileId(ulong.Parse(m_options.steamID)));
                };
            }
        }
    }
}
