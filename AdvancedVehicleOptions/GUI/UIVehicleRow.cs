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

        private static readonly Color32 EnabledTextColor = new Color32(255, 255, 255, 255);
        private static readonly Color32 DisabledTextColor = new Color32(128, 128, 128, 255);

        private UISprite m_icon;
        private UISprite m_disabled;
        private UILabel m_name;
        private UISprite m_steamIcon;

        private VehicleOptions m_options;

        public override float RowHeight => Height;

        public override void Display(object data, int rowIndex)
        {
            m_options = data as VehicleOptions;
            if (m_options == null) return;

            if (m_icon == null) SetupControls();

            m_icon.spriteName = UIMainPanel.vehicleIconList[(int)m_options.category];
            m_icon.size = m_icon.spriteInfo.pixelSize;
            UIUtils.ResizeIcon(m_icon, new Vector2(IconSize, IconSize));
            m_icon.relativePosition = new Vector3(IconX, Mathf.Floor((height - m_icon.height) / 2));

            m_name.text = m_options.localizedName;
            m_name.width = width - NameX - SteamIconSize - ScrollbarSpace - 10f;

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
