using System; // Math

namespace FinanceOverhaul.Core
{
    /// <summary>What the "A bond is due" dialog shows for one bond the city cannot afford to repay.</summary>
    public sealed class BondDueView
    {
        public int BondId;
        public string Title;
        public string Lead;
        public string Cash;
        public string Cover;
        public string CoverHelp;

        /// <summary>False when the market refuses the cover bond: the button is disabled.</summary>
        public bool CoverAllowed;
        public string Pay;
        public string PayHelp;
        public string CloseTip;
    }

    /// <summary>
    /// The words of the "A bond is due" dialog (docs/features/bonds.md, Repayment): what is owed,
    /// what the city has, and the two ways out. Pure: the host passes the bond, the cash and the
    /// market's offer for a cover bond.
    /// </summary>
    public static class BondDueText
    {
        public static BondDueView View(
            IssuedBond bond,
            ShortRepayment owed,
            BondOffer cover,
            int exchangeLevel = BondLadder.TopLevel
        )
        {
            long lastCoupon = owed.OwedCents - bond.Terms.FaceCents;
            var view = new BondDueView
            {
                BondId = bond.Id,
                Title = Strings.Get("bond.due.title"),
                Lead = Strings.Format(
                    "bond.due.lead",
                    BondText.CardTitle(bond),
                    BondText.Money(owed.OwedCents)
                ),
                Cash =
                    owed.CashCents < 0
                        ? Strings.Format(
                            "bond.due.cashDebt",
                            BondText.WholeMoney(-owed.CashCents),
                            BondText.WholeMoney(owed.ShortCents)
                        )
                        : Strings.Format(
                            "bond.due.cash",
                            BondText.WholeMoney(owed.CashCents),
                            BondText.WholeMoney(owed.ShortCents)
                        ),
                Cover = Strings.Get("bond.due.cover"),
                CoverAllowed = cover.Allowed,
                Pay = Strings.Format("bond.due.pay", BondText.Money(owed.OwedCents)),
                PayHelp = Strings.Format("bond.due.payHelp", BondText.WholeMoney(owed.ShortCents)),
                CloseTip = Strings.Get("bond.due.close.tip"),
            };
            if (cover.Allowed)
            {
                BondTerms terms = cover.Terms(bond.Terms.FaceCents);
                view.CoverHelp = Strings.Format(
                    "bond.due.coverHelp",
                    BondText.WeeksText(cover.Term),
                    BondText.WholeMoney(terms.FaceCents),
                    BondPricing.RateText(cover.RateBasisPoints),
                    BondText.Money(Math.Max(0, lastCoupon)),
                    BondText.Money(BondText.CouponCents(terms))
                );
            }
            else
            {
                view.CoverHelp =
                    cover.Reason == BondPricing.ReasonNoIncome
                        ? Strings.Get("bond.due.coverNoIncome")
                        : Strings.Format(
                            "bond.due.coverRefused",
                            BondText.WholeMoney(bond.Terms.FaceCents),
                            BondLadder.At(exchangeLevel).LimitText
                        );
            }

            return view;
        }
    }
}
