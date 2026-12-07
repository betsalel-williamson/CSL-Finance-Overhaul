using System; // Math
using System.Collections.Generic; // ICollection, List

namespace FinanceOverhaul.Core
{
    /// <summary>A bond whose repayment the city cannot afford today.</summary>
    public struct ShortRepayment
    {
        public int BondId;

        /// <summary>The face plus the last coupon.</summary>
        public long OwedCents;

        /// <summary>The city's cash when this bond's turn comes.</summary>
        public long CashCents;

        /// <summary>What paying it in full leaves the city owing (positive).</summary>
        public long ShortCents
        {
            get { return Math.Max(0, OwedCents - CashCents); }
        }
    }

    /// <summary>A bond that is repaid soon and that the city could not repay today.</summary>
    public struct RepaymentWarning
    {
        public int BondId;
        public int Weeks;
        public long FaceCents;
        public long CashCents;
    }

    /// <summary>
    /// What happens when a bond reaches its end (docs/features/bonds.md, Repayment). A repayment
    /// the city can afford is simply paid. One it cannot afford is held and the player is asked:
    /// pay it anyway, or sell a new bond of the same amount to cover it. Ahead of that, a bond
    /// the city could not repay today is warned about four weeks and one week before its end.
    /// </summary>
    public static class BondRepayment
    {
        /// <summary>Warnings go out this many weeks before the repayment day.</summary>
        public static readonly int[] WarningWeeks = { 4, 1 };

        /// <summary>
        /// The bonds at their end today whose last payment (face plus last coupon) is more than
        /// the cash left, taking them in order of their repayment day: an earlier bond the city
        /// can afford is paid first and its cost is no longer there for the next.
        /// </summary>
        public static List<ShortRepayment> Short(BondBook book, int today, long cashCents)
        {
            return Short(book, today, cashCents, null);
        }

        /// <summary>
        /// As <see cref="Short(BondBook, int, long)"/>, leaving out the bonds in
        /// <paramref name="skip"/>: they are not paid today, so they neither take cash nor ask.
        /// </summary>
        public static List<ShortRepayment> Short(
            BondBook book,
            int today,
            long cashCents,
            ICollection<int> skip
        )
        {
            var result = new List<ShortRepayment>();
            if (book == null)
            {
                return result;
            }

            var ending = new List<IssuedBond>();
            foreach (IssuedBond b in book.Bonds)
            {
                if (b.FinalDay <= today && (skip == null || !skip.Contains(b.Id)))
                {
                    ending.Add(b);
                }
            }

            ending.Sort(
                (x, y) =>
                    x.FinalDay != y.FinalDay
                        ? x.FinalDay.CompareTo(y.FinalDay)
                        : x.Id.CompareTo(y.Id)
            );
            long cash = cashCents;
            foreach (IssuedBond b in ending)
            {
                long owed = FinalPaymentCents(b);
                if (cash < owed)
                {
                    result.Add(
                        new ShortRepayment
                        {
                            BondId = b.Id,
                            OwedCents = owed,
                            CashCents = cash,
                        }
                    );
                }
                else
                {
                    cash -= owed;
                }
            }

            return result;
        }

        /// <summary>The face plus the last coupon: what the bond's last day costs.</summary>
        public static long FinalPaymentCents(IssuedBond b)
        {
            BondPayment[] schedule = BondMath.Schedule(b.Terms);
            return schedule[schedule.Length - 1].Total;
        }

        /// <summary>
        /// The bonds exactly four weeks or one week from their repayment day whose face is more
        /// than the city's cash today. Empty on any other day, so each warning is given once.
        /// </summary>
        public static List<RepaymentWarning> Warnings(BondBook book, int today, long cashCents)
        {
            var result = new List<RepaymentWarning>();
            if (book == null)
            {
                return result;
            }

            foreach (IssuedBond b in book.Bonds)
            {
                foreach (int weeks in WarningWeeks)
                {
                    if (
                        b.FinalDay - today == weeks * BondMath.WeekDays
                        && cashCents < b.Terms.FaceCents
                    )
                    {
                        result.Add(
                            new RepaymentWarning
                            {
                                BondId = b.Id,
                                Weeks = weeks,
                                FaceCents = b.Terms.FaceCents,
                                CashCents = cashCents,
                            }
                        );
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// The market's offer for a bond that covers <paramref name="old"/>: the same amount for
        /// the same number of weeks, priced as if the old bond were already repaid (it is, the
        /// same day), so a city within its debt limit can always cover what it owes.
        /// </summary>
        public static BondOffer CoverOffer(
            IssuedBond old,
            BondTerm term,
            long debtCents,
            long annualIncomeCents,
            int exchangeLevel = BondLadder.TopLevel
        )
        {
            long debtWithout = Math.Max(0, debtCents - old.Terms.FaceCents);
            return BondPricing.Offer(
                term,
                debtWithout,
                old.Terms.FaceCents,
                annualIncomeCents,
                exchangeLevel
            );
        }

        /// <summary>
        /// The term a cover bond gets: the old bond's own length, to the nearest term the city
        /// can sell that is no longer (the shortest, sold at every step, if none is).
        /// </summary>
        public static BondTerm CoverTerm(IssuedBond old, int exchangeLevel = BondLadder.TopLevel)
        {
            int weeks = old.Terms.TermDays / BondMath.WeekDays;
            BondTerm best = BondTerm.OneYear;
            foreach (BondTerm t in BondLadder.Terms(exchangeLevel))
            {
                if (BondPricing.Periods(t) <= weeks)
                {
                    best = t;
                }
            }

            return best;
        }
    }
}
