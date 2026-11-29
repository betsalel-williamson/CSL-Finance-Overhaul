using System; // DateTime
// ColossalFramework.UI: UIButton, UIComponent, UILabel, UIMouseEventParameter, UIPanel, UISprite,
//   UITextureSprite
using ColossalFramework.UI;
using FinanceOverhaul.Core; // CompanyPanelText, DialogSide, LocalCompany, StockMonitor, Strings
using UnityEngine; // Color32, Mathf, Texture2D, Vector2, Vector3

// Game classes used without a using (global namespace, Assembly-CSharp): EconomyManager,
//   Investment, InvestmentAI, InvestmentInfo, SimulationManager, ToolsModifierControl

namespace FinanceOverhaul
{
    /// <summary>
    /// The listing section a listed company's info panel shows (Figma UI Map band 19, designs
    /// B and C): the coin, symbol and badge, the price with its change and sparkline (or the
    /// offering note in the first week), the city's stake with its bar, and Buy, Sell and Show
    /// in Investments; a click anywhere else on it opens the Invest dialog. The host panel says
    /// where it goes; every control is named
    /// <c>prefix + part</c> ("…Badge", "…Stake") so game UI tests find it.
    /// </summary>
    public sealed class ListingSection
    {
        private const float BarHeight = 4f;
        private const int SparkW = 84,
            SparkH = 24,
            SparkScale = 2;

        private static readonly Color32 Gold = FoTheme.OfferGold;
        private static readonly Color32 GoldHover = FoTheme.OfferGoldHover;
        private static readonly Color32 GoldText = FoTheme.OfferGoldText;
        private static readonly Color32 White = FoTheme.TextPrimary;
        private static readonly Color32 Muted = FoTheme.TextMuted;
        private static readonly Color32 Note = FoTheme.TickerSymbol;

        private readonly UIPanel section;
        private UISprite sectionCoin;
        private UILabel symbol;
        private UILabel badge;
        private UILabel line;
        private UILabel price;
        private UILabel note;
        private UILabel change;
        private UITextureSprite spark;
        private Texture2D sparkTexture;
        private UILabel stake;
        private UILabel gain;
        private UIPanel barFill;
        private UIButton buy;
        private UIButton sell;
        private UIButton again;
        private UIButton show;

        private int shownCompany = -1;
        private int slot;
        private string shown;

        /// <summary>Adds the section to <paramref name="parent"/>, hidden, named <c>prefix + "Listing"</c>.</summary>
        public ListingSection(UIComponent parent, string prefix, float width)
        {
            // A click anywhere on the stock (not on its own buttons) opens the Invest dialog,
            // with its chart, stats and orders; it lights up under the mouse to say so. The
            // game sends a quick second click as a double click: that opens it too.
            section = FoRow.Add(
                parent,
                prefix + "Listing",
                new Vector2(width, CompanyPanelText.SectionHeight),
                Vector3.zero,
                OnSectionClick
            );
            section.isVisible = false;
            section.eventDoubleClick += (c, p) => OnSectionClick(p);
            Build(prefix);
        }

        private void OnSectionClick(UIMouseEventParameter p)
        {
            if (p.source is UIButton)
            {
                return; // Buy, Sell and Show in Investments do their own thing
            }

            // On Buy; a dialog with nothing left to buy turns to Sell (OrderTicket).
            Trade(DialogSide.Buy);
        }

        /// <summary>The section itself, for the host to place.</summary>
        public UIPanel Panel
        {
            get { return section; }
        }

        /// <summary>Shown for this company, listed in that investment slot; refills on change only.</summary>
        public void Show(LocalCompany company, int listedSlot)
        {
            section.isVisible = true;
            if (listedSlot != slot)
            {
                shown = null;
            }

            slot = listedSlot;
            Fill(company);
        }

        public void Hide()
        {
            section.isVisible = false;
            shownCompany = -1;
            shown = null;
        }

        /// <summary>Removes the section and its texture (unload, hot reload).</summary>
        public void Destroy()
        {
            if (section != null)
            {
                UnityEngine.Object.Destroy(section.gameObject);
            }

            if (sparkTexture != null)
            {
                UnityEngine.Object.Destroy(sparkTexture);
            }
        }

        private void Fill(LocalCompany company)
        {
            int today = OrderDesk.Today;
            Investment[] buffer = EconomyManager.instance.m_investments.m_buffer;
            InvestmentInfo info = buffer[slot].Info;
            InvestmentAI ai = info == null ? null : info.m_investmentAI;
            if (ai == null)
            {
                return;
            }

            uint owned = ai.OwnedCount(ref buffer[slot]);
            long spent = buffer[slot].m_playerSpentMoney;
            long worth = owned == 0 ? 0 : ai.CalculatePrice(ref buffer[slot], owned);
            float rate = ai.CalculateChangeRate((byte)slot, ref buffer[slot], 5);
            string signature =
                company.Id
                + "|"
                + company.FirstTradingDay
                + "|"
                + today
                + "|"
                + company.PriceCents
                + "|"
                + owned
                + "|"
                + spent
                + "|"
                + worth
                + "|"
                + rate.ToString("0.##")
                + "|"
                + Strings.Language;
            if (signature == shown)
            {
                return;
            }

            shown = signature;
            if (shownCompany != company.Id)
            {
                shownCompany = company.Id;
                ai.SetSpriteName(sectionCoin);
            }

            bool offering = CompanyPanelText.Offering(company, today);
            DateTime now = SimulationManager.instance.m_currentGameTime;
            string firstDay = now.AddDays(company.FirstTradingDay - today).ToString("dd/MM/yyyy");
            string listed = now.AddDays(company.AnnouncedDay - today).ToString("dd/MM/yyyy");
            float width = section.width;

            symbol.text = StockSymbols.For(info);
            badge.text = CompanyPanelText.Badge(company, today);
            badge.color = offering ? Gold : (Color32)FoTheme.TickerGain;
            badge.relativePosition = new Vector3(
                symbol.relativePosition.x + symbol.width + 8f,
                10f
            );

            price.text = CompanyPanelText.Price(company);
            price.relativePosition = new Vector3(width - 8f - price.width, 6f);
            string offeringNote = CompanyPanelText.OfferingNote(company, today);
            note.isVisible = offeringNote != null;
            change.isVisible = offeringNote == null;
            spark.isVisible = offeringNote == null;
            if (offeringNote != null)
            {
                note.text = offeringNote;
                note.relativePosition = new Vector3(width - 8f - note.width, 28f);
            }
            else
            {
                Color32 colour = FoTheme.Change(StockMonitor.ChangeColour(rate));
                change.text = StockMonitor.ChangeText(rate);
                change.color = colour;
                var history = new float[Investment.kPastValueCount];
                buffer[slot].FillGraphValues(history);
                history = CompanyListing.ChartDays(ai, history);
                FoSparkline.Draw(sparkTexture, history, colour, SparkScale + 1);
            }

            // The line under the symbol ends before whatever stands at the right of its row.
            float lineEnd =
                offeringNote != null ? note.relativePosition.x : spark.relativePosition.x;
            // Too long for the row even scaled down: the kind goes (the panel names it).
            const float lineHeight = 14f;
            float lineWidth = lineEnd - 10f - 52f;
            if (
                FoText.Fit(
                    line,
                    CompanyPanelText.Line(company, today, firstDay, listed),
                    0.7f,
                    0.5f,
                    lineWidth,
                    lineHeight
                ) > lineHeight
            )
            {
                FoText.Fit(
                    line,
                    CompanyPanelText.ShortLine(company, today, firstDay, listed),
                    0.7f,
                    0.5f,
                    lineWidth,
                    lineHeight
                );
            }

            string gained = CompanyPanelText.Gain(owned, spent, worth);
            FoText.Fit(
                stake,
                CompanyPanelText.Stake(company, CompanyDesk.Current, today, owned, spent),
                0.75f,
                0.6f,
                width - 16f - (gained == null ? 0f : 90f),
                15f
            );
            gain.isVisible = gained != null;
            if (gained != null)
            {
                int sign = CompanyPanelText.GainSign(spent, worth);
                gain.text = gained;
                gain.textColor = FoTheme.Trend(sign, FoTheme.GameValue);
                gain.relativePosition = new Vector3(width - 8f - gain.width, 54f);
            }

            barFill.width = Mathf.Max(0f, (width - 16f) * CompanyPanelText.StakeFraction(owned));
            barFill.isVisible = owned > 0;

            // Offering, none held yet: one wide gold Buy. Otherwise Buy and Sell at the same size
            // (gold while offering), so a city that bought in can always get back to the dialog.
            buy.text = CompanyPanelText.Buy(company, today, owned);
            bool wide = CompanyPanelText.WideBuy(company, today, owned);
            buy.width = wide ? 200f : 96f;
            // Gold needs the game's white button art: its dark menu button turns gold to mud.
            string art = offering ? "ButtonWhite" : "ButtonMenu";
            buy.normalBgSprite = art;
            buy.hoveredBgSprite = offering ? art : "ButtonMenuHovered";
            buy.pressedBgSprite = offering ? art : "ButtonMenuPressed";
            buy.disabledBgSprite = offering ? art : "ButtonMenuDisabled";
            buy.focusedBgSprite = art;
            buy.hoveredColor = offering ? GoldHover : FoTheme.Untinted;
            buy.pressedColor = offering ? Gold : FoTheme.Untinted;
            buy.focusedColor = offering ? Gold : FoTheme.Untinted;
            buy.color = offering ? Gold : FoTheme.Untinted;
            buy.textColor = offering ? GoldText : White;
            buy.hoveredTextColor = buy.textColor;
            buy.pressedTextColor = buy.textColor;
            buy.focusedTextColor = buy.textColor;
            buy.isEnabled = ai.AvailableForBuyingCount(ref buffer[slot]) > 0;
            sell.isVisible = !wide;
            sell.isEnabled = owned > 0;
            sell.relativePosition = new Vector3(8f + 96f + 6f, 88f);

            // Offering window: "Show the offering" reopens the IPO dialog (decided 2026-11-29).
            // The row then holds three or four buttons, so the right two are smaller and Buy
            // (and Sell) share what is left.
            again.isVisible = offering;
            // Short words in the crowded row; the whole action in the tooltip.
            float scale = offering ? 0.75f : 0.8f;
            show.text = offering
                ? CompanyPanelText.ShowInInvestmentsShort
                : CompanyPanelText.ShowInInvestments;
            show.tooltip = offering ? CompanyPanelText.ShowInInvestments : string.Empty;
            show.textScale = scale;
            show.width = offering ? 110f : 160f;
            show.relativePosition = new Vector3(width - 8f - show.width, 88f);
            if (offering)
            {
                again.width = 96f;
                again.textScale = scale;
                again.relativePosition = new Vector3(
                    show.relativePosition.x - 6f - again.width,
                    88f
                );
                float left = again.relativePosition.x - 6f - 8f;
                buy.textScale = scale;
                sell.textScale = scale;
                buy.width = wide ? left : (left - 6f) / 2f;
                sell.width = buy.width;
                sell.relativePosition = new Vector3(8f + buy.width + 6f, 88f);
            }
            else
            {
                buy.textScale = 0.8f;
                sell.textScale = 0.8f;
                sell.width = 96f;
            }
        }

        private void Build(string prefix)
        {
            float w = section.width;

            sectionCoin = section.AddUIComponent<UISprite>();
            sectionCoin.name = prefix + "ListingCoin";
            sectionCoin.size = new Vector2(40f, 40f);
            sectionCoin.relativePosition = new Vector3(6f, 5f);

            symbol = FoText.Label(section, prefix + "Symbol", "", 1.0f, White);
            symbol.relativePosition = new Vector3(52f, 6f);
            badge = FoPill.AddBadge(section, 0.6f, GoldText, Gold);
            badge.name = prefix + "Badge";
            badge.useDropShadow = false;
            line = FoText.Label(section, prefix + "Line", "", 0.7f, Muted);
            line.relativePosition = new Vector3(52f, 28f);

            price = FoText.Label(section, prefix + "Price", "", 1.0f, FoTheme.GameValue);
            note = FoText.Label(section, prefix + "Note", "", 0.7f, Note);
            change = FoPill.AddValue(section, new Vector2(62f, 16f), 0.7f, FoTheme.Header);
            change.name = prefix + "Change";
            change.relativePosition = new Vector3(w - 8f - 62f, 27f);

            sparkTexture = FoTexture.Canvas(SparkW * SparkScale, SparkH * SparkScale);
            spark = section.AddUIComponent<UITextureSprite>();
            spark.name = prefix + "Spark";
            spark.texture = sparkTexture;
            spark.size = new Vector2(SparkW, SparkH);
            spark.relativePosition = new Vector3(w - 8f - 62f - 70f - SparkW, 10f);

            stake = FoText.Label(section, prefix + "Stake", "", 0.75f, White);
            stake.relativePosition = new Vector3(8f, 54f);
            gain = FoText.Label(section, prefix + "Gain", "", 0.75f, FoTheme.GamePositive);

            UIPanel track = section.AddUIComponent<UIPanel>();
            track.backgroundSprite = "EmptySprite";
            track.color = FoTheme.BarTrack;
            track.size = new Vector2(w - 16f, BarHeight);
            track.relativePosition = new Vector3(8f, 74f);
            barFill = section.AddUIComponent<UIPanel>();
            barFill.name = prefix + "StakeBar";
            barFill.backgroundSprite = "EmptySprite";
            barFill.color = Gold;
            barFill.size = new Vector2(0f, BarHeight);
            barFill.relativePosition = new Vector3(8f, 74f);

            buy = FoButton.Add(section, prefix + "Buy", "", new Vector2(96f, 30f), 0.8f);
            buy.relativePosition = new Vector3(8f, 88f);
            buy.eventClick += (c, p) => Trade(DialogSide.Buy);
            sell = FoButton.Add(
                section,
                prefix + "Sell",
                CompanyPanelText.Sell,
                new Vector2(96f, 30f),
                0.8f
            );
            sell.eventClick += (c, p) => Trade(DialogSide.Sell);
            again = FoButton.Add(
                section,
                prefix + "ShowOffering",
                CompanyPanelText.ShowOfferingShort,
                new Vector2(96f, 30f),
                0.75f
            );
            again.tooltip = CompanyPanelText.ShowOffering;
            again.isVisible = false;
            again.eventClick += (c, p) =>
            {
                if (shownCompany >= 0)
                {
                    IpoDialog.Reopen(shownCompany);
                }
            };
            show = FoButton.Add(
                section,
                prefix + "Show",
                CompanyPanelText.ShowInInvestments,
                new Vector2(160f, 30f),
                0.8f
            );
            show.relativePosition = new Vector3(w - 8f - 160f, 88f);
            show.eventClick += (c, p) =>
                ToolsModifierControl.mainToolbar.ShowEconomyPanel(
                    GameInternals.Economy.TabIndex(GameInternals.Economy.InvestmentTab)
                );
        }

        private void Trade(DialogSide side)
        {
            if (slot > 0)
            {
                TradeDialog.Show(slot, side);
            }
        }
    }
}
