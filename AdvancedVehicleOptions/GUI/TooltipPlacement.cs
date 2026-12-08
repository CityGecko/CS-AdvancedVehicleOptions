using System.Text;
using ColossalFramework.UI;
using UnityEngine;

namespace AdvancedVehicleOptionsUID.GUI
{
    /// <summary>
    /// One rule for all tooltips in AVO's windows (main window, options area, vehicle list, dialogs):
    /// below the element if there is room, otherwise above it (never covering it), always on screen; long lines are
    /// broken at word boundaries (game tooltips do not wrap and became as wide as the screen).
    /// The game itself places tooltips at the mouse or above the element - the box is moved when it is shown.
    /// </summary>
    internal static class TooltipPlacement
    {
        /// <summary>Maximum line length of tooltip text (characters).</summary>
        internal const int LineLength = 70;

        private const float Gap = 4f;

        private static bool s_wrapping;

        /// <summary>Applies the rule to <paramref name="root"/> and all its current children.</summary>
        internal static void Attach(UIComponent root)
        {
            if (root == null) return;
            foreach (UIComponent component in root.GetComponentsInChildren<UIComponent>(true))
            {
                AttachOne(component);
            }
        }

        /// <summary>Applies the rule to one component (also for components created later, e.g. list rows).</summary>
        internal static void AttachOne(UIComponent component)
        {
            if (component == null) return;

            // Subscribe only once
            component.eventTooltipShow -= OnTooltipShow;
            component.eventTooltipShow += OnTooltipShow;
            component.eventTooltipHide -= OnTooltipHide;
            component.eventTooltipHide += OnTooltipHide;
            component.eventTooltipTextChanged -= OnTooltipTextChanged;
            component.eventTooltipTextChanged += OnTooltipTextChanged;

            WrapTooltip(component);
        }

        /// <summary>Breaks long lines at word boundaries; existing line breaks are kept.</summary>
        internal static string Wrap(string text, int maxLineLength = LineLength)
        {
            if (string.IsNullOrEmpty(text)) return text;

            string[] paragraphs = text.Split('\n');

            // 1.10.0: balanced lines - one common width for the whole tooltip: the narrowest width that still needs
            // no more lines than the maximum width. All paragraphs form one even block instead of full lines with
            // a short rest (e.g. "... vehicles in" / "the Transport Line Overview ...") or paragraphs of
            // different widths.
            int lineCount = CountLines(paragraphs, maxLineLength);
            int width = maxLineLength;
            for (int w = 1; w < maxLineLength; w++)
            {
                if (CountLines(paragraphs, w) <= lineCount)
                {
                    width = w;
                    break;
                }
            }

            StringBuilder result = new StringBuilder();
            for (int l = 0; l < paragraphs.Length; l++)
            {
                if (l > 0) result.Append('\n');
                WrapParagraph(paragraphs[l], width, result);
            }

            return result.ToString();
        }

        private static int CountLines(string[] paragraphs, int width)
        {
            int count = 0;
            foreach (string paragraph in paragraphs)
            {
                count += WrapParagraph(paragraph, width, null);
            }

            return count;
        }

        /// <summary>Greedy word wrap of one paragraph; appends to <paramref name="result"/> if given, returns the line count.</summary>
        private static int WrapParagraph(string paragraph, int width, StringBuilder result)
        {
            int lines = 1;
            int lineLength = 0;
            foreach (string word in paragraph.Split(' '))
            {
                if (lineLength > 0 && lineLength + 1 + word.Length > width)
                {
                    result?.Append('\n');
                    lines++;
                    lineLength = 0;
                }
                else if (lineLength > 0)
                {
                    result?.Append(' ');
                    lineLength++;
                }

                result?.Append(word);
                lineLength += word.Length;
            }

            return lines;
        }

        private static void OnTooltipTextChanged(UIComponent component, string text) => WrapTooltip(component);

        private static void WrapTooltip(UIComponent component)
        {
            if (s_wrapping || string.IsNullOrEmpty(component.tooltip)) return;

            string wrapped = Wrap(component.tooltip);
            if (wrapped == component.tooltip) return;

            s_wrapping = true;
            try
            {
                component.tooltip = wrapped;
            }
            finally
            {
                s_wrapping = false;
            }
        }

        private static void OnTooltipShow(UIComponent component, UITooltipEventParameter p)
        {
            UIComponent box = p.tooltip;
            UIView view = component.GetUIView();
            if (box == null || view == null) return;

            Vector2 screen = view.GetScreenResolution();
            Vector3 element = component.absolutePosition;

            float y = element.y + component.height + Gap;                         // below
            if (y + box.height > screen.y) y = element.y - box.height - Gap;      // no room: above
            y = Mathf.Clamp(y, 0f, Mathf.Max(0f, screen.y - box.height));

            float x = Mathf.Clamp(element.x, 0f, Mathf.Max(0f, screen.x - box.width));

            box.absolutePosition = new Vector3(Mathf.Floor(x), Mathf.Floor(y));

            // 1.10.0: AVO's tooltips with several lines left-aligned (the game centres every line); the game's own
            // tooltips get their alignment back when ours is hidden
            if (box is UILabel label)
            {
                s_previousAlignment = label.textAlignment;
                label.textAlignment = UIHorizontalAlignment.Left;
                s_aligned = label;
            }
        }

        private static UILabel s_aligned;
        private static UIHorizontalAlignment s_previousAlignment;

        private static void OnTooltipHide(UIComponent component, UITooltipEventParameter p)
        {
            if (s_aligned == null) return;
            s_aligned.textAlignment = s_previousAlignment;
            s_aligned = null;
        }
    }
}
