# Changelog

## 0.3.0

City bonds grow with the city's Stock Exchange, a repayment the city cannot afford asks first, and
the Stock Monitor's button goes where you want it. Your saves carry over. Player guide, with a
What's new page: https://betsalel-williamson.github.io/CSL-Finance-Overhaul/

### City bonds

- Bonds open up as the city's Stock Exchange grows. Without one the city can sell 52-week bonds and
  owe up to half its annual income; a Stock Exchange raises that to 1× and adds 104 weeks, level 3
  to 2× and 260 weeks, level 5 to 3× and a new 520-week bond. A term that is not open yet is grayed
  out and its tooltip says what unlocks it; the amount hint names the next step. Bonds already sold
  are not changed. Before this, every city could sell any term up to 3× its income.
- When a bond reaches its end and the city cannot afford to repay it, the game pauses and asks
  instead of taking the city straight into debt: sell a new bond of the same amount to cover it (the
  city then pays only the last coupon), or pay it in full. City Treasury also warns four weeks and
  one week ahead when a repayment is more than the city has in cash.
- Bonds are now paid in every city. In a city where the Stock Exchange was not unlocked yet, a bond
  could be sold but its weekly coupons and its repayment were never taken. Such a city is asked
  once, when it loads, whether to pay what is late or start fresh from today; a bond that reached
  its end is repaid either way.
- A bond card's Total is the amount plus all the interest still to pay, as on a loan card; the Pay
  Now button's tooltip says what paying today costs.
- The "Bonds you owe" list stays where you scrolled it. It jumped back to its first bond whenever
  its cards were redrawn (every new day, and after a sale).

### Stock Monitor

- The round button moves when you drag it with the left mouse button (the right button still works).
  A plain click opens and closes the window as before.
- The settings have a "Reset button position" button that puts the round button back where it
  started.
- The settings button is the small gear the game uses inside its own windows (as on the Chirper),
  the size of the close button beside it, not the ringed button of the game's main options.
- Under "Stocks shown" in the settings, a stock with a four-letter symbol (a local company such as
  BOTB) ran into the checkbox beside it. The list now uses as many columns as the longest symbol
  allows.

### Local IPOs

- Without the Industries DLC, Economy → Investments no longer shows a "Unique factories" card under
  Local companies: no unique factory can be built without the DLC.

## 0.2.0

Two big features and a polish of almost everything from 0.1.0. Player guide, with a What's new page:
https://betsalel-williamson.github.io/CSL-Finance-Overhaul/

### The Investments tab

- The updated Economy → Investments tab shows every stock in one list: coin, symbol and name, a
  30-day line, price and change, and for a holding the shares, average cost and gain since bought;
  open orders sit under their stock with Cancel and the days left. All, Owned, Orders, Local and
  Locked tabs, Group (Your portfolio, Local companies, Other stocks, Locked stocks), and the Stock
  Monitor's sorts with a direction button. A click on a line opens the Invest dialog.
- An overview beside it with five views: Market (the market index, its 7 or 30 day chart, today's
  top gainers and losers), Portfolio (value, today and since bought, a chart, a donut of holdings,
  open orders), Heatmap (a treemap sized by market value, colored by today's or the 7 or 30 day
  change), City (the city figure behind each stock and what moves it) and Feed (what is coming up
  and what happened lately; a chirp opens in the Chirper).
- One % / ₡ switch: a click on any change pill turns every pill, and the Stock Exchange's LED boards
  follow (new default in Options → "Stock Exchange ticker shows"). The tab and the Stock Monitor
  share one sort and one % / ₡ by default; Options can unlink them.

### Local IPOs

- A business that has done well for a year can go public: shops, offices and industry at the top
  level of their kind, industry areas at level 3 and unique factories at full production, once the
  Stock Exchange reaches level 2. Rare by design: at most two a year.
- The IPO: a City Brokerage chirp and a dialog (View headquarters), a 7-day offering window at a
  price from what the business earns (the city can buy up to 1,000 shares, a 10% stake), a first
  trading day that opens up or down, then a price that follows the business every day.
- The company's building is marked Historical and its panel shows the listing with Buy, Sell and
  Show in Investments. Buy-outs at a premium now and then; a company that loses its headquarters
  moves to another business of its kind, or closes after 90 days and pays the city its last price.
- When a company's headquarters is lost the game pauses and you choose: move it to any business of
  its kind (best earners first), let it find a home on its own, or close it at today's price.
- A new listing swings twice as much on its first trading day, settling to normal over its first
  year. During the offering window the IPO dialog opens again from the company's building panel
  (Offering) or its Coming up item in the Feed.
- Players updating from 0.1.0 meet Local IPOs once, with the choice to keep them on or turn them
  off; Local IPOs is an option for everyone.
- Every value is an option, with Less likely, Default and More likely presets and your own saved
  ones. Companies are kept in the save and come back with your shares after time without the mod.
- The Investments tab's All and Local filters end with Going public: a card per kind of business in
  your city. A click opens its checklist of what a business needs to list (squares, top level,
  workers, staffing, land value, a steady year), ticked from the business closest to listing;
  folded, it says how many are met and what is next. Under the cards, the city's rules, ticked.

### Invest dialog

- Buy | Sell tabs turn an open dialog from buying to selling and back; Sell is grayed out, with a
  tooltip, when the city holds none.
- A Chirps tab: what Chirper said about the stock lately (the game's rising and falling chirps and
  the mod's notices).
- The stats the Stock Monitor's detail page had: 7D | 30D on the chart, the change since yesterday,
  yesterday, the 30-day high and low, shares owned, average cost, value held, gain, open orders. The
  dialog stays centered as it grows. The game's own look for tabs, fields, charts and colors.
- A Buy dialog with nothing left to buy no longer ignores every click: Buy is grayed out, and a Buy
  dialog opened anyway turns to Sell.

### Stock Monitor

- A click on a stock opens the game's Invest dialog. An Orders tab lists every open order with how
  far its stock is from the trigger and the days left, sorted by nearest, soonest or symbol.
- The game's gray window and caption, solid under the mouse, the whole window fading with the
  opacity setting, Esc closes it, heavier text on the pills, and the list fades at an edge with more
  to scroll.

### City bonds

- Bonds look like the game's loan cards, with a name you can type (saved with the city), the Total
  that paying now costs and Pay Now. Terms in weeks (52, 104 or 260), and the coupon goes out every
  week like a loan payment, under loan expenses. Bonds already owed are converted on load (same
  amount, rate and name; the interest left is never more than before).
- The amount box groups the number as you type.

### Everything else

- Options are shorter: Local IPOs shows its presets, with every value one checkbox away (Show every
  Local IPOs value). The log is quiet unless you turn on Detailed log (for bug reports).
- When two copies of the mod are switched on, the mod asks which to keep; switching one copy off no
  longer takes the order tabs, cards and Index out of the other.
- The Index has a coin icon of its own. "1 share", not "1 shares"; all wording now comes from one
  table that follows the game's language, ready for translations.
- The ticker follows a Stock Exchange that was turned or moved; the Welcome back dialog opens in the
  middle of any screen; the ticker option's text is no longer cut off.

## 0.1.0

First public release. Player guide: https://betsalel-williamson.github.io/CSL-Finance-Overhaul/

### Trading

- Limit buy, stop-loss, take-profit and trailing stop orders in the game's Invest and Sell dialogs,
  checked once per game day; orders stay open for 90 days by default (30 to 365 in Options).
- Open orders in Your Portfolio with Cancel and days left; average cost per share on every holding.
- Typed share amount in the Invest and Sell dialogs.

### Stock Monitor

- A window listing every stock with a 30-day sparkline, price and change; All, Portfolio and Orders
  filters; sort by change, symbol, price or value held, with a direction button.
- Stock detail with a 7 or 30 day chart, hover readout, holdings, gain and open orders, and Buy and
  Sell into the game's dialog; settings for opacity, compact rows, sparklines and ₡ or % change.
- The game's Share value charts drawn in the same style.

### Stock Exchange

- Live LED ticker boards on the Stock Exchange: change % or price and ₡ change, three brightness
  levels, optional in info views, full as soon as the city loads.

### Index stock

- Index (IDX): one stock that follows all of the city's unlocked share stocks (chain-linked
  geometric average), with its 30-day history filled in from the first day.

### City bonds

- Sell 1, 2 or 5 year bonds on Economy → Loans; the rate rises with the city's debt and is capped at
  three times annual income; coupons every 30 days, repayment at maturity, early repayment.

### Notices

- Chirps from City Brokerage (orders filled, expired or canceled; Index shares restored) and City
  Treasury (bonds repaid, optionally every coupon); busy days roll up into one chirp.

### Saves

- Cities always open without the mod. Orders and bonds stay in the save; Index shares come back when
  the mod returns. A Welcome back window handles bond payments missed while the mod was off.
- Room for up to 254 investments, with every listing kept safe: new listings never take a slot the
  city already holds.
