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
        private const float TEXT_PADDING = 16f;   // left + right inside the button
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
                // Emergency: the row is full. Equal share for all, the texts that do not fit get smaller.
                float share = Mathf.Floor(room / count);
                for (int i = 0; i < count; i++)
                {
                    width[i] = share;
                    float text = TextWidth(buttons[i]);
                    if (text + TEXT_PADDING > share)
                    {
                        buttons[i].textScale = Mathf.Max(MIN_TEXT_SCALE, buttons[i].textScale * (share - TEXT_PADDING) / text);
                        Logging.Message("button text '", buttons[i].text, "' made smaller to fit (", share.ToString(), " px)");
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
