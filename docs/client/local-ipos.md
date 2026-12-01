# Local IPOs

A business that has done well in your city for a long time can **go public**: it lists on the Stock
Exchange as a stock of its own, and the city can buy a stake in it.

![A local company going public](./img/ipo-dialog.jpg)

## What can go public

- **Shops, offices and industry** at the top level of their kind (level 3, or the one level of a
  specialization such as leisure, tourism, organic produce, IT cluster, farming, forestry, oil or
  ore).
- **Industry areas**\* at level 3 or above, and **unique factories**\* running at full production.
- Only a business that has been **healthy for a year**: staffed, no problem icons, and among the
  larger employers of its kind (at least 45 workers).
- Shops and offices also need good land value.

\* Industry areas and unique factories come with the Industries DLC, which is optional: the mod
works with and without it. See
[With and without the Industries DLC](#with-and-without-the-industries-dlc).

IPOs are rare on purpose: a kind of business needs 200 squares in your city before its first
listing, at most two companies list in a year, and **none list until your Stock Exchange reaches
level 2**. Listed companies are under the **Local** tab of the
[Investments tab](./investments-tab.md).

### Going public

The **All** and **Local** tabs end with **Going public**: a card for each kind of business your city
has, with how many listing slots are open, how many businesses could take one, and a bar towards the
next slot (or, while the kind is still locked, towards the squares it needs).

Each card starts folded, with one line: how many of the rules are met and the next one to work on,
for example "5 of 6 met · next: Steady for a year: 209 / 329 days". **Click a card** to open its
checklist, every rule ticked or not:

- **200 squares built** of that kind in your city.
- **At the top level** of its kind (level 3, or the one level of a specialization).
- **At least 45 workers** (50 for farms, forests, oil and ore), with the best business's count.
- **Fully staffed, no problem icons.**
- **Good land value** (shops and offices).
- **Steady for a year:** healthy on 329 of the last 365 days.

The numbers come from the business of that kind closest to listing (for farms, forests, oil and ore,
an industry area\* when it is doing better). Unique factories\* have their own list: a unique
factory, running well and profitable today, its workers, steady for a year. When everything is met
the card says when a listing can happen. Under the cards, the rules for the whole city: the Stock
Exchange at level 2, the IPOs this year, and room on the local board.

![Going public in the Local tab](./img/ipo-cards.jpg)

## The IPO

1. **Announcement:** City Brokerage chirps, and a dialog shows the company, its building, the
   offering price and the dates. **View headquarters** takes the camera there. Closed it? During the
   offering window, **Offering** on the company's building panel, or its **Coming up** item in the
   Investments tab's Feed, shows it again.
2. **Offering window (7 days):** the city can buy up to 1,000 shares (a 10% stake) at the offering
   price. The price comes from what the business earns.
3. **First trading day:** the price opens up or down from the offering price, usually a little up,
   now and then a lot, sometimes down.
4. **After that** it moves every day: up as the business earns more, down as it earns less, with a
   daily swing like the game's own stocks.

The building is marked **Historical** while the company is listed. Its info panel shows the listing,
with Buy, Sell and Show in Investments.

![A company's building panel](./img/company-panel.jpg)

## Later on

- **Buy-outs:** now and then a listed company is bought out at a premium. The city's shares are sold
  at the buyer's price and the company leaves the exchange.
- **Losing its headquarters:** if its building is demolished, abandoned, collapses or burns down,
  the game pauses and you choose: **Move here** on any business of its kind (best earners first,
  **View** to look first), **Let it find a home** (it moves to the healthiest business that earns
  the most), or **Close it** (it leaves the exchange at today's price and the city is paid for its
  shares). It keeps its name, symbol, price and shareholders. If no business can take it in, its
  price falls for 90 days while it keeps looking, then it closes and the city is paid the last
  price. An industry area\* or unique factory\* has no other building: it waits for its main
  building or factory to be switched back on or rebuilt. With the dialogs for local companies turned
  off, companies find a home on their own.

Chirper tells you each step ([Notices](./notices.md)).

## With and without the Industries DLC

Local IPOs works with or without Industries. There is nothing to set: the mod reads what your city
has.

| Kind of business                     | With Industries                                           | Without Industries                                                |
| ------------------------------------ | --------------------------------------------------------- | ----------------------------------------------------------------- |
| Shops, offices and generic industry  | Can go public                                             | Can go public, the same way                                       |
| Zoned farming, forestry, oil and ore | Can go public with 50 workers                             | Can go public with 50 workers (a zoned plot rarely has that many) |
| Industry areas                       | Can go public at level 3 or above                         | None in the city, so none list                                    |
| Unique factories                     | Can go public, with their own card under **Going public** | None in the city, so none list                                    |

Without Industries the farming, forestry, oil and ore cards still show when your city has zoned
plots of those kinds. They are waiting for a plot large enough to list, which is rare: those kinds
mostly go public through industry areas. There is no Unique factories card, unless a factory company
is still listed from a time the city had Industries: then the card stays until that company closes.

**Turning Industries off in a city that has it:** the game removes the DLC's buildings when the city
loads, industry areas' main buildings and unique factories among them. A company that was listed on
one of them has lost its headquarters and has no other building to move to. City Brokerage chirps
it, its price falls for 90 days, and then it closes and the city is paid the last price for its
shares. Companies on shops, offices and zoned industry are not touched. Nothing is lost until you
save: load the city again with Industries on and those companies are as they were.

## Options

**Show dialogs for local companies (going public, a lost headquarters)** turns the IPO dialog on or
off (the chirp stays). Every value Local IPOs uses is an option in four groups (when companies list,
which businesses can list, prices, buy-outs and closing), with **Less likely**, **Default** and
**More likely** presets and your own saved presets. See [Options](./options.md).

Your companies are kept in the save. Without the mod they leave Investments and come back, with your
shares, when the mod is on again (see [Saves](./saves.md)).
