# What's new in 0.3.0

The third release is about [city bonds](./city-bonds.md): they grow with your Stock Exchange, and a
repayment the city cannot afford no longer takes it straight into debt. The Stock Monitor's button
goes where you want it. Your saves carry over: nothing to do but update.

## New

- **Bonds grow with the Stock Exchange:** how much the city may owe and how long a bond can run now
  depend on the city's Stock Exchange. Without one: 52-week bonds, up to half the city's annual
  income. With one: 1× and 104 weeks; at level 3, 2× and 260 weeks; at level 5, 3× and a new
  **520-week bond**. A term that is not open yet is grayed out; hover it to see what unlocks it. See
  [What the Stock Exchange unlocks](./city-bonds.md#what-the-stock-exchange-unlocks).
- **A bond is due:** when a bond reaches its end and the city cannot afford to repay it, the game
  pauses and asks. Sell a new bond of the same amount to cover it, and the city pays only the last
  coupon that day; or pay it in full. City Treasury warns you four weeks and one week ahead. See
  [When a bond is repaid](./city-bonds.md#when-a-bond-is-repaid).
- **Move the Stock Monitor's button:** drag the round button with the left mouse button to put it
  anywhere on screen. **Reset button position** in the monitor's settings puts it back.

## Changed

- **Bonds you already sold are not changed** by the new limits: each runs to its end as agreed. A
  city that owes more than its new limit just cannot sell more until it owes less.
- **A bond card's Total** is the amount plus all the interest still to pay, as on the game's loan
  cards. Hover **Pay Now** to see what paying the bond off today costs.
- **The Stock Monitor's settings button** is the small gear the game uses inside its own windows,
  the size of the close button beside it.

## Fixed

- **Bonds are paid in every city.** In a city where the Stock Exchange was not unlocked yet, a bond
  could be sold but its coupons and its repayment were never taken. Such a city is asked once, when
  it loads, whether to pay what is late or start fresh from today.
- The **Bonds you owe** list stays where you scrolled it; it jumped back to the first bond every new
  day and after a sale.
- Without the Industries DLC, the Investments tab no longer shows a **Unique factories** card: no
  unique factory can be built without it.
- In the Stock Monitor's settings, a four-letter symbol under **Stocks shown** no longer runs into
  the checkbox beside it.

The full list is in the
[changelog](https://github.com/betsalel-williamson/CSL-Finance-Overhaul/blob/main/CHANGELOG.md).

## Earlier: 0.2.0

The second release added two big features and polished almost everything from 0.1.0.

### New

- **[Updated Investments tab](./investments-tab.md):** Economy → Investments now shows every stock
  in one list, with your holdings, average cost, gain and open orders on each line, and an overview
  beside it with five views: Market, Portfolio, Heatmap, City and Feed.
- **[Local IPOs](./local-ipos.md):** a business that has done well in your city for a long time can
  go public. Buy in at the offering price, follow it from its building, and watch it trade. Going
  public cards at the end of the list show what each kind of business still needs, as a checklist.
  When a company loses its headquarters, you choose where it moves.
- **Chirps tab** in the Invest dialog: what Chirper said about that stock lately (see
  [Buying, selling and orders](./trading-and-orders.md#chirps)).
- **Buy | Sell tabs** in the Invest dialog: turn an open dialog from buying to selling without
  closing it.
- **Stock Monitor Orders tab:** every open order, how far its stock is from the trigger, and when it
  ends.

### Changed

- **% or points, everywhere at once:** a click on any change pill switches every pill between % and
  ₡ (points), and the Stock Exchange's LED boards follow. The Investments tab and the Stock Monitor
  share one sort and one % / ₡ by default; Options can unlink them.
- **Group** splits the Investments list into Your portfolio, Local companies, Other stocks and
  Locked stocks.
- **Stock Monitor:** a click on a stock opens the game's Invest dialog with its chart and stats; Esc
  closes the window; it is solid under the mouse; its list fades at the edges when there is more to
  scroll.
- **City bonds** look like the game's loan cards, pay their coupon every week like loans do, have
  terms in weeks (52, 104 or 260) and a name you can type.
- **The game's look:** the mod's windows, tabs, pills, charts and numbers use the game's own colors,
  fonts and controls.

### Fixed

- The Buy dialog no longer ignores clicks when there is nothing left to buy.
- "1 share", not "1 shares".
- The LED ticker follows a Stock Exchange that was turned or moved.
- Two copies of the mod switched on: the mod asks which to keep.

## Enjoying Finance Overhaul?

Please **rate it**, **add it to your favorites** and **leave a comment** on the
[Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3840721874): it helps other
players find it, and every comment is read. Ideas and problems are welcome on
[Discord](https://discord.com/channels/1024242828114673724/1571077936797192243).
