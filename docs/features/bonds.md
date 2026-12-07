# Bonds and treasury instruments

Single-piece flow: one instrument at a time, each end to end (math → engine → UI → game UI test →
Figma → docs), each behind its own Options flag, each stored in the mod's own save data
(`ISerializableDataExtension` style), never in vanilla structures (see
[Save compatibility](./save-compatibility.md)).

## Pieces, in order

1. **Issue city bonds (raise money)** — the city sells a bond, receives the face value now, pays a
   coupon every week, and repays the face at maturity; it can also redeem early. Cash moves through
   the game's own budget lines (`EconomyManager.AddResource(LoanAmount, …)` in,
   `FetchResource(LoanPayment, …)` out), so debt service shows up beside vanilla loans without using
   the three vanilla loan slots. _Status: shipped behind the Options flag — math, pricing, book,
   daily engine and the Economy → Loans section (below)._
2. **Buy bonds (lend surplus)** — the same schedule from the holder's side, plus a price for selling
   before maturity (needs price/yield math with its own proofs).
3. **Dividend investments** — holdings that pay a periodic cash dividend (which also makes dividend
   reinvestment a real automated order).
4. **IPOs** — city companies listing on the exchange (see [Market analogs](./market-analogs.md)).

## Game money units (measured)

The budget calls take **cents**, the same unit as `BondMath`, so bond cash flows need no conversion.
Measured in a live city by game UI scenario 36 (`money-probe 100`, simulation paused):
`AddResource(LoanAmount, 100, …)` raised the cash field `m_cashAmount` by exactly 100 and
`EconomyManager.playerMoney` by ₡1; `FetchResource(LoanPayment, 100, …)` returned the cash field
exactly to its start. `playerMoney` is whole ₡ (what the order desk compares prices against), so a
bond of `F` cents moves it by about `F / 100`.

## Weekly coupons and the conversion of older bonds (2026-11-17)

Coupons were paid every 30 days until 0.2.0. They are now weekly, for two reasons: the game's loans
are paid weekly, and Economy shows loan expenses for the last week, so a monthly coupon made that
line read ₡0 most of the time. A coupon goes out through the game's loan-payment line
(`FetchResource(LoanPayment)`), which `EconomyManager.GetLoanExpenses` (the Economy panel's loans
figure) includes: game UI scenario 63 sells a ₡10,000,000 bond and sees its ₡6,057.69 weekly coupon
there.

A bond sold with 30-day coupons is converted when the city loads (`BondMigration.ToWeekly`, called
by `BondDesk` before anything else reads the book):

- Same number, name, face and rate.
- The rest of its term in weekly coupons, counted from its last paid coupon, so no interest is
  skipped or paid twice. If a week or more has passed since that coupon, the weekly coupons already
  due are paid on the first day (at most four).
- The remaining days are rounded to whole weeks, so the repayment day moves by at most three days.
- The interest left to pay is never more than before and within 2% of it (52 weeks are 364 days, the
  old count used 360).
- The save keeps each bond's period, so a build from before the change still reads converted bonds.

Unit tests: `BondWeeklyTests`. Checked in game on a city owing a 5-year bond with 30-day coupons.

## Cash-flow math (shipped: `BondMath`)

A fixed-rate **bullet** bond in integer **cents**: face `F`, annual rate `r` in basis points, `n`
periods of `d` days.

- **Day count:** a bond with weekly coupons counts 52 weeks to the year (a 7-day period is exactly
  1/52 of a year, as the game's loans count their weekly cost), so a 52-week bond pays exactly its
  yearly rate. Bonds sold before coupons became weekly used 30/360 (a 30-day period = 1/12 of a
  year); the maths still handles them, and they are converted on load (below).
- **Total interest** `I = round(F × r × n × d / 360)`, half up, computed once for the whole bond.
- **Coupons:** `I` split over the `n` periods by largest remainder — each coupon is `⌊I/n⌋` or
  `⌈I/n⌉`, the first `I mod n` carry the extra cent — and the face is repaid with the last coupon.
- **Early redemption** after `k` coupons and `t` days into the period: `F + ⌊coupon(k+1) × t / d⌋`.
- **Bounds:** face up to ₡100,000,000, rate up to 20%, up to 360 periods of up to 365 days; every
  product stays below 2⁶³.

**Proved properties** (`BondMathTests`, 1,000 seeded random bonds plus exact examples): conservation
(coupons + principal = face + interest, to the cent); total interest is the rounded exact value;
each coupon is the floor or ceiling of the ideal; bullet shape (no negative payment, principal only
at maturity); more rate or more periods never means less interest; zero rate pays nothing; early
redemption lies between the face and face + next coupon, never falls within a period and equals
those at the period's ends; no overflow at the bounds; invalid terms are rejected. Example:
₡1,000,000 at 4.5% for 104 weekly periods → ₡90,000 interest, ₡865.38 a week.

## City bond pricing — rate by debt (shipped: `BondPricing`)

- **Terms:** 52, 104, 260 or 520 weeks (1, 2, 5 or 10 years of 52 weeks), a coupon every 7 days.
- **Base rate:** 3.00% (1 year), 3.50% (2 years), 4.50% (5 years), 5.50% (10 years).
- **Debt premium:** +1.50% per 1× of leverage, where leverage = (debt already owed — vanilla loans
  left + outstanding bond faces — plus this bond) ÷ the city's annual income; capped at +6.00%.
- **Cap:** an issue that would put leverage above the ladder step's limit (below; 3× annual income
  at the top) is refused ("the city would owe more than 3× its annual income"), as is a term the
  step does not sell; no income or invalid input is refused too.

**Proved properties** (`BondPricingTests`, 5,000 seeded random cities plus exact examples): the rate
always lies between the base rate and base + 6.00% and under the 20% bond maximum; more existing
debt, a bigger bond, less income or a longer term never gives a cheaper rate; the 3× cap is exact
(at 3× offered, above refused); bad inputs never get a rate.

## Ladder: terms and limit by Stock Exchange level (shipped: `BondLadder`)

Bonds open up as the city's Stock Exchange grows. The step is the highest one at or under the
exchange's level (0: no Stock Exchange); the rate does not depend on it.

| Stock Exchange | Debt limit (× annual income) | Longest term |
| -------------- | ---------------------------- | ------------ |
| none           | 0.5×                         | 52 weeks     |
| level 1        | 1×                           | 104 weeks    |
| level 3        | 2×                           | 260 weeks    |
| level 5        | 3×                           | 520 weeks    |

A bond sold at a higher step is kept and paid as agreed if the level drops; only new sales follow
the step. Covering a bond that falls due is open at every step: the cover is the old bond's term or
the longest the step sells, and must fit under the step's limit with the old bond gone. In the
section a term not yet sold is a locked tab (drawn disabled, never chosen, its tooltip naming what
unlocks it: `FoToggleTabs.SetLocked`), and the amount hint names the limit and the next step. Unit
tests: `BondLadderTests`. Game UI scenario 94.

## Bond book and daily engine (shipped: `BondBook`, host `BondDesk`)

- **Book:** each sold bond keeps its terms, issue day and coupons paid. `Due(today)` pays every
  coupon (and the face with the last one) whose day has come, catching up skipped days, then drops
  matured bonds. `Redeem` pays anything already due, then the face plus interest accrued since the
  last coupon.
- **Saved** as versioned text in mod data `FinanceOverhaul.Bonds` (`v1`; one `issued|…` line per
  bond). Unknown versions and bad lines are skipped; vanilla ignores mod data, so a city saved with
  bonds still opens without the mod (the bonds, and what they owe, simply disappear; the cash
  already received stays). Reloaded from mod data after a hot reload or level load.
- **Daily step:** a postfix on `EconomyManager.SimulationStepImpl`, which the game runs every
  simulation step in every city; all but the first call of a game day return at once. Until 0.2.1 it
  was the investments step, which the game runs only once the Stock Exchange is unlocked
  (`UnlockManager.Unlocked(Feature.Investments)`), so a city without it sold bonds that never paid a
  coupon or their repayment (game UI scenario 90; such a city is asked about the late payments, see
  [Save compatibility](./save-compatibility.md#welcome-back-dialog)).
- **Cash:** once per game day each due payment goes out through `FetchResource(LoanPayment, …)` and
  a sale comes in through `AddResource(LoanAmount, …)`, in cents, split into `int`-sized pieces.
  Payments are made even if cash goes below zero (game UI scenario 61: a ₡2.50 coupon against ₡1 of
  cash leaves −₡1.50, and repaying the ₡1,000 face then leaves −₡1,001.50); a short-paid amount is
  logged as a warning.
- **City finances for pricing:** debt = vanilla loans' `m_amountLeft` + outstanding bond faces;
  annual income = the game's weekly income total (`GetIncomeAndExpenses`, all services) × 52.
  Checked in game: the weekly figure matched the Economy panel's total (residential ₡104,668 =
  38.86% → about ₡269k a week; the mod read ₡264k a moment earlier).
- **Flag:** Options → "City bonds (sell bonds to raise money; adds mod save data)", off by default.
  It gates new sales only; bonds already sold keep paying.

**Proved properties** (`BondBookTests`, 500 seeded random books and day paths plus examples):
everything paid over a bond's life is face + total interest to the cent on any path of checked days
(daily, jumps, once at the end); what is paid by a day depends only on that day; checking a day
twice pays nothing more; no payment is made before its due day; early redemption brings the total
paid between face + coupons paid and face + total interest and removes only that bond; the codec
round-trips and skips what it cannot read.

**In game** (scenario 37, 2026-11-14): a ₡1,000 1-year bond sold at 3.02% raised cash by exactly
100,000 cents; backdated 30 days, its first coupon (₡2.52) was paid on the next day; redeemed for
₡1,000.08 (face + one day's accrual).

## Repayment the city cannot afford (2026-12-07)

A bond's last day costs its face plus the last coupon. If the city's cash covers it, it is paid as
any other payment. If not (`BondRepayment.Short`; bonds ending the same day are taken in order and
share the cash), that last payment is held, the game pauses and **A bond is due** (`BondDueDialog`)
asks:

- **Sell a new bond to cover it:** a new bond of the same amount and the same length (to the nearest
  term sold), at today's rate, priced as if the old bond were already repaid, so a city within its
  debt limit can always cover what it owes. Its money comes in first, then the old bond's last
  coupon and face go out: the city pays only the last coupon. The new bond keeps the old one's name.
  Switched off, with the reason, when the market refuses (over the debt limit, or no income).
- **Pay it in full:** as before, even though cash goes below zero (the game may then offer its
  bailout). × does this.

Nothing about a held bond is saved: the daily step works it out again, so a city saved with the
question open is asked again when it loads, and a city that found the money meanwhile simply pays.
Earlier coupons of a held bond are paid as usual. Payments missed while the mod was off (Welcome
back) leave a held repayment out of their total; it gets this question afterwards.

Ahead of the day, City Treasury chirps four weeks and one week before a repayment that is more than
the city's cash that day (`BondRepayment.Warnings`): "Bond #2 is repaid in 4 weeks: ₡500,000. The
city has ₡120,000."

Unit tests: `BondRepaymentTests`. Game UI scenarios 92 (warned, asked, covered) and 93 (no cover on
offer, paid in full).

## UI (shipped: `CityBondsSection`; Figma UI Map band 11)

A **City bonds** section on Economy → Loans, in the help strip plus the gap above the three vanilla
loan cards (about 1230 × 312 UI units); the strip's "three loans" sentence becomes its header line.
Left, **sell a bond**: term tab group (52 / 104 / 260 / 520 Weeks, drawn as the game's tab strip:
years in the unit the game's loan cards use; locked terms greyed, see Ladder), amount field whose
hint shows the most the city can raise before the step's limit and what the next step brings, a live
quote (rate as base + premium, weekly cost, total interest, Total = amount + interest as on a loan
card, repay date) and **Sell bond · receive ₡…**; over the cap the hint turns red with the reason
and the button is disabled. Right, **bonds you owe** (`FO/BondRow`): each bond is a card in the look
of the game's loan cards, with a name box on top ("Bond #63" until the player types a name such as
the project it pays for; saved with the city as its own line, so a build from before names still
reads the bonds), then Amount, Term, Interest, Total, Weekly Cost, Time Left (weeks) and Repaid On,
as a loan card lists them; Total is the face plus every coupon still to pay; **Pay Now** pays the
face plus the interest accrued this period (its tooltip gives the amount); footer with total owed
and leverage vs the step's cap; more rows scroll in a Kit `FoScrollList` (a vertical scrollbar, a
band of the panel's colour over an edge with more cards past it, and its place kept when the cards
are drawn again, as on every new day: scenario 95) (shown only on overflow; scenario 44). Shown when
the Options flag is on or while the city still owes a bond. Pins and catalog ids:
[UI Figma map](../developer/ui-figma-map.md).

In game it replaces the vanilla help strip (`LoanDesc`, hidden while the section shows and restored
when it hides or the mod reloads) at 1108 × 271 UI units. The amount accepts whole ₡ with commas or
spaces (`BondText.ParseAmountCents`); above one bond's ₡100,000,000 maximum the hint says so. The
shown maximum is exactly the market's limit (`BondTextTests`, 5,000 random cities: that amount is
offered, ₡1 more is refused). Game UI scenario 39 sells ₡1,000 through the button, checks the owed
row and both refused states, and repays it with the row's Repay button (₡1,000.00 the same day).

## Decided for piece 1 (2026-11-14)

- Terms and rates: 1/2/5 years, rate by debt (above).
- When the city can't pay a coupon or the face: **pay anyway** — cash can go negative, like vanilla
  loans.
- Still open: without the mod, mod-stored bonds disappear (the city keeps the cash and the debt
  vanishes); the UI lives in Economy → Loans next to vanilla loans.
