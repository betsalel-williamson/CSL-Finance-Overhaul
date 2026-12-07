using Xunit; // Assert, FactAttribute

namespace FinanceOverhaul.Core.Tests
{
    /// <summary>
    /// The bond ladder: the terms sold and the debt limit by Stock Exchange level, and that
    /// pricing, the amount hint and the cover of a bond that falls due all follow it.
    /// </summary>
    public class BondLadderTests
    {
        private const long Income = 100_000_000; // ₡1,000,000 a year

        [Fact]
        public void StepsByStockExchangeLevel()
        {
            Assert.Equal(new[] { BondTerm.OneYear }, BondLadder.Terms(0).ToArray());
            Assert.Equal("0.5", BondLadder.At(0).LimitText);
            Assert.Equal(
                new[] { BondTerm.OneYear, BondTerm.TwoYears },
                BondLadder.Terms(1).ToArray()
            );
            Assert.Equal("1", BondLadder.At(2).LimitText); // level 2 is still the level 1 step
            Assert.Equal(3, BondLadder.Terms(3).Count);
            Assert.Equal("2", BondLadder.At(4).LimitText);
            Assert.Equal(BondLadder.AllTerms, BondLadder.Terms(5).ToArray());
            Assert.Equal("3", BondLadder.At(5).LimitText);
            Assert.Equal(0, BondLadder.UnlockLevel(BondTerm.OneYear));
            Assert.Equal(1, BondLadder.UnlockLevel(BondTerm.TwoYears));
            Assert.Equal(3, BondLadder.UnlockLevel(BondTerm.FiveYears));
            Assert.Equal(5, BondLadder.UnlockLevel(BondTerm.TenYears));
            Assert.Null(BondLadder.Next(5));
            Assert.Equal(3, BondLadder.Next(1).Value.Level);
        }

        [Fact]
        public void TheLimitAndTheTermsBindNewSales()
        {
            // No Stock Exchange: half the income, one year only.
            Assert.True(BondPricing.Offer(BondTerm.OneYear, 0, Income / 2, Income, 0).Allowed);
            BondOffer over = BondPricing.Offer(BondTerm.OneYear, 0, Income / 2 + 100, Income, 0);
            Assert.False(over.Allowed);
            Assert.Equal(BondPricing.ReasonDebtCap, over.Reason);
            BondOffer locked = BondPricing.Offer(BondTerm.TwoYears, 0, 100_000, Income, 0);
            Assert.Equal(BondPricing.ReasonTermLocked, locked.Reason);
            Assert.Equal(Income / 2, BondText.MaxRaiseCents(0, Income, 0));

            // Each step doubles what the last allowed, up to today's 3×.
            Assert.True(BondPricing.Offer(BondTerm.TwoYears, 0, Income, Income, 1).Allowed);
            Assert.False(BondPricing.Offer(BondTerm.TwoYears, 0, Income + 100, Income, 2).Allowed);
            Assert.True(BondPricing.Offer(BondTerm.FiveYears, 0, 2 * Income, Income, 3).Allowed);
            Assert.False(BondPricing.Offer(BondTerm.TenYears, 0, Income, Income, 4).Allowed);
            Assert.True(BondPricing.Offer(BondTerm.TenYears, 0, 3 * Income, Income, 5).Allowed);
            Assert.Equal(3 * Income, BondText.MaxRaiseCents(0, Income, 5));

            // The same rate at every step: the ladder limits, it does not reprice.
            Assert.Equal(
                BondPricing.Offer(BondTerm.OneYear, 0, Income / 4, Income, 0).RateBasisPoints,
                BondPricing.Offer(BondTerm.OneYear, 0, Income / 4, Income, 5).RateBasisPoints
            );
        }

        [Fact]
        public void TheTenYearBond()
        {
            BondOffer offer = BondPricing.Offer(BondTerm.TenYears, 0, 50_000_000, Income * 100);
            Assert.Equal(551, offer.RateBasisPoints); // 5.50% + 0.01% for the debt
            BondTerms t = offer.Terms(50_000_000);
            Assert.Equal(520, t.Periods);
            Assert.Equal("520 Weeks", BondText.WeeksText(BondTerm.TenYears));
            Assert.Equal(27_550_000, BondMath.TotalInterest(t)); // ten years of 5.51%
            // It survives the save format.
            var book = new BondBook();
            IssuedBond b;
            book.Issue(t, 1000, out b);
            Assert.Equal(
                520,
                BondBookCodec.Parse(BondBookCodec.Format(book)).Bonds[0].Terms.Periods
            );
        }

        [Fact]
        public void TheWordsNameTheStepAndTheNext()
        {
            Assert.Equal(
                "Up to ₡500,000 before the city owes 0.5× its annual income (₡1,000,000). Next: a Stock Exchange (1× income, 104 Weeks).",
                BondText.RoomHint(50_000_000, Income, 0)
            );
            Assert.Equal(
                "Up to ₡1,000,000 before the city owes 1× its annual income (₡1,000,000). Next: Stock Exchange level 3 (2× income, 260 Weeks).",
                BondText.RoomHint(Income, Income, 2)
            );
            Assert.Equal(
                "Up to ₡3,000,000 before the city owes 3× its annual income (₡1,000,000).",
                BondText.RoomHint(3 * Income, Income, 5)
            );
            Assert.Equal("Needs a Stock Exchange.", BondText.TermLockedTip(BondTerm.TwoYears));
            Assert.Equal(
                "Needs a Stock Exchange at level 5.",
                BondText.TermLockedTip(BondTerm.TenYears)
            );
            Assert.Equal(
                "the city would owe more than 0.5× its annual income",
                BondText.ReasonText(BondPricing.ReasonDebtCap, 0)
            );
        }

        [Fact]
        public void ACoverIsOpenAtEveryStepUnderItsLimit()
        {
            // A 260-week ₡400,000 bond sold at a higher level falls due in a city with no Stock
            // Exchange now: the cover is the longest term still sold, and fits under 0.5×.
            var book = new BondBook();
            IssuedBond old;
            book.Issue(new BondTerms(40_000_000, 450, 260, 7), 1000, out old);
            Assert.Equal(BondTerm.OneYear, BondRepayment.CoverTerm(old, 0));
            Assert.Equal(BondTerm.FiveYears, BondRepayment.CoverTerm(old, 5));
            Assert.True(
                BondRepayment.CoverOffer(old, BondTerm.OneYear, 40_000_000, Income, 0).Allowed
            );
            // Over the step's limit there is no cover.
            Assert.False(
                BondRepayment.CoverOffer(old, BondTerm.OneYear, 40_000_000, Income / 2, 0).Allowed
            );
        }

        [Fact]
        public void ASkippedBondPaysNothingUntilItIsNoLongerSkipped()
        {
            // Game UI tests freeze the player's bonds: no payment and no question while one runs.
            var book = new BondBook();
            IssuedBond mine,
                other;
            book.Issue(new BondTerms(100_000, 300, 52, 7), 1000, out mine);
            book.Issue(new BondTerms(100_000, 300, 52, 7), 1000, out other);
            int end = mine.FinalDay;
            var skip = new[] { mine.Id };
            var paid = book.Due(end, null, skip);
            Assert.All(paid, c => Assert.Equal(other.Id, c.BondId));
            Assert.Equal(0, book.Find(mine.Id).CouponsPaid);
            Assert.Empty(BondRepayment.Short(book, end, 0, skip));
            Assert.Single(BondRepayment.Short(book, end, 0));
            // Released: everything it owed is paid at once.
            Assert.Equal(53, book.Due(end).Count); // 52 coupons and the face
            Assert.Empty(book.Bonds);
        }
    }
}
