using System.Collections.Generic; // List

namespace FinanceOverhaul.Core
{
    /// <summary>
    /// Mod Options toggles — pure data, no Cities Options UI.
    /// </summary>
    public sealed class ModSettings
    {
        /// <summary>
        /// Feature flags (whether a feature exists at all) are dev-only: release builds hide them
        /// and use these values, so a player never meets a half-finished feature or gets stuck
        /// with a hidden flag switched off. Preferences (how a shipped feature looks or behaves)
        /// stay in Options in every build. See docs/features/ui-catalog.md.
        /// </summary>
        public void PinReleaseFlags()
        {
            // Shipped in 0.1 (confirmed with the player-facing owner, 2026-11-15): on.
            LimitBuyEnabled = true;
            StopLossEnabled = true;
            TakeProfitEnabled = true;
            TrailingStopEnabled = true;
            Monitor.Enabled = true;
            ShareChartsEnabled = true;
            IndexStockEnabled = true;
            CityBondsEnabled = true;

            // Shipped in 0.2 (confirmed with the player-facing owner, 2026-11-27): on. Local IPOs
            // is a preference since 2026-11-29 (players updating from 0.1.0 are asked), so the
            // player's choice stands.
            InvestmentListEnabled = true;

            // Dev only.
            DevTestStockEnabled = false;
        }

        /// <summary>
        /// The Index stock. Off by default in dev builds because it adds a mod-only investment to
        /// the save (docs/features/save-compatibility.md); release builds pin it on.
        /// Read when the investment collection loads, so toggle before loading a city.
        /// </summary>
        public bool IndexStockEnabled { get; set; }

        /// <summary>
        /// Live Stock Exchange ticker overlay. Visual only and save-neutral, so on by default.
        /// </summary>
        public bool LiveTickerEnabled { get; set; } = true;

        /// <summary>
        /// Dev builds only: lists "Test Stock (dev)" (TST) for game UI tests. Adds an
        /// investment to the save, so off by default and meant for a test save.
        /// </summary>
        public bool DevTestStockEnabled { get; set; }

        /// <summary>
        /// Temporary feature flag: the game's "Share value" charts (Invest dialog, Economy
        /// tooltip) drawn in the Stock Monitor style. UI only; off shows the vanilla chart.
        /// </summary>
        public bool ShareChartsEnabled { get; set; } = true;

        /// <summary>
        /// Feature flag: the city may sell bonds (Economy → Loans). Off by default in dev builds;
        /// release builds pin it on. It gates new issues only — bonds already sold keep paying, so turning
        /// it off never strands a debt.
        /// </summary>
        public bool CityBondsEnabled { get; set; }

        /// <summary>
        /// Local IPOs (businesses from the city go public): on for every player; a preference in
        /// Options, and the choice of the introduction shown once to players updating from 0.1.0.
        /// </summary>
        public bool LocalIposEnabled { get; set; } = true;

        /// <summary>
        /// The Local IPOs introduction was shown (or never needed: a new player). False only for
        /// a settings file written before 0.2.0, which has no such line.
        /// </summary>
        public bool LocalIposIntroduced { get; set; } = true;

        /// <summary>
        /// Options → "Detailed log (for bug reports)": release builds write only warnings and a
        /// few one-time lines unless this is on (dev builds always log in detail).
        /// </summary>
        public bool DetailedLog { get; set; }

        /// <summary>
        /// Options → "Show every Local IPOs value": the 29 values in their four groups. Off, the
        /// page shows the Local IPOs presets alone.
        /// </summary>
        public bool IpoShowAllValues { get; set; }

        /// <summary>
        /// Feature flag, off by default in dev builds (release builds pin it on): one sectioned list in place of Economy → Investments' two (design:
        /// investments-and-research.md). UI only and save-neutral; off gives the game's tab back.
        /// </summary>
        public bool InvestmentListEnabled { get; set; }

        /// <summary>
        /// Preference: the Investments list uses the Stock Monitor's sort, direction and ₡ / %
        /// pills instead of its own. On by default (one sort and one ₡ / % for both, the LED
        /// boards too); Options unlinks them.
        /// </summary>
        public bool InvestmentListSortSynced { get; set; } = true;

        /// <summary>The Investments list's own sort (when not synced with the Stock Monitor).</summary>
        public MonitorSort InvestmentListSort { get; set; } = MonitorSort.Change;

        /// <summary>The Investments list's own sort direction (the ▲/▼).</summary>
        public bool InvestmentListSortReversed { get; set; }

        /// <summary>The Investments list's own pills show the change in ₡ instead of %.</summary>
        public bool InvestmentListChangeAsCurrency { get; set; }

        /// <summary>The overview page the Investments tab's right-hand column last showed.</summary>
        public OverviewPage InvestmentOverviewPage { get; set; } = OverviewPage.Market;

        /// <summary>The days the overview's charts span (7 or 30).</summary>
        public int InvestmentOverviewDays { get; set; } = StockDetail.LongRange;

        /// <summary>The span the overview's heatmap colours by: 1 (today), 7 or 30 days.</summary>
        public int InvestmentHeatmapDays { get; set; } = HeatmapOverview.Today;

        /// <summary>
        /// Preference: show the IPO dialog when a local company is announced. The dialog's
        /// "Don't show this for future IPOs" checkbox is this same value, read the other way.
        /// </summary>
        public bool IpoDialogEnabled { get; set; } = true;

        /// <summary>
        /// Every Local IPOs value (Options: the player's groups and, in dev builds, the finer
        /// workings; <see cref="IpoTuning"/>). Saved as <c>ipo.*</c> lines, only where a value
        /// differs from its default.
        /// </summary>
        public IpoRules Ipo { get; set; } = new IpoRules();

        /// <summary>Local IPOs presets the player saved by name (<see cref="IpoPresets"/>).</summary>
        public List<IpoUserPreset> IpoUserPresets { get; set; } = new List<IpoUserPreset>();

        /// <summary>How the Stock Exchange LED ticker shows the change (visual only).</summary>
        public TickerDisplay TickerShows { get; set; } = TickerDisplay.FollowPills;

        /// <summary>
        /// Whether the Investments list's change pills show ₡ (points): the Stock Monitor's when
        /// the list follows it (Options), else the list's own.
        /// </summary>
        public bool PillsInCurrency
        {
            get
            {
                return InvestmentListSortSynced
                    ? Monitor.ChangeAsCurrency
                    : InvestmentListChangeAsCurrency;
            }
        }

        /// <summary>
        /// The style the ticker draws now: the chosen one, or with Follow the pills, % while the
        /// pills show % and price and ₡ change while they show points.
        /// </summary>
        public TickerDisplay TickerShowsNow()
        {
            if (TickerShows != TickerDisplay.FollowPills)
            {
                return TickerShows;
            }

            return PillsInCurrency ? TickerDisplay.PriceAndChange : TickerDisplay.ChangePercent;
        }

        /// <summary>LED board brightness (visual only); Bright by default for daylight.</summary>
        public LedBrightness TickerBrightness { get; set; } = LedBrightness.Bright;

        /// <summary>
        /// Keep the live LED boards while an info view (traffic, population…) is open. Off: they
        /// hide there and the facade shows the game's own info-view look, like the original.
        /// </summary>
        public bool TickerInInfoViews { get; set; } = true;

        /// <summary>Temporary feature flag: order and bond notices in Chirper (UI only, on).</summary>
        public bool NoticesEnabled { get; set; } = true;

        /// <summary>Also chirp every bond coupon (off: monthly per bond is chatty).</summary>
        public bool NoticesBondCoupons { get; set; }

        /// <summary>Whether the live boards draw now (the ticker on, and not hidden by an info view).</summary>
        public bool TickerShownNow(bool infoViewOpen)
        {
            return LiveTickerEnabled && (TickerInInfoViews || !infoViewOpen);
        }

        /// <summary>Stock Monitor flag and per-player window state (UI only, never in saves).</summary>
        public StockMonitorSettings Monitor { get; } = new StockMonitorSettings();

        // Automated orders, one temporary feature flag per order type (on by default; orders
        // live in the mod's own save data, so turning one off never touches holdings). Off:
        // its ticket tab is hidden and its open orders stay saved but are not checked.
        public bool LimitBuyEnabled { get; set; } = true;

        public bool StopLossEnabled { get; set; } = true;

        public bool TakeProfitEnabled { get; set; } = true;

        public bool TrailingStopEnabled { get; set; } = true;

        private int orderLifetimeDays = TradeOrder.DefaultLifetimeDays;

        /// <summary>How long new orders stay open, in game days (Options; default 90).</summary>
        public int OrderLifetimeDays
        {
            get { return orderLifetimeDays; }
            set { orderLifetimeDays = TradeOrder.ClampLifetime(value); }
        }

        public bool IsEnabled(OrderKind kind)
        {
            switch (kind)
            {
                case OrderKind.LimitBuy:
                    return LimitBuyEnabled;
                case OrderKind.StopLossSell:
                    return StopLossEnabled;
                case OrderKind.TakeProfitSell:
                    return TakeProfitEnabled;
                case OrderKind.TrailingStopSell:
                    return TrailingStopEnabled;
                default:
                    return false; // a kind this build doesn't know
            }
        }

        public void SetEnabled(OrderKind kind, bool enabled)
        {
            switch (kind)
            {
                case OrderKind.LimitBuy:
                    LimitBuyEnabled = enabled;
                    break;
                case OrderKind.StopLossSell:
                    StopLossEnabled = enabled;
                    break;
                case OrderKind.TakeProfitSell:
                    TakeProfitEnabled = enabled;
                    break;
                case OrderKind.TrailingStopSell:
                    TrailingStopEnabled = enabled;
                    break;
            }
        }

        /// <summary>Every order type, in ticket order, for the Options toggles.</summary>
        public static readonly OrderKind[] OrderKinds =
        {
            OrderKind.LimitBuy,
            OrderKind.StopLossSell,
            OrderKind.TakeProfitSell,
            OrderKind.TrailingStopSell,
        };
    }
}
