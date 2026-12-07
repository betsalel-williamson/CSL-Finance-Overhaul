# Workshop storefront

Paste-ready Steam Workshop text for Finance Overhaul. How to publish:
[Release process](./release-process.md).

## Workshop item

| Field                 | Value                                                               |
| --------------------- | ------------------------------------------------------------------- |
| **Published file ID** | `3840721874` (first published 2026-11-15, 0.1.0)                    |
| **URL**               | <https://steamcommunity.com/sharedfiles/filedetails/?id=3840721874> |

Keep this ID for every Update. Never create a second item.

## Title

```text
Finance Overhaul
```

## Short description

`IUserMod.Description` (Content Manager) and the first line of the Workshop page:

```text
Stock Exchange overhaul for Financial Districts: an updated Investments tab with a market overview, your city's own companies going public, limit, stop-loss, take-profit and trailing stop orders, a Stock Monitor, an Index stock, city bonds and a live LED ticker.
```

## Plain text description

For the Share dialog's description field (plain text, no formatting):

```text
Finance Overhaul turns the Financial Districts Stock Exchange into a trading desk for your city's treasury.

The updated Economy -> Investments tab lists every stock with a market overview beside it: Market, Portfolio, Heatmap, City and Feed. Businesses that do well in your city can go public, and you can buy in at the offering price. Place limit buy, stop-loss, take-profit and trailing stop orders and let the city trade while you build. Follow every stock in the Stock Monitor, watch live prices on the Stock Exchange's LED boards, buy the Index stock to own the whole market at once, and sell city bonds on the Loans tab to raise money.

Your city always opens without the mod. Orders, bonds, Index shares and your local companies stay in the save and come back when the mod is turned on again.

Enjoying it? Please rate it, add it to your favorites and leave a comment.

Requires Financial Districts and Harmony.
Player guide: https://betsalel-williamson.github.io/CSL-Finance-Overhaul/
Community discussion (Discord): https://discord.com/channels/1024242828114673724/1571077936797192243
Source and issues: https://github.com/betsalel-williamson/CSL-Finance-Overhaul
```

## Change notes

For the Workshop change note on each Share or Update (plain text).

### 0.2.0

```text
Two big features, and almost everything from 0.1.0 polished. Full list and pictures in the player guide's What's new page.
- Updated Investments tab: every stock in one list, with your holdings and orders on each line, and an overview with Market, Portfolio, Heatmap, City and Feed views.
- Local IPOs: businesses that do well in your city go public; buy in at the offering price and follow them from their building. Going public cards show what each kind of business still needs.
- Invest dialog: Buy | Sell tabs, a Chirps tab, and the stock's stats.
- One % / ₡ switch for every pill, the Stock Monitor and the LED boards.
- Stock Monitor: opens the Invest dialog, new Orders tab, Esc closes it, the game's look.
- City bonds: loan-style cards with names, weekly coupons, terms in weeks.
- Many fixes; your saves carry over.
Enjoying it? Please rate it, add it to your favorites and leave a comment.
```

### 0.1.0

```text
First release.
- Orders: limit buy, stop-loss, take-profit and trailing stop, checked once a day.
- Open orders and average cost per share in Your Portfolio.
- Stock Monitor window with charts, filters and sorting.
- Live LED ticker on the Stock Exchange.
- Index stock that follows the whole market.
- City bonds on the Loans tab.
- Chirper notices for orders and bonds.
- Saves stay safe without the mod; a Welcome back window handles missed bond payments.
```

## Long description

For the description box on the Steam page, in Steam's markup (the Share dialog's field stays plain:
[Plain text description](#plain-text-description)). Write the next release's description the same
way, with only the tags Steam's
[formatting help](https://steamcommunity.com/comment/Recommendation/formattinghelp) lists:

| For                   | Markup                                                      |
| --------------------- | ----------------------------------------------------------- |
| Section heading       | `[h2]New in 0.2.0[/h2]`, a blank line before it, none after |
| Bullets               | `[list]`, one `[*]` per line, `[/list]`; never `•` or `-`   |
| Lead term of a bullet | `[b]Orders:[/b]`                                            |
| Link                  | `[url=https://…]label[/url]`; never "link below"            |
| Rule between parts    | `[hr][/hr]`                                                 |

A bare Steam or YouTube address on its own turns into a widget, so every address goes inside
`[url=…]`. Tags are set in the Share dialog and on the page, not in this text ([Tags](#tags)).
`scripts/release-texts.mjs` writes this block to `Steam/workshop-page-description.txt` and fails
unless it has the `[h2]New in <version>[/h2]` heading, and when a tag is left open, a plain bullet
is left in, or the text is over Steam's 8000 bytes.

```text
Finance Overhaul turns the Financial Districts Stock Exchange into a proper trading desk for your city's treasury.

[h2]New in 0.2.0[/h2]
[list]
[*][b]Local IPOs:[/b] a business that does well in your city for a year can go public once your Stock Exchange reaches level 2. Buy in at the offering price during its 7-day window, watch its first trading day, and follow it from its building. Rare by design, and every value is an option, with presets. Going public cards in the Investments tab show, as a checklist, what each kind of business still needs to list.
[*][b]Updated Investments tab:[/b] every stock in one list, with its 30-day line, your shares, average cost and gain, and your open orders right under it. Filter by All, Owned, Orders, Local or Locked, group it, sort it.
[*][b]A market overview beside the list:[/b] Market (the market index and today's top movers), Portfolio (what your shares are worth, a chart and a donut of your holdings), Heatmap (every stock sized by market value and colored by its change), City (the city figure behind each stock, like crime or oil productivity) and Feed (what's coming up and what happened lately).
[*]The [b]Invest dialog[/b] gets Buy | Sell tabs, a Chirps tab with what Chirper said about the stock, and the stock's stats.
[*]Click any [b]% pill[/b] to see every change in points (₡); the Stock Monitor and the LED boards follow.
[/list]

[h2]Also in the mod[/h2]
[list]
[*][b]Orders:[/b] limit buys, stop-loss, take-profit and trailing stop sells. They check once a day and stay open for 90 days (change it in Options).
[*][b]Stock Monitor:[/b] a window listing every stock with a 30-day sparkline, price and daily change, and an Orders tab with how close each order is to its trigger.
[*][b]Live LED ticker:[/b] the Stock Exchange boards scroll real prices.
[*][b]Index stock:[/b] one stock that tracks all of the city's share stocks.
[*][b]City bonds:[/b] raise money on Economy → Loans without using a loan slot; weekly coupons, like loans. Longer bonds and a higher debt limit unlock as your Stock Exchange grows: 52 weeks and half your annual income without one, up to 520 weeks and 3× income at level 5. If the city cannot afford a repayment, the game pauses and offers a new bond to cover it.
[*][b]Chirper notices[/b] from City Brokerage and City Treasury.
[/list]

[h2]Requires[/h2]
[list]
[*]Cities: Skylines with the [b]Financial Districts[/b] DLC
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402]Harmony[/url] (2.2+)
[/list]

[h2]Saves[/h2]
[list]
[*]Your city save file is always safe to open without the mod. Orders, bonds, Index shares and local companies are kept in the save and come back when the mod is enabled again. If bond payments were missed while the mod was off, a Welcome back window asks how to handle them.
[/list]

[hr][/hr]
[h2]Links[/h2]
[list]
[*][url=https://betsalel-williamson.github.io/CSL-Finance-Overhaul/]Player guide[/url] (everything, with pictures)
[*][url=https://discord.com/channels/1024242828114673724/1571077936797192243]Community discussion[/url] (Discord)
[*][url=https://github.com/betsalel-williamson/CSL-Finance-Overhaul]Source and issues[/url]
[/list]

Enjoying Finance Overhaul? Please rate it, add it to your favorites and leave a comment: it helps other players find it, and every comment is read.

[hr][/hr]
[h2]Support[/h2]
A lot of work went into testing, but if you find any bugs or issues, please report problems with your mod list and the log file finance-overhaul.log from your temp folder (turn on Options → Detailed log first) [url=https://github.com/betsalel-williamson/CSL-Finance-Overhaul/issues]on GitHub[/url].
```

## Images (0.2.0)

Five feature images and a sixth that sends players to the guide, 1920 × 1080, built by
`scripts/workshop-images.sh` from in-game captures (the store-\* ones from
`tests/game-ui/store/captures.uitest`; the LED one from the `FinanceOverhaul.focus` trigger). Upload
in this order after the preview; Figma file `ZJ0oXFLXCOFOXQsLxE86Vh`, page "Release 0.2.0", lays
them out with these captions for review.

| #   | File                                   | Title                                             |
| --- | -------------------------------------- | ------------------------------------------------- |
| 1   | `img/workshop/1-investments-tab.jpg`   | Updated Investments tab                           |
| 2   | `img/workshop/2-overview.jpg`          | See the whole market at a glance                  |
| 3   | `img/workshop/3-local-ipos.jpg`        | Your city's businesses can now go public!         |
| 4   | `img/workshop/4-orders-and-chirps.jpg` | Submit stock orders to make money while you build |
| 5   | `img/workshop/5-led-ticker.jpg`        | Live prices on the Stock Exchange                 |
| 6   | `img/workshop/6-player-guide.jpg`      | There's more in the player guide                  |

## Announcement (0.2.0)

For the Workshop announcement and Discord:

```text
Finance Overhaul 0.2.0 is out!

Your city's treasury gets a proper market view:
• Updated Investments tab: every stock in one list, with your shares, cost and orders on each line, and an overview beside it with Market, Portfolio, Heatmap, City and Feed views.
• Local IPOs: businesses that thrive in your city for a year can go public. Buy in at the offering price and follow them from their building, and see what each kind of business still needs on its Going public card.
• A Chirps tab in the Invest dialog, Buy | Sell tabs, and the stock's stats right there.
• One click on any % pill switches everything to points, LED boards included.
• City bonds now pay weekly, like loans, and look like the game's loan cards.

Your saves carry over: just update. What's new, with pictures: https://betsalel-williamson.github.io/CSL-Finance-Overhaul/whats-new/

If you enjoy it, please rate it, add it to your favorites and leave a comment on the Workshop page. It really helps, and I read every one.
```

## Tags

`economy` · `stocks` · `finance` · `investments` · `Financial Districts` · `stock exchange` ·
`bonds` · `UI`

## Share dialog and Steam page

| Field          | Value                                                                                                                |
| -------------- | -------------------------------------------------------------------------------------------------------------------- |
| Required items | [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402) only                                    |
| Preview        | `mod/PreviewImage.png` (512×512): in-game evening shot of the LED boards and Stock Monitor (0.1.0's, kept for 0.2.0) |
| Visibility     | Hidden or friends only for the soft launch, then public                                                              |
