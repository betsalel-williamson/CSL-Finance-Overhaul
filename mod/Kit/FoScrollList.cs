using System; // Action
using System.Collections; // IEnumerator
// ColossalFramework.UI: LayoutDirection, UIComponent, UIOrientation, UIScrollablePanel,
//   UIScrollbar, UITextureSprite
using ColossalFramework.UI;
using FinanceOverhaul.Core; // ScrollFade
using UnityEngine; // Color32, Mathf, RectOffset, Texture2D, Vector2, Vector3

namespace FinanceOverhaul
{
    /// <summary>
    /// The scrolling list every surface uses (Figma band 12, the scrolling-list rule): it scrolls
    /// with the mouse wheel and a scrollbar shown only while there is more than fits
    /// (<see cref="FoScrollbar"/>), its rows fade at an edge with more past it
    /// (<see cref="FoScrollFade"/>), and it keeps its place when its rows are drawn again
    /// (<see cref="Rebuild"/>). Knows no feature: the caller adds the rows.
    /// </summary>
    internal sealed class FoScrollList
    {
        /// <summary>The list itself: add the rows to this.</summary>
        public UIScrollablePanel Panel { get; private set; }

        /// <summary>Its scrollbar; null when made without one.</summary>
        public UIScrollbar Bar { get; private set; }

        // Band fades (see Bands): the list's edges covered by the colour behind it.
        private UITextureSprite bandTop,
            bandBottom;

        private FoScrollList() { }

        /// <summary>
        /// A list at <paramref name="at"/> in <paramref name="parent"/>, <paramref name="size"/>
        /// including the scrollbar's strip on its right when <paramref name="scrollbar"/> is on
        /// (named <c>name + "Scrollbar"</c>). <paramref name="rowGap"/> at or above zero stacks
        /// the rows with that gap; below zero the caller places them.
        /// </summary>
        public static FoScrollList Add(
            UIComponent parent,
            string name,
            Vector3 at,
            Vector2 size,
            float rowGap,
            bool scrollbar
        )
        {
            var l = new FoScrollList();
            UIScrollablePanel list = parent.AddUIComponent<UIScrollablePanel>();
            l.Panel = list;
            list.name = name;
            list.relativePosition = at;
            float width = scrollbar ? size.x - FoScrollbar.Width - 4f : size.x;
            list.size = new Vector2(width, size.y);
            list.clipChildren = true;
            list.autoLayout = rowGap >= 0f;
            if (list.autoLayout)
            {
                list.autoLayoutDirection = LayoutDirection.Vertical;
                list.autoLayoutPadding = new RectOffset(0, 0, 0, Mathf.RoundToInt(rowGap));
            }

            list.scrollWheelDirection = UIOrientation.Vertical;
            // The game's scrolling list only takes the mouse wheel with this on; without it the
            // wheel passes on to whatever scrolls behind.
            list.builtinKeyNavigation = true;
            list.eventScrollPositionChanged += (c, p) => l.Fade();
            if (scrollbar)
            {
                l.Bar = FoScrollbar.Add(
                    parent,
                    name + "Scrollbar",
                    new Vector3(at.x + size.x - FoScrollbar.Width, at.y),
                    size.y
                );
                list.verticalScrollbar = l.Bar;
            }

            return l;
        }

        /// <summary>
        /// Draws the rows again and keeps the list where the player left it:
        /// <paramref name="fill"/> removes and adds the rows. See <see cref="Keep"/>.
        /// </summary>
        public void Rebuild(Action fill)
        {
            Keep(Panel, fill, Fade);
        }

        /// <summary>How far one notch of the mouse wheel moves the list.</summary>
        public FoScrollList Wheel(int amount)
        {
            Panel.scrollWheelAmount = amount;
            return this;
        }

        /// <summary>The edge fades for the rows as they sit now (after rows changed size or place).</summary>
        public void Fade()
        {
            if (bandTop == null)
            {
                FoScrollFade.Rows(Panel);
                return;
            }

            float top,
                bottom;
            ScrollFade.Alphas(
                Panel.scrollPosition.y,
                Panel.height,
                Panel.CalculateViewSize().y,
                ScrollFade.DefaultLength,
                out top,
                out bottom
            );
            bandTop.opacity = top;
            bandBottom.opacity = bottom;
            bandTop.BringToFront();
            bandBottom.BringToFront();
        }

        /// <summary>
        /// For rows too tall to fade whole (cards) on a plain background: instead of the rows,
        /// a band of <paramref name="behind"/> (the colour behind the list) covers each edge
        /// with more past it. Named <c>name + "FadeTop"</c> and <c>"FadeBottom"</c>. The owner
        /// calls <see cref="Dispose"/> when it goes: the bands' textures are not the game's.
        /// </summary>
        public FoScrollList Bands(Color32 behind)
        {
            if (bandTop == null)
            {
                bandTop = Band(behind, true);
                bandBottom = Band(behind, false);
                Fade();
            }

            return this;
        }

        /// <summary>Frees the band textures (the components go with their parent).</summary>
        public void Dispose()
        {
            foreach (UITextureSprite band in new[] { bandTop, bandBottom })
            {
                if (band != null && band.texture != null)
                {
                    UnityEngine.Object.Destroy(band.texture);
                }
            }

            bandTop = null;
            bandBottom = null;
        }

        private UITextureSprite Band(Color32 behind, bool top)
        {
            const int h = 32;
            Texture2D t = FoTexture.Canvas(1, h);
            for (int y = 0; y < h; y++)
            {
                float f = y / (float)(h - 1); // 0 = bottom row of the texture
                float a = top ? f : 1f - f;
                a = a * a * (3f - 2f * a); // smoothstep: a soft feather
                t.SetPixel(0, y, new Color32(behind.r, behind.g, behind.b, (byte)(255 * a)));
            }

            t.Apply();
            UITextureSprite s = Panel.parent.AddUIComponent<UITextureSprite>();
            s.name = Panel.name + (top ? "FadeTop" : "FadeBottom"); // not shown: control names
            s.texture = t;
            s.size = new Vector2(Panel.width, ScrollFade.DefaultLength);
            s.relativePosition = new Vector3(
                Panel.relativePosition.x,
                Panel.relativePosition.y + (top ? 0f : Panel.height - ScrollFade.DefaultLength)
            );
            s.isInteractive = false;
            s.opacity = 0f;
            return s;
        }

        /// <summary>Back to the first row (a list showing something else now).</summary>
        public void ToTop()
        {
            Panel.scrollPosition = Vector2.zero;
            Fade();
        }

        /// <summary>
        /// Runs <paramref name="change"/> (rows removed and added) on any scrolling list and puts
        /// its position back: removing rows shortens the list, the list then clamps a position
        /// near the end to the top, and the rows that come back in the same pass would start
        /// from there. A list that really got shorter stops at its new end. For a list that is not a
        /// <see cref="FoScrollList"/> (the game's own): its rows are not faded.
        /// </summary>
        public static void Keep(UIScrollablePanel list, Action change)
        {
            Keep(list, change, null);
        }

        private static void Keep(UIScrollablePanel list, Action change, Action fade)
        {
            if (list == null)
            {
                change();
                return;
            }

            Vector2 before = list.scrollPosition;
            try
            {
                change();
            }
            finally
            {
                if (list.scrollPosition != before)
                {
                    list.scrollPosition = before;
                }

                if (fade != null)
                {
                    fade();
                }

                // Rows that stack themselves are placed on the list's next update: until then the
                // list is as long as it was empty, and the position above was cut short.
                if (list.autoLayout && before.y > 0f && list.gameObject.activeInHierarchy)
                {
                    list.StartCoroutine(Later(list, before, fade));
                }
            }
        }

        private static IEnumerator Later(UIScrollablePanel list, Vector2 position, Action fade)
        {
            yield return null;
            if (list != null && list.scrollPosition != position)
            {
                list.scrollPosition = position;
            }

            if (fade != null && list != null)
            {
                fade();
            }
        }
    }
}
