# Saves and turning the mod off

Your city always opens without Finance Overhaul. Turning the mod off never breaks a save.

- **Orders and bonds** are stored in the save and come back when you turn the mod on again.
- **Index shares** disappear from Investments while the mod is off, and come back with the mod (a
  City Brokerage chirp says so).
- **Local companies** leave Investments while the mod is off and come back, with your shares, when
  it is on again. Their buildings stay marked Historical meanwhile.
- **Missed bond payments:** if you play days without the mod, bonds cannot pay. The first time the
  city loads with the mod again, a Welcome back window asks what to do:

![Welcome back](./img/welcome-back.jpg)

- **Pay what was missed** pays them all today, as if the mod had been on.
- **Start fresh from today** skips them; payments carry on as normal. Closing the window does the
  same. A bond that reached its end while the mod was off is still repaid.

**Bonds sold before 0.3.0 in a city without a Stock Exchange** were never paid: their coupons and
repayment were not taken. The first time such a city loads, the same kind of window asks whether to
pay what is late or start fresh from today; a bond that reached its end is repaid either way.

If you stop using the mod for good, sell your Index and local company shares and repay your bonds
first, or they are lost with the mod (the cash you raised stays).
