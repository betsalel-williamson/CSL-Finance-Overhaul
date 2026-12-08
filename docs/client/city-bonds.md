# City bonds

Bonds raise money now and pay it back later, without using one of the game's three loan slots. Find
them at the top of **Economy → Loans**.

![City bonds on the Loans tab](./img/city-bonds.jpg)

## Selling a bond

1. Pick a term: **52, 104, 260 or 520 Weeks**. A grayed-out term is not open to the city yet: hover
   it to see what unlocks it.
2. Type the amount in ₡ (it groups as you type). The panel shows the rate, the weekly cost, the
   total interest, the total and the repayment date.
3. Click **Sell bond**. The cash arrives at once.

The rate is the base rate for the term plus a premium that grows with how much the city already
owes. The market refuses a bond that would leave the city owing more than its limit; the panel tells
you the most you can raise and what the next step brings.

## What the Stock Exchange unlocks

Longer bonds and a higher limit open up as the city's Stock Exchange grows:

| Stock Exchange | The city may owe up to | Longest bond |
| -------------- | ---------------------- | ------------ |
| none           | half its annual income | 52 Weeks     |
| level 1        | 1× its annual income   | 104 Weeks    |
| level 3        | 2× its annual income   | 260 Weeks    |
| level 5        | 3× its annual income   | 520 Weeks    |

What the city owes counts its loans and its bonds together. A bond you already sold is never changed
by this: it runs to its end as agreed.

## Bonds you owe

Each bond is a card like the game's loans: its amount, term, interest, weekly cost, time left, the
day it is repaid and the Total: the amount plus all the interest still to pay. Type a name in its
box (it starts as `Bond #63`) to remember what the money was for; the name is saved with the city.

- A coupon (the interest) goes out **every week**, like a loan payment, and shows in Economy under
  loan expenses.
- The amount you raised is repaid with the last coupon.
- **Pay Now** pays a bond off early: the amount raised plus the interest built up since the last
  coupon. Hover the button to see what that costs today.
- Bonds are paid whether or not the city has a Stock Exchange.

The list scrolls when you owe several bonds. City Treasury chirps when a bond is repaid (see
[Notices](./notices.md)).

## When a bond is repaid

On its last day a bond repays the amount you raised, with its last coupon. If the city has the cash,
that just happens. If it does not, the game pauses and **A bond is due** gives you two choices:

![A bond is due](./img/bond-due.jpg)

- **Sell a new bond to cover it:** a new bond for the same amount, at today's rate, repays the old
  one. The city pays only the last coupon that day, then the new bond's weekly cost. Not on offer
  when the city already owes more than the market will lend against its income.
- **Pay it in full:** the city pays and goes into debt. The game may then offer its bailout.

City Treasury warns you four weeks and one week ahead when a bond's repayment is more than the city
has in cash.
