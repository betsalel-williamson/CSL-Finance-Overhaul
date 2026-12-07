using System; // StringComparer
using System.Collections.Generic; // Dictionary

namespace FinanceOverhaul.Core
{
    /// <summary>
    /// The built-in English wording, one entry per id. Ids are grouped by where the text
    /// shows; "{0}" marks a value filled in by the code. Plural entries end ".one" / ".other".
    /// </summary>
    internal static class EnglishStrings
    {
        internal static readonly Dictionary<string, string> Table = new Dictionary<string, string>(
            StringComparer.Ordinal
        )
        {
            // Shared units
            { "shares.one", "{0} share" },
            { "shares.other", "{0} shares" },
            { "daysLeft.one", "{0} day left" },
            { "daysLeft.other", "{0} days left" },
            { "daysAgo.one", "{0} day ago" },
            { "daysAgo.other", "{0} days ago" },
            { "days.one", "{0} day" },
            { "days.other", "{0} days" },
            // Joining: two whole sentences, and items in a list.
            { "join.sentences", "{0} {1}" },
            { "join.list", "{0}, {1}" },
            // The thousands separator put into a number while the player types it.
            { "number.group", "," },
            // Price charts (the Invest dialog, the portfolio tooltip): the
            // right-hand end of the time axis. The left-hand end is "daysAgo".
            { "chart.today", "today" },
            // Stock Monitor: window
            { "monitor.title", "Stock Monitor" },
            { "monitor.button.tip", "Stock Monitor (drag to move)" },
            { "monitor.settings.tip", "Stock Monitor settings" },
            { "monitor.pill.tip", "Click: show the change in ₡ or %" },
            { "monitor.footer", "Daily close · {0}" },
            // The footer's date, as a .NET date pattern (day, short month name, year). Month
            // names stay English.
            { "monitor.footer.date", "d MMM yyyy" },
            // Stock Monitor: tabs
            { "monitor.filter.all", "All" },
            { "investments.filter.All", "All {0}" },
            { "investments.filter.Owned", "Owned {0}" },
            { "investments.filter.Orders", "Orders {0}" },
            { "investments.filter.Local", "Local {0}" },
            { "investments.filter.Locked", "Locked {0}" },
            { "investments.group", "Group" },
            { "overview.tab.Market", "Market" },
            { "overview.tab.Portfolio", "Portfolio" },
            { "overview.tab.Heatmap", "Heatmap" },
            { "overview.tab.City", "City" },
            { "overview.tab.Feed", "Feed" },
            { "overview.tab.later", "Not built yet" },
            { "overview.market.index", "Market index" },
            { "overview.market.indexFund", "Market index ({0})" },
            {
                "overview.market.indexTip",
                "Every stock on sale, each counted equally, as the city index fund counts them: each day it moves by their average move."
            },
            { "overview.market.overDays", "over {0} days" },
            { "overview.market.points", "{0} pts" },
            { "overview.market.gainers", "Top gainers today" },
            { "overview.market.losers", "Top losers today" },
            { "overview.market.noMovers", "None today" },
            { "overview.market.breadth", "{0} up · {1} down · {2} flat" },
            { "overview.market.daysAgo", "{0} days ago" },
            { "overview.market.today", "Today" },
            { "overview.market.high", "H {0}" },
            { "overview.portfolio.value", "Value held" },
            { "overview.portfolio.today", "Today" },
            { "overview.portfolio.gain", "Gain since bought" },
            { "overview.portfolio.holdings", "Holdings" },
            { "overview.portfolio.orders", "Open orders" },
            { "overview.portfolio.noOrders", "No open orders" },
            { "overview.portfolio.moreOrders", "+{0} more in the list" },
            {
                "overview.portfolio.none",
                "The city holds no shares yet. Click a stock to buy some."
            },
            { "overview.portfolio.other", "Other" },
            { "overview.portfolio.side.limit", "BUY" },
            { "overview.portfolio.side.stopLoss", "SELL (stop-loss)" },
            { "overview.portfolio.side.takeProfit", "SELL (take-profit)" },
            { "overview.portfolio.side.trailingStop", "SELL (trailing stop)" },
            { "overview.market.low", "L {0}" },
            { "overview.heatmap.tab.today", "Today" },
            { "overview.heatmap.today", "Today's change" },
            { "overview.heatmap.overDays", "Change over {0} days" },
            { "overview.heatmap.locked", "Locked" },
            { "overview.heatmap.tip", "{0} ({1}) · {2}" },
            { "overview.heatmap.tipHeld", "{0} ({1}) · {2} · {3} held" },
            { "overview.heatmap.held", "Held by the city" },
            { "overview.heatmap.detailHeld", "{0} · {1}" },
            { "overview.heatmap.sizeTip", "Tile size: the stock's market value" },
            {
                "overview.heatmap.indexTip",
                "{0}: the average of the tiles, so it has no tile of its own. Click: show the change in ₡ or %"
            },
            { "overview.heatmap.scale", "Color scale" },
            { "overview.city.heading", "What moves each stock" },
            {
                "overview.city.tip",
                "The city figure the game reads each day to set this stock's price"
            },
            { "overview.city.driver.GenericIndustry", "Industry" },
            { "overview.city.driver.Farming", "Farming industry" },
            { "overview.city.driver.Forestry", "Forestry industry" },
            { "overview.city.driver.Ore", "Ore industry" },
            { "overview.city.driver.Oil", "Oil industry" },
            { "overview.city.driver.Health", "Healthcare" },
            { "overview.city.driver.HealthRisk", "Healthcare" },
            { "overview.city.driver.DeathCare", "Deathcare" },
            { "overview.city.driver.Vehicles", "Vehicles" },
            { "overview.city.driver.Traffic", "Traffic" },
            { "overview.city.driver.Crime", "Crime" },
            { "overview.city.driver.Flights", "Air travel" },
            { "overview.city.driver.Ships", "Sea travel" },
            { "overview.city.driver.Company", "Local company" },
            { "overview.city.driver.Index", "Index fund" },
            { "overview.city.driver.Coin", "Speculation" },
            { "overview.city.driver.None", "Other" },
            { "overview.city.figure.industry", "{0}% productive · area {1}" },
            { "overview.city.figure.health", "City health {0}% · care for {1}" },
            { "overview.city.figure.healthRisk", "{0} sick of {1} citizens · care for {2}" },
            { "overview.city.figure.deathCare", "{0}% productive · capacity {1}" },
            { "overview.city.figure.vehicles", "{0} vehicles in the city" },
            { "overview.city.figure.traffic", "Traffic flow {0}%" },
            { "overview.city.figure.crime", "Crime rate {0}%" },
            { "overview.city.figure.flights", "{0} plane passengers" },
            { "overview.city.figure.ships", "{0} ship passengers" },
            { "overview.city.figure.company", "{0} business · earns {1} a year" },
            { "overview.city.figure.companyNew", "{0} business in your city" },
            { "overview.city.figure.index.one", "Follows {0} stock equally" },
            { "overview.city.figure.index.other", "Follows {0} stocks equally" },
            { "overview.city.figure.coin", "No city figure" },
            { "overview.city.figure.none", "No city figure" },
            { "overview.city.rule.industry", "Rises with productivity and more industry" },
            { "overview.city.rule.Health", "Rises as the city gets sicker" },
            { "overview.city.rule.HealthRisk", "Follows sickness and care, with random streaks" },
            { "overview.city.rule.DeathCare", "Rises with deathcare work and capacity" },
            { "overview.city.rule.Vehicles", "Rises with every vehicle" },
            { "overview.city.rule.Traffic", "Rises as traffic flows better" },
            { "overview.city.rule.Crime", "Rises with crime" },
            { "overview.city.rule.passengers", "Rises with passengers" },
            { "overview.city.rule.Company", "Follows its building's earnings" },
            { "overview.city.rule.Index", "The market's average" },
            { "overview.city.rule.Coin", "Random swings" },
            { "overview.city.rule.None", "Set by its own rules" },
            { "overview.feed.upcoming", "Coming up" },
            { "overview.feed.lately", "Lately" },
            { "investments.chirps", "Chirps" },
            { "chirps.none", "No chirps about this stock yet." },
            { "chirps.recently", "Recently" },
            {
                "chirps.tip",
                "What Chirper said about this stock lately: the city's own chirps and the mod's notices"
            },
            { "overview.feed.openOffering", "Click to see the offering" },
            { "overview.feed.openChirp", "Click: open it in the Chirper" },
            {
                "overview.feed.nothingLately",
                "Nothing yet. Big moves, new listings and filled orders show here."
            },
            { "overview.feed.ipoSoon", "{0} ({1}) starts trading" },
            { "overview.feed.nearTrigger", "{0} is {1}% from your {2} at {3}" },
            { "overview.feed.ending", "Your {0} {1} ends" },
            { "overview.feed.unlockSoon", "{0} unlocks soon" },
            { "overview.feed.unlockSoonWhy", "{0} unlocks soon: {1}" },
            { "overview.feed.order.limit", "limit buy" },
            { "overview.feed.order.stopLoss", "stop-loss" },
            { "overview.feed.order.takeProfit", "take-profit" },
            { "overview.feed.order.trailingStop", "trailing stop" },
            { "overview.feed.jumped", "{0} jumped {1}" },
            { "overview.feed.dropped", "{0} dropped {1}" },
            { "overview.feed.high", "{0} hit a 30-day high at {1}" },
            { "overview.feed.low", "{0} hit a 30-day low at {1}" },
            { "overview.feed.listed", "{0} ({1}) began trading" },
            { "overview.feed.when.today", "Today" },
            { "overview.feed.when.now", "Now" },
            { "overview.feed.when.ago.one", "{0} day ago" },
            { "overview.feed.when.ago.other", "{0} days ago" },
            { "overview.feed.when.in.one", "in {0} day" },
            { "overview.feed.when.in.other", "in {0} days" },
            { "investments.ungroup", "Ungroup" },
            { "investments.row.order", "{0} · {1}" },
            { "investments.row.local", "LOCAL" },
            {
                "order.viewHome.lost",
                "The headquarters isn't standing right now (lost or being rebuilt)."
            },
            { "order.side.sellNone", "The city holds no shares of this stock to sell." },
            {
                "order.side.buyNone",
                "No shares left to buy: the city holds all it may of this stock."
            },
            { "investments.section.Portfolio", "Your portfolio" },
            { "investments.section.Local", "Local companies" },
            { "investments.section.Other", "Other stocks" },
            { "investments.section.Locked", "Locked stocks" },
            { "investments.section.Coming", "Going public" },
            { "investments.section.count.one", "{0} stock" },
            { "investments.section.count.other", "{0} stocks" },
            { "investments.section.portfolioDetail", "{0} · {1}" },
            { "investments.row.holding.one", "{0} share · avg {1}" },
            { "investments.row.holding.other", "{0} shares · avg {1}" },
            { "investments.row.gainPercent", "{0} ({1}%)" },
            { "investments.row.orders.one", "{0} order" },
            { "investments.row.orders.other", "{0} orders" },
            { "investments.row.locked", "Locked · {0}" },
            { "investments.empty", "Nothing to show here yet." },
            { "monitor.filter.portfolio", "Portfolio" },
            { "monitor.filter.orders", "Orders" },
            { "monitor.filter.ordersCount", "Orders ({0})" },
            { "investments.buy", "Buy" },
            { "investments.sell", "Sell" },
            { "monitor.empty.all", "No stocks are listed yet." },
            { "monitor.empty.portfolio", "The city holds no shares yet." },
            { "monitor.empty.orders", "No open orders." },
            // Stock Monitor: sort
            { "monitor.sort.change", "Sort: Change %" },
            { "monitor.sort.changeCurrency", "Sort: Change ₡" },
            { "monitor.sort.symbol", "Sort: Symbol" },
            { "monitor.sort.price", "Sort: Price" },
            { "monitor.sort.valueHeld", "Sort: Value held" },
            { "monitor.sort.nearest", "Sort: Nearest" },
            { "monitor.sort.expires", "Sort: Expires" },
            { "monitor.direction.flip", "{0} (click to flip)" },
            { "monitor.direction.highest", "Highest first" },
            { "monitor.direction.lowest", "Lowest first" },
            { "monitor.direction.az", "A → Z" },
            { "monitor.direction.za", "Z → A" },
            { "monitor.direction.nearest", "Nearest first" },
            { "monitor.direction.farthest", "Farthest first" },
            { "monitor.direction.soonest", "Soonest first" },
            { "monitor.direction.latest", "Latest first" },
            // Stock Monitor: rows
            { "monitor.badge.one", "{0} order" },
            { "monitor.badge.other", "{0} orders" },
            { "monitor.hover", "{0} · {1}" },
            { "monitor.hover.symbol", "{0} · {1} · {2}" },
            { "monitor.hover.today", "today" },
            { "monitor.hover.yesterday", "yesterday" },
            // Stock Monitor: order lines
            { "orders.type.limitBuy", "BUY · Limit" },
            { "orders.type.stopLoss", "SELL · Stop-loss" },
            { "orders.type.takeProfit", "SELL · Take-profit" },
            { "orders.type.trailingStop", "SELL · Trailing stop" },
            { "orders.paused", "{0} · paused in Options" },
            { "orders.away", "₡{0} away" },
            { "orders.awayPercent", "{0} · {1}%" },
            { "orders.atTrigger", "at the trigger" },
            { "orders.short.limitBuy", "BUY ≤ ₡{0}" },
            { "orders.short.stopLoss", "SELL ≤ ₡{0} (stop)" },
            { "orders.short.takeProfit", "SELL ≥ ₡{0} (target)" },
            { "orders.short.trailingStop", "SELL, {0}% trail" },
            { "orders.compact.trailingStop", "SELL, {0}% trail · stop ₡{1}" },
            { "orders.compact", "{0} · {1} · {2}" },
            { "orders.summary.many", "{0} open (see Your Portfolio)" },
            // Stock Monitor: detail view
            { "detail.today", "Today" },
            { "detail.todayYesterday", "Today · yesterday {0}" },
            { "detail.yesterday", "Yesterday" },
            { "detail.high", "{0}-day high" },
            { "detail.low", "{0}-day low" },
            { "detail.gain", "Gain" },
            { "detail.loss", "Loss" },
            { "detail.noShares", "none" },
            { "detail.youOwn", "You own" },
            { "detail.avgCost", "Avg cost / share" },
            { "detail.openOrders", "Open orders" },
            { "order.info.held", "Value held" },
            { "detail.buy", "Buy" },
            { "detail.sell", "Sell" },
            // Stock Exchange LED ticker: the boards draw Latin letters, digits and ₡ only.
            { "ticker.waiting", "Waiting for market data" },
            // More than one copy of the mod switched on. The game's Yes / No dialog shows about
            // five short lines, so these stay brief.
            { "duplicate.title", "Finance Overhaul is switched on twice" },
            { "duplicate.copy.workshop", "{0} (Workshop)" },
            { "duplicate.copy.local", "{0} (local)" },
            { "duplicate.copy.unnamed", "unknown version" },
            {
                "duplicate.ask.two",
                "Two copies are switched on and both would act on your city.\n\nYes: keep {0}\nNo: keep {1}"
            },
            {
                "duplicate.ask.many",
                "{0} copies are switched on and all would act on your city.\n\nYes: keep only {1}\nNo: leave them all on"
            },
            // Stock Monitor: settings
            { "monitor.settings.title", "Stock Monitor settings" },
            { "monitor.settings.opacity", "Window opacity" },
            { "monitor.settings.opacity.note", "Text and charts fade with the background" },
            { "monitor.settings.solidOnHover", "Solid while the mouse is over it" },
            { "monitor.settings.compact", "Compact rows (hide names)" },
            { "monitor.settings.sparklines", "Show sparklines" },
            { "monitor.settings.changeCurrency", "Change as ₡ instead of %" },
            { "monitor.settings.resetButton", "Reset button position" },
            {
                "monitor.settings.resetButton.tip",
                "Moves the Stock Monitor's round button back to where it started."
            },
            { "monitor.settings.stocks", "Stocks shown" },
            { "monitor.settings.note", "Kept per player (settings file), not in the city save." },
            // Order ticket (the game's Invest dialog)
            { "order.tab.buyNow", "Buy now" },
            { "order.tab.sellNow", "Sell now" },
            { "order.tab.limit", "Limit" },
            { "order.tab.stopLoss", "Stop-loss" },
            { "order.tab.takeProfit", "Take-profit" },
            { "order.tab.trailingStop", "Trailing stop" },
            { "order.place.limit", "Place limit order" },
            { "order.place.stopLoss", "Place stop-loss" },
            { "order.place.takeProfit", "Place take-profit" },
            { "order.place.trailingStop", "Place trailing stop" },
            { "order.caption.limit", "Limit price (₡ per share)" },
            { "order.caption.stopLoss", "Stop price (₡ per share)" },
            { "order.caption.takeProfit", "Target price (₡ per share)" },
            { "order.caption.trailingStop", "Trail (% below the peak)" },
            { "order.estimate.limit", "Est. cost (at limit): ₡{0}" },
            { "order.estimate.stopLoss", "Est. proceeds (at stop): ₡{0}" },
            { "order.estimate.takeProfit", "Est. proceeds (at target): ₡{0}" },
            { "order.estimate.trailingStop", "Est. proceeds (at today's stop): ₡{0}" },
            { "order.estimate.problem", "{0} — {1}" },
            { "order.hint.limit", "Buys when the daily price is at or below ₡{0}." },
            {
                "order.hint.stopLoss",
                "Sells when the daily price is at or below ₡{0}. After a sharp drop it can sell for less."
            },
            {
                "order.hint.takeProfit",
                "Sells when the daily price is at or above ₡{0}. After a sharp rise it can sell for more."
            },
            {
                "order.hint.trailingStop",
                "Sells if the daily price falls {0}% below its highest since you place it (stop now ₡{1}). The stop only moves up."
            },
            { "order.hint.goodFor.one", "Good for {0} day." },
            { "order.hint.goodFor.other", "Good for {0} days." },
            { "order.problem.trail", "Set the trail between {0}% and {1}%." },
            { "order.problem.stop", "Set the stop below today's price (₡{0})." },
            { "order.problem.target", "Set the target above today's price (₡{0})." },
            { "order.problem.afford", "The city can't afford this many shares at your limit." },
            { "order.problem.failed", "The order could not be placed." },
            { "order.enter.price", "Enter a price in whole ₡." },
            { "order.enter.trail", "Enter the trail in whole percent." },
            { "order.enter.priceShares", "Enter a price in whole ₡ and at least one share." },
            {
                "order.enter.trailShares",
                "Enter the trail in whole percent and at least one share."
            },
            { "order.price.tip", "Whole ₡ per share · orders trade at the daily price" },
            { "order.shares.tip", "Type a share amount · Enter/Tab apply · Esc reverts" },
            // Your Portfolio: open order cards
            { "order.card.side.limit", "Open order · BUY" },
            { "order.card.side.stopLoss", "Open order · SELL (stop-loss)" },
            { "order.card.side.takeProfit", "Open order · SELL (take-profit)" },
            { "order.card.side.trailingStop", "Open order · SELL (trailing stop)" },
            { "order.card.limit.one", "{0} share at or below ₡{1}" },
            { "order.card.limit.other", "{0} shares at or below ₡{1}" },
            { "order.card.stopLoss.one", "{0} share if the price drops to ₡{1}" },
            { "order.card.stopLoss.other", "{0} shares if the price drops to ₡{1}" },
            { "order.card.takeProfit.one", "{0} share if the price rises to ₡{1}" },
            { "order.card.takeProfit.other", "{0} shares if the price rises to ₡{1}" },
            { "order.card.trailingStop.one", "{0} share, {1}% trail, stop ₡{2}" },
            { "order.card.trailingStop.other", "{0} shares, {1}% trail, stop ₡{2}" },
            { "order.card.detail", "{0} · {1}" },
            { "order.card.cancel", "Cancel" },
            { "portfolio.avgCost", "Avg cost / share:" },
            // City bonds (Economy → Loans)
            { "bond.title", "City bonds" },
            {
                "bond.about",
                "You can only have three loans at once. Bonds don't use a loan slot: the city pays a coupon every week and repays the face at maturity."
            },
            { "bond.sellTitle", "Sell a bond" },
            { "bond.term", "Term" },
            { "bond.weeks.one", "{0} Week" },
            { "bond.weeks.other", "{0} Weeks" },
            { "bond.amount", "Amount (₡)" },
            { "bond.rate", "Rate" },
            { "bond.coupon", "Weekly Cost" },
            { "bond.interest", "Total interest" },
            { "bond.total", "Total" },
            { "bond.repaidOn", "Repaid on" },
            { "bond.repaidOn.value", "{0} · {1}" },
            { "bond.sell", "Sell bond" },
            { "bond.sell.receive", "Sell bond · receive {0}" },
            { "bond.due.title", "A bond is due" },
            { "bond.due.lead", "{0} is repaid today: {1}." },
            { "bond.due.cash", "The city has {0}. Paying it in full leaves the city {1} in debt." },
            {
                "bond.due.cashDebt",
                "The city is already {0} in debt. Paying this in full takes that to {1}."
            },
            { "bond.due.cover", "Sell a new bond to cover it" },
            {
                "bond.due.coverHelp",
                "A new bond for {1} over {0} at {2} repays this one. The city pays the last {3} of interest today, then {4} a week."
            },
            {
                "bond.due.coverRefused",
                "The market will not lend the city another {0}: it would owe more than {1}× its annual income."
            },
            { "bond.due.coverNoIncome", "The market will not lend to a city with no income." },
            { "bond.due.pay", "Pay it in full ({0})" },
            {
                "bond.due.payHelp",
                "Leaves the city {0} in debt. The game may then offer a bailout."
            },
            { "bond.due.close.tip", "Close: pay it in full" },
            { "bond.owedTitle", "Bonds you owe" },
            { "bond.owedTitle.count", "Bonds you owe ({0})" },
            { "bond.none", "None yet. Coupons and repayments show in the budget under loans." },
            { "bond.repay", "Pay Now" },
            {
                "bond.repay.tip",
                "Pays {0} today: the amount plus the interest since the last weekly payment."
            },
            {
                "bond.hint.off",
                "Selling new bonds is off (Options → City bonds). Bonds already sold keep paying."
            },
            {
                "bond.hint.amount",
                "Type a whole amount in ₡. Up to {0} before the city owes {1}× its annual income."
            },
            { "bond.hint.room", "Up to {0} before the city owes {2}× its annual income ({1})." },
            { "bond.hint.withNext", "{0} {1}" },
            { "bond.next.exchange", "Next: a Stock Exchange ({0}× income, {1})." },
            { "bond.next.level", "Next: Stock Exchange level {0} ({1}× income, {2})." },
            { "bond.term.locked.exchange", "Needs a Stock Exchange." },
            { "bond.term.locked.level", "Needs a Stock Exchange at level {0}." },
            { "bond.reason.termLocked", "the city cannot sell a bond this long yet" },
            { "bond.refused.max", "Refused: one bond can raise at most {0}." },
            { "bond.refused", "Refused: {0}. Most you can raise: {1}." },
            { "bond.reason.debtCap", "the city would owe more than {0}× its annual income" },
            { "bond.reason.noIncome", "the city has no income to borrow against" },
            { "bond.reason.badInput", "invalid bond request" },
            { "bond.rateLine", "{0} a year ({1} + {2})" },
            { "bond.card.defaultName", "Bond #{0}" },
            { "bond.card.nameTip", "Name this bond, for example after the project it pays for." },
            { "bond.card.amount", "Amount" },
            { "bond.card.term", "Term" },
            { "bond.card.interest", "Interest" },
            { "bond.card.total", "Total" },
            { "bond.card.weeklyCost", "Weekly Cost" },
            { "bond.card.timeLeft", "Time Left" },
            { "bond.card.repaidOn", "Repaid On" },
            // Local IPOs
            { "notice.tag.ipo", "#ipo" },
            {
                "notice.ipo.announced.one",
                "{0} is going public at {1} a share. The city can buy at the offering price for {2} day."
            },
            {
                "notice.ipo.announced.other",
                "{0} is going public at {1} a share. The city can buy at the offering price for {2} days."
            },
            {
                "notice.ipo.firstDay.up",
                "{0} opened at {1} on its first trading day, {2}% above the offering price."
            },
            {
                "notice.ipo.firstDay.down",
                "{0} opened at {1} on its first trading day, {2}% below the offering price."
            },
            {
                "notice.ipo.firstDay.flat",
                "{0} opened at {1} on its first trading day, level with the offering price."
            },
            {
                "notice.ipo.boughtOut.one",
                "{0} was bought out at {1} a share, {2}% above its price. The city received {3} for its {4} share."
            },
            {
                "notice.ipo.boughtOut.other",
                "{0} was bought out at {1} a share, {2}% above its price. The city received {3} for its {4} shares."
            },
            {
                "notice.ipo.homeRestored",
                "{0} has its headquarters back and stays on the exchange. Its shares trade as before."
            },
            {
                "notice.ipo.moved",
                "{0} lost its headquarters and moved to {1}. Its shares trade as before."
            },
            {
                "notice.ipo.homeLost.one",
                "{0} lost its headquarters and no business can take it in. Unless one can within {1} day, it closes, and its price falls until then."
            },
            {
                "notice.ipo.homeLost.other",
                "{0} lost its headquarters and no business can take it in. Unless one can within {1} days, it closes, and its price falls until then."
            },
            {
                "notice.ipo.defunct.one",
                "{0} closed with no headquarters. The city received {2} for its {3} share, at the last price of {1}."
            },
            {
                "notice.ipo.defunct.other",
                "{0} closed with no headquarters. The city received {2} for its {3} shares, at the last price of {1}."
            },
            {
                "notice.ipo.defunct.none",
                "{0} closed with no headquarters, at a last price of {1} a share. The city held no shares."
            },
            {
                "notice.ipo.boughtOut.none",
                "{0} was bought out at {1} a share, {2}% above its price. The city held no shares."
            },
            { "company.kind.Commercial", "Commercial" },
            { "company.kind.Office", "Office" },
            { "company.kind.Industry", "Industry" },
            { "company.kind.ItCluster", "IT cluster" },
            { "company.kind.Leisure", "Leisure" },
            { "company.kind.Tourism", "Tourism" },
            { "company.kind.Organic", "Organic and local produce" },
            { "company.kind.Farming", "Farming" },
            { "company.kind.Forestry", "Forestry" },
            { "company.kind.Oil", "Oil" },
            { "company.kind.Ore", "Ore" },
            { "company.kind.UniqueFactory", "Unique factory" },
            { "company.panel.offering", "OFFERING" },
            { "company.panel.sharesTab", "Shares" },
            { "company.panel.trading", "TRADING" },
            { "company.panel.line.offering", "{0} · First trading day {1}" },
            { "company.panel.line.trading", "{0} · Listed {1}" },
            { "company.panel.line.offering.short", "First trading day {0}" },
            { "company.panel.line.trading.short", "Listed {0}" },
            { "company.panel.offeringNote.one", "Offering price · {0} day left" },
            { "company.panel.offeringNote.other", "Offering price · {0} days left" },
            { "company.panel.canBuy", "The city can buy up to {0} shares (a {1}% stake, {2})" },
            { "company.panel.holdsNone", "City holds 0 of {0} shares" },
            { "company.panel.holds.one", "City holds {0} of {1} shares · avg {2}" },
            { "company.panel.holds.other", "City holds {0} of {1} shares · avg {2}" },
            { "company.panel.show", "Show in Investments" },
            { "company.panel.showOffering", "Show the offering" },
            { "company.panel.showOfferingShort", "Offering" },
            { "company.panel.showShort", "Investments" },
            {
                "company.panel.historical.tip",
                "A company listed on the Stock Exchange keeps its headquarters as a Historical building. It goes back to how it was if the company is bought out."
            },
            { "ipo.card.section", "Local companies" },
            { "ipo.card.title.Commercial", "Commercial companies" },
            { "ipo.card.title.Office", "Office companies" },
            { "ipo.card.title.Industry", "Industrial companies" },
            { "ipo.card.title.ItCluster", "IT cluster companies" },
            { "ipo.card.title.Leisure", "Leisure companies" },
            { "ipo.card.title.Tourism", "Tourism companies" },
            { "ipo.card.title.Organic", "Organic and local produce companies" },
            { "ipo.card.title.Farming", "Farming companies" },
            { "ipo.card.title.Forestry", "Forestry companies" },
            { "ipo.card.title.Oil", "Oil companies" },
            { "ipo.card.title.Ore", "Ore companies" },
            { "ipo.card.title.UniqueFactory", "Unique factories" },
            {
                "ipo.card.locked",
                "Unlock requirement: {0} squares of these businesses in your city."
            },
            { "ipo.card.full", "{0} of {1} listed" },
            { "ipo.card.joined", "{0} · {1}" },
            { "ipo.card.slotsOpen.one", "{0} slot open" },
            { "ipo.card.slotsOpen.other", "{0} slots open" },
            { "ipo.card.candidates.one", "{0} candidate" },
            { "ipo.card.candidates.other", "{0} candidates" },
            { "ipo.card.note.open", "A listing is likely within one to two years." },
            { "ipo.card.note.waiting", "No business has been healthy long enough yet." },
            { "ipo.card.note.large", "A business needs {0} workers and a steady year to list." },
            {
                "ipo.card.note.waitingArea",
                "No industry area or large business has been steady for a year yet."
            },
            {
                "ipo.card.note.waitingFactory",
                "A factory needs {0} workers and a steady year to list."
            },
            { "ipo.card.note.pacing", "Next listing possible from {0}." },
            { "ipo.card.note.exchange", "Needs the Stock Exchange at level {0}." },
            { "ipo.card.note.boardFull", "The local board is full ({0} of {1})." },
            { "ipo.card.bar.unlock", "To unlock" },
            { "ipo.card.bar.nextSlot", "Next slot" },
            { "ipo.card.bar.value", "{0} / {1}" },
            {
                "ipo.card.footer",
                "Local listings {0} of {1} · {2} per map tile ({3} owned) · at most {4} IPOs a year"
            },
            { "ipo.check.squares", "{0} squares built ({1})" },
            { "ipo.check.topLevel.one", "At the top level ({0} building)" },
            { "ipo.check.topLevel.other", "At the top level ({0} buildings)" },
            { "ipo.check.workers", "At least {0} workers (best: {1})" },
            { "ipo.check.staffed", "Fully staffed, no problem icons" },
            { "ipo.check.land", "Good land value" },
            { "ipo.check.steady", "Steady for a year: {0} / {1} days" },
            { "ipo.check.factory.one", "A unique factory ({0} built)" },
            { "ipo.check.factory.other", "A unique factory ({0} built)" },
            { "ipo.check.runningWell", "Running well and profitable today" },
            { "ipo.check.summary", "{0} of {1} met · next: {2}" },
            { "ipo.check.allMet", "All {0} met" },
            { "ipo.check.allMetNote", "All {0} met · {1}" },
            { "ipo.check.exchange", "Stock Exchange at level {0}" },
            { "ipo.check.iposYear", "IPOs this year: {0} of {1}" },
            { "ipo.check.board", "Local board: {0} of {1} listed" },
            { "ipo.check.perTile.one", "{0} listing per map tile ({1} owned)" },
            { "ipo.check.perTile.other", "{0} listings per map tile ({1} owned)" },
            { "ipo.check.toggle", "Click to show or hide what a business needs" },
            { "ipo.intro.headline", "New in 0.2.0" },
            { "ipo.intro.subtitle", "Your city's businesses can now go public" },
            {
                "ipo.intro.point1",
                "• A business that does well for a year can list on the Stock Exchange: shops, offices and industry at the top level of their kind, industry areas and unique factories."
            },
            {
                "ipo.intro.point2",
                "• IPOs start once your Stock Exchange reaches level {0}, and stay rare: at most {1} a year."
            },
            {
                "ipo.intro.point3",
                "• Buy in at the offering price, then follow the company from its building. The Investments tab's Going public cards show what each kind of business still needs."
            },
            { "ipo.intro.keep", "Keep Local IPOs on" },
            { "ipo.intro.off", "Turn them off" },
            { "ipo.intro.later", "You can change this any time in Options." },
            { "options.ipo.enabled", "Local IPOs: businesses from your city go public" },
            { "options.ipo.showAll", "Show every Local IPOs value" },
            { "options.detailedLog", "Detailed log (for bug reports)" },
            {
                "options.detailedLog.tip",
                "Writes what the mod does to finance-overhaul.log in your temp folder. Leave off unless you are reporting a problem."
            },
            { "ipo.hq.headline", "{0} lost its headquarters" },
            { "ipo.hq.subtitle", "{0} · {1}" },
            { "ipo.hq.subtitleHeld.one", "{0} · {1} · the city holds {2} share" },
            { "ipo.hq.subtitleHeld.other", "{0} · {1} · the city holds {2} shares" },
            { "ipo.hq.loss.Demolished", "Demolished" },
            { "ipo.hq.loss.BurnedDown", "Burned down" },
            { "ipo.hq.loss.Collapsed", "Collapsed" },
            { "ipo.hq.loss.Abandoned", "Abandoned" },
            { "ipo.hq.loss.SwitchedOff", "Switched off" },
            { "ipo.hq.what", "{0} · {1}" },
            { "ipo.hq.place", "{0}, {1}" },
            {
                "ipo.hq.lead",
                "Choose the building that takes it in. The company keeps its name, symbol, price and shareholders; the new building becomes Historical."
            },
            { "ipo.hq.list", "Businesses of its kind that can take it in, best first" },
            { "ipo.hq.earns", "earns {0} a year" },
            { "ipo.hq.workers.one", "{0} worker" },
            { "ipo.hq.workers.other", "{0} workers" },
            { "ipo.hq.candidate", "{0} · {1} · {2}" },
            { "ipo.hq.candidateNoPlace", "{0} · {1}" },
            {
                "ipo.hq.nobody",
                "No business of its kind can take it in today. Let it find a home: it keeps looking every day for {0} days."
            },
            {
                "ipo.hq.waitsArea",
                "An industry area has no other building to move to. The company waits up to {0} days for its main building to be switched back on or rebuilt; until then its price falls {1}% a day."
            },
            {
                "ipo.hq.waitsFactory",
                "A unique factory has no other building to move to. The company waits up to {0} days for the factory to be switched back on or rebuilt; until then its price falls {1}% a day."
            },
            { "ipo.hq.moveHere", "Move here" },
            { "ipo.hq.view", "View" },
            { "ipo.hq.findHome", "Let it find a home" },
            { "ipo.hq.wait", "Wait for it" },
            { "ipo.hq.close", "Close it at {0} a share" },
            { "ipo.hq.dontShow", "Don't show dialogs for local companies" },
            { "ipo.dialog.congrats", "Congratulations!" },
            { "ipo.dialog.title", "{0} is going public" },
            { "ipo.dialog.where.crossDistrict", "{0} · on {1} at {2}, {3}" },
            { "ipo.dialog.where.cross", "{0} · on {1} at {2}" },
            { "ipo.dialog.where.streetDistrict", "{0} · on {1}, {2}" },
            { "ipo.dialog.where.street", "{0} · on {1}" },
            { "ipo.dialog.where.district", "{0} · in {1}" },
            { "ipo.dialog.lead", "A business your city grew is listing on the Stock Exchange." },
            {
                "ipo.dialog.lead.Area",
                "An industry area your city grew is listing on the Stock Exchange."
            },
            {
                "ipo.dialog.lead.Factory",
                "A unique factory your city built is listing on the Stock Exchange."
            },
            { "company.kind.area", "{0} industry area" },
            { "ipo.dialog.price", "Offering price" },
            { "ipo.dialog.price.value", "{0} a share" },
            { "ipo.dialog.window", "Offering window" },
            { "ipo.dialog.window.value.one", "{0} day · until {1}" },
            { "ipo.dialog.window.value.other", "{0} days · until {1}" },
            { "ipo.dialog.canBuy", "The city can buy" },
            { "ipo.dialog.canBuy.value", "up to {0} shares (a {1}% stake, {2})" },
            { "ipo.dialog.firstDay", "First trading day" },
            { "ipo.dialog.firstDay.value", "{0} · the price then moves freely" },
            {
                "ipo.dialog.smallPrint",
                "The headquarters is now a Historical building. Closing this changes nothing: the listing stays in Economy → Investments and the offering price holds for the window."
            },
            {
                "ipo.dialog.smallPrint.site",
                "Closing this changes nothing: the listing stays in Economy → Investments and the offering price holds for the window."
            },
            { "ipo.dialog.buy", "Buy at the offering price" },
            { "ipo.dialog.view", "View headquarters" },
            { "ipo.dialog.dontShow", "Don't show this for future IPOs" },
            { "ipo.dialog.closeTip", "Close (the listing stays; nothing else changes)" },
            {
                "options.ipo.dialog",
                "Show dialogs for local companies (going public, a lost headquarters)"
            },
            { "options.ipo.group.Listing", "Local IPOs: when companies list" },
            { "options.ipo.group.Candidates", "Local IPOs: which businesses can list" },
            { "options.ipo.group.Prices", "Local IPOs: prices" },
            { "options.ipo.group.BuyoutsAndClosing", "Local IPOs: buy-outs and closing" },
            { "options.ipo.group.Market", "Local IPOs: the finer workings (dev builds only)" },
            { "options.ipo.group.Presets", "Local IPOs: presets" },
            { "options.ipo.preset", "Preset" },
            { "options.ipo.preset.new", "New Preset" },
            { "options.ipo.preset.name.LessLikely", "Less likely" },
            { "options.ipo.preset.name.Default", "Default" },
            { "options.ipo.preset.name.MoreLikely", "More likely" },
            { "options.ipo.preset.suggest", "My preset" },
            { "options.ipo.preset.saveAs", "Save as…" },
            { "options.ipo.preset.delete", "Delete" },
            { "options.ipo.preset.saveTitle", "Save Local IPOs preset as…" },
            { "options.ipo.preset.ok", "OK" },
            { "options.ipo.preset.cancel", "Cancel" },
            {
                "options.ipo.preset.tip",
                "The player's Local IPOs values all at once. Changing any value makes it a New Preset; Save as… keeps it under a name."
            },
            { "options.ipo.preset.LessLikely", "Less likely" },
            { "options.ipo.preset.Default", "Defaults" },
            { "options.ipo.preset.MoreLikely", "More likely" },
            {
                "options.ipo.preset.tip.Listing",
                "Less likely: fewer IPOs, later. More likely: more IPOs, sooner. Defaults: the values above as they come."
            },
            {
                "options.ipo.preset.tip.Candidates",
                "Less likely: only the steadiest, largest businesses can list. More likely: smaller and newer ones can too. Defaults: the values above as they come."
            },
            {
                "options.ipo.preset.tip.Prices",
                "Less likely: calmer first days and a short offering window. More likely: bigger first-day jumps and a longer window. Defaults: the values above as they come."
            },
            {
                "options.ipo.preset.tip.BuyoutsAndClosing",
                "Less likely: rare buy-outs with small premiums, a short grace period. More likely: more buy-outs with larger premiums, a long grace period. Defaults: the values above as they come."
            },
            { "options.ipo.preset.tip.Market", "Puts this section's values back as they come." },
            { "options.ipo.min", "Min {0}" },
            { "options.ipo.max", "Max {0}" },
            { "options.ipo.field.tip", "Type a number, then press Enter" },
            { "options.ipo.exchangeLevel", "Stock Exchange level before any IPO: {0}" },
            {
                "options.ipo.gateSquares",
                "Squares of a kind of business to unlock its listings: {0}"
            },
            {
                "options.ipo.slotDoublingBase",
                "Top-level buildings for a kind's second listing slot: {0}"
            },
            {
                "options.ipo.listingsPerTile",
                "Local listings for each map tile the city owns: {0}"
            },
            { "options.ipo.listingCap", "Most local companies listed at once: {0}" },
            { "options.ipo.maxIposPerYear", "Most IPOs in a year: {0}" },
            { "options.ipo.slotFillDays", "Days an open listing slot waits on average: {0}" },
            { "options.ipo.drawEveryDays", "Days between the rolls for IPOs and buy-outs: {0}" },
            { "options.ipo.healthyDays", "Healthy days a business needs to go public: {0}" },
            {
                "options.ipo.topEmployersPercent",
                "A business must be among the largest {0}% of its kind by workers"
            },
            { "options.ipo.minWorkers", "Workers any business needs to go public: {0}" },
            {
                "options.ipo.specialisedMinWorkers",
                "Workers a zoned farm, forest, oil or ore business needs: {0}"
            },
            {
                "options.ipo.shortlistSize",
                "The draw picks from the {0} largest candidates of each kind"
            },
            {
                "options.ipo.sizeWeightPercent",
                "How much a candidate's workers count in the draw: {0}%"
            },
            {
                "options.ipo.maxVacancyPercent",
                "Most jobs a healthy business may leave unfilled: {0}%"
            },
            { "options.ipo.landValueFloor", "Land value a shop or office needs: {0}" },
            { "options.ipo.areaMinLevel", "Industry area level to go public: {0}" },
            {
                "options.ipo.factoryMinProductionPercent",
                "Production a unique factory needs: {0}%"
            },
            {
                "options.ipo.profitWeeks",
                "Weeks an industry area's or factory's profit is averaged over: {0}"
            },
            { "options.ipo.offerDays", "Days the city can buy at the offering price: {0}" },
            { "options.ipo.priceToEarnings", "Offering price: earnings × {0}" },
            { "options.ipo.cityStakePercent", "The city's 1,000 shares are {0}% of a company" },
            { "options.ipo.popAveragePercent", "First-day jump on average: {0}%" },
            { "options.ipo.popSpreadPercent", "How much the first-day jump varies: {0}%" },
            {
                "options.ipo.buyoutPercentPerYear",
                "A listed company's chance of a buy-out each year: {0}%"
            },
            { "options.ipo.buyoutMinDaysListed", "No buy-out in a company's first {0} days" },
            { "options.ipo.buyoutPremiumAveragePercent", "Buy-out premium on average: {0}%" },
            {
                "options.ipo.buyoutPremiumSpreadPercent",
                "How much the buy-out premium varies: {0}%"
            },
            {
                "options.ipo.homeGraceDays",
                "Days a company without a headquarters stays listed: {0}"
            },
            {
                "options.ipo.steadyPercent",
                "Share of the healthy days a candidate must keep: {0}%"
            },
            { "options.ipo.badDayCost", "Healthy days lost for one bad day: {0}" },
            { "options.ipo.dailySwingPercent", "A company's daily swing: {0}%" },
            {
                "options.ipo.newListingVolatilityPercent",
                "A new listing's swing on its first day, settling over a year: {0}% of the daily swing"
            },
            {
                "options.ipo.fairPullPercent",
                "Daily pull towards what the business is worth: {0}%"
            },
            { "options.ipo.maxDailyMovePercent", "Most a price moves in a day: {0}%" },
            { "options.ipo.homelessFallPercent", "Daily fall without a headquarters: {0}%" },
            { "options.ipo.popMinPercent", "Lowest first-day jump: {0}%" },
            { "options.ipo.popMaxPercent", "Highest first-day jump: {0}%" },
            { "options.ipo.buyoutPremiumMinPercent", "Lowest buy-out premium: {0}%" },
            { "options.ipo.buyoutPremiumMaxPercent", "Highest buy-out premium: {0}%" },
            {
                "company.description",
                "{0} is a company from your own city. It went public on the Stock Exchange, and the city can hold up to {1}% of it."
            },
            { "bond.owed", "Owed: loans {0} + bonds {1} = {2} · {3} annual income (cap {4}×)" },
            // Chirper notices
            { "notice.sender.brokerage", "City Brokerage" },
            { "notice.sender.treasury", "City Treasury" },
            { "notice.tag.orders", "#orders" },
            { "notice.tag.bonds", "#citybonds" },
            { "notice.tagged", "{0} {1}" },
            { "notice.title.limit", "Limit buy" },
            { "notice.title.stopLoss", "Stop-loss" },
            { "notice.title.takeProfit", "Take-profit" },
            { "notice.title.trailingStop", "Trailing stop" },
            {
                "notice.filled.limit",
                "Limit buy filled: bought {0} {1} at {2} (limit {3}) for {4}."
            },
            {
                "notice.filled.stopLoss",
                "Stop-loss filled: sold {0} {1} at {2} (stop {3}) for {4}."
            },
            {
                "notice.filled.takeProfit",
                "Take-profit filled: sold {0} {1} at {2} (target {3}) for {4}."
            },
            {
                "notice.filled.trailingStop",
                "Trailing stop filled: sold {0} {1} at {2} (stop {3}) for {4}."
            },
            { "notice.expired.one", "{0} for {1} {2} expired after {3} day without filling." },
            { "notice.expired.other", "{0} for {1} {2} expired after {3} days without filling." },
            { "notice.cancelled", "{0} for {1} {2} canceled: {3}." },
            { "notice.why.funds", "not enough cash" },
            { "notice.why.fundsNeeds", "not enough cash (needs {0})" },
            { "notice.why.shareLimit", "the exchange has no more shares to sell" },
            { "notice.why.noShares", "the city no longer holds any {0}" },
            { "notice.why.cancelled", "canceled" },
            { "notice.bond.matured", "Bond #{0} repaid at maturity: {1}." },
            {
                "notice.bond.maturedCoupon",
                "Bond #{0} repaid at maturity: {1} plus the last {2} coupon."
            },
            { "notice.bond.coupon", "Bond #{0} coupon paid: {1} ({2} of {3} left)." },
            {
                "notice.bond.dueSoon.one",
                "Bond #{0} is repaid in {1} week: {2}. The city has {3}."
            },
            {
                "notice.bond.dueSoon.other",
                "Bond #{0} is repaid in {1} weeks: {2}. The city has {3}."
            },
            { "notice.bond.covered", "Bond #{0} was repaid with a new bond, #{1}: {2} at {3}." },
            {
                "notice.index.restored",
                "Your Index shares ({0}) are back. They were kept safe while Finance Overhaul was off."
            },
            { "notice.summary", "{0} order updates today: {1}. Details in Economy → Investments." },
            { "notice.summary.filled", "{0} filled ({1})" },
            { "notice.summary.expired", "{0} expired ({1})" },
            { "notice.summary.cancelled", "{0} canceled ({1})" },
            // Welcome back dialog
            { "welcome.title", "Welcome back" },
            { "welcome.lead.one", "Finance Overhaul was off for {0} day in this city." },
            { "welcome.lead.other", "Finance Overhaul was off for {0} days in this city." },
            {
                "welcome.ask",
                "Your city bonds did not make their payments while it was off. How do you want to handle them?"
            },
            { "welcome.pay", "Pay what was missed ({0})" },
            {
                "welcome.payHelp.one",
                "Pays the {0} day of bond payments today, as if the mod had been on."
            },
            {
                "welcome.payHelp.other",
                "Pays the {0} days of bond payments today, as if the mod had been on."
            },
            { "welcome.skip", "Start fresh from today" },
            {
                "welcome.skipHelp",
                "Skips the missed payments. Payments carry on as normal from today."
            },
            { "welcome.footer", "This choice only affects this city." },
            { "welcome.close.tip", "Close: start fresh from today (the default)" },
            {
                "welcome.matured",
                "A bond reached its end while the mod was off: its {0} is repaid today either way."
            },
            { "welcome.indexBack", "Your Index shares ({0}) are back." },
            { "welcome.late.title", "Bond payments are late" },
            { "welcome.late.lead.one", "Your city bonds are {0} day behind on their payments." },
            { "welcome.late.lead.other", "Your city bonds are {0} days behind on their payments." },
            {
                "welcome.late.ask",
                "The payments were not being taken in this city. How do you want to handle them?"
            },
            { "welcome.late.payHelp.one", "Pays the {0} day of bond payments today." },
            { "welcome.late.payHelp.other", "Pays the {0} days of bond payments today." },
            {
                "welcome.late.matured",
                "A bond reached its end in that time: its {0} is repaid today either way."
            },
            // Content Manager and Options page
            {
                "mod.description",
                "Stock Exchange overhaul for Financial Districts: limit, stop-loss, take-profit and trailing stop orders, a Stock Monitor, an Index stock, city bonds, a live LED ticker and Chirper notices."
            },
            { "options.ticker.live", "Live Stock Exchange ticker (visual only)" },
            { "options.ticker.shows", "Stock Exchange ticker shows" },
            { "options.ticker.shows.pills", "As the change pills show it (% or ₡)" },
            { "options.ticker.shows.percent", "Change % (+3.22%)" },
            { "options.ticker.shows.price", "Price and ₡ change (₡951 +₡30)" },
            {
                "options.ticker.infoViews",
                "Show the LED ticker in info views (traffic, population…)"
            },
            { "options.ticker.brightness", "LED ticker brightness" },
            { "options.ticker.brightness.classic", "Classic" },
            { "options.ticker.brightness.bright", "Bright" },
            { "options.ticker.brightness.brightest", "Brightest (daylight)" },
            { "options.orders.lifetime", "Orders stay open for (new orders)" },
            {
                "options.investmentList.syncSort",
                "Link the Investments list and the Stock Monitor (sort and ₡ / %)"
            },
            {
                "options.investmentList.syncSort.tip",
                "On (default): one sort and one ₡ / % for both windows and the Stock Exchange boards; changing one changes all. Off: the Investments list keeps its own."
            },
            { "options.notices", "Order and bond notices in Chirper" },
            { "options.notices.coupons", "Also chirp every bond coupon" },
            { "options.flags", "Feature flags (dev builds only)" },
            { "options.flag.limit", "Orders: Limit buys" },
            { "options.flag.stopLoss", "Orders: Stop-loss sells" },
            { "options.flag.takeProfit", "Orders: Take-profit sells" },
            { "options.flag.trailingStop", "Orders: Trailing stop sells" },
            { "options.flag.monitor", "Stock Monitor window" },
            { "options.flag.charts", "Share value charts in the Stock Monitor style" },
            { "options.flag.index", "Index stock (adds an investment to saves)" },
            { "options.flag.bonds", "City bonds (sell bonds to raise money; adds mod save data)" },
            {
                "options.flag.investmentList",
                "Investments list and research (being built: one list in place of the two)"
            },
            {
                "options.flag.testStock",
                "Dev: Test Stock (TST) for game UI tests (adds a listing; use a test save)"
            },
            { "options.copyBuildInfo", "Copy build info" },
            { "options.copiedBuildInfo", "Copied build info" },
        };
    }
}
