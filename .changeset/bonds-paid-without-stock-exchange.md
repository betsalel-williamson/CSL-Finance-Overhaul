---
"csl-finance-overhaul": patch
---

City bonds are now paid in every city. In a city where the Stock Exchange was not unlocked yet, a
bond could be sold but its weekly coupons and its repayment were never taken. Such a city is asked
once, when it loads, whether to pay what is late or start fresh from today; a bond that reached its
end is repaid either way. A bond card's Total is now the amount plus all the interest still to pay,
as on a loan card; the Pay Now button's tooltip says what paying today costs.
