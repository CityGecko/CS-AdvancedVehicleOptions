using System;
using ColossalFramework.UI;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// Invisible text field that takes the keyboard for the vehicle list after a click into the list.
    /// The game only holds back its own keys (camera with the arrow keys, pause with space) while a text field
    /// has the focus (UIView.HasInputFocus), so a text field is used - no text can be entered.
    /// Up/Down move the marker, Enter selects the marked vehicle, Space switches "allow spawn" of the selected
    /// vehicle, Escape gives the keyboard back to the game.
    /// </summary>
    public class UIListKeyCatcher : UITextField
    {
        /// <summary>Marker one row up (-1) or down (+1).</summary>
        internal event Action<int> eventMoveMarker;

        /// <summary>Select the marked vehicle.</summary>
        internal event Action eventSelectMarked;

        /// <summary>Switch "allow spawn" of the selected vehicle.</summary>
        internal event Action eventToggleSpawn;

        /// <summary>Keyboard taken (true) or given back (false).</summary>
        internal event Action<bool> eventKeyboardFocus;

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
                    eventMoveMarker?.Invoke(-1);
                    break;
                case KeyCode.DownArrow:
                    eventMoveMarker?.Invoke(1);
                    break;
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                    eventSelectMarked?.Invoke();
                    break;
                case KeyCode.Space:
                    eventToggleSpawn?.Invoke();
                    break;
                case KeyCode.Escape:
                    Unfocus();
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
            eventKeyboardFocus?.Invoke(true);
        }

        protected override void OnLostFocus(UIFocusEventParameter p)
        {
            base.OnLostFocus(p);
            text = string.Empty;
            eventKeyboardFocus?.Invoke(false);
        }
    }
}
