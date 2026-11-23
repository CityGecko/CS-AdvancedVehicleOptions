using System;
using ColossalFramework.UI;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// Invisible text field that takes the keyboard for the vehicle list after a click into the list.
    /// The game only holds back its own keys (camera W/A/S/D, pause with Space) while a text field has the focus
    /// (UIView.HasInputFocus), so a text field is used - no text can be entered.
    /// Up/Down select the previous/next vehicle, Space switches "allow spawn" of the selected vehicle,
    /// Escape closes the AVO window (and so gives the keyboard back to the game).
    /// </summary>
    public class UIListKeyCatcher : UITextField
    {
        /// <summary>Select the previous (-1) or next (+1) vehicle.</summary>
        internal event Action<int> eventMoveSelection;

        /// <summary>Switch "allow spawn" of the selected vehicle.</summary>
        internal event Action eventToggleSpawn;

        /// <summary>Close the AVO window (Escape).</summary>
        internal event Action eventClose;

        public override void Awake()
        {
            base.Awake();
            canFocus = true;
            isInteractive = true;
            size = new Vector2(1f, 1f);
            submitOnFocusLost = false;
            selectOnFocus = false;
            textColor = new Color32(0, 0, 0, 0);
        }

        protected override void OnKeyDown(UIKeyEventParameter p)
        {
            switch (p.keycode)
            {
                case KeyCode.UpArrow:
                    eventMoveSelection?.Invoke(-1);
                    break;
                case KeyCode.DownArrow:
                    eventMoveSelection?.Invoke(1);
                    break;
                case KeyCode.Space:
                    eventToggleSpawn?.Invoke();
                    break;
                case KeyCode.Escape:
                    eventClose?.Invoke();
                    break;
                default:
                    // Everything else is swallowed: nothing is typed into the hidden field.
                    break;
            }

            p.Use();
        }

        protected override void OnKeyPress(UIKeyEventParameter p)
        {
            // No text input (e.g. the space character).
            p.Use();
        }

        protected override void OnGotFocus(UIFocusEventParameter p)
        {
            base.OnGotFocus(p);
            text = string.Empty;
        }

        protected override void OnLostFocus(UIFocusEventParameter p)
        {
            base.OnLostFocus(p);
            text = string.Empty;
        }
    }
}
