using System.Collections.Generic;
using ColossalFramework.UI;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// 1.10.0: lays out a row of buttons by the width of their texts (long translations). Each button keeps at least
    /// its given width and grows for its text; free room in the row is shared out. Only when the row is full is the text
    /// of the buttons that still do not fit made smaller - the emergency case.
    /// </summary>
    internal static class ButtonRow
    {
        private const float TEXT_PADDING = 10f;   // left + right inside the button (16 shrank texts that still fitted, 3.12.2026)
        private const float MIN_TEXT_SCALE = 0.6f;

        /// <summary>Width of a text in the button's font and scale.</summary>
        internal static float TextWidth(UIButton button)
        {
            UILabel probe = button.parent.AddUIComponent<UILabel>();
            try
            {
                probe.isVisible = false;
                probe.autoSize = true;
                probe.processMarkup = false;
                probe.font = button.font;
                probe.textScale = button.textScale;
                probe.text = button.text;
                return probe.width;
            }
            finally
            {
                button.parent.RemoveUIComponent(probe);   // a destroyed child left in the list breaks the UI
                Object.Destroy(probe.gameObject);
            }
        }

        /// <summary>
        /// Places the buttons from <paramref name="x"/> to at most <paramref name="right"/>, <paramref name="gap"/>
        /// apart. <paramref name="fill"/>: share the free room out so the row ends exactly at <paramref name="right"/>;
        /// otherwise the buttons take only what they need. Returns the right edge of the last button.
        /// </summary>
        internal static float Layout(IList<UIButton> buttons, float x, float right, float gap, bool fill)
        {
            int count = buttons.Count;
            float room = right - x - gap * (count - 1);
            float[] width = new float[count];
            float needed = 0f;
            for (int i = 0; i < count; i++)
            {
                width[i] = Mathf.Max(buttons[i].width, Mathf.Ceil(TextWidth(buttons[i]) + TEXT_PADDING));
                needed += width[i];
            }

            if (needed <= room)
            {
                if (fill)
                {
                    float extra = Mathf.Floor((room - needed) / count);
                    for (int i = 0; i < count; i++) width[i] += extra;
                }
            }
            else
            {
                // Emergency: the row is full. Short texts keep what they need, the long ones share the rest - only
                // their text gets smaller, and only as much as needed.
                bool[] fixedWidth = new bool[count];
                float rest = room;
                int open = count;
                bool changed = true;
                while (changed && open > 0)
                {
                    changed = false;
                    float share = Mathf.Floor(rest / open);
                    for (int i = 0; i < count; i++)
                    {
                        if (fixedWidth[i] || width[i] > share) continue;
                        fixedWidth[i] = true;
                        rest -= width[i];
                        open--;
                        changed = true;
                    }
                }
                float longShare = open > 0 ? Mathf.Floor(rest / open) : 0f;
                for (int i = 0; i < count; i++)
                {
                    if (fixedWidth[i]) continue;
                    width[i] = longShare;
                    float text = TextWidth(buttons[i]);
                    if (text + TEXT_PADDING > longShare)
                    {
                        buttons[i].textScale = Mathf.Max(MIN_TEXT_SCALE, buttons[i].textScale * (longShare - TEXT_PADDING) / text);
                        Logging.Message("button text '", buttons[i].text, "' (", Mathf.Ceil(text).ToString(), " px) made smaller to fit (", longShare.ToString(), " px)");
                    }
                }
            }

            for (int i = 0; i < count; i++)
            {
                buttons[i].width = width[i];
                buttons[i].relativePosition = new Vector3(x, buttons[i].relativePosition.y);
                x += width[i] + gap;
            }
            return x - gap;
        }
    }
}
