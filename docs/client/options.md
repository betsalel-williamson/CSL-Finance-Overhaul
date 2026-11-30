# Options

Open **Options → Finance Overhaul**.

| Option                                                               | Default                     | What it changes                                                                  |
| -------------------------------------------------------------------- | --------------------------- | -------------------------------------------------------------------------------- |
| Live Stock Exchange ticker                                           | On                          | Off brings back the game's original boards                                       |
| Stock Exchange ticker shows                                          | As the change pills show it | As the pills (% or ₡), change %, or price and ₡ change                           |
| Show the LED ticker in info views                                    | On                          | Keep the ticker in info views or hide it there                                   |
| LED ticker brightness                                                | Bright                      | Classic, Bright or Brightest (daylight)                                          |
| Orders stay open for (new orders)                                    | 90 days                     | 30, 60, 90, 120, 180 or 365 days                                                 |
| Link the Investments list and the Stock Monitor                      | On                          | One sort and one % / ₡ for both (and the LED boards); off gives the list its own |
| Order and bond notices in Chirper                                    | On                          | All mod chirps on or off                                                         |
| Also chirp every bond coupon                                         | Off                         | A chirp for every coupon, not just repayments                                    |
| Show dialogs for local companies (going public, a lost headquarters) | On                          | The IPO dialog; the chirp comes either way                                       |

## Local IPOs

**Local IPOs: businesses from your city go public** turns the feature on or off (on unless you turn
it off; players updating from 0.1.0 are asked once when a city loads).

**Presets** pick how lively Local IPOs are: **Less likely**, **Default** or **More likely**, or
**Save as…** to keep your own values under a name (Delete removes one). Most players need nothing
more. Tick **Show every Local IPOs value** to see and change each value:

Every value [Local IPOs](./local-ipos.md) uses is an option, in four groups: **when companies list**
(Stock Exchange level, squares of a kind, listings per map tile, the most at once and in a year),
**which businesses can list** (healthy days, size, land value, industry area level\*, factory
production\*), **prices** (offering window, price from earnings, first-day jump) and **buy-outs and
closing**. Each row has a slider and a box to type the value.

\* Industry areas and unique factories come with the Industries DLC, which is optional: the mod
works with and without it, and these two values do nothing in a city that has neither. See
[Local IPOs](./local-ipos.md#with-and-without-the-industries-dlc).

Each group also has its own Less likely, Defaults and More likely buttons. A change applies from the
next game day.

**Detailed log (for bug reports)** makes the mod write what it does to `finance-overhaul.log` in
your temp folder; leave it off otherwise (the mod then writes only warnings and a few lines a
session). **Copy build info** puts the version on your clipboard; paste it into bug reports. Stock
Monitor settings are under its own gear button (see [Stock Monitor](./stock-monitor.md)).
