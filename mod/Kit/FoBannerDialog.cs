using System; // Action
// ColossalFramework.UI: UIButton, UIComponent, UIHorizontalAlignment, UILabel, UIPanel,
//   UISlicedSprite, UISprite, UIView
using ColossalFramework.UI;
using UnityEngine; // Color32, Mathf, RectOffset, Vector2, Vector3

namespace FinanceOverhaul
{
    /// <summary>
    /// The frame of the game's own celebration dialogs (a park levelling up, the end of an
    /// academic year), for the mod's full-screen dialogs (Figma UI Map bands 16 and 22): the
    /// game's panel sprite, a coloured banner with a large headline and a line under it, a
    /// close button, a dark body, wrapped text, a card, and the game's big buttons centred two
    /// to a row. Knows no feature: the caller writes the words and wires the buttons.
    /// </summary>
    internal sealed class FoBannerDialog
    {
        public const float Pad = 20f;
        private const float BannerMin = 96f;
        private const float Icon = 64f;

        public readonly UIPanel Panel;
        private readonly UISlicedSprite body;
        private readonly float width;
        private readonly float bannerHeight;

        /// <summary>Where the next piece goes, from the panel's top.</summary>
        public float Y;

        private FoBannerDialog(UIPanel panel, UISlicedSprite body, float width, float bannerHeight)
        {
            Panel = panel;
            this.body = body;
            this.width = width;
            this.bannerHeight = bannerHeight;
            Y = 3f + bannerHeight + 16f;
        }

        /// <summary>The width text and cards take inside the padding.</summary>
        public float Inner
        {
            get { return width - 2f * Pad; }
        }

        /// <summary>
        /// A new dialog named <paramref name="name"/> (an old one of that name is removed):
        /// the banner in <paramref name="banner"/>, the headline and its line centred, with
        /// <paramref name="sideSprite"/> (a game sprite, or null) either side.
        /// </summary>
        public static FoBannerDialog Open(
            string name,
            float width,
            Color32 banner,
            string headline,
            string subtitle,
            string sideSprite,
            string closeTip,
            Action onClose
        )
        {
            UIView view = UIView.GetAView();
            UIComponent stale = view.FindUIComponent(name);
            if (stale != null)
            {
                UnityEngine.Object.Destroy(stale.gameObject);
            }

            var panel = (UIPanel)view.AddUIComponent(typeof(UIPanel));
            panel.name = name;
            panel.backgroundSprite = FoTheme.GameLoanCardSprite;
            panel.width = width;

            UIPanel top = panel.AddUIComponent<UIPanel>();
            top.name = name + "Banner";
            top.backgroundSprite = FoTheme.GameLoanCardSprite;
            top.color = banner;
            top.size = new Vector2(width - 6f, BannerMin);
            top.relativePosition = new Vector3(3f, 3f);
            top.clipChildren = true;
            float textLeft = 22f;
            if (sideSprite != null)
            {
                foreach (float x in new[] { 22f, width - 6f - 22f - Icon })
                {
                    UISprite s = top.AddUIComponent<UISprite>();
                    s.spriteName = sideSprite;
                    s.size = new Vector2(Icon, Icon);
                    s.relativePosition = new Vector3(x, (BannerMin - Icon) / 2f);
                }

                textLeft = 22f + Icon + 10f;
            }

            float textWidth = width - 6f - 2f * textLeft;
            UILabel head = Wrapped(top, headline, 2f, FoTheme.TextPrimary, textWidth);
            head.name = name + "Headline";
            head.textAlignment = UIHorizontalAlignment.Center;
            head.relativePosition = new Vector3(textLeft, 12f);
            UILabel sub = Wrapped(top, subtitle, 1.125f, FoTheme.TextPrimary, textWidth);
            sub.name = name + "Subtitle";
            sub.textAlignment = UIHorizontalAlignment.Center;
            sub.relativePosition = new Vector3(textLeft, 12f + head.height + 2f);
            float height = Mathf.Max(BannerMin, sub.relativePosition.y + sub.height + 12f);
            top.height = height;
            foreach (UISprite s in top.GetComponentsInChildren<UISprite>())
            {
                s.relativePosition = new Vector3(s.relativePosition.x, (height - s.height) / 2f);
            }

            UISlicedSprite back = panel.AddUIComponent<UISlicedSprite>();
            back.spriteName = "UnlockingPanel"; // not shown: a game sprite name
            back.color = FoTheme.GameDialogBody;
            back.relativePosition = new Vector3(3f, 3f + height);

            UIButton close = panel.AddUIComponent<UIButton>();
            close.name = name + "Close";
            close.size = new Vector2(32f, 32f);
            close.normalBgSprite = "buttonclose"; // not shown: a game sprite name
            close.hoveredBgSprite = "buttonclosehover"; // not shown: a game sprite name
            close.pressedBgSprite = "buttonclosepressed"; // not shown: a game sprite name
            close.relativePosition = new Vector3(width - 34f, 2f);
            close.tooltip = closeTip;
            close.eventClick += (c, p) => onClose();
            return new FoBannerDialog(panel, back, width, height);
        }

        /// <summary>Wrapped text across the body, then a gap.</summary>
        public UILabel Text(string name, string text, float scale, Color32 colour, float gapAfter)
        {
            return TextAt(name, text, scale, colour, Pad, Inner, gapAfter);
        }

        /// <summary>Wrapped text at <paramref name="x"/>, <paramref name="w"/> wide, then a gap.</summary>
        public UILabel TextAt(
            string name,
            string text,
            float scale,
            Color32 colour,
            float x,
            float w,
            float gapAfter
        )
        {
            UILabel l = Wrapped(Panel, text, scale, colour, w);
            l.name = name;
            l.relativePosition = new Vector3(x, Y);
            Y += l.height + gapAfter;
            return l;
        }

        /// <summary>A dark card across the body holding one wrapped line (where something is).</summary>
        public UIPanel Card(string name, string text, Color32 colour)
        {
            UIPanel card = Panel.AddUIComponent<UIPanel>();
            card.name = name;
            card.backgroundSprite = "GenericPanelWhite"; // not shown: a game sprite name
            card.color = FoTheme.PanelAlt;
            card.width = Inner;
            card.relativePosition = new Vector3(Pad, Y);
            UILabel l = Wrapped(card, text, 0.875f, colour, Inner - 24f);
            l.name = name + "Text";
            l.relativePosition = new Vector3(12f, 10f);
            card.height = l.relativePosition.y + l.height + 10f;
            Y += card.height + 12f;
            return card;
        }

        /// <summary>
        /// The game's big buttons, centred in one row at one width (the widest, at least 201),
        /// each running its action.
        /// </summary>
        public UIButton[] Buttons(string[] names, string[] texts, Action[] actions)
        {
            var row = new UIButton[names.Length];
            float w = 201f;
            for (int i = 0; i < row.Length; i++)
            {
                row[i] = BigButton(Panel, names[i], texts[i]);
                w = Mathf.Max(w, row[i].width);
            }

            float gap = 12f;
            w = Mathf.Min(w, (width - 2f * Pad - gap * (row.Length - 1)) / row.Length);
            float left = (width - (row.Length * w + (row.Length - 1) * gap)) / 2f;
            for (int i = 0; i < row.Length; i++)
            {
                Action act = actions[i];
                row[i].width = w;
                row[i].relativePosition = new Vector3(left + i * (w + gap), Y);
                row[i].eventClick += (c, p) => act();
            }

            Y += row[0].height + 12f;
            return row;
        }

        /// <summary>The game's big dialog button (its OK on its own dialogs), sized to its text.</summary>
        public static UIButton BigButton(UIComponent parent, string name, string text)
        {
            UIButton b = parent.AddUIComponent<UIButton>();
            b.name = name;
            b.text = text;
            b.textScale = 0.875f;
            b.normalBgSprite = "ButtonMenu"; // not shown: a game sprite name
            b.hoveredBgSprite = "ButtonMenuHovered"; // not shown: a game sprite name
            b.pressedBgSprite = "ButtonMenuPressed"; // not shown: a game sprite name
            b.textColor = FoTheme.GameText;
            b.autoSize = true;
            b.textPadding = new RectOffset(14, 14, 14, 12);
            b.autoSize = false;
            b.height = 47f;
            return b;
        }

        /// <summary>Sizes the body to what was added, centres the dialog and brings it forward.</summary>
        public void Finish(float bottomGap)
        {
            Panel.height = Y + bottomGap;
            body.size = new Vector2(width - 6f, Panel.height - bannerHeight - 6f);
            FoWindow.CenterOnScreen(Panel);
            Panel.BringToFront();
        }

        private static UILabel Wrapped(
            UIComponent parent,
            string text,
            float scale,
            Color32 colour,
            float w
        )
        {
            UILabel l = parent.AddUIComponent<UILabel>();
            l.textScale = scale;
            l.textColor = colour;
            l.wordWrap = true;
            l.autoSize = false;
            l.autoHeight = true;
            l.width = w;
            l.text = text;
            return l;
        }
    }
}
