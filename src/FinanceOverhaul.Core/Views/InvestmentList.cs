using System; // Math
using System.Collections.Generic; // ICollection, IEnumerable, IList, List
using System.Globalization; // CultureInfo

namespace FinanceOverhaul.Core
{
    /// <summary>Which stocks Economy → Investments lists (the filter tabs).</summary>
    public enum InvestmentFilter
    {
        All,

        /// <summary>Stocks the city holds.</summary>
        Owned,

        /// <summary>Stocks with an open order (buy limit, sell limit, stop-loss).</summary>
        Orders,

        /// <summary>Local companies (Local IPOs), held or not.</summary>
        Local,

        /// <summary>Stocks whose requirement is not met yet.</summary>
        Locked,
    }

    /// <summary>The sections the Group button splits the list into, in the order shown.</summary>
    public enum InvestmentSection
    {
        Portfolio,
        Local,

        /// <summary>The game's own stocks the city can buy (ungrouped: every stock).</summary>
        Other,

        /// <summary>Stocks whose requirement is not met yet.</summary>
        Locked,

        /// <summary>The kinds of business that can go public next (All and Local, Local IPOs on).</summary>
        Coming,
    }

    /// <summary>What a line of the list is.</summary>
    public enum InvestmentRowKind
    {
        /// <summary>A section heading (only with Group on).</summary>
        Heading,
        Stock,

        /// <summary>An open order, tucked under its stock.</summary>
        Order,

        /// <summary>A kind of business on its way to the exchange: where it stands, with its bar.</summary>
        IpoCard,

        /// <summary>The local board's rules under the cards: listings, per tile, per year.</summary>
        IpoFooter,
    }

    /// <summary>One line of the list: a section heading, a stock, or an open order under it.</summary>
    public sealed class InvestmentRow
    {
        public InvestmentRowKind Kind;
        public InvestmentSection Section;

        /// <summary>The stock (an order's stock too); null for a heading.</summary>
        public MonitorQuote Stock;

        /// <summary>An order line's order.</summary>
        public TradeOrder Order;

        /// <summary>A heading's stock count.</summary>
        public int Count;

        /// <summary>An IPO card's kind of business and where it stands.</summary>
        public KindStatus Ipo;

        /// <summary>An IPO card is open: its checklist shows (the tree toggle).</summary>
        public bool Open;

        /// <summary>An IPO card's checklist (its rules, met or not).</summary>
        public List<CheckItem> Checks;

        /// <summary>An IPO card's listing note (empty: none), under an open checklist.</summary>
        public string Note = string.Empty;

        /// <summary>
        /// An open order of this stock is the next line: the two are drawn as one card, with no
        /// gap between them.
        /// </summary>
        public bool JoinsNext;

        public bool IsHeading
        {
            get { return Kind == InvestmentRowKind.Heading; }
        }

        /// <summary>Stable key: the section, the stock's symbol, or the order's id.</summary>
        public string Key
        {
            get
            {
                switch (Kind)
                {
                    case InvestmentRowKind.Heading:
                        return "#" + Section;
                    case InvestmentRowKind.Order:
                        return "order:" + Order.Id.ToString(CultureInfo.InvariantCulture);
                    case InvestmentRowKind.IpoCard:
                        return "ipo:" + Ipo.Kind;
                    case InvestmentRowKind.IpoFooter:
                        return "ipo:footer";
                    default:
                        return Stock.Symbol;
                }
            }
        }

        /// <summary>The line's height with its gap: a holding takes a third line.</summary>
        public float Height
        {
            get
            {
                switch (Kind)
                {
                    case InvestmentRowKind.Heading:
                        return InvestmentList.HeadingHeight;
                    case InvestmentRowKind.Order:
                        return InvestmentList.OrderHeight;
                    case InvestmentRowKind.IpoCard:
                        return Open
                            ? InvestmentList.IpoCardOpenHeight(
                                Checks == null ? 0 : Checks.Count,
                                !string.IsNullOrEmpty(Note)
                            )
                            : InvestmentList.IpoCardHeight;
                    case InvestmentRowKind.IpoFooter:
                        return InvestmentList.IpoFooterHeight;
                    default:
                        return Stock.Owned > 0
                            ? InvestmentList.HeldHeight
                            : InvestmentList.RowHeight;
                }
            }
        }
    }

    /// <summary>
    /// The list that replaces Economy → Investments' two (design: investments-and-research.md,
    /// Figma band 18 "Condensed B"): which stocks show for a filter tab and in which order; one
    /// list sorted as a whole unless the player turns Group on, which splits it into Your
    /// portfolio, Local companies, Other stocks and Locked; open orders under their stock; the lines'
    /// places for a scroll offset; keeping the same line in view when the list changes; and the
    /// list's wording. Cities-free.
    /// </summary>
    public static class InvestmentList
    {
        /// <summary>Height of a stock line (symbol and name), with its gap.</summary>
        public const float RowHeight = 48f;

        /// <summary>Height of a held stock's line (a third line: shares and average cost).</summary>
        public const float HeldHeight = 64f;

        /// <summary>Height of an open order's line under its stock.</summary>
        public const float OrderHeight = 26f;

        /// <summary>Height of a section heading, with its gap.</summary>
        public const float HeadingHeight = 30f;

        /// <summary>Height of a folded IPO card (title and bar, where it stands, the checklist's summary).</summary>
        public const float IpoCardHeight = 64f;

        /// <summary>Height of one line of an open card's checklist (two rules side by side).</summary>
        public const float IpoCheckLine = 17f;

        /// <summary>The city's rules under the IPO cards (ticked, two to a line) and the per-tile rule.</summary>
        public const float IpoFooterHeight = 62f;

        /// <summary>An open card: title, slots line, the checklist two to a line, the note, a gap.</summary>
        public static float IpoCardOpenHeight(int checks, bool note)
        {
            return 54f + (checks + 1) / 2 * IpoCheckLine + (note ? IpoCheckLine : 0f);
        }

        /// <summary>Pixels a wheel notch moves: three plain lines.</summary>
        public const float NotchPixels = 3f * RowHeight;

        public static readonly InvestmentFilter[] Filters =
        {
            InvestmentFilter.All,
            InvestmentFilter.Owned,
            InvestmentFilter.Orders,
            InvestmentFilter.Local,
            InvestmentFilter.Locked,
        };

        /// <summary>Whether a stock shows under a filter tab.</summary>
        public static bool Matches(MonitorQuote q, InvestmentFilter filter)
        {
            switch (filter)
            {
                case InvestmentFilter.Owned:
                    return q.Owned > 0;
                case InvestmentFilter.Orders:
                    return q.OpenOrders > 0;
                case InvestmentFilter.Local:
                    return q.Local;
                case InvestmentFilter.Locked:
                    return q.Locked;
                default:
                    return true;
            }
        }

        public static List<InvestmentRow> Rows(
            IEnumerable<MonitorQuote> quotes,
            InvestmentFilter filter,
            MonitorSort sort,
            bool reversed
        )
        {
            return Rows(quotes, filter, sort, reversed, false, null, false);
        }

        /// <summary>
        /// The lines for a filter tab, sorted as one list (locked stocks last, A–Z), each stock
        /// followed by its open orders. With <paramref name="grouped"/> the same stocks are split
        /// into Your portfolio (held), Local companies (not held), Other stocks (the game's, not
        /// held) and Locked (not buyable yet), each
        /// under a heading, empty ones left out; the sort applies within each.
        /// </summary>
        /// <param name="orders">Open orders; matched to stocks by <see cref="MonitorQuote.Prefab"/>.</param>
        public static List<InvestmentRow> Rows(
            IEnumerable<MonitorQuote> quotes,
            InvestmentFilter filter,
            MonitorSort sort,
            bool reversed,
            bool grouped,
            IList<TradeOrder> orders
        )
        {
            return Rows(quotes, filter, sort, reversed, grouped, orders, false);
        }

        /// <param name="changeInCurrency">
        /// The pills show ₡ (the Stock Monitor's setting): Change sorts by that ₡ amount, as there.
        /// </param>
        public static List<InvestmentRow> Rows(
            IEnumerable<MonitorQuote> quotes,
            InvestmentFilter filter,
            MonitorSort sort,
            bool reversed,
            bool grouped,
            IList<TradeOrder> orders,
            bool changeInCurrency
        )
        {
            var shown = new List<MonitorQuote>();
            foreach (MonitorQuote q in quotes ?? new List<MonitorQuote>())
            {
                if (q != null && Matches(q, filter))
                {
                    shown.Add(q);
                }
            }

            var rows = new List<InvestmentRow>();
            if (!grouped)
            {
                Add(
                    rows,
                    null,
                    InvestmentSection.Other,
                    Ordered(shown, sort, reversed, changeInCurrency),
                    orders
                );
                return rows;
            }

            var portfolio = new List<MonitorQuote>();
            var local = new List<MonitorQuote>();
            var rest = new List<MonitorQuote>();
            var locked = new List<MonitorQuote>();
            foreach (MonitorQuote q in shown)
            {
                (
                    q.Owned > 0 ? portfolio
                    : q.Locked ? locked
                    : q.Local ? local
                    : rest
                ).Add(q);
            }

            Add(
                rows,
                InvestmentSection.Portfolio,
                Ordered(portfolio, sort, reversed, changeInCurrency),
                orders
            );
            Add(
                rows,
                InvestmentSection.Local,
                Ordered(local, sort, reversed, changeInCurrency),
                orders
            );
            Add(
                rows,
                InvestmentSection.Other,
                Ordered(rest, sort, reversed, changeInCurrency),
                orders
            );
            Add(
                rows,
                InvestmentSection.Locked,
                Ordered(locked, sort, reversed, changeInCurrency),
                orders
            );
            return rows;
        }

        /// <summary>
        /// The All and Local tabs end with what is coming: a Going public heading, one card per
        /// kind of business the city has (the old Investments tab's cards) and the board's rules.
        /// Owned, Orders and Locked, no board (Local IPOs off) or a board with no kinds leave the
        /// rows as they are.
        /// </summary>
        public static List<InvestmentRow> WithBoard(
            List<InvestmentRow> rows,
            InvestmentFilter filter,
            BoardView board
        )
        {
            return WithBoard(rows, filter, board, null, null, string.Empty);
        }

        /// <param name="open">The kinds whose cards the player opened (the tree toggle).</param>
        /// <param name="nextAllowedDate">The day pacing allows another IPO, formatted by the host.</param>
        public static List<InvestmentRow> WithBoard(
            List<InvestmentRow> rows,
            InvestmentFilter filter,
            BoardView board,
            ICollection<BusinessKind> open,
            IpoRules rules,
            string nextAllowedDate
        )
        {
            if (
                (filter != InvestmentFilter.Local && filter != InvestmentFilter.All)
                || board == null
                || board.Kinds.Count == 0
            )
            {
                return rows;
            }

            rows.Add(
                new InvestmentRow
                {
                    Kind = InvestmentRowKind.Heading,
                    Section = InvestmentSection.Coming,
                    Count = board.Kinds.Count,
                }
            );
            foreach (KindStatus k in board.Kinds)
            {
                rows.Add(
                    new InvestmentRow
                    {
                        Kind = InvestmentRowKind.IpoCard,
                        Section = InvestmentSection.Coming,
                        Ipo = k,
                        Open = open != null && open.Contains(k.Kind),
                        Checks = IpoCheckText.Items(k, rules),
                        Note = IpoCheckText.ListingNote(k, board, nextAllowedDate, rules),
                    }
                );
            }

            rows.Add(
                new InvestmentRow
                {
                    Kind = InvestmentRowKind.IpoFooter,
                    Section = InvestmentSection.Coming,
                }
            );
            return rows;
        }

        /// <summary>Each row's top edge in the list, and the list's whole height last.</summary>
        public static float[] Tops(IList<InvestmentRow> rows)
        {
            var tops = new float[rows.Count + 1];
            float y = 0f;
            for (int i = 0; i < rows.Count; i++)
            {
                tops[i] = y;
                y += rows[i].Height;
            }

            tops[rows.Count] = y;
            return tops;
        }

        /// <summary>The furthest the list scrolls: its height less the view's, never below 0.</summary>
        public static float MaxOffset(float[] tops, float viewHeight)
        {
            return Math.Max(0f, tops[tops.Length - 1] - viewHeight);
        }

        public static float Clamp(float offset, float[] tops, float viewHeight)
        {
            return Math.Max(0f, Math.Min(MaxOffset(tops, viewHeight), offset));
        }

        /// <summary>The first row showing at that offset (any part of it).</summary>
        public static int FirstVisible(float[] tops, float offset)
        {
            int lo = 0;
            int hi = tops.Length - 2;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (tops[mid] <= offset)
                {
                    lo = mid;
                }
                else
                {
                    hi = mid - 1;
                }
            }

            return Math.Max(0, lo);
        }

        /// <summary>
        /// The offset that keeps the row that was at the top of the view where it was when the list
        /// changes (a purchase moves a stock into Your portfolio, the daily sort): found by key,
        /// else the same offset.
        /// </summary>
        public static float KeepInView(
            IList<InvestmentRow> before,
            float offset,
            IList<InvestmentRow> after,
            float viewHeight
        )
        {
            if (before == null || before.Count == 0 || after == null || after.Count == 0)
            {
                return 0f;
            }

            float[] oldTops = Tops(before);
            int top = FirstVisible(oldTops, offset);
            float into = offset - oldTops[top];
            string key = before[top].Key;
            float[] newTops = Tops(after);
            for (int i = 0; i < after.Count; i++)
            {
                if (after[i].Key == key)
                {
                    return Clamp(newTops[i] + into, newTops, viewHeight);
                }
            }

            return Clamp(offset, newTops, viewHeight);
        }

        /// <summary>"All 17", "Owned 3", "Orders 1", "Local 2", "Locked 3": a filter tab with its count.</summary>
        public static string FilterLabel(InvestmentFilter filter, IEnumerable<MonitorQuote> quotes)
        {
            int n = 0;
            foreach (MonitorQuote q in quotes ?? new List<MonitorQuote>())
            {
                if (q != null && Matches(q, filter))
                {
                    n++;
                }
            }

            return Strings.Format("investments.filter." + filter, Number(n));
        }

        /// <summary>The Group button's text: "Group" or, while grouped, "Ungroup".</summary>
        public static string GroupLabel(bool grouped)
        {
            return Strings.Get(grouped ? "investments.ungroup" : "investments.group");
        }

        /// <summary>"Stop-loss · sell 500 if the price drops to ₡6,800 · 54 days left": an order line.</summary>
        public static string OrderLine(TradeOrder order, int today)
        {
            return Strings.Format(
                "investments.row.order",
                OrderText.CardSide(order.Kind),
                OrderText.CardDetail(order, today)
            );
        }

        /// <summary>"Your portfolio", "Local companies", "All stocks".</summary>
        public static string Heading(InvestmentSection section)
        {
            return Strings.Get("investments.section." + section);
        }

        /// <summary>
        /// A heading's right-hand side: Your portfolio's value and gain ("₡3,284,000 · −₡510,500"),
        /// otherwise how many stocks ("3 stocks").
        /// </summary>
        public static string HeadingDetail(InvestmentSection section, IList<InvestmentRow> rows)
        {
            int count = 0;
            double worth = 0;
            long spent = 0;
            foreach (InvestmentRow r in rows)
            {
                if (r.Kind == InvestmentRowKind.Stock && r.Section == section)
                {
                    count++;
                    worth += r.Stock.ValueHeld;
                    spent += r.Stock.Spent;
                }
            }

            if (section == InvestmentSection.Coming)
            {
                return string.Empty; // the board's rules are the line under the cards
            }

            if (section != InvestmentSection.Portfolio)
            {
                return Strings.Plural("investments.section.count", count, Number(count));
            }

            long worthCents = (long)Math.Round(worth * 100.0);
            return Strings.Format(
                "investments.section.portfolioDetail",
                BondText.WholeMoney(worthCents),
                SignedMoney(worthCents - spent * 100L)
            );
        }

        /// <summary>"500 shares · avg ₡6,616" for a holding; null when the city holds none.</summary>
        public static string Holding(MonitorQuote q)
        {
            if (q == null || q.Owned == 0)
            {
                return null;
            }

            return Strings.Plural(
                "investments.row.holding",
                q.Owned,
                Number((int)Math.Min(int.MaxValue, q.Owned)),
                BondText.WholeMoney((long)Math.Round(100.0 * q.Spent / q.Owned))
            );
        }

        /// <summary>"+₡489,500 (+14.8%)" for a holding: current value less what was paid; null with none.</summary>
        public static string Gain(MonitorQuote q)
        {
            if (q == null || q.Owned == 0)
            {
                return null;
            }

            long worthCents = (long)Math.Round(q.ValueHeld * 100.0);
            long gainCents = worthCents - q.Spent * 100L;
            if (q.Spent <= 0)
            {
                return SignedMoney(gainCents);
            }

            return Strings.Format(
                "investments.row.gainPercent",
                SignedMoney(gainCents),
                (gainCents / (q.Spent * 100.0) * 100.0).ToString(
                    "+0.0;−0.0;0.0",
                    CultureInfo.InvariantCulture
                )
            );
        }

        /// <summary>1, −1 or 0: whether a holding is up, down or even.</summary>
        public static int GainSign(MonitorQuote q)
        {
            if (q == null || q.Owned == 0)
            {
                return 0;
            }

            return Math.Sign(Math.Round(q.ValueHeld * 100.0) - q.Spent * 100.0);
        }

        /// <summary>"2 orders" (or "1 order"); null without open orders.</summary>
        public static string Orders(MonitorQuote q)
        {
            return q == null || q.OpenOrders <= 0
                ? null
                : Strings.Plural("investments.row.orders", q.OpenOrders, Number(q.OpenOrders));
        }

        /// <summary>"Locked · 64 / 200": the game's requirement on a locked stock's row.</summary>
        public static string LockLine(MonitorQuote q)
        {
            return Strings.Format("investments.row.locked", q == null ? "" : q.UnlockText ?? "");
        }

        private static string SignedMoney(long cents)
        {
            string whole = BondText.WholeMoney(Math.Abs(cents));
            return cents > 0 ? "+" + whole
                : cents < 0 ? "−" + whole
                : whole;
        }

        /// <summary>The sort, with locked stocks (no price yet) last in A–Z order (the City view's order too).</summary>
        public static List<MonitorQuote> Ordered(
            List<MonitorQuote> quotes,
            MonitorSort sort,
            bool reversed,
            bool changeInCurrency
        )
        {
            var open = new List<MonitorQuote>();
            var locked = new List<MonitorQuote>();
            foreach (MonitorQuote q in quotes)
            {
                (q.Locked ? locked : open).Add(q);
            }

            List<MonitorQuote> ordered = StockMonitor.Rows(
                open,
                MonitorFilter.All,
                sort,
                null,
                reversed,
                changeInCurrency
            );
            ordered.AddRange(
                StockMonitor.Rows(locked, MonitorFilter.All, MonitorSort.Symbol, null)
            );
            return ordered;
        }

        /// <param name="section">Null: no heading (the list is not grouped).</param>
        private static void Add(
            List<InvestmentRow> rows,
            InvestmentSection? section,
            InvestmentSection where,
            List<MonitorQuote> stocks,
            IList<TradeOrder> orders
        )
        {
            if (stocks.Count == 0)
            {
                return;
            }

            if (section.HasValue)
            {
                rows.Add(
                    new InvestmentRow
                    {
                        Kind = InvestmentRowKind.Heading,
                        Section = where,
                        Count = stocks.Count,
                    }
                );
            }

            foreach (MonitorQuote q in stocks)
            {
                rows.Add(
                    new InvestmentRow
                    {
                        Kind = InvestmentRowKind.Stock,
                        Section = where,
                        Stock = q,
                    }
                );
                foreach (TradeOrder o in orders ?? new List<TradeOrder>())
                {
                    if (o != null && q.Prefab != null && o.InvestmentKey == q.Prefab)
                    {
                        rows[rows.Count - 1].JoinsNext = true;
                        rows.Add(
                            new InvestmentRow
                            {
                                Kind = InvestmentRowKind.Order,
                                Section = where,
                                Stock = q,
                                Order = o,
                            }
                        );
                    }
                }
            }
        }

        private static void Add(
            List<InvestmentRow> rows,
            InvestmentSection section,
            List<MonitorQuote> stocks,
            IList<TradeOrder> orders
        )
        {
            Add(rows, section, section, stocks, orders);
        }

        private static string Number(int value)
        {
            return value.ToString("#,0", CultureInfo.InvariantCulture);
        }
    }
}
