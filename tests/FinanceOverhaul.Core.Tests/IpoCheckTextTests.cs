using System.Collections.Generic; // List
// FinanceOverhaul.Core: BoardView, BusinessFacts, BusinessKind, CheckItem, ClosestBusiness,
//   IpoCheckText, IpoChecklist, IpoRules, KindState, KindStatus
using FinanceOverhaul.Core;
using Xunit; // Assert, FactAttribute

namespace FinanceOverhaul.Core.Tests
{
    public class IpoCheckTextTests
    {
        private static readonly IpoRules Rules = new IpoRules();

        private static BusinessFacts Office(
            int workers = 62,
            bool staffed = true,
            bool problems = false,
            int land = 60,
            bool top = true
        )
        {
            return new BusinessFacts
            {
                Kind = BusinessKind.Office,
                TopLevel = top,
                Workers = workers,
                WorkersFloor = 45,
                FullyStaffed = staffed,
                HasProblems = problems,
                LandValue = land,
            };
        }

        private static KindStatus Status(BusinessKind kind, ClosestBusiness closest)
        {
            return new KindStatus
            {
                Kind = kind,
                State = KindState.Waiting,
                Squares = 1302,
                TopLevelBuildings = 12,
                Closest = closest,
            };
        }

        private static string Texts(List<CheckItem> items)
        {
            var parts = new List<string>();
            foreach (CheckItem i in items)
            {
                parts.Add((i.Met ? "+ " : "- ") + i.Text);
            }

            return string.Join(" | ", parts.ToArray());
        }

        [Fact]
        public void AnOfficeCardListsEveryRuleFromItsClosestBusiness()
        {
            ClosestBusiness b = IpoChecklist.FromBusiness(Office(), 210, Rules);
            Assert.Equal(
                "+ 200 squares built (1,302) | + At the top level (12 buildings) | "
                    + "+ At least 45 workers (best: 62) | + Fully staffed, no problem icons | "
                    + "+ Good land value | - Steady for a year: 210 / 329 days",
                Texts(IpoCheckText.Items(Status(BusinessKind.Office, b), Rules))
            );
        }

        [Fact]
        public void IndustryHasNoLandValueRule_AndNoBusinessTicksNothingOfItsOwn()
        {
            var status = new KindStatus { Kind = BusinessKind.Industry, Squares = 40 };
            Assert.Equal(
                "- 200 squares built (40) | - At the top level (0 buildings) | "
                    + "- At least 45 workers (best: 0) | - Fully staffed, no problem icons | "
                    + "- Steady for a year: 0 / 329 days",
                Texts(IpoCheckText.Items(status, Rules))
            );
        }

        [Fact]
        public void UniqueFactoriesHaveTheirOwnRules()
        {
            var status = new KindStatus
            {
                Kind = BusinessKind.UniqueFactory,
                ExtraSlots = 3,
                Site = IpoChecklist.FromSite(true, 52, 120),
            };
            Assert.Equal(
                "+ A unique factory (3 built) | + Running well and profitable today | "
                    + "+ At least 45 workers (best: 52) | - Steady for a year: 120 / 329 days",
                Texts(IpoCheckText.Items(status, Rules))
            );
        }

        [Fact]
        public void AnAreaOfTheKindCountsTowardsSteadyDays()
        {
            KindStatus status = Status(
                BusinessKind.Farming,
                IpoChecklist.FromBusiness(Office(), 10, Rules)
            );
            status.Site = IpoChecklist.FromSite(true, 80, 400);
            List<CheckItem> items = IpoCheckText.Items(status, Rules);
            Assert.Equal("Steady for a year: 329 / 329 days", items[items.Count - 1].Text);
            Assert.True(items[items.Count - 1].Met);
        }

        [Fact]
        public void AHealthyIndustryAreaLeadsAFarmingCardOverASmallPlot()
        {
            var plot = new BusinessFacts
            {
                Kind = BusinessKind.Farming,
                TopLevel = true,
                Workers = 5,
                WorkersFloor = 50,
                FullyStaffed = true,
                LandValue = 0,
            };
            KindStatus status = Status(
                BusinessKind.Farming,
                IpoChecklist.FromBusiness(plot, 0, Rules)
            );
            status.Site = IpoChecklist.FromSite(true, 120, 329);
            List<CheckItem> items = IpoCheckText.Items(status, Rules);
            Assert.Equal("At least 45 workers (best: 120)", items[2].Text);
            Assert.True(items[2].Met && items[3].Met && items[4].Met);

            // Offices have no areas: the zoned business always reads.
            status.Kind = BusinessKind.Office;
            Assert.Equal(5, IpoCheckText.Leading(status, Rules).Workers);
        }

        [Fact]
        public void TheClosestBusinessMeetsTheMostRulesThenHasTheMostDays()
        {
            ClosestBusiness small = IpoChecklist.FromBusiness(Office(workers: 20), 300, Rules);
            ClosestBusiness big = IpoChecklist.FromBusiness(Office(), 5, Rules);
            ClosestBusiness older = IpoChecklist.FromBusiness(Office(), 50, Rules);
            Assert.Equal(5, big.Score);
            Assert.Equal(4, small.Score);
            Assert.Equal(5, IpoChecklist.Closer(small, big).Score);
            Assert.Equal(50, IpoChecklist.Closer(big, older).SteadyDays);
            Assert.Equal(5, IpoChecklist.Closer(new ClosestBusiness(), big).SteadyDays);
        }

        [Fact]
        public void AFoldedCardSaysHowManyAreMetAndWhatIsNext()
        {
            var items = new List<CheckItem>
            {
                new CheckItem { Met = true, Text = "200 squares built (4,410)" },
                new CheckItem { Met = false, Text = "At least 45 workers (best: 28)" },
                new CheckItem { Met = false, Text = "Good land value" },
            };
            Assert.Equal(
                "1 of 3 met · next: At least 45 workers (best: 28)",
                IpoCheckText.Summary(items, "ignored")
            );
            items[1] = new CheckItem { Met = true, Text = "x" };
            items[2] = new CheckItem { Met = true, Text = "y" };
            Assert.Equal(
                "All 3 met · A listing is likely within one to two years.",
                IpoCheckText.Summary(items, "A listing is likely within one to two years.")
            );
            Assert.Equal("All 3 met", IpoCheckText.Summary(items, ""));
        }

        [Fact]
        public void TheListingNoteStaysOnlyWhenAListingCanHappenOrWaitsOnTheCity()
        {
            var board = new BoardView
            {
                Listed = 1,
                Cap = 6,
                PacingAllows = true,
            };
            var status = new KindStatus { Kind = BusinessKind.Office, State = KindState.Waiting };
            Assert.Equal("", IpoCheckText.ListingNote(status, board, "01/01/2100", Rules));
            status.State = KindState.Open;
            Assert.Equal(
                "A listing is likely within one to two years.",
                IpoCheckText.ListingNote(status, board, "01/01/2100", Rules)
            );
            status.State = KindState.Waiting;
            board.ExchangeAllows = false;
            board.ExchangeNeeded = 2;
            Assert.Equal(
                "Needs the Stock Exchange at level 2.",
                IpoCheckText.ListingNote(status, board, "01/01/2100", Rules)
            );
        }

        [Fact]
        public void TheCityRulesAreTickedUnderTheCards()
        {
            var board = new BoardView
            {
                Listed = 7,
                Cap = 12,
                Tiles = 9,
                PacingAllows = true,
                ExchangeNeeded = 2,
                IposThisYear = 0,
            };
            Assert.Equal(
                "+ Stock Exchange at level 2 | + IPOs this year: 0 of 2 | + Local board: 7 of 12 listed",
                Texts(IpoCheckText.BoardItems(board, Rules))
            );
            Assert.Equal("2 listings per map tile (9 owned)", IpoCheckText.PerTile(board, Rules));
            board.Listed = 12;
            board.PacingAllows = false;
            board.IposThisYear = 2;
            Assert.Equal(
                "+ Stock Exchange at level 2 | - IPOs this year: 2 of 2 | - Local board: 12 of 12 listed",
                Texts(IpoCheckText.BoardItems(board, Rules))
            );
        }
    }
}
