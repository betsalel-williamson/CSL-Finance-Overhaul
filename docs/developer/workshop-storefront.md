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

### 0.3.0

```text
City bonds grow with your city. Full list and pictures in the player guide's What's new page.
- Bonds open up with the Stock Exchange: 52 weeks and half your annual income without one, up to a new 520-week bond and 3× income at level 5. A grayed-out term says what unlocks it. Bonds you already sold are not changed.
- A bond is due: if the city cannot afford a repayment, the game pauses and offers a new bond to cover it. City Treasury warns four weeks and one week ahead.
- Bonds are now paid in every city (they were skipped where the Stock Exchange was not unlocked yet); such a city is asked once how to settle what is late.
- A bond card's Total counts all the interest still to pay; the bond list stays where you scrolled it.
- Stock Monitor: drag its round button anywhere, Reset button position in its settings, and the game's small gear for the settings.
- No Unique factories card without the Industries DLC.
Your saves carry over.
Enjoying it? Please rate it, add it to your favorites and leave a comment.
```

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
| Section heading       | `[h2]New in 0.3.0[/h2]`, a blank line before it, none after |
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

[h2]New in 0.3.0[/h2]
[list]
[*][b]City bonds grow with your Stock Exchange:[/b] how much the city may owe and how long a bond can run now depend on the Stock Exchange. 52 weeks and half your annual income without one; 104 weeks and 1× with one; 260 weeks and 2× at level 3; a new 520-week bond and 3× at level 5. A grayed-out term tells you what unlocks it. Bonds you already sold are not changed.
[*][b]A bond is due:[/b] when the city cannot afford to repay a bond, the game pauses and asks. Sell a new bond of the same amount to cover it and pay only the last coupon that day, or pay it in full. City Treasury warns you four weeks and one week ahead.
[*][b]Stock Monitor:[/b] drag its round button anywhere on screen; Reset button position in its settings puts it back.
[*][b]Fixed:[/b] bonds are paid in every city, also where the Stock Exchange is not unlocked yet; the list of bonds you owe stays where you scrolled it.
[/list]

[h2]Also in the mod[/h2]
[list]
[*][b]Updated Investments tab:[/b] every stock in one list, with its 30-day line, your shares, average cost and gain, and your open orders right under it. Filter by All, Owned, Orders, Local or Locked, group it, sort it.
[*][b]A market overview beside the list:[/b] Market, Portfolio, Heatmap, City and Feed views.
[*][b]Local IPOs:[/b] a business that does well in your city for a year can go public once your Stock Exchange reaches level 2. Buy in at the offering price, watch its first trading day, and follow it from its building. Every value is an option, with presets.
[*][b]Invest dialog:[/b] Buy | Sell tabs, a Chirps tab with what Chirper said about the stock, and the stock's stats. Click any % pill to see every change in points (₡).
[*][b]Orders:[/b] limit buys, stop-loss, take-profit and trailing stop sells. They check once a day and stay open for 90 days (change it in Options).
[*][b]Stock Monitor:[/b] a window listing every stock with a 30-day sparkline, price and daily change, and an Orders tab with how close each order is to its trigger.
[*][b]Live LED ticker:[/b] the Stock Exchange boards scroll real prices.
[*][b]Index stock:[/b] one stock that tracks all of the city's share stocks.
[*][b]City bonds:[/b] raise money on Economy → Loans without using a loan slot; weekly coupons, like loans, on cards that look like the game's.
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

## Images (0.3.0)

Eight feature images and a ninth that sends players to the guide, 1920 × 1080, built by
`scripts/workshop-images.sh` from in-game captures. The first three are new in 0.3.0 and come from
the scenarios named in the script (94, 92 and 96); the others are 0.2.0's, renumbered, and are kept
as they are when their captures are no longer in the game's folder (to rebuild them: the store-\*
ones from `tests/game-ui/store/captures.uitest`, the LED one from the `FinanceOverhaul.focus`
trigger). Upload in this order after the preview; Figma file `ZJ0oXFLXCOFOXQsLxE86Vh`, page "Release
0.3.0", lays them out with these captions for review ("Release 0.2.0" keeps the last set).

| #   | File                                   | Title                                             |
| --- | -------------------------------------- | ------------------------------------------------- |
| 1   | `img/workshop/1-city-bonds.jpg`        | City bonds grow with your Stock Exchange          |
| 2   | `img/workshop/2-bond-due.jpg`          | Can't repay a bond? Cover it with a new one       |
| 3   | `img/workshop/3-stock-monitor.jpg`     | Put the Stock Monitor button where you want it    |
| 4   | `img/workshop/4-investments-tab.jpg`   | Updated Investments tab                           |
| 5   | `img/workshop/5-overview.jpg`          | See the whole market at a glance                  |
| 6   | `img/workshop/6-local-ipos.jpg`        | Your city's businesses can now go public!         |
| 7   | `img/workshop/7-orders-and-chirps.jpg` | Submit stock orders to make money while you build |
| 8   | `img/workshop/8-led-ticker.jpg`        | Live prices on the Stock Exchange                 |
| 9   | `img/workshop/9-player-guide.jpg`      | There's more in the player guide                  |

## Announcement (0.3.0)

For the Workshop announcement and Discord:

```text
Finance Overhaul 0.3.0 is out!

This one is about city bonds:
• Bonds grow with your Stock Exchange: 52 weeks and half your annual income without one, up to a new 520-week bond and 3× income at level 5. Bonds you already sold are not changed.
• A bond is due: if the city cannot afford a repayment, the game pauses and offers a new bond to cover it. City Treasury warns you weeks ahead.
• Bonds are now paid in every city, also where the Stock Exchange is not unlocked yet.
• Stock Monitor: drag its round button anywhere; Reset button position puts it back.

Your saves carry over: just update. What's new, with pictures: https://betsalel-williamson.github.io/CSL-Finance-Overhaul/whats-new/

If you enjoy it, please rate it, add it to your favorites and leave a comment on the Workshop page. It really helps, and I read every one.
```

## Tags

`economy` · `stocks` · `finance` · `investments` · `Financial Districts` · `stock exchange` ·
`bonds` · `UI`

## Share dialog and Steam page

| Field          | Value                                                                                                            |
| -------------- | ---------------------------------------------------------------------------------------------------------------- |
| Required items | [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402) only                                |
| Preview        | `mod/PreviewImage.png` (512×512): in-game evening shot of the LED boards and Stock Monitor (0.1.0's, kept since) |
| Visibility     | Hidden or friends only for the soft launch, then public                                                          |
