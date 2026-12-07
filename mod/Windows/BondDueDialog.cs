using System; // Exception
using ColossalFramework.UI; // UIButton, UIComponent, UILabel, UIPanel, UIView
using FinanceOverhaul.Core; // BondDueView
using UnityEngine; // MonoBehaviour, RectOffset, Time, Vector2, Vector3

// Game classes used without a using (global namespace, Assembly-CSharp): SimulationManager

namespace FinanceOverhaul
{
    /// <summary>
    /// "A bond is due" (docs/features/bonds.md, Repayment): shown, with the game paused, when a
    /// bond reaches its end and repaying it would take the city into debt. Two choices: sell a
    /// new bond of the same amount to cover it (when the market allows), or pay it in full. ×
    /// pays in full. Answered through <see cref="BondDesk.SettleDue"/>; if several bonds are
    /// due, they are asked about one after the other.
    /// </summary>
    public class BondDueDialog : MonoBehaviour
    {
        private const string PanelName = "FinanceOverhaulBondDue";
        private const float Width = 480f;
        private const float Pad = 20f;

        private UIPanel panel;
        private int bondId;
        private float nextCheck;

        public static BondDueDialog Current { get; private set; }

        public bool IsShown
        {
            get { return panel != null && panel.isVisible; }
        }

        private void Awake()
        {
            Current = this;
        }

        private void Update()
        {
            if (panel != null || Time.unscaledTime < nextCheck)
            {
                return;
            }

            nextCheck = Time.unscaledTime + 0.5f;
            try
            {
                BondDueView view = BondDesk.DueNow;
                if (view != null)
                {
                    Build(view);
                }
            }
            catch (Exception ex)
            {
                ModLog.Warn("bond due: show failed: " + ex);
                nextCheck = Time.unscaledTime + 10f;
            }
        }

        /// <summary>The player's answer (also used by game UI tests).</summary>
        public void Choose(bool cover)
        {
            if (!BondDesk.SettleDue(bondId, cover) && cover)
            {
                return; // the market refused meanwhile: the question stays
            }

            Close();
        }

        private void Close()
        {
            if (panel != null)
            {
                Destroy(panel.gameObject);
                panel = null;
            }

            nextCheck = Time.unscaledTime + 0.3f; // the next bond that is due, if any
        }

        private void OnDestroy()
        {
            try
            {
                if (panel != null)
                {
                    Destroy(panel.gameObject);
                }
            }
            catch
            {
                // fail soft on unload
            }

            if (Current == this)
            {
                Current = null;
            }
        }

        private void Build(BondDueView v)
        {
            UIView view = UIView.GetAView();
            UIComponent stale = view.FindUIComponent(PanelName);
            if (stale != null)
            {
                Destroy(stale.gameObject);
            }

            bondId = v.BondId;
            SimulationManager.instance.SimulationPaused = true;
            panel = (UIPanel)view.AddUIComponent(typeof(UIPanel));
            panel.name = PanelName;
            panel.backgroundSprite = "GenericPanelWhite";
            panel.color = FoTheme.Dialog;
            panel.width = Width;

            UIPanel header = panel.AddUIComponent<UIPanel>();
            header.backgroundSprite = "GenericPanelWhite";
            header.color = FoTheme.Header;
            header.size = new Vector2(Width, 36f);
            header.relativePosition = Vector3.zero;
            FoText
                .Wrapped(header, v.Title, 1.1f, FoTheme.TextPrimary, Width - 60f)
                .relativePosition = new Vector3(12f, 8f);

            UIButton close = header.AddUIComponent<UIButton>();
            close.name = PanelName + "Close";
            close.size = new Vector2(30f, 30f);
            close.normalBgSprite = "buttonclose";
            close.hoveredBgSprite = "buttonclosehover";
            close.pressedBgSprite = "buttonclosepressed";
            close.relativePosition = new Vector3(Width - 34f, 3f);
            close.tooltip = v.CloseTip;
            close.eventClick += (c, p) => Choose(false);

            float y = 48f;
            float inner = Width - 2 * Pad;
            y = Place(FoText.Wrapped(panel, v.Lead, 0.875f, FoTheme.TextPrimary, inner), y, 8f);
            UILabel cash = FoText.Wrapped(panel, v.Cash, 0.8125f, FoTheme.TextLabel, inner);
            cash.name = PanelName + "Cash";
            y = Place(cash, y, 12f);
            y = Choice(y, "Cover", v.Cover, v.CoverHelp, 36f, true, v.CoverAllowed);
            y = Choice(y, "Pay", v.Pay, v.PayHelp, 26f, false, true);
            panel.height = y + 6f;
            FoWindow.CenterOnScreen(panel);
            panel.BringToFront();
            ModLog.Info(
                "bond due: shown for #" + v.BondId + (v.CoverAllowed ? "" : " (no cover offered)")
            );
        }

        private float Choice(
            float y,
            string name,
            string button,
            string help,
            float buttonHeight,
            bool cover,
            bool enabled
        )
        {
            float inner = Width - 2 * Pad;
            UIPanel card = panel.AddUIComponent<UIPanel>();
            card.backgroundSprite = "GenericPanelWhite";
            card.color = FoTheme.PanelAlt;
            card.width = inner;
            card.relativePosition = new Vector3(Pad, y);

            UIButton b = card.AddUIComponent<UIButton>();
            b.name = PanelName + name;
            b.text = button;
            b.textScale = cover ? 0.875f : 0.8125f;
            b.normalBgSprite = "ButtonMenu";
            b.hoveredBgSprite = "ButtonMenuHovered";
            b.pressedBgSprite = "ButtonMenuPressed";
            b.disabledBgSprite = "ButtonMenuDisabled";
            b.textColor = FoTheme.TextPrimary;
            b.disabledTextColor = FoTheme.TextMuted;
            b.autoSize = true;
            b.textPadding = new RectOffset(14, 14, cover ? 10 : 5, cover ? 8 : 4);
            b.autoSize = false;
            b.height = buttonHeight;
            b.relativePosition = new Vector3(12f, 10f);
            b.isEnabled = enabled;
            b.eventClick += (c, p) => Choose(cover);

            UILabel h = FoText.Wrapped(card, help, 0.75f, FoTheme.TextMuted, inner - 24f);
            h.name = PanelName + name + "Help";
            h.relativePosition = new Vector3(12f, 10f + buttonHeight + 6f);
            card.height = h.relativePosition.y + h.height + 10f;
            return y + card.height + 10f;
        }

        private float Place(UILabel l, float y, float gapAfter)
        {
            l.relativePosition = new Vector3(Pad, y);
            return y + l.height + gapAfter;
        }
    }
}
