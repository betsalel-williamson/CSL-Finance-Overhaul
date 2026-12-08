# Testing

What proves what, the commands that run it, and every step a game UI scenario can use. How the game
UI framework works inside, and how to add it to another mod:
[Game UI test framework](./game-ui-test-framework.md).

- [Layers](#layers)
- [Commands](#commands)
- [Game UI scenarios](#game-ui-scenarios): [running](#running-scenarios),
  [writing](#writing-a-scenario), [what a scenario may touch](#what-a-scenario-may-touch),
  [steps](#steps)
- [Performance tests](#performance-tests) · [Layer rule](#layer-rule) ·
  [Formal models](#formal-models-alloy) · [Save round trip](#save-round-trip-in-game)

## Layers

| Layer                        | Proves                                                  | Needs the game? |
| ---------------------------- | ------------------------------------------------------- | --------------- |
| `FinanceOverhaul.Core.Tests` | Market math, ticker, settings, UI calculations, budgets | No              |
| `npm run build:mod`          | The mod compiles against the game                       | Yes (installed) |
| Game UI scenarios            | Harmony patches, UI and flows in the running game       | Yes (running)   |
| Formal models (Alloy)        | Save and load safety                                    | No (Java)       |

## Commands

| Command                        | Runs                                                                       | Needs                             |
| ------------------------------ | -------------------------------------------------------------------------- | --------------------------------- |
| `npm run test:unit`            | Core unit and performance tests (the agents' and CI default)               | .NET SDK                          |
| `npm test`                     | Same as `test:unit`                                                        | .NET SDK                          |
| `npm run build:mod`            | Compiles the mod; skipped when the game is not installed                   | The game installed                |
| `npm run hooks:agent-validate` | The full trunk gate: lint, tests, build, formatting, import comments, docs | See [Validation](./validation.md) |
| `npm run test:game`            | Every game UI scenario (same as `scripts/game-ui-test.sh`)                 | Running game, `--dev` build       |
| `scripts/check-formal.sh`      | The Alloy save models (about eight minutes)                                | Java, Alloy 6 jar                 |

## Game UI scenarios

`scripts/game-ui-test.sh` copies each `tests/game-ui/*.uitest` scenario into the mod's
`FinanceOverhaul.uitest` trigger file. The mod (`UiTestRunner`, `--dev` builds only) runs it in the
loaded city and logs `uitest: PASS name` or `uitest: FAIL name step N 'line': reason`; the script
prints each step, the result, and exits 1 if any scenario failed. Captures land beside the settings
file as `FinanceOverhaul-uitest-*.png`.

### Running scenarios

| To run                        | Command or setting                                                                      |
| ----------------------------- | --------------------------------------------------------------------------------------- |
| Every scenario                | `npm run test:game`                                                                     |
| One or a few                  | `scripts/game-ui-test.sh tests/game-ui/05-limit-fills-next-day.uitest [more…]`          |
| The test stock (TST) ones     | `FO_TST=1 npm run test:game` (or pass them by path); a test save with the TST option on |
| The save round trip           | `tests/game-ui/save/1-…` then `2-…`, by path ([below](#save-round-trip-in-game))        |
| A longer wait per scenario    | `FO_UITEST_TIMEOUT=SECONDS` (default 180)                                               |
| Another game data folder      | `FO_GAME_DATA=PATH`                                                                     |
| After changing the mod's code | `scripts/install-mod-local.sh --dev`: the game reloads the mod; no restart              |

Before a full run: load a city with a Stock Exchange and close the Pause Menu. A modal window stops
the simulation, and every scenario that runs days then fails with "game time did not advance (a
modal window is open: the pause menu?)".

### Writing a scenario

| Part               | Rule                                                                                                         |
| ------------------ | ------------------------------------------------------------------------------------------------------------ |
| File name          | `NN-what-it-proves.uitest`; `NN-tst-…` when it needs the test stock (skipped unless `FO_TST=1`)              |
| `name TEXT`        | First line: what should happen, in a sentence. It is the title in the result line.                           |
| `# …`              | Comments: why a step is there. Blank lines are ignored.                                                      |
| One step per line  | A command word and its arguments; the last argument takes the rest of the line.                              |
| `cleanup:`         | Every line after it always runs, even after a failed step: undo what the scenario did.                       |
| `set-flag all on`  | Second line of most scenarios: every order type on, whatever the player's Options say (put back after).      |
| `$owned:SYMBOL`    | In any step: the shares of that stock the city owns now.                                                     |
| `$order` · `$bond` | In any step: the newest order or bond this scenario created.                                                 |
| Controls           | Found by their `name` (`FinanceOverhaulLimitPriceField`): the open Invest dialog first, then anywhere shown. |

A scenario never assumes what the loaded city holds or earns: it sets the state up itself (buys the
shares, fixes the finances with `bond-finances`, sets a price on TST) or reads it from the game
(`$owned:SYMBOL`), and undoes it in `cleanup:`.

### What a scenario may touch

Scenarios run in a real city. The runner protects what was there before:

| Protection             | What happens                                                                                                                                                                                                    |
| ---------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Your orders are frozen | Every order open when the scenario starts is frozen (no fill, expiry or trailing peak) until it ends, even across `run-days` (`OrderDesk.Freeze`).                                                              |
| Your bonds are frozen  | Every bond owed when the scenario starts is frozen (no coupon, repayment, warning or "A bond is due" question) until it ends, even across `run-days`; what it owes is paid on the next day (`BondDesk.Freeze`). |
| Settings come back     | Options a scenario changes (order flags, ticker, list sort, Local IPOs values…) are put back and saved when it ends, passed or failed.                                                                          |
| Nothing is announced   | Chirper notices and the IPO dialogs are muted unless a step asks (`notices on`, `ipo-dialog on`).                                                                                                               |
| Test values end        | Test-only values (fixed finances, exchange level, profits, cash taken) go back to the city's own when the scenario ends.                                                                                        |
| A throw is a failure   | A step that throws fails its scenario; the cleanup lines still run.                                                                                                                                             |

Days still pass for the city itself, and the trades a scenario makes are real until its cleanup
undoes them: use a test save for long runs.

### Steps

Every step is a `case` in `mod/Dev/UiTestRunner.*.cs` (one file per area), with a comment saying
what it does. `CONTROL` is a component name. "Put back" means the player's value returns when the
scenario ends. Steps marked _dev_ are for investigating, not for scenarios that stay.

- [Scenario and time](#scenario-and-time) · [Controls](#controls) · [Checks](#checks) ·
  [Scrolling lists](#scrolling-lists) · [Captures and recording](#captures-and-recording) ·
  [Inspecting](#inspecting)
- [Trading and orders](#trading-and-orders) ·
  [Economy and the Investments tab](#economy-and-the-investments-tab) ·
  [Stock Monitor](#stock-monitor) · [LED ticker](#led-ticker) ·
  [City bonds and cash](#city-bonds-and-cash)
- [Local IPOs](#local-ipos) · [Options window](#options-window) ·
  [Saves and copies](#saves-and-copies) · [Many stocks](#many-stocks)

#### Scenario and time

| Step                              | What it does                                                                         | Scenario                                                                                                                 |
| --------------------------------- | ------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------ |
| `name TEXT`                       | The scenario's title.                                                                | all                                                                                                                      |
| `wait SECONDS`                    | Waits real time (works while paused).                                                |                                                                                                                          |
| `run-days N`                      | Runs the simulation until the date moves N days, then pauses again if it was paused. | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)                                                                 |
| `pause on\|off`                   | Pauses or resumes the simulation (a later scenario must resume).                     |                                                                                                                          |
| `expect-paused on\|off`           | The simulation is paused, or runs.                                                   |                                                                                                                          |
| `notices on\|off`                 | Lets this scenario's notices reach Chirper (muted by default).                       | [46](../../tests/game-ui/46-tst-fill-notice.uitest)                                                                      |
| `set-flag ORDERKIND\|all on\|off` | An order type's Options flag, as its checkbox does. Put back.                        | [26](../../tests/game-ui/26-tst-order-flags.uitest)                                                                      |
| `share-charts on\|off`            | The share charts flag. Put back.                                                     | [29](../../tests/game-ui/29-tst-stock-monitor-detail.uitest), [32](../../tests/game-ui/32-tst-share-chart-dialog.uitest) |

#### Controls

| Step                      | What it does                                                                                                                                       | Scenario                                                                                                            |
| ------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------- |
| `click CONTROL`           | `SimulateClick()` on the shown control.                                                                                                            | [01](../../tests/game-ui/01-limit-ticket-ui.uitest)                                                                 |
| `type CONTROL TEXT`       | Focuses the field, sets the text, unfocuses it (what typing and Tab leave).                                                                        | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)                                                            |
| `keys CONTROL TOKEN…`     | Real key presses through the field's own key handling, one a frame: a character, or `home` `end` `left` `right` `backspace` `delete`. Keeps focus. | [57](../../tests/game-ui/57-bond-amount-typing.uitest), [58](../../tests/game-ui/58-price-box-typing.uitest)        |
| `blur CONTROL`            | The field gives up focus (applies what was typed).                                                                                                 | [57](../../tests/game-ui/57-bond-amount-typing.uitest)                                                              |
| `expect-caret CONTROL N`  | The caret stands after N characters.                                                                                                               | [58](../../tests/game-ui/58-price-box-typing.uitest)                                                                |
| `set-text CONTROL TEXT`   | Sets a label's or button's text, as a stale label left by an older build would.                                                                    | [07](../../tests/game-ui/07-sell-label-repairs.uitest), [08](../../tests/game-ui/08-price-label-repairs.uitest)     |
| `wheel CONTROL NOTCHES`   | The mouse wheel over a control as the game delivers it (to it, then up its parents); negative is down.                                             | [79](../../tests/game-ui/79-investments-list.uitest), [89](../../tests/game-ui/89-options-wheel-over-slider.uitest) |
| `hover CONTROL FX FY`     | A simulated mouse at that fraction of the control; `hover off` returns to the real mouse.                                                          | [30](../../tests/game-ui/30-tst-stock-monitor-hover.uitest)                                                         |
| `game-escape`             | The game's own Esc handling, as the key runs it (also closes the Pause Menu).                                                                      | [60](../../tests/game-ui/60-monitor-esc-closes.uitest)                                                              |
| `button-state NAME STATE` | _Dev:_ puts a button in `Normal`, `Hovered`, `Pressed`, `Focused` or `Disabled`, to capture its art.                                               |                                                                                                                     |

#### Checks

| Step                               | Passes when                                                                                                                                                                    | Scenario                                                        |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------- |
| `expect-visible CONTROL`           | The control and every parent are shown.                                                                                                                                        |                                                                 |
| `expect-hidden CONTROL`            | It is not shown.                                                                                                                                                               |                                                                 |
| `expect-text CONTROL TEXT`         | Its text contains TEXT.                                                                                                                                                        |                                                                 |
| `expect-text-is CONTROL TEXT`      | Its text is exactly TEXT.                                                                                                                                                      |                                                                 |
| `expect-tooltip CONTROL TEXT`      | The control is enabled (a disabled control shows no tooltip) and its tooltip contains TEXT.                                                                                    |                                                                 |
| `expect-text-fits CONTROL`         | A label's text is no wider than the label, measured with the game's font.                                                                                                      |                                                                 |
| `expect-opacity CONTROL on\|off`   | A fade or overlay is fully shown or hidden.                                                                                                                                    |                                                                 |
| `expect-no-overflow [CONTROL]`     | Every visible part is inside the control (default: the Invest dialog) and none of our fixed-width labels cuts its text off. Inside a scrolling list only the width is checked. | [01](../../tests/game-ui/01-limit-ticket-ui.uitest)             |
| `expect-no-overlap A B`            | The two controls' boxes do not overlap.                                                                                                                                        | [09](../../tests/game-ui/09-price-row-never-overlaps.uitest)    |
| `expect-children-apart CONTROL`    | No two visible children of the control overlap (a grid of cells).                                                                                                              | [97](../../tests/game-ui/97-monitor-settings-stock-grid.uitest) |
| `expect-in-view CONTROL CONTAINER` | CONTROL's box overlaps CONTAINER's (not scrolled out of a list).                                                                                                               |                                                                 |
| `expect-prev-has CONTROL TEXT`     | The entry before CONTROL in its list has a label with TEXT.                                                                                                                    |                                                                 |
| `expect-slider CONTROL [max]`      | The slider's thumb is drawn at its value (with `max`: the value is the maximum).                                                                                               | [38](../../tests/game-ui/38-sell-slider-thumb-at-max.uitest)    |
| `expect-log TEXT`                  | The mod log has TEXT since the scenario started.                                                                                                                               | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)        |

#### Scrolling lists

| Step                            | What it does                                                                        | Scenario                                                             |
| ------------------------------- | ----------------------------------------------------------------------------------- | -------------------------------------------------------------------- |
| `scroll-bottom LIST`            | Scrolls the list to its end.                                                        | [52](../../tests/game-ui/52-portfolio-scroll-stays-at-bottom.uitest) |
| `scroll-into-view CONTROL`      | Scrolls the list above CONTROL until it shows, as a player would.                   |                                                                      |
| `expect-at-bottom LIST`         | The list is long enough to scroll and sits at its end.                              | [52](../../tests/game-ui/52-portfolio-scroll-stays-at-bottom.uitest) |
| `expect-scroll LIST top\|moved` | The list (or `FinanceOverhaulInvestmentsView`) is at its top, or has moved from it. | [79](../../tests/game-ui/79-investments-list.uitest)                 |
| `expect-fade LIST`              | A row at an edge fades only when there are more rows past that edge.                |                                                                      |
| `expect-scroll-consistent LIST` | The rows sit where the list's scroll says, after a redraw.                          |                                                                      |
| `expect-wheel-step LIST MIN`    | One wheel notch moves the list at least MIN pixels.                                 | [69](../../tests/game-ui/69-investments-wheel.uitest)                |

#### Captures and recording

| Step                                      | What it does                                                                                          | Scenario                                                  |
| ----------------------------------------- | ----------------------------------------------------------------------------------------------------- | --------------------------------------------------------- |
| `capture LABEL`                           | Saves the frame as `FinanceOverhaul-uitest-LABEL.png`.                                                |                                                           |
| `record NAME [CONTROL]`                   | Saves every shown frame (whole screen or one control) to `FinanceOverhaul-video-NAME/`.               | [81](../../tests/game-ui/81-investments-recording.uitest) |
| `record-stop`                             | Ends the recording.                                                                                   | [81](../../tests/game-ui/81-investments-recording.uitest) |
| `record-format video\|jpeg\|count\|probe` | How the next recording is saved; see [Live reload](./live-reload.md#video-capture-every-shown-frame). |                                                           |
| `focus-exchange`                          | Frames the first Stock Exchange (the LED boards only redraw near the camera).                         |                                                           |

#### Inspecting

All log what they find; none fails unless the control is missing.

| Step                      | Logs                                                                                                                                                            |
| ------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `inspect CONTROL`         | One control: box, text, colours, font and scale, and the opacity it is drawn with.                                                                              |
| `inspect-parents CONTROL` | The control and every parent: absolute box, background, clipping (for measuring the game's own UI).                                                             |
| `dump NAME`               | A control's tree; `building-panel` and `invest-dialog` name the game's panels; any name with a space works.                                                     |
| `dump-all NAME`           | Every control with that name, shown or not, with its parents: finds copies a hot reload or a second copy left.                                                  |
| `dump-library NAME`       | The tree of one of the game's own dialogs (such as `ParkAreaUnlockingPanel`); `peek-library` shows it for 2 s.                                                  |
| `log-modal`               | _Dev:_ which control holds the game's modal, and what the mouse input thinks is pressed.                                                                        |
| `log-fonts`               | Every UI font the game has loaded.                                                                                                                              |
| `game-colors [expect]`    | The game's gain, loss and value colours; with `expect`, fails unless the theme's copies match ([53](../../tests/game-ui/53-theme-matches-game-colours.uitest)). |
| `sprites PATTERN`         | The game's sprite names that contain PATTERN.                                                                                                                   |
| `log-effects PATTERN`     | The game's loaded effects whose name contains PATTERN.                                                                                                          |

#### Trading and orders

| Step                             | What it does                                                                       | Scenario                                                      |
| -------------------------------- | ---------------------------------------------------------------------------------- | ------------------------------------------------------------- |
| `show-buy SYMBOL\|any`           | Opens the Invest dialog on Buy (`any`: the first stock on sale with shares left).  | [01](../../tests/game-ui/01-limit-ticket-ui.uitest)           |
| `show-sell SYMBOL`               | Opens it on Sell.                                                                  | [06](../../tests/game-ui/06-sell-tabs-default-vanilla.uitest) |
| `close-dialog`                   | Closes the Invest dialog.                                                          |                                                               |
| `remember SYMBOL`                | Notes the shares owned now, for `expect-owned-delta`.                              | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)      |
| `expect-owned-delta SYMBOL N`    | The shares owned changed by N since `remember`.                                    | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)      |
| `expect-orders-delta N`          | This scenario has N open orders (only orders it created).                          | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)      |
| `freeze-new-orders`              | Freezes this scenario's orders too, as the player's are.                           | [35](../../tests/game-ui/35-tst-player-orders-frozen.uitest)  |
| `cancel-new-orders`              | Cancels every order this scenario created (cleanup).                               | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)      |
| `sell-back SYMBOL N`             | Sells N shares back, as the panel's Sell does (cleanup).                           | [05](../../tests/game-ui/05-limit-fills-next-day.uitest)      |
| `set-price TST PRICE`            | The test stock's price from the next daily update.                                 | [10](../../tests/game-ui/10-tst-price-driver.uitest)          |
| `expect-price SYMBOL PRICE`      | The stock's price now.                                                             | [10](../../tests/game-ui/10-tst-price-driver.uitest)          |
| `expect-graph-last SYMBOL PRICE` | The game's chart for the stock ends at PRICE.                                      | [13](../../tests/game-ui/13-tst-chart-ends-at-price.uitest)   |
| `log-prices`                     | Every stock's kept daily prices (up to 30, newest first) and its price rule.       |                                                               |
| `log-basket`                     | _Dev:_ every investment's daily history, for checking the Index math offline.      |                                                               |
| `log-symbols`                    | Every stock with its ticker symbol, and any clash.                                 | [28](../../tests/game-ui/28-symbols-unique.uitest)            |
| `index-members`                  | Every investment, its unit, whether it is on sale and whether the Index counts it. |                                                               |

#### Economy and the Investments tab

| Step                                                          | What it does                                                                                                                | Scenario                                                  |
| ------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------- |
| `show-economy [loans]`                                        | Opens Economy on Investments (or Loans), as the toolbar button does.                                                        |                                                           |
| `close-economy`                                               | Closes it, as its close button does.                                                                                        |                                                           |
| `investments-list on\|off\|restore`                           | The "Investments list and research" flag.                                                                                   | [79](../../tests/game-ui/79-investments-list.uitest)      |
| `investments-sort sync on\|off`, `keep`, or `SORT [currency]` | The list's own sort settings (`Change`, `Symbol`, `Price`, `ValueHeld`). Put back.                                          | [79](../../tests/game-ui/79-investments-list.uitest)      |
| `investments-group on\|off`                                   | The list's Group button.                                                                                                    | [79](../../tests/game-ui/79-investments-list.uitest)      |
| `investments-scroll PIXELS`                                   | Moves the list as the wheel would.                                                                                          |                                                           |
| `investments-scroll-smooth PIXELS SECONDS`                    | A little every frame, as a wheel does (for recordings).                                                                     | [81](../../tests/game-ui/81-investments-recording.uitest) |
| `investments-scroll-to KEY`                                   | That line at the top: a symbol, a heading (`#Portfolio` `#Local` `#Other` `#Locked` `#Coming`), `ipo:KIND` or `ipo:footer`. | [82](../../tests/game-ui/82-ipo-cards-in-list.uitest)     |
| `expect-investments SECTION SYMBOL`                           | The stock is listed in `Portfolio`, `Local` or `All` (`none`: not listed); logs the list.                                   | [80](../../tests/game-ui/80-tst-investments-list.uitest)  |
| `expect-sparks-in-rows`                                       | Every 30-day line in the list lies inside its own stock's row.                                                              |                                                           |
| `overview-orders longest\|off`                                | The Portfolio view shows one order of each kind with the longest numbers.                                                   |                                                           |
| `feed-notice SYMBOL TEXT`                                     | A notice in the Feed as if the Brokerage chirped it today (taken out after).                                                |                                                           |
| `feed-click TEXT`                                             | Clicks the Feed item that reads TEXT.                                                                                       |                                                           |
| `expect-chirper TEXT`                                         | The Chirper is open and holds a chirp that reads TEXT.                                                                      |                                                           |
| `chirper close`                                               | Folds the Chirper away.                                                                                                     |                                                           |

#### Stock Monitor

| Step                                            | What it does                                                                                                                          | Scenario                                                   |
| ----------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------- |
| `monitor open\|close`                           | Sets the window open or closed outright (never toggles the player's).                                                                 | [27](../../tests/game-ui/27-stock-monitor-list.uitest)     |
| `monitor remember\|restore`                     | Snapshots the player's monitor settings and puts them back exactly.                                                                   | [27](../../tests/game-ui/27-stock-monitor-list.uitest)     |
| `monitor-sort Change\|Symbol\|Price\|ValueHeld` | The sort, in its natural direction.                                                                                                   | [45](../../tests/game-ui/45-monitor-sort-direction.uitest) |
| `monitor-change percent\|currency`              | What the pills show.                                                                                                                  | [45](../../tests/game-ui/45-monitor-sort-direction.uitest) |
| `monitor-compact on\|off`                       | The Compact rows setting.                                                                                                             | [54](../../tests/game-ui/54-monitor-orders-tab.uitest)     |
| `monitor-button-drag DX DY`                     | A left press on the Stock Monitor button dragged DX, DY screen pixels and let go: the button must move and the window stay as it was. | [96](../../tests/game-ui/96-monitor-button-drag.uitest)    |
| `expect-monitor-order az\|za`                   | The shown rows' symbols run that way, top to bottom.                                                                                  | [45](../../tests/game-ui/45-monitor-sort-direction.uitest) |
| `expect-monitor-pills-desc`                     | The shown ₡ pills never increase, top to bottom.                                                                                      | [45](../../tests/game-ui/45-monitor-sort-direction.uitest) |

#### LED ticker

| Step                                                    | What it does                                                                                     | Scenario                                                           |
| ------------------------------------------------------- | ------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------ |
| `live-ticker on\|off`                                   | The Options ticker toggle. Put back.                                                             | [43](../../tests/game-ui/43-ticker-info-views.uitest)              |
| `ticker-shows percent\|price\|restore`                  | Options → "Stock Exchange ticker shows"; logs today's entries as drawn. Put back.                | [40](../../tests/game-ui/40-ticker-shows.uitest)                   |
| `ticker-brightness classic\|bright\|brightest\|restore` | The boards' brightness. Put back.                                                                | [42](../../tests/game-ui/42-ticker-brightness.uitest)              |
| `ticker-in-info-views on\|off`                          | The "in info views" checkbox. Put back.                                                          | [43](../../tests/game-ui/43-ticker-info-views.uitest)              |
| `info-view traffic\|population\|none`                   | Opens or closes an info view. Put back.                                                          | [43](../../tests/game-ui/43-ticker-info-views.uitest)              |
| `info-view-swap MODE shown\|hidden`                     | Switches the info view and checks, inside the game's own event, that the boards already swapped. | [43](../../tests/game-ui/43-ticker-info-views.uitest)              |
| `expect-ticker shown\|hidden`                           | The live boards right now.                                                                       | [43](../../tests/game-ui/43-ticker-info-views.uitest)              |
| `expect-ticker-full`                                    | The boards have today's entries (no "Waiting for market data").                                  |                                                                    |
| `expect-ticker-style`                                   | The boards are drawn in the style Options gives now.                                             | [40](../../tests/game-ui/40-ticker-shows.uitest)                   |
| `turn-exchange DEGREES\|restore`                        | Turns the first Stock Exchange where it stands, and puts it back.                                | [55](../../tests/game-ui/55-ticker-follows-turned-building.uitest) |
| `expect-ticker-on-building`                             | Every set of live boards stands where its Stock Exchange stands.                                 | [55](../../tests/game-ui/55-ticker-follows-turned-building.uitest) |

#### City bonds and cash

| Step                                     | What it does                                                                                                  | Scenario                                                                                                                                                            |
| ---------------------------------------- | ------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `bonds-section show\|auto`               | Shows the Loans tab's City bonds section even with the flag off (`auto`: back to the flag).                   | [39](../../tests/game-ui/39-city-bonds-section.uitest)                                                                                                              |
| `bonds-amount TEXT` · `bonds-term YEARS` | Fills the section's amount or term.                                                                           | [39](../../tests/game-ui/39-city-bonds-section.uitest), [57](../../tests/game-ui/57-bond-amount-typing.uitest)                                                      |
| `bond-finances [DEBT INCOME\|real]`      | Fixes the debt and annual income (whole ₡) that pricing sees, until the scenario ends; no argument logs them. | [37](../../tests/game-ui/37-city-bond-cash.uitest)                                                                                                                  |
| `issue-bond YEARS FACE`                  | Sells a bond at the offered rate, simulation paused; cash must rise by exactly the face.                      | [37](../../tests/game-ui/37-city-bond-cash.uitest)                                                                                                                  |
| `bond-backdate DAYS`                     | Moves this scenario's newest bond's schedule earlier, so a coupon falls due now.                              | [63](../../tests/game-ui/63-bond-coupons-in-expenses.uitest)                                                                                                        |
| `bond-pay-due`                           | Runs the daily bond step now (simulation paused).                                                             | [61](../../tests/game-ui/61-bond-pays-below-zero.uitest)                                                                                                            |
| `expect-bond-coupons N`                  | Coupons paid on this scenario's newest bond.                                                                  | [37](../../tests/game-ui/37-city-bond-cash.uitest), [48](../../tests/game-ui/48-welcome-back-skip.uitest)                                                           |
| `redeem-new-bonds`                       | Repays every bond this scenario sold, never the player's (cleanup).                                           | [37](../../tests/game-ui/37-city-bond-cash.uitest)                                                                                                                  |
| `away DAYS`                              | Pretends the mod was off: this scenario's bonds missed DAYS of payments.                                      | [48](../../tests/game-ui/48-welcome-back-skip.uitest), [49](../../tests/game-ui/49-welcome-back-pay.uitest), [50](../../tests/game-ui/50-welcome-back-close.uitest) |
| `bond-due cover\|pay`                    | Answers the "A bond is due" dialog; `dismiss` in cleanup pays if it is still shown.                           | [92](../../tests/game-ui/92-bond-due-cover.uitest)                                                                                                                  |
| `expect-bond-due shown\|hidden`          | The "A bond is due" dialog.                                                                                   | [93](../../tests/game-ui/93-bond-due-pay-in-full.uitest)                                                                                                            |
| `away-unseen DAYS`                       | The same with no bookmark in the save: a city whose bond payments were never taken.                           | [91](../../tests/game-ui/91-bond-payments-never-taken.uitest)                                                                                                       |
| `investments-step off\|on`               | Off: the mod ignores the game's investments step, as in a city without the Stock Exchange.                    | [90](../../tests/game-ui/90-bond-pays-without-stock-exchange.uitest)                                                                                                |
| `welcome-back pay\|skip\|close`          | Answers the Welcome back dialog (`close` clicks ×).                                                           | [48](../../tests/game-ui/48-welcome-back-skip.uitest), [49](../../tests/game-ui/49-welcome-back-pay.uitest), [50](../../tests/game-ui/50-welcome-back-close.uitest) |
| `expect-welcome-back shown\|hidden`      | The Welcome back dialog.                                                                                      | [48](../../tests/game-ui/48-welcome-back-skip.uitest), [49](../../tests/game-ui/49-welcome-back-pay.uitest), [50](../../tests/game-ui/50-welcome-back-close.uitest) |
| `cash-set ₡` · `cash-restore`            | Sets the city's cash outright (after `pause on`); what it took comes back with `cash-restore` or at the end.  | [61](../../tests/game-ui/61-bond-pays-below-zero.uitest)                                                                                                            |
| `expect-cash ₡`                          | The city's cash, to the cent.                                                                                 | [61](../../tests/game-ui/61-bond-pays-below-zero.uitest)                                                                                                            |
| `money-probe AMOUNT`                     | Adds AMOUNT through the loan-taken budget line and takes it back; fails unless cash ends where it began.      | [36](../../tests/game-ui/36-money-units.uitest)                                                                                                                     |
| `log-loan-expenses`                      | What Economy shows as the weekly loans expense.                                                               |                                                                                                                                                                     |
| `expect-loan-expenses ₡MIN`              | That expense is at least ₡MIN.                                                                                | [63](../../tests/game-ui/63-bond-coupons-in-expenses.uitest)                                                                                                        |

#### Local IPOs

Rules and scanning:

| Step                                      | What it does                                                                                               | Scenario                                                              |
| ----------------------------------------- | ---------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------- |
| `local-ipos on\|off\|restore`             | The Options preference (`keep`: on for good, for trying it in a test city).                                | [64](../../tests/game-ui/64-ipo-daily-scan.uitest)                    |
| `expect-local-ipos on\|off`               | The preference as it stands.                                                                               | [84](../../tests/game-ui/84-ipo-intro.uitest)                         |
| `ipo-intro show\|keep\|off`               | Shows the Local IPOs introduction, or answers it as its buttons do.                                        | [84](../../tests/game-ui/84-ipo-intro.uitest)                         |
| `ipo-healthy-days N`                      | The healthy days a candidate needs, until the scenario ends (the rule is 365).                             | [64](../../tests/game-ui/64-ipo-daily-scan.uitest)                    |
| `ipo-grace N`                             | Days a company without headquarters stays listed, until the scenario ends (the rule is 90).                | [74](../../tests/game-ui/74-ipo-company-loses-home.uitest)            |
| `ipo-exchange-level N\|real`              | The Stock Exchange level IPOs see, until the scenario ends (0 = none).                                     | [75](../../tests/game-ui/75-ipo-stock-exchange-gate.uitest)           |
| `ipo-industries-dlc owned\|missing\|real` | Whether the Industries DLC counts as owned, until the scenario ends (real: as the game says).              | [88](../../tests/game-ui/88-ipo-no-industries-no-factory-card.uitest) |
| `ipo-scan`                                | Reads every zoned business now and logs each kind: squares, top level, candidates, slots, why others fail. | [64](../../tests/game-ui/64-ipo-daily-scan.uitest)                    |
| `ipo-workers`                             | Jobs and workers today, as the game's panels count them.                                                   |                                                                       |
| `ipo-income`                              | Per zone: the income the game reports and the offering prices its businesses would list at.                | [65](../../tests/game-ui/65-ipo-earnings.uitest)                      |
| `expect-ipo-candidates none\|some`        | Candidates after the last scan.                                                                            | [64](../../tests/game-ui/64-ipo-daily-scan.uitest)                    |
| `expect-daily-scan MAX_MS`                | Waits for the next daily step; fails if the scan ran on the main thread or took over MAX_MS.               | [86](../../tests/game-ui/86-ipo-daily-scan-cost.uitest)               |
| `ipo-forget`                              | Forgets the healthy-day counts in memory (the save is untouched).                                          |                                                                       |
| `ipo-look-behind`                         | _Dev:_ the next scan credits the full period again, as on a city's first scan.                             |                                                                       |
| `ipo-forget-pacing`                       | _Dev:_ forgets the IPO days counted towards the year's limit.                                              |                                                                       |

Companies:

| Step                                                        | What it does                                                                                            | Scenario                                                          |
| ----------------------------------------------------------- | ------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- |
| `ipo-list-now [area\|factory\|keep]`                        | Lists the first candidate (after `ipo-scan`); `keep` leaves it listed after the scenario.               | [66](../../tests/game-ui/66-ipo-listing.uitest)                   |
| `ipo-first-day` · `ipo-buyout`                              | Closes its offering window today · it is bought out today.                                              | [66](../../tests/game-ui/66-ipo-listing.uitest)                   |
| `ipo-remove-test`                                           | Removes what this scenario listed (also done at the end).                                               | [66](../../tests/game-ui/66-ipo-listing.uitest)                   |
| `expect-company offering\|trading\|gone [listed\|unlisted]` | The newest company's state, and whether the game has a stock for it.                                    | [66](../../tests/game-ui/66-ipo-listing.uitest)                   |
| `expect-company-first`                                      | The newest company is the first card of Purchasable Investments.                                        | [70](../../tests/game-ui/70-ipo-find-the-company.uitest)          |
| `expect-company-moving DAYS`                                | Its stock closed at a different price on each of its last DAYS days.                                    | [72](../../tests/game-ui/72-ipo-price-moves.uitest)               |
| `expect-company-cards`                                      | Economy → Investments shows one card per kind of business, each with its text.                          | [68](../../tests/game-ui/68-ipo-cards.uitest)                     |
| `expect-exchange-note on\|off`                              | Every open card says the Stock Exchange must grow, or none does.                                        | [75](../../tests/game-ui/75-ipo-stock-exchange-gate.uitest)       |
| `expect-headquarters historical\|as-before\|locked`         | The headquarters is Historical, is as before (after a buy-out), or its tick cannot change.              | [71](../../tests/game-ui/71-ipo-building-panel.uitest)            |
| `ipo-lose-home [nowhere]`                                   | The newest company loses its headquarters today (`nowhere`: every business of its kind counts as lost). | [74](../../tests/game-ui/74-ipo-company-loses-home.uitest)        |
| `ipo-home-back`                                             | Buildings the scenario treated as lost stand again; today's step runs.                                  | [76](../../tests/game-ui/76-ipo-industry-area-and-factory.uitest) |
| `expect-company-home moved\|same\|lost\|gone`               | Where the newest company has its headquarters now.                                                      | [74](../../tests/game-ui/74-ipo-company-loses-home.uitest)        |
| `ipo-dialog on\|off\|close`                                 | Lets the listing open the IPO dialog (off in tests), or closes it.                                      | [67](../../tests/game-ui/67-ipo-dialog-and-chirps.uitest)         |
| `ipo-buy SHARES`                                            | The city buys shares of the newest company through the game's own purchase.                             | [67](../../tests/game-ui/67-ipo-dialog-and-chirps.uitest)         |
| `ipo-open-buy`                                              | Opens the game's dialog on Buy for the newest company.                                                  |                                                                   |
| `ipo-view`                                                  | Presses the dialog's View headquarters.                                                                 | [70](../../tests/game-ui/70-ipo-find-the-company.uitest)          |
| `feed-offering`                                             | Clicks the Feed's Coming up item of the newest company (reopens the IPO dialog).                        | [83](../../tests/game-ui/83-ipo-reopen-offering.uitest)           |
| `company-home SYMBOL`                                       | Opens a listed company's headquarters panel, as View headquarters does.                                 |                                                                   |
| `expect-building-panel`                                     | A building's info panel is open and the camera is framed on it.                                         | [70](../../tests/game-ui/70-ipo-find-the-company.uitest)          |
| `expect-fireworks`                                          | Fireworks were launched since the last check.                                                           | [70](../../tests/game-ui/70-ipo-find-the-company.uitest)          |
| `historical-off NAME…`                                      | Takes the Historical flag off every zoned business with exactly that name.                              |                                                                   |
| `ipo-remove-all`                                            | _Dev:_ every local company removed as if none had listed; the mod data is rewritten.                    |                                                                   |

Industry areas and unique factories:

| Step                                       | What it does                                                                                   | Scenario                                                          |
| ------------------------------------------ | ---------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- |
| `ipo-industry`                             | Logs every area and factory: level, workers, a week's money, as the game's panels work it out. |                                                                   |
| `ipo-site-profit CENTS\|real`              | The weekly profit every area and factory reports, until the scenario ends.                     | [76](../../tests/game-ui/76-ipo-industry-area-and-factory.uitest) |
| `ipo-site-workers N\|real`                 | The workers every area and factory reports, until the scenario ends.                           | [76](../../tests/game-ui/76-ipo-industry-area-and-factory.uitest) |
| `expect-company-site area\|factory\|zoned` | What the newest company is.                                                                    | [76](../../tests/game-ui/76-ipo-industry-area-and-factory.uitest) |
| `ipo-area-panel`                           | Opens the industry area's own panel for the newest company (an area).                          | [78](../../tests/game-ui/78-ipo-area-and-factory-panels.uitest)   |
| `ipo-credit-sites-again`                   | _Dev:_ the areas' one-time credit starts again, as for a city updating to 0.2.0.               |                                                                   |

#### Options window

| Step                                                        | What it does                                                                                                     | Scenario                                                                                                  |
| ----------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| `options-window open [release]`                             | Opens the game's real Options window on this mod's page (`release`: as a release build shows it, until `close`). | [77](../../tests/game-ui/77-ipo-options.uitest), [87](../../tests/game-ui/87-options-release-page.uitest) |
| `options-window top\|bottom`                                | Scrolls the page to its top or bottom.                                                                           | [88](../../tests/game-ui/88-options-window-scrollbar.uitest)                                              |
| `options-window measure`                                    | Logs the page's layout and scroll bar.                                                                           | [88](../../tests/game-ui/88-options-window-scrollbar.uitest)                                              |
| `options-window expect-clear`                               | A click down the scroll bar reaches only the bar, and the bar fits the page.                                     | [88](../../tests/game-ui/88-options-window-scrollbar.uitest)                                              |
| `options-window remember` · `expect-moved` · `expect-still` | Notes the page's scroll · it has moved since · it has not.                                                       | [89](../../tests/game-ui/89-options-wheel-over-slider.uitest)                                             |
| `options-window focus\|unfocus NAME`                        | The control takes or lets go of focus.                                                                           | [89](../../tests/game-ui/89-options-wheel-over-slider.uitest)                                             |
| `options-window reveal NAME`                                | Scrolls the page until the control shows.                                                                        | [89](../../tests/game-ui/89-options-wheel-over-slider.uitest)                                             |
| `options-window press-on NAME`                              | A mouse press lands on the control, as a selected slider's watcher sees it.                                      | [89](../../tests/game-ui/89-options-wheel-over-slider.uitest)                                             |
| `options-window expect-selected\|expect-unselected NAME`    | The slider looks selected, or not.                                                                               | [89](../../tests/game-ui/89-options-wheel-over-slider.uitest)                                             |
| `options-window close`                                      | Closes the window.                                                                                               | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `ipo-show-all on\|off`                                      | Options → "Show every Local IPOs value". Put back.                                                               | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `ipo-options-keep` · `ipo-options-put-back`                 | Remembers and puts back the player's Local IPOs values and presets.                                              | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `ipo-option-type KEY TEXT\|restore`                         | Types into an option's number field and submits it (`restore`: its value from before).                           | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `expect-ipo-option KEY VALUE`                               | The option's value in the settings, its label and its field.                                                     | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `expect-ipo-options N`                                      | The page shows N Local IPOs sliders, each label saying its value.                                                | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `ipo-section GROUP LessLikely\|Default\|MoreLikely`         | Clicks that section's preset button.                                                                             | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `ipo-preset-save NAME` · `ipo-preset-delete`                | Save as…, the name, OK · Delete.                                                                                 | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |
| `expect-ipo-preset NAME`                                    | The presets dropdown shows NAME.                                                                                 | [77](../../tests/game-ui/77-ipo-options.uitest)                                                           |

#### Saves and copies

| Step                                           | What it does                                                                                           | Scenario                                                    |
| ---------------------------------------------- | ------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------- |
| `save-snapshot NAME`                           | Writes what the mod keeps in the save to a file.                                                       | [save/1](../../tests/game-ui/save/1-save-and-reload.uitest) |
| `expect-snapshot NAME`                         | What the mod keeps now matches that snapshot.                                                          | [save/2](../../tests/game-ui/save/2-after-reload.uitest)    |
| `save-game NAME`                               | Saves the city under a name of its own (the game adds the time) and waits for the file.                | [save/1](../../tests/game-ui/save/1-save-and-reload.uitest) |
| `quick-load`                                   | Loads that save back; the scenario ends with the load.                                                 | [save/1](../../tests/game-ui/save/1-save-and-reload.uitest) |
| `duplicate-alert preview\|close`               | Shows the "switched on twice" dialog for every installed copy (changes nothing), or closes it with No. | [73](../../tests/game-ui/73-duplicate-alert-waits.uitest)   |
| `duplicate-alert live\|end\|busy\|escape`      | The real check as a rehearsal (nothing switched off) · stop it · another question on the dialog · Esc. | [73](../../tests/game-ui/73-duplicate-alert-waits.uitest)   |
| `duplicate-alert expect-ours\|expect-not-ours` | What the dialog asks now.                                                                              | [73](../../tests/game-ui/73-duplicate-alert-waits.uitest)   |

#### Many stocks

[Scenario 51](../../tests/game-ui/51-many-stocks-limit.uitest): a test save with the dev test stock
option. It never overwrites a held investment.

| Step                                            | What it does                                                                            |
| ----------------------------------------------- | --------------------------------------------------------------------------------------- |
| `stress-stocks add N\|fill TOTAL\|slots\|clear` | Adds N stress listings (or up to TOTAL investments), logs the slots, or frees them all. |
| `stress-measure SECONDS`                        | Frame time and the daily investment update cost while the city runs.                    |
| `stress-panel`                                  | Opens Economy → Investments, logs how long that takes, and closes it.                   |
| `scroll-investments bottom`                     | Scrolls the game's list of stocks to buy to its end.                                    |
| `count-investment-rows`                         | Rows shown for stocks to buy, against the number of investments.                        |

## Performance tests

`PriceBiasPerformanceTests` budget the equal-weight index (best of nine batches, so a busy machine
cannot fail them) and assert it allocates nothing. They measure Core CPU only, not the game's frame
time; `stress-measure` and `expect-daily-scan` cover that in game.

## Layer rule

`src/FinanceOverhaul.Core` must not reference Cities types: see
[ADR 0003](../features/adr/0003-market-library-vs-mod-surface.md) and `npm run layer:lint`.

## Formal models (Alloy)

`formal/saves.als` models save and load safety (situations in
[Save compatibility](../features/save-compatibility.md)). `scripts/check-formal.sh` runs every
command with the Glucose solver and compares the outcome with the command's `expect` (0 = the
promise holds, 1 = a known gap or a reachability run); it exits 1 on any surprise. Needs Java and
the Alloy 6 jar (`FO_ALLOY_JAR`, default `~/.cache/factory/org.alloytools.alloy.dist.jar`). About
eight minutes, so it is not part of `hooks:agent-validate`; run it whenever the save design changes.

## Save round trip (in game)

[`tests/game-ui/save/1-save-and-reload.uitest`](../../tests/game-ui/save/1-save-and-reload.uitest)
pauses the city, writes a snapshot of what the mod keeps in the save (holdings and their cost, open
orders, bonds, local companies and the city's shares in them), saves the city as
`FO roundtrip<time>` and loads it back; then
[`tests/game-ui/save/2-after-reload.uitest`](../../tests/game-ui/save/2-after-reload.uitest)
compares. Run them by path, one after the other (the load ends the first). They are outside the
default run because they reload the city. Loading a city without the mod still needs the player
(Content Manager).
