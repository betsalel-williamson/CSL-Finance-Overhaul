using UnityEngine; // Color32, FilterMode, Mathf, Texture2D, TextureFormat

namespace FinanceOverhaul
{
    /// <summary>
    /// Small drawn marks for checklists and folding lists (Figma UI Map band 21): a tick box,
    /// met (a green box with a dark tick) or not (a muted outline), and a tree toggle, ▸ closed
    /// or ▾ open. The textures are made once and shared; a hot reload makes them again.
    /// </summary>
    internal static class FoCheck
    {
        public const int BoxSize = 11;
        public const int ToggleSize = 8;

        private static Texture2D met,
            notMet,
            closed,
            open;

        /// <summary>The tick box for a rule, met or not.</summary>
        public static Texture2D Box(bool isMet)
        {
            if (isMet)
            {
                return met != null ? met : (met = MakeBox(true));
            }

            return notMet != null ? notMet : (notMet = MakeBox(false));
        }

        /// <summary>The tree toggle: ▾ when open, ▸ when closed.</summary>
        public static Texture2D Toggle(bool isOpen)
        {
            if (isOpen)
            {
                return open != null ? open : (open = MakeToggle(true));
            }

            return closed != null ? closed : (closed = MakeToggle(false));
        }

        private static Texture2D MakeBox(bool isMet)
        {
            const int n = BoxSize * 2; // drawn at twice the size, shown at BoxSize
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            t.name = isMet ? "FinanceOverhaulCheckMet" : "FinanceOverhaulCheckNotMet";
            t.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    Color32 c;
                    if (isMet)
                    {
                        c = OnTick(x, n - 1 - y, n) ? FoTheme.Window : FoTheme.GamePositive;
                    }
                    else
                    {
                        bool edge = x < 2 || y < 2 || x >= n - 2 || y >= n - 2;
                        c = edge ? FoTheme.TextMuted : FoTheme.Clear;
                    }

                    t.SetPixel(x, y, c);
                }
            }

            t.Apply();
            return t;
        }

        // The tick: from (0.18, 0.5) down to (0.42, 0.74), then up to (0.82, 0.27) of the box,
        // in rows counted from the top; about three pixels thick at the doubled size.
        private static bool OnTick(int x, int y, int n)
        {
            float px = (x + 0.5f) / n,
                py = (y + 0.5f) / n;
            return Near(px, py, 0.18f, 0.5f, 0.42f, 0.74f)
                || Near(px, py, 0.42f, 0.74f, 0.82f, 0.27f);
        }

        private static bool Near(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax,
                dy = by - ay;
            float k = Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / (dx * dx + dy * dy));
            float cx = ax + k * dx - px,
                cy = ay + k * dy - py;
            return cx * cx + cy * cy <= 0.085f * 0.085f;
        }

        private static Texture2D MakeToggle(bool isOpen)
        {
            const int n = ToggleSize * 2;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            t.name = isOpen ? "FinanceOverhaulToggleOpen" : "FinanceOverhaulToggleClosed";
            t.filterMode = FilterMode.Bilinear;
            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    float px = (x + 0.5f) / n,
                        py = (n - 1 - y + 0.5f) / n; // from the top
                    // A chevron: ▸ points right, ▾ points down.
                    bool lit = isOpen
                        ? Near(px, py, 0.1f, 0.3f, 0.5f, 0.75f)
                            || Near(px, py, 0.5f, 0.75f, 0.9f, 0.3f)
                        : Near(px, py, 0.3f, 0.1f, 0.75f, 0.5f)
                            || Near(px, py, 0.75f, 0.5f, 0.3f, 0.9f);
                    t.SetPixel(x, y, lit ? FoTheme.Accent : FoTheme.Clear);
                }
            }

            t.Apply();
            return t;
        }
    }
}
