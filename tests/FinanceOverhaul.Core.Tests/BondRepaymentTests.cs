using System.Collections.Generic; // List
using Xunit; // Assert, FactAttribute

namespace FinanceOverhaul.Core.Tests
{
    /// <summary>
    /// A bond at its end (docs/features/bonds.md, Repayment): which repayments the city cannot
    /// afford, holding them back, covering one with a new bond, the warnings ahead of the day and
    /// the dialog's words.
    /// </summary>
    public class BondRepaymentTests
    {
        // ₡500,000 at 4.76% for 52 weeks: ₡457.69 or ₡457.70 a week, ₡23,800 in all.
        private static BondBook Book(out IssuedBond bond, int issued = 1000)
        {
            var book = new BondBook();
            book.Issue(new BondTerms(50_000_000, 476, 52, 7), issued, out bond);
            return book;
        }

        [Fact]
        public void ARepaymentTheCityCanAffordIsNotHeld()
        {
            IssuedBond bond;
            BondBook book = Book(out bond);
            Assert.Empty(BondRepayment.Short(book, 1363, 0)); // not at its end yet
            Assert.Empty(BondRepayment.Short(book, 1364, 50_045_769));
            List<ShortRepayment> s = BondRepayment.Short(book, 1364, 50_045_768);
            Assert.Single(s);
            Assert.Equal(bond.Id, s[0].BondId);
            Assert.Equal(50_045_769, s[0].OwedCents);
            Assert.Equal(1, s[0].ShortCents);
        }

        [Fact]
        public void BondsAtTheirEndAreTakenInOrderAndShareTheCash()
        {
            IssuedBond first,
                second;
            BondBook book = Book(out first);
            book.Issue(new BondTerms(10_000_000, 300, 52, 7), 1000, out second);
            // Enough for the larger, earlier-numbered bond only: the second is short.
            List<ShortRepayment> s = BondRepayment.Short(book, 1364, 55_000_000);
            Assert.Single(s);
            Assert.Equal(second.Id, s[0].BondId);
            Assert.Equal(55_000_000 - 50_045_769, s[0].CashCents);
        }

        [Fact]
        public void AHeldBondKeepsItsLastPaymentOwed()
        {
            IssuedBond bond;
            BondBook book = Book(out bond);
            List<BondCash> paid = book.Due(1400, new List<int> { bond.Id });
            Assert.Equal(51, paid.Count); // every coupon but the last, and no face
            Assert.All(paid, c => Assert.Equal(BondCashKind.Coupon, c.Kind));
            Assert.Equal(51, bond.CouponsPaid);
            Assert.NotNull(book.Find(bond.Id));
            Assert.Empty(book.Due(1400, new List<int> { bond.Id })); // nothing more while held

            // Released, the rest is paid and the bond is gone.
            List<BondCash> rest = book.Due(1400);
            Assert.Equal(2, rest.Count);
            Assert.Equal(50_045_769, rest[0].Cents + rest[1].Cents);
            Assert.Null(book.Find(bond.Id));
        }

        [Fact]
        public void CoveringCostsTheCityOnlyTheLastCoupon()
        {
            IssuedBond bond;
            BondBook book = Book(out bond);
            bond.Name = "Hospital";
            book.Due(1364, new List<int> { bond.Id });
            IssuedBond cover;
            Assert.Null(
                book.Cover(bond.Id, new BondTerms(50_000_000, 500, 52, 7), 1300, out cover)
            );
            List<BondCash> cash = book.Cover(
                bond.Id,
                new BondTerms(50_000_000, 500, 52, 7),
                1364,
                out cover
            );
            long net = 0;
            foreach (BondCash c in cash)
            {
                net += c.Kind == BondCashKind.Proceeds ? c.Cents : -c.Cents;
            }

            Assert.Equal(BondCashKind.Proceeds, cash[0].Kind); // the money comes in first
            Assert.Equal(-45_769, net);
            Assert.Null(book.Find(bond.Id));
            Assert.Equal("Hospital", cover.Name);
            Assert.Equal(1364, cover.IssueDay);
            Assert.Equal(50_000_000, book.OutstandingFaceCents);
        }

        [Fact]
        public void ACoverIsPricedAsIfTheOldBondWereRepaid()
        {
            IssuedBond bond;
            Book(out bond);
            // The city owes exactly its limit (3 × ₡166,667 income is just over ₡500,000): a
            // second ₡500,000 on top would be refused, the cover is not.
            Assert.False(
                BondPricing.Offer(BondTerm.OneYear, 50_000_000, 50_000_000, 16_666_700).Allowed
            );
            BondOffer offer = BondRepayment.CoverOffer(
                bond,
                BondTerm.OneYear,
                50_000_000,
                16_666_700
            );
            Assert.True(offer.Allowed);
            Assert.Equal(BondTerm.OneYear, BondRepayment.CoverTerm(bond));
            // No income: nothing to lend against.
            Assert.False(BondRepayment.CoverOffer(bond, BondTerm.OneYear, 50_000_000, 0).Allowed);
        }

        [Fact]
        public void WarningsComeFourWeeksAndOneWeekAheadWhenTheCityIsShort()
        {
            IssuedBond bond;
            BondBook book = Book(out bond);
            Assert.Empty(BondRepayment.Warnings(book, 1364 - 28, 50_000_000)); // can pay
            Assert.Empty(BondRepayment.Warnings(book, 1364 - 27, 0)); // not the day
            List<RepaymentWarning> four = BondRepayment.Warnings(book, 1364 - 28, 12_000_000);
            Assert.Single(four);
            Assert.Equal(4, four[0].Weeks);
            Assert.Equal(
                "Bond #1 is repaid in 4 weeks: ₡500,000. The city has ₡120,000. #citybonds",
                NoticeText.BondDueSoon(four[0]).Text
            );
            List<RepaymentWarning> one = BondRepayment.Warnings(book, 1364 - 7, -500_000);
            Assert.Equal(
                "Bond #1 is repaid in 1 week: ₡500,000. The city has −₡5,000. #citybonds",
                NoticeText.BondDueSoon(one[0]).Text
            );
        }

        [Fact]
        public void TheDialogSaysWhatIsOwedAndWhatEachChoiceCosts()
        {
            IssuedBond bond;
            BondBook book = Book(out bond);
            ShortRepayment owed = BondRepayment.Short(book, 1364, 12_000_000)[0];
            BondOffer offer = BondRepayment.CoverOffer(
                bond,
                BondTerm.OneYear,
                50_000_000,
                100_000_000
            );
            BondDueView v = BondDueText.View(bond, owed, offer);
            Assert.Equal("A bond is due", v.Title);
            Assert.Equal("Bond #1 is repaid today: ₡500,457.69.", v.Lead);
            Assert.Equal(
                "The city has ₡120,000. Paying it in full leaves the city ₡380,457 in debt.",
                v.Cash
            );
            Assert.True(v.CoverAllowed);
            Assert.Equal(
                "A new bond for ₡500,000 over 52 Weeks at 3.75% repays this one. The city pays the last ₡457.69 of interest today, then ₡360.58 a week.",
                v.CoverHelp
            );
            Assert.Equal("Pay it in full (₡500,457.69)", v.Pay);

            owed.CashCents = -500_000;
            BondDueView refused = BondDueText.View(
                bond,
                owed,
                BondRepayment.CoverOffer(bond, BondTerm.OneYear, 50_000_000, 10_000)
            );
            Assert.False(refused.CoverAllowed);
            Assert.Equal(
                "The market will not lend the city another ₡500,000: it would owe more than 3× its annual income.",
                refused.CoverHelp
            );
            Assert.Equal(
                "The city is already ₡5,000 in debt. Paying this in full takes that to ₡505,457.",
                refused.Cash
            );
        }

        [Fact]
        public void MissedPaymentsLeaveAHeldRepaymentToItsOwnQuestion()
        {
            IssuedBond bond;
            BondBook book = Book(out bond);
            var hold = new List<int> { bond.Id };
            MissedPayments m = WelcomeBack.Missed(book, SeenCodec.None, 1500, hold);
            Assert.True(m.Late);
            Assert.Equal(51, m.Payments.Count);
            Assert.Equal(0, m.MaturedCents);
            WelcomeBack.Settle(book, 1500, false, hold); // start fresh: the coupons are skipped
            Assert.Equal(51, bond.CouponsPaid);
            Assert.NotNull(book.Find(bond.Id)); // the face is still owed
        }
    }
}
