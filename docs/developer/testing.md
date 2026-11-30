# Testing

## Layers

| Project                      | Proves                                      | Cities? |
| ---------------------------- | ------------------------------------------- | ------- |
| `FinanceOverhaul.Core.Tests` | Index math, ticker, settings, perf budgets  | No      |
| `npm run build:mod`          | The mod compiles against the game           | Yes     |
| Local game + Automate        | Harmony patches against Financial Districts | Yes     |

## Commands

```bash
npm run test:unit              # Market only — agents/CI default
npm run build:mod              # compile the mod (needs the game; skipped without it)
npm test                       # same as test:unit
npm run hooks:agent-validate   # full trunk gate
npm run test:game              # game UI scenarios (running game, --dev build)
```

### Game UI scenarios

How the framework works, and how to use it in another mod:
[Game UI test framework](./game-ui-test-framework.md).

Most scenarios are built from a few core steps: `name` (the scenario's title), `wait SECONDS`,
`capture NAME`, `click CONTROL`, `remember`, `expect-hidden CONTROL`, `expect-text-is CONTROL TEXT`,
`expect-no-overlap`, `expect-in-view`, `scroll-into-view`, `scroll-bottom`, `show-economy [loans]` /
`close-economy`, `show-sell`, `close-dialog`, `set-price SYMBOL PRICE`, `sell-back`,
`cancel-new-orders` and `notices`. The step code (`mod/Dev/UiTestRunner.*.cs`) says what each one
does, above its `case`.

`scripts/game-ui-test.sh` copies each `tests/game-ui/*.uitest` script into the mod's
`FinanceOverhaul.uitest` trigger; the mod (`UiTestRunner`, `--dev` only) drives the real UI —
`show-buy NAME|any` (`any`: the first stock on sale), `click`, `type` (focus, type, tab out),
`run-days`, `set-flag <OrderKind|all> on|off` (same as ticking an order type's Options checkbox; the
player's flags are put back after the scenario), `monitor-compact on|off` (the Compact rows
setting), `monitor open|close` (sets the Stock Monitor window outright, never toggling a player's
window), `monitor remember|restore` (snapshot and put back the player's monitor settings),
`log-symbols` (logs every stock prefab with its ticker symbol and any clash), `info-view MODE` /
`info-view-swap MODE shown|hidden` (switch the info view; the swap variant checks the boards inside
the game's switch event), `live-ticker on|off`, `pause on|off` (a later scenario must resume),
`expect-ticker-full`, `ticker-in-info-views on|off`, `expect-ticker shown|hidden`,
`ticker-shows percent|price|pills|restore`, `ticker-brightness LEVEL|restore` (all put the player's
choices back), `bonds-section show|auto` (shows the Loans tab's City bonds section and allows
selling with the flag off), `bonds-term YEARS` / `bonds-amount TEXT` (fill the section), `$bond`
(the newest bond the scenario sold), `bond-finances` (logs debt and annual income used for bond
pricing; `bond-finances DEBT INCOME` fixes them in whole ₡ until the scenario ends, the bond
counterpart of the test stock; `bond-finances real` undoes it), `issue-bond YEARS FACE` (sells a
bond, simulation paused; cash must rise by exactly the face), `bond-backdate DAYS` and
`expect-bond-coupons N` (the scenario's newest bond), `away DAYS` (pretends the mod was off: the
scenario's bonds miss DAYS of payments and the bookmark goes back),
`stress-stocks add N|fill TOTAL|slots|clear`, `stress-measure SECONDS`, `stress-panel`,
`scroll-investments bottom` and `count-investment-rows` (dev many-stocks test, scenario 51: test
save with the dev test stock option; never overwrites a held investment), `welcome-back pay|skip`
and `expect-welcome-back shown|hidden` (scenarios 48–49), `redeem-new-bonds` (cleanup: repays the
scenario's own bonds — scenario 37), `money-probe AMOUNT` (adds AMOUNT cents through the loan-taken
budget line and fetches it back, simulation paused; fails unless cash ends where it began — scenario
36), `hover CONTROL FX FY` / `hover off` (a simulated mouse at that fraction of a control, for the
Stock Monitor hover), `log-basket` (every investment's daily history, for auditing the Index math
offline), `inspect-parents CONTROL` (a control and every parent: absolute box, background, clipping
— for measuring vanilla UI), `inspect CONTROL` (one control: box, text, colour, text colour, font
and scale, and the opacity it is drawn with), `game-colors [expect]` (logs the game's own gain, loss
and value colours from the Economy panel; with `expect`, fails unless the theme's copies match —
scenario 53), `log-fonts` (every UI font the game has loaded), `keys CONTROL TOKEN…` (real key
presses through the field's own key handling, one a frame: a character types it; `home`, `end`,
`left`, `right`, `backspace`, `delete` press that key), `blur CONTROL` and `expect-caret CONTROL N`
(scenarios 57–58: typing regroups thousands), `turn-exchange DEGREES|restore` and
`expect-ticker-on-building` (turns the first Stock Exchange where it stands and checks the live
boards stand on it — scenario 55), `duplicate-alert preview|close` (shows the "switched on twice"
dialog for every installed copy without changing anything, or closes it with No; needs a second copy
installed), `duplicate-alert live|end|busy|escape|expect-ours|expect-not-ours` (the real check as a
rehearsal over every installed copy, answers logged and nothing switched off; another question on
the game's Yes / No dialog; Escape; what the dialog asks — scenario 73), `game-escape` (runs the
game's own Esc handling, as the key would — scenario 60), `cash-set ₡`, `cash-restore`,
`expect-cash ₡` and `bond-pay-due` (with the simulation paused by `pause on`: set the city's cash
outright, put back what was taken, check the cash to the cent, and run the daily bond step now —
scenario 61), `local-ipos on|off|restore`, `ipo-healthy-days N`, `ipo-forget`, `ipo-scan` (reads
every zoned business now and logs each kind's squares, top-level buildings, candidates, slots and
why businesses fail the health check, and every business's jobs and workers per kind), `ipo-workers`
(a full count of jobs and workers today: zoned kinds by building type, every industry building with
its area, every unique factory) and `expect-ipo-candidates none|some` (scenario 64), `ipo-list-now`,
`ipo-first-day`, `ipo-buyout`, `expect-company offering|trading|gone [listed|unlisted]` and
`ipo-remove-test` (scenario 66: a company lists as a stock, opens and is bought out),
`expect-company-cards` (scenario 68: a card per kind of business in Economy → Investments),
`ipo-dialog on|off|close` and `ipo-buy SHARES` (scenario 67: the IPO dialog and the chirps),
`ipo-look-behind` (dev: the next scan looks behind again, as on a city's first scan),
`ipo-forget-pacing` (dev clean-up: forgets the IPO days counted towards the year's limit),
`ipo-remove-all` (dev clean-up: every local company removed as if none had listed, mod data
rewritten), `historical-off NAME` (takes the Historical flag off businesses of that name),
`ipo-industry` (logs every industry area and unique factory with its level, workers and a week's
money, as the game's panels work them out), `ipo-grace N` (days a company with no headquarters stays
listed, until the scenario ends), `ipo-list-now area|factory` (lists the first industry area or
unique factory candidate), `sprites PATTERN` (logs the game's sprite names that contain PATTERN),
`ipo-site-profit CENTS|real` (the weekly profit every area and factory reports until the scenario
ends, not recorded), `ipo-site-workers N|real` (the workers every area and factory reports until the
scenario ends), `ipo-credit-sites-again` (dev: the areas' one-time credit starts again, as for a
city updating to 0.2.0), `ipo-home-back` (buildings the scenario treated as lost stand again;
today's step runs), `expect-company-site area|factory|zoned`, `expect-ipo-options N` (the Options
window's page shows N visible Local IPOs sliders, each with its number field and a label saying its
value), `ipo-option-type KEY TEXT|restore` (types into an option's number field and submits it;
restore puts back its value from before), `expect-ipo-option KEY VALUE` (the value in the settings
and its field), `ipo-options-keep` / `ipo-options-put-back` (remember and put back the player's
values and saved presets), `ipo-section GROUP LessLikely|Default|MoreLikely` (clicks a section's
button), `ipo-preset-save NAME` (Save as…, the name, OK), `ipo-preset-delete`,
`expect-ipo-preset NAME` (the preset the dropdown shows), `ipo-exchange-level N|real` (the Stock
Exchange level IPOs see, until the scenario ends; 0 = none), `expect-exchange-note on|off` (every
card with a slot open says the Stock Exchange must grow, or none does), `ipo-lose-home [nowhere]`
(the scenario's company loses its headquarters at a step run now; with `nowhere`, every business of
its kind counts as lost too, also one that qualifies later; the buildings are not touched) and
`expect-company-home moved|same|lost|gone` (scenario 74), `ipo-income` (per zone: the income the
game reports and the offering prices its businesses would list at — scenario 65),
`log-loan-expenses` and `expect-loan-expenses ₡MIN` (what Economy shows as loan expenses — scenario
63), `dump-library NAME` and `peek-library NAME` (log the tree of one of the game's own dialogs,
such as `ParkAreaUnlockingPanel`, or show it for two seconds for a capture of its look),
`expect-wheel-step LIST MIN` (pixels the mouse wheel moves a list a notch — scenario 69),
`log-prices` (logs every listed stock's kept daily prices, up to 30 and newest first, with its price
rule, for measuring how the game's stocks move), `expect-sparks-in-rows` (every 30-day line shown in
the Investments list lies inside its own stock's line), `overview-orders longest|off` (the Portfolio
view shows one order of each kind with the longest numbers instead of the city's), `index-members`
(logs every investment, its unit, whether it is on sale and whether the city index fund counts it),
`local-ipos keep` and `ipo-list-now keep` (switch the flag on for good and leave the company listed:
for trying the feature in a test city, not for scenarios), `ipo-view`, `expect-building-panel`,
`expect-fireworks`, `expect-paused on|off`, `expect-company-moving DAYS` (the company's stock closed
at a different price on each of its last DAYS days) and `expect-company-first` (scenario 70: View
headquarters opens the building's info panel with the camera framed on it, fireworks go off, and the
new company is the first card), `log-effects PATTERN` (the game's loaded effects by name),
`dump building-panel` (the tree of the game's zoned building info panel; scenario 71 checks what the
mod adds to it for a listed company; `dump (Library) UniqueFactoryWorldInfoPanel` takes any control
name with a space in it), `ipo-area-panel` (opens the industry area's own panel for the scenario's
newest company, an area; scenario 78), `investments-list on|off|restore` (the "Investments list and
research" flag; scenarios that check the game's own Investments lists start with
`investments-list off` and restore it), `investments-sort sync on|off` or
`investments-sort SORT [currency]` (the list's own sort settings, put back after),
`investments-group on|off` (the list's Group button), `expect-daily-scan MAX_MS` (waits for the
game's own next daily step and logs the real Local IPOs scan's time and thread; fails on the main
thread or over MAX_MS),
`options-window open|top|bottom|measure|expect-clear|remember|expect-moved|expect-still|close` (the
game's real Options window on this mod's page, scrolled to its top or bottom: logs its layout and
scroll bar and casts the game's own ray at points down the bar; expect-clear fails when a click
there would reach anything but the bar, or the bar does not fit the page; `open release` rebuilds
the page as a release build shows it, no feature flags and no Built footer, until `close`), and
`options-window focus|unfocus|reveal|press-on|expect-selected|expect-unselected NAME` (a control
takes or lets go of focus, is scrolled into view, or has a mouse press land on it as a selected
slider's watcher hands it over; a slider looks selected or not), `save-snapshot NAME` /
`expect-snapshot NAME` (what the mod keeps in the save, written before and compared after a load),
`save-game NAME` (the game's quick save under a name of its own; the game adds the time) and
`quick-load` (loads it back; the scenario ends with the load), `investments-scroll PIXELS` (moves
that list as the wheel would), `expect-investments SECTION SYMBOL` (the stock is in Portfolio, Local
or All, or `none`; logs the list; scenarios 79 and 80), `log-modal` (dev: which control holds the
game's modal and which is under the mouse), `ipo-open-buy` (the game's dialog on Buy for the test
company), `button-state NAME Normal|Hovered|Pressed|Focused|Disabled` (dev: puts a button in that
state to capture its art), `investments-scroll-to KEY` (that line at the top of the list: a symbol,
a heading such as `#Other`, or `ipo:KIND` / `ipo:footer`), `focus-exchange` (frames the Stock
Exchange; the LED boards only redraw near the camera), `investments-scroll-smooth PIXELS SECONDS`
(scrolls a little every frame, as a wheel does), `record NAME [CONTROL]`, `record-stop` and
`record-format video|jpeg|count|probe` (every shown frame saved as an MP4 or JPEGs; see
[Live reload](./live-reload.md#video-capture-every-shown-frame)), `dump-all NAME` (every control
with that name, shown or not, with its parents: finds copies another loaded copy of the mod or an
old build left; a text field's dump shows its text, focus and hover), `share-charts on|off` (the
share chart flag, put back after the scenario) — and checks `expect-visible`, `expect-text`,
`company-home SYMBOL` (opens a listed company's headquarters panel, as View headquarters does),
`feed-notice SYMBOL TEXT` (a test notice in the Feed, taken out after), `feed-click TEXT` (clicks
the Feed item that reads it), `expect-chirper TEXT` (the Chirper is open and holds it),
`chirper close`, `wheel CONTROL NOTCHES` (the mouse wheel over a control as the game delivers it;
negative is down), `expect-scroll LIST top|moved` (a scrolling list, or
`FinanceOverhaulInvestmentsView`, is at its top or has moved), `expect-fade LIST` (the rows at the
view's edges fade only where there is more past them), `expect-scroll-consistent LIST` (the rows sit
where the list's scroll says, after a redraw), `expect-text-fits CONTROL` (a label's text is no
wider than the label, measured with the game's font), `expect-slider CONTROL [max]` (the slider's
thumb is drawn where its value is; with `max`, the value is the maximum), `expect-no-overflow`
(every visible part inside the dialog or the named control, and none of our fixed-width labels
cutting its text off; inside a clipping, scrolling list only the width is checked, against the
list), `expect-at-bottom LIST` (a scrolling list that is long enough to scroll sits at its end —
scenario 52), `expect-owned-delta`, `expect-orders-delta` (orders this scenario created) and
`expect-log`. `$owned:SYMBOL` in any step becomes the shares owned now. A step that throws fails the
scenario and its cleanup still runs. Lines after `cleanup:` always run (cancel orders, sell back,
close the dialog). Results: `uitest: PASS|FAIL` in the mod log, captures as
`FinanceOverhaul-uitest-*.png`. Scenarios trade small amounts in the loaded city and undo them in
cleanup; use a test save.

**Your orders are safe:** when a scenario starts, every order already open (the player's) is frozen
— no fill, no expiry, no trailing peak — until the scenario ends, even when it runs days
(`OrderDesk.Freeze`, logged as `orders: N order(s) frozen …`). `freeze-new-orders` freezes the
scenario's own orders too (scenario `35-tst-player-orders-frozen` proves the rule). Days still pass
for the city itself.

Performance tests in `PriceBiasPerformanceTests` budget the equal-weight index (best of nine
batches, so a busy machine cannot fail them) and assert it allocates nothing. They measure Market
CPU only, not Cities frame time.

## Layer rule

`src/FinanceOverhaul.Core` must not reference Cities types — see
[ADR 0003](../features/adr/0003-market-library-vs-mod-surface.md) and `npm run layer:lint`.

## Formal models (Alloy)

`formal/saves.als` models save and load safety (situations in
[Save compatibility](../features/save-compatibility.md)). `scripts/check-formal.sh` runs every
command with the Glucose solver and compares the outcome with the command's `expect` (0 = the
promise holds, 1 = a known gap or a reachability run); it exits 1 on any surprise. Needs Java and
the Alloy 6 jar (`FO_ALLOY_JAR`, default `~/.cache/factory/org.alloytools.alloy.dist.jar`). About
eight minutes, so it is not part of `hooks:agent-validate`; run it whenever the save design changes.

## Save round trip (in game)

`tests/game-ui/save/1-save-and-reload.uitest` pauses the city, writes a snapshot of what the mod
keeps in the save (holdings and their cost, open orders, bonds, local companies and the city's
shares in them), saves the city as `FO roundtrip<time>` and loads it back; then
`tests/game-ui/save/2-after-reload.uitest` compares. Run them by path, one after the other (the load
ends the first). They are outside the default run because they reload the city. Loading a city
without the mod still needs the player (Content Manager).
