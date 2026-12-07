# Stock Monitor

## Value

A floating, see-through window that watches every listed stock while the player keeps building —
like a phone stocks app, styled like the City Vitals window players already know.

## List window (shipped)

- **Open it** with the round button in the top-left mod row (drag it with either mouse button to
  move it; the place is remembered). The button looks pressed while the window is open.
- **Window:** centred title, the game's close button and its small in-window gear (the Chirper's
  settings gear; the ringed round one is the game's main options button), a dark background behind
  the rows (35% by default; the gear cycles 35% → 60% → 90% → 0% until the settings popover ships).
  Drag the title to move it; the position is remembered. Esc closes the settings popover if it is
  open, then the window, taking its turn before the game's pause menu; while the game's Buy/Sell
  dialog is open Esc closes that first, as in the game (a prefix on `GameKeyShortcuts.Escape`; game
  UI scenario 60).
- **Filters:** a tab group (`FoToggleTabs`, drawn as the game's tab strip) All · Portfolio (stocks
  the city holds) · Orders (stocks with open orders). **Sort** (click it) cycles Change (biggest
  gain first) → Symbol → Price → Value held. Change follows what the pills show and names its unit:
  "Sort: Change %" with % pills; with ₡ pills it orders by that ₡ amount and reads "Sort: Change ₡"
  (a cheap stock with a big % move is a small ₡ move); proved over 2,000 random lists, checked in
  scenario 45.
- **Sort direction:** a ▼/▲ button right of "Sort: …" flips the order (highest or Z first ↔ lowest
  or A first). Each sort starts in its natural direction (Change, Price, Value held highest first;
  Symbol A→Z); ties stay A→Z. Kept per player (`monitor.sortReversed`). Proved over 2,000 random
  lists for every sort (`MonitorSortDirectionTests`); game UI scenario 45 flips it in game.
- **Rows:** ticker symbol (same as the LED board; unique per stock, see
  [Brokerage mechanics map](./brokerage-mechanics-map.md)) and name; a cyan dot when the city holds
  it and a gold "N orders" badge for open orders; a sparkline of the game's 30 daily prices with a
  dashed line at yesterday's price, coloured by the change rate; today's price in whole ₡; a change
  pill with the game's change rate (the same number as the Economy panel and the LED), green / red /
  grey for 0.00, black text.
- Up to 10 rows show at once; the list scrolls with the mouse wheel. Footer: "Daily close · date".

## Edge fades (2026-11-27)

The list follows the scrolling-list rule (Figma band 12 option A): at an edge with more rows past
it, the rows dissolve as they reach it, so a cut-off row says there is more. The window is
see-through, so the rows fade themselves (Kit `FoScrollFade`, each row's opacity from
`ScrollFade.RowOpacity`, over a row's height) rather than a band in the panel's colour as the bonds
list has. The Investments overview's City and Feed lists fade the same way. Scenario 45
`expect-fade` checks the top and bottom rows at the top and after a scroll.

The Kit's `FoScrollList` puts the rule in one place for a list the mod builds: the wheel, the
scrollbar shown only while there is more than fits (`FoScrollbar`), the edge fade (rows fading
themselves, or `Bands(colour)` for cards too tall to fade whole on a plain panel), and `Rebuild`,
which draws the rows again without losing the player's place. `FoScrollList.Keep` does the last part
for a list the game owns (Your Portfolio's orders). Every list the mod builds uses it: the bonds
list, the Stock Monitor, the overview's City and Feed lists and the Invest dialog's chirps.

## Orders tab (shipped)

The Orders tab lists the orders themselves, grouped by stock (Figma band 10, pins 13 to 20). The tab
shows how many are open on the stocks listed, "Orders (6)", on every tab.

- **A line per order** under its stock's row: a bar and the side and type in the side's colour ("BUY
  · Limit", "SELL · Take-profit"), how far today's price is from the trigger at the right ("₡42 away
  · 4.5%": whole ₡, cents under ₡1, and % of today's price), then the Your Portfolio card's wording
  ("50 shares at or below ₡900 · 89 days left"). Buys use the game's gain colour, sells its loss
  colour. The gold count badge is not shown here.
- **Paused:** an order whose type is switched off in Options is muted, reads "· paused in Options"
  and shows no distance, because it cannot trigger (it also does not expire while paused).
- **Compact rows:** one line per order in the short form, "BUY ≤ ₡900 · 50 shares · 89 days left",
  with the ₡ distance at the right.
- **Nothing is cut off:** a line that is too wide is scaled down, then wrapped, and the row grows.
  The window is as tall as its rows, up to the height of ten plain rows, then scrolls.
- **Its own sort:** rows are grouped by stock, so Change, Price and Value held are not offered (they
  are stock numbers that say nothing about an order). The tab cycles Nearest (closest active order
  to its trigger; default) → Expires (fewest days left) → Symbol. The key orders the groups, each
  ranked by its best active order, and the lines inside them; with Symbol the lines stay nearest
  first. Paused orders go last, and a group with only paused orders goes to the end. The direction
  button flips groups and lines together. Ties: symbol, then the order placed first.
- **Remembered apart:** the Orders sort is kept per player in `monitor.ordersSort` and
  `monitor.ordersSortReversed`; All and Portfolio keep sharing `monitor.sort`. Switching tabs never
  changes either.
- Rules and wording: `MonitorOrders` (`MonitorOrdersTests`); game UI scenario 54.

## A click opens the Invest dialog (2026-11-26)

Click a row (or click it twice quickly): the game's Invest dialog opens for that stock, on Buy, or
on Sell when the city may buy no more (`OrderTicket.NothingToBuy`). The Monitor keeps its list, sort
and filters as they were (scenario 62). The dialog shows what the Monitor's own detail view used to,
so there is one place to look at a stock and trade it:

- **Chart:** **7D** or **30D** tabs (a secondary tab group) on the game's chart, in the Monitor's
  style (`ShareChartView`): line, shaded area, dashed line at yesterday's price, ₡ grid, hover. The
  range is remembered while the game runs (`ShareChartOverlay.DialogDays`).
- **Change:** beside "Current value: ₡X / share", the change in ₡ and % — the game's change rate,
  the same measure as the row's pill.
- **Stats** (`FO/StatGrid`, three rows between the description and the trade): yesterday, the
  range's high and low; shares held, avg cost / share ([Cost basis](./cost-basis.md)), the value
  held; gain or loss like Your Portfolio ("—" with no shares) and **Open orders** across two cells
  ("BUY ≤ ₡95 · SELL ≥ ₡125 (target)", or "3 open (see Your Portfolio)"). Each value is
  right-aligned in the space its label leaves and shrinks slightly (never below 0.6) rather than
  being cut off; scenario `33-tst-monitor-orders-fit` checks it with three open orders.
- The dialog grows by the stats' height and is centred again whenever it grows, so it stays on
  screen.

The Monitor's detail view (« All stocks, its own chart, stats and Buy / Sell buttons) is gone: it
showed the same stock in a second place and needed a second click to trade.

## Hover (shipped)

Over any row sparkline (and the Invest dialog's chart): a crosshair, a dot on the line and a bubble
with that day's price ("Oil · 8 days ago · ₡925", "today", "yesterday"), like City Vitals' value
bubble. Hit-testing runs only while the mouse is over the window.

## Opacity and hover

The window is drawn on the game's own window art (`MenuPanel`: grey, with its title band), as City
Vitals and the game's panels are; until 2026-11-25 it was a near-black fill.

Like City Vitals' "Transparent Unhovered": the whole window sits at the chosen opacity and turns
fully solid while the mouse is over it (`monitor.transparentUnhovered`, on by default), its
background included, so nothing of the city shows through while reading it (City Vitals' panel is
opaque under the mouse too; the background was 90% until 2026-11-25). Background, text, pills and
charts fade together, as City Vitals' panel does. The window never goes below 15%, so it can always
be found again.

## Settings popover (shipped)

The gear opens a popover beside the window (it follows the window, and flips to the left near the
screen edge):

- **Window opacity** slider, 0% to 90% in 5% steps; the window is drawn at no less than 15%.
- **Solid while the mouse is over it** (City Vitals' "Transparent Unhovered").
- **Compact rows (hide names):** one line per stock — symbol, sparkline, price, pill.
- **Show sparklines.**
- **Reset button position:** puts the round toolbar button back at its default place (the saved
  position is cleared, so it follows the default again).
- **Change as ₡ instead of %:** the pill shows the same change as the % pill (the game's change
  rate) in ₡ — `price × r ÷ (1 + r)`, cents under ₡10 — so both modes always agree in sign and
  colour (unit tested over 5,000 random cases). Clicking any row's pill flips this too.
- **Stocks shown:** a checkbox per listed stock, kept by prefab name (the same in every language).

All of it is kept per player in the settings file (`monitor.compact`, `monitor.sparklines`,
`monitor.change`, `monitor.hidden`, …), never in the city save.

## Share value charts (shipped)

The game's own "Share value" charts — in the Invest dialog and in the Economy panel's hover tooltip
— are drawn in the same style as the Monitor (`ShareChartView`): line and shaded area coloured by
the change rate, dashed line at yesterday's price, ₡ grid on the right, "30 days ago … today", and
the same hover (crosshair, dot, "Oil · 8 days ago · ₡925").

- **Fit:** the vanilla `UIGraph` stays in place (layouts do not move), and so does the game's dark
  chart panel. Its `GraphParent` sliced sprite draws about 9 UI units wider than the graph on each
  side and stops about 21 short of its bottom (measured in game at 1920×1200), so the chart is drawn
  inside that panel with no background of its own.
- **Updates:** after each vanilla update (`BuySellInvestmentPanel.UpdateBindings`,
  `InvestmentTooltip.Update`) the mod draws its chart and clears the curve the game just added. The
  tooltip updates every frame, so the chart redraws only when its stock or prices change.
- **Flag:** **Share value charts in the Stock Monitor style** (`shareChartsEnabled`, on by default).
  Off — and on mod disable or hot reload — the overlay is removed and the game redraws its own chart
  on its next update.

## One colour rule

Green, red and grey everywhere — row pills (% and ₡), row sparklines, the dialog's change and chart,
and the Invest dialog / tooltip charts — follow **one measure: the game's change rate**, the number
the Economy panel shows as "Change rate" and the LED board shows (`CalculateChangeRate(…, 5)`, a
short trend over the last few days, not just since yesterday). 0.00 is grey, as on the LED. The
dashed line marks yesterday's price as a reference only. **One ₡-change rule everywhere:** every ₡
change (Monitor pills, the dialog's change, the LED "price and ₡ change" mode, the ₡ sort) comes
from `StockMonitor.ChangeAmount` = price × r / (1 + r), shown with cents up to ₡9.99 and whole ₡
from ₡10 (decided on the rounded value, so never "₡10.00"); proved over 5,000 quotes in
`OneCurrencyChangeRuleTests`. The dashed line is drawn as thick as the price line (dash and gap 3×
that thickness), stays on top of the shaded area and of the grid lines, so it survives the chart
being scaled down in every view (sparklines, share charts; `SparklineTests`).

## History limit

The game keeps exactly 30 daily prices per stock (`Investment.kPastValueCount`), so the monitor's
history is 7 to 30 days. Longer, mod-recorded history (6M–10Y) is parked.

## Save and reload safety

UI only: nothing is written to the city save. The open state, window and button positions, filter,
sort and opacity are kept per player in the settings file (`monitor.*` keys). It lives on the ticker
root, so a level unload or a DLL hot reload removes it and rebuilds it; UI left by an older assembly
is removed by name. Prices move once per game day, so rows are rebuilt only when a cheap signature
(day, holdings, open orders, filter, sort) changes, checked twice a second while open.

## Options flag (temporary)

**Stock Monitor window** — on by default. Off removes the button and the window at once.

## Later steps

## Code

- Rules: `StockMonitor`, `Sparkline`, `StockMonitorSettings` in the Market library (unit tested).
- Host: `StockMonitorHost` (`mod/Windows/StockMonitorWindow.cs`), added to the ticker root.
- Game UI scenarios `27-stock-monitor-list`, `29-tst-stock-monitor-detail` and
  `62-monitor-click-opens-dialog` (UI only: no days advanced, no trades).
- Dialog numbers and wording: `StockDetail` (Market, unit tested); host
  `mod/Investments/OrderTicket.Info.cs`, grid `mod/Kit/FoStatGrid.cs`.
- Share charts: `mod/Investments/ShareChart.cs`; scenario `32-tst-share-chart-dialog`.
- Figma: UI Map band 10; component `FO/ShareChart` restyled to match.
