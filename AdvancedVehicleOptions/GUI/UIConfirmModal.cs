using System;
using ColossalFramework;
using ColossalFramework.UI;
using UnityEngine;

using UIUtils = SamsamTS.UIUtils;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// Message window for longer texts (the game's ConfirmPanel has a fixed height and cuts them off):
    /// title, scrollable text in a smaller font, Yes/No or OK on the left and a "Copy text" button (clipboard) on the
    /// right. Escape counts as "No" (or OK), Enter as "Yes" (or OK). The question (Yes/No) is modal, the message (OK) is not, so the check on
    /// game load does not block the game or other mods.
    /// </summary>
    public class UIConfirmModal : UIPanel
    {
        private const float WIDTH = 640f;
        private const float TEXT_MAX_HEIGHT = 320f;
        private const float MARGIN = 12f;
        private const float BUTTON_MIN_WIDTH = 90f;
        private const float COPY_MIN_WIDTH = 200f;
        private const float BUTTON_PADDING = 24f;

        // Keyboard focus before the window opened (e.g. the vehicle list after Space) - given back on close.
        private UIComponent m_previousFocus;

        private string m_titleText;
        private string m_messageText;
        private bool m_yesNo;
        private bool m_showCopy;
        private bool m_modal;
        private Action<bool> m_callback;
        private bool m_closed;
        private bool m_warning;

        // Title bar colours: warnings red, everything else the blue of the mouse hover in the vehicle list.
        private static readonly Color32 WarningTitleColor = new Color32(170, 45, 45, 255);
        private static readonly Color32 InfoTitleColor = new Color32(110, 110, 110, 255);

        private UIButton m_copy;

        // Notice (1.10.0): extra button that does not close the window, and a "Don't show again" check box
        private string m_extraText;
        private Action m_extraAction;
        private string m_dontShowText;
        private Action<bool> m_dontShowCallback;
        private UICheckBox m_dontShow;
        private Action<bool, bool> m_answerWithCheck;

        // Choice (1.10.0): two action buttons and Cancel; the callback gets 1 or 2, or 0 for Cancel / (X) / Escape
        private string m_choice1Text;
        private string m_choice2Text;
        private bool m_choice2Enabled;
        private string m_choice2DisabledTooltip;
        private int m_choice;
        private Action<int> m_choiceCallback;
        private Action<int, bool> m_choiceWithCheck;   // 1.11.0: choice and the state of the check box

        /// <summary>
        /// Modal question with two actions and Cancel. <paramref name="choice2Enabled"/> false greys out the second one
        /// (its tooltip says why). The callback gets 1, 2 or 0 (cancelled).
        /// </summary>
        public static void ShowChoice(string title, string message, string choice1, string choice2, bool choice2Enabled,
            string choice2DisabledTooltip, Action<int> callback, bool warning = false)
        {
            UIConfirmModal window = Create(title, message, false, false, true, null, warning);
            window.m_choice1Text = choice1;
            window.m_choice2Text = choice2;
            window.m_choice2Enabled = choice2Enabled;
            window.m_choice2DisabledTooltip = choice2DisabledTooltip;
            window.m_choiceCallback = callback;
        }

        /// <summary>
        /// 1.11.0: <see cref="ShowChoice"/> with a check box (unchecked); the callback gets 1, 2 or 0 and its state.
        /// </summary>
        public static void ShowChoiceWithCheckBox(string title, string message, string choice1, string choice2, bool choice2Enabled,
            string choice2DisabledTooltip, string checkText, Action<int, bool> callback, bool warning = false)
        {
            UIConfirmModal window = Create(title, message, false, false, true, null, warning);
            window.m_choice1Text = choice1;
            window.m_choice2Text = choice2;
            window.m_choice2Enabled = choice2Enabled;
            window.m_choice2DisabledTooltip = choice2DisabledTooltip;
            window.m_dontShowText = checkText;
            window.m_choiceWithCheck = callback;
        }

        /// <summary>
        /// Modal question with Yes/No and a check box (unchecked); the callback gets the answer and the check box state.
        /// </summary>
        public static void ShowQuestionWithCheckBox(string title, string message, string checkText, Action<bool, bool> callback, bool warning = false)
        {
            UIConfirmModal window = Create(title, message, true, false, true, null, warning);
            window.m_dontShowText = checkText;
            window.m_answerWithCheck = callback;
        }

        /// <summary>
        /// Information with OK, an extra button (e.g. "Open in Steam Workshop", the window stays open) and a
        /// "Don't show again" check box; <paramref name="closed"/> gets the state of the check box. Modal.
        /// </summary>
        public static void ShowNotice(string title, string message, string extraText, Action extraAction, string dontShowText, Action<bool> closed)
        {
            UIConfirmModal window = Create(title, message, false, false, true, null, false);
            window.m_extraText = extraText;
            window.m_extraAction = extraAction;
            window.m_dontShowText = dontShowText;
            window.m_dontShowCallback = closed;
        }

        /// <summary>Shows a modal question with Yes/No. The callback gets true for "Yes". A warning gets a red title bar.</summary>
        public static void ShowQuestion(string title, string message, Action<bool> callback, bool showCopy = true, bool warning = false)
        {
            Create(title, message, true, showCopy, true, callback, warning);
        }

        /// <summary>Shows a message with OK - by default not modal (information only, blocks nothing). A warning gets a red title bar.</summary>
        public static void ShowMessage(string title, string message, bool showCopy = true, bool modal = false, bool warning = false, Action closed = null)
        {
            // While another AVO window is modal (e.g. the save slots), a non-modal message would stay behind it and
            // could only be reached after closing that window - then it is modal too, on top
            Create(title, message, false, showCopy, modal || UIView.HasModalInput(),
                closed == null ? (Action<bool>)null : _ => closed(), warning);
        }

        private static UIConfirmModal Create(string title, string message, bool yesNo, bool showCopy, bool modal, Action<bool> callback, bool warning)
        {
            UIConfirmModal window = UIView.GetAView().AddUIComponent(typeof(UIConfirmModal)) as UIConfirmModal;
            window.m_warning = warning;
            window.m_titleText = title;
            window.m_messageText = message;
            window.m_yesNo = yesNo;
            window.m_showCopy = showCopy;
            window.m_modal = modal;
            window.m_callback = callback;
            return window;
        }

        public override void Start()
        {
            base.Start();

            backgroundSprite = "UnlockingPanel2";
            canFocus = true;
            isInteractive = true;
            clipChildren = true;
            width = WIDTH;

            // Title bar like the main window: AVO icon, title, close button; the window can be moved by it.
            UITitleBar titleBar = AddUIComponent<UITitleBar>();
            titleBar.iconSprite = "InfoIconTrafficCongestion";
            titleBar.title = m_titleText;
            titleBar.closeButton.eventClick += (c, p) => Close(false);

            // Coloured title bar: red for warnings (white sprite tinted), blue for information (the list's hover look:
            // the blue highlight sprite tinted darker).
            titleBar.backgroundSprite = m_warning ? "GenericPanelWhite" : "ListItemHighlight";
            titleBar.color = m_warning ? WarningTitleColor : InfoTitleColor;

            // Scrollable text
            UIScrollablePanel scroll = AddUIComponent<UIScrollablePanel>();
            scroll.relativePosition = new Vector3(MARGIN, 50f);
            scroll.width = WIDTH - 2 * MARGIN - 24f;
            scroll.clipChildren = true;
            scroll.scrollWheelDirection = UIOrientation.Vertical;
            scroll.builtinKeyNavigation = true;

            UILabel text = scroll.AddUIComponent<UILabel>();
            text.wordWrap = true;
            text.autoSize = false;
            text.width = scroll.width - 4f;
            text.autoHeight = true;
            text.textScale = 0.85f;
            text.text = m_messageText;
            text.relativePosition = Vector3.zero;

            scroll.height = Mathf.Min(text.height + 4f, TEXT_MAX_HEIGHT);

            if (text.height + 4f > TEXT_MAX_HEIGHT)
            {
                UIScrollbar scrollbar = AddUIComponent<UIScrollbar>();
                scrollbar.width = 20f;
                scrollbar.height = scroll.height;
                scrollbar.orientation = UIOrientation.Vertical;
                scrollbar.relativePosition = new Vector3(WIDTH - MARGIN - 20f, 50f);
                scrollbar.incrementAmount = 30f;

                UISlicedSprite track = scrollbar.AddUIComponent<UISlicedSprite>();
                track.relativePosition = Vector2.zero;
                track.autoSize = true;
                track.size = scrollbar.size;
                track.fillDirection = UIFillDirection.Vertical;
                track.spriteName = "ScrollbarTrack";
                scrollbar.trackObject = track;

                UISlicedSprite thumb = track.AddUIComponent<UISlicedSprite>();
                thumb.relativePosition = Vector2.zero;
                thumb.fillDirection = UIFillDirection.Vertical;
                thumb.autoSize = true;
                thumb.width = track.width - 8f;
                thumb.spriteName = "ScrollbarThumb";
                scrollbar.thumbObject = thumb;

                scroll.verticalScrollbar = scrollbar;
            }

            // Buttons: answer buttons on the left, "Copy text" on the right
            float buttonsY = 50f + scroll.height + MARGIN;

            if (m_dontShowText != null)
            {
                m_dontShow = UIUtils.CreateCheckBox(this);
                m_dontShow.label.text = m_dontShowText;
                m_dontShow.width = WIDTH - 2 * MARGIN;
                m_dontShow.relativePosition = new Vector3(MARGIN, buttonsY);
                m_dontShow.isChecked = false;
                buttonsY += m_dontShow.height + MARGIN;
            }

            if (m_choiceCallback != null || m_choiceWithCheck != null)   // 1.11.0: also with check box
            {
                UIButton first = UIUtils.CreateButton(this);
                first.text = m_choice1Text;
                FitButton(first, BUTTON_MIN_WIDTH);
                first.relativePosition = new Vector3(MARGIN, buttonsY);
                first.eventClick += (c, p) => { m_choice = 1; Close(true); };

                UIButton second = UIUtils.CreateButton(this);
                second.text = m_choice2Text;
                FitButton(second, BUTTON_MIN_WIDTH);
                second.relativePosition = new Vector3(first.relativePosition.x + first.width + 10f, buttonsY);
                second.disabledBgSprite = "ButtonMenuDisabled";
                second.disabledTextColor = new Color32(110, 110, 110, 255);
                second.isEnabled = m_choice2Enabled;
                if (!m_choice2Enabled) second.tooltip = m_choice2DisabledTooltip;
                second.eventClick += (c, p) => { if (!m_choice2Enabled) return; m_choice = 2; Close(true); };

                UIButton cancel = UIUtils.CreateButton(this);
                cancel.text = Translations.Translate("AVO_MOD_MP134");
                FitButton(cancel, BUTTON_MIN_WIDTH);
                cancel.relativePosition = new Vector3(WIDTH - MARGIN - cancel.width, buttonsY);
                cancel.eventClick += (c, p) => Close(false);
            }
            else if (m_yesNo)
            {
                UIButton yes = UIUtils.CreateButton(this);
                yes.text = Translations.Translate("AVO_MOD_OP59");
                FitButton(yes, BUTTON_MIN_WIDTH);
                yes.relativePosition = new Vector3(MARGIN, buttonsY);
                yes.eventClick += (c, p) => Close(true);

                UIButton no = UIUtils.CreateButton(this);
                no.text = Translations.Translate("AVO_MOD_OP60");
                FitButton(no, BUTTON_MIN_WIDTH);
                no.relativePosition = new Vector3(yes.relativePosition.x + yes.width + 10f, buttonsY);
                no.eventClick += (c, p) => Close(false);
            }
            else
            {
                UIButton ok = UIUtils.CreateButton(this);
                ok.text = "OK";
                FitButton(ok, BUTTON_MIN_WIDTH);
                ok.relativePosition = new Vector3(MARGIN, buttonsY);
                ok.eventClick += (c, p) => Close(true);

                if (m_extraText != null)
                {
                    UIButton extra = UIUtils.CreateButton(this);
                    extra.text = m_extraText;
                    FitButton(extra, BUTTON_MIN_WIDTH);
                    extra.relativePosition = new Vector3(WIDTH - MARGIN - extra.width, buttonsY);
                    extra.eventClick += (c, p) =>
                    {
                        try { m_extraAction?.Invoke(); }
                        catch (Exception e) { Logging.LogException(e, "exception in dialog button"); }
                    };
                }
            }

            if (m_showCopy)
            {
                m_copy = UIUtils.CreateButton(this);
                m_copy.text = Translations.Translate("AVO_MOD_OP57");
                FitButton(m_copy, COPY_MIN_WIDTH);
                m_copy.relativePosition = new Vector3(WIDTH - MARGIN - m_copy.width, buttonsY);
                m_copy.eventClick += (c, p) =>
                {
                    GUIUtility.systemCopyBuffer = m_titleText + "\n\n" + m_messageText;
                    m_copy.text = Translations.Translate("AVO_MOD_OP58");
                };
            }

            height = buttonsY + 30f + MARGIN;
            // Real UI area (aspect ratio / UI scaling) - fixedWidth is always 1920 and missed the centre on 21:9 screens
            Vector2 screen = GetUIView().GetScreenResolution();
            relativePosition = new Vector3(Mathf.Floor((screen.x - width) / 2), Mathf.Floor((screen.y - height) / 2));

            m_previousFocus = UIView.activeComponent;

            // Questions are modal (they must be answered); information messages are not by default, so they do not
            // block the game or other mods' windows.
            if (m_modal) ShowModal();
            else
            {
                Show(true);
                BringToFront();
                Focus();
            }

            TooltipPlacement.Attach(this);
        }

        protected override void OnKeyDown(UIKeyEventParameter p)
        {
            if (p.keycode == KeyCode.Escape)
            {
                p.Use();
                Close(false);
                return;
            }

            // Enter = "Yes" (or OK)
            if (p.keycode == KeyCode.Return || p.keycode == KeyCode.KeypadEnter)
            {
                p.Use();
                Close(true);
                return;
            }

            base.OnKeyDown(p);
        }

        /// <summary>
        /// Button as wide as its (translated) text needs, at least <paramref name="minWidth"/>.
        /// </summary>
        private void FitButton(UIButton button, float minWidth)
        {
            // Measure the text with a temporary label in the button's font - the button's own autoSize would also
            // shrink its height to the text and left-align it.
            UILabel measure = AddUIComponent<UILabel>();
            measure.font = button.font;
            measure.textScale = button.textScale;
            measure.autoSize = true;
            measure.text = button.text;
            float textWidth = measure.width;
            RemoveUIComponent(measure);
            Destroy(measure.gameObject);

            button.width = Mathf.Max(minWidth, textWidth + BUTTON_PADDING);
            button.textHorizontalAlignment = UIHorizontalAlignment.Center;
        }

        private void ShowModal()
        {
            UIView.PushModal(this);
            Show(true);
            Focus();

            if (UIView.GetAView().panelsLibraryModalEffect is UIComponent modalEffect)
            {
                modalEffect.FitTo(null);
                if (!modalEffect.isVisible || modalEffect.opacity != 1f)
                {
                    modalEffect.Show(false);
                    ValueAnimator.Cancel("ModalEffect67419");
                    ValueAnimator.Animate("ModalEffect67419", val => modalEffect.opacity = val, new AnimatedFloat(0f, 1f, 0.7f, EasingType.CubicEaseOut));
                }
            }
        }

        private void Close(bool result)
        {
            if (m_closed) return;
            m_closed = true;

            bool wasModal = UIView.GetModalComponent() == this;
            if (wasModal) UIView.PopModal();

            if (wasModal && UIView.GetAView().panelsLibraryModalEffect is UIComponent modalEffect)
            {
                if (!UIView.HasModalInput())
                {
                    ValueAnimator.Cancel("ModalEffect67419");
                    ValueAnimator.Animate("ModalEffect67419", val => modalEffect.opacity = val, new AnimatedFloat(1f, 0f, 0.7f, EasingType.CubicEaseOut), () => modalEffect.Hide());
                }
                else
                {
                    modalEffect.zOrder = UIView.GetModalComponent().zOrder - 1;
                }
            }

            Hide();

            try
            {
                m_callback?.Invoke(result);
                m_dontShowCallback?.Invoke(m_dontShow != null && m_dontShow.isChecked);
                m_answerWithCheck?.Invoke(result, m_dontShow != null && m_dontShow.isChecked);
                m_choiceCallback?.Invoke(m_choice);   // 0 unless one of the two actions was clicked
                m_choiceWithCheck?.Invoke(m_choice, m_dontShow != null && m_dontShow.isChecked);
            }
            catch (Exception e)
            {
                Logging.LogException(e, "exception in confirm dialog callback");
            }

            // Give the keyboard back (e.g. to the vehicle list, if the question came from Space there)
            if (m_previousFocus != null && m_previousFocus != this && m_previousFocus.isVisible && m_previousFocus.isEnabled)
                m_previousFocus.Focus();

            Destroy(gameObject);
        }
    }
}
