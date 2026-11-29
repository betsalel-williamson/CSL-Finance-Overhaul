using System.Collections.Generic; // KeyValuePair, List
// FinanceOverhaul.Core: BuildingKey, BusinessKind, BusinessSite, CompanyRegistry,
//   HeadquartersChoice, HeadquartersText, HomeLoss, IpoRules, LocalCompany
using FinanceOverhaul.Core;
using Xunit; // Assert, FactAttribute

namespace FinanceOverhaul.Core.Tests
{
    public class HeadquartersChoiceTests
    {
        private static KeyValuePair<BuildingKey, long> B(ushort id, long earnings)
        {
            return new KeyValuePair<BuildingKey, long>(new BuildingKey(id, id), earnings);
        }

        [Fact]
        public void BestEarnersFirst_NoHeadquartersNorTheComingIpo_AtMostFive()
        {
            var registry = new CompanyRegistry();
            registry.Companies.Add(new LocalCompany { Id = 1, Home = new BuildingKey(2, 2) });
            registry.IpoScheduled = true;
            registry.IpoBusiness = new BuildingKey(3, 3);
            var all = new List<KeyValuePair<BuildingKey, long>>
            {
                B(1, 10),
                B(2, 99), // a company's headquarters
                B(3, 98), // picked for the coming IPO
                B(4, 50),
                B(5, 50), // a tie keeps the order it came in
                B(6, 70),
                B(7, 5),
                B(8, 1),
            };

            List<BuildingKey> ranked = HeadquartersChoice.Rank(all, registry);
            Assert.Equal(5, ranked.Count);
            Assert.Equal(new[] { 6, 4, 5, 1, 7 }, ranked.ConvertAll(k => (int)k.Id).ToArray());
        }

        [Fact]
        public void NothingToOffer()
        {
            Assert.Empty(
                HeadquartersChoice.Rank(
                    new List<KeyValuePair<BuildingKey, long>>(),
                    new CompanyRegistry()
                )
            );
        }

        [Fact]
        public void TheDialogSaysWhoWhatAndWhere()
        {
            var office = new LocalCompany
            {
                Name = "Goldwoman Investments",
                Kind = BusinessKind.Office,
            };
            Assert.Equal(
                "Goldwoman Investments lost its headquarters",
                HeadquartersText.Headline(office)
            );
            Assert.Equal(
                "GWI · Office · the city holds 320 shares",
                HeadquartersText.Subtitle(office, "GWI", 320)
            );
            Assert.Equal("GWI · Office", HeadquartersText.Subtitle(office, "GWI", 0));
            Assert.Equal(
                "Burned down · 14 Elm Street, Riverside",
                HeadquartersText.What(HomeLoss.BurnedDown, "14 Elm Street, Riverside")
            );
            Assert.Equal("Demolished", HeadquartersText.What(HomeLoss.Demolished, null));
            Assert.Equal(
                "Maple Avenue, Downtown · earns ₡182,000 a year · 64 workers",
                HeadquartersText.Candidate("Maple Avenue, Downtown", 18_200_000, 64)
            );
            Assert.Equal("earns ₡5 a year · 1 worker", HeadquartersText.Candidate("", 500, 1));
            Assert.Equal("Close it at ₡412 a share", HeadquartersText.CloseAt(41_200));
            var area = new LocalCompany
            {
                Name = "Park Oil Group",
                Kind = BusinessKind.Oil,
                Site = BusinessSite.Area,
            };
            Assert.StartsWith(
                "An industry area has no other building",
                HeadquartersText.Waits(area, new IpoRules())
            );
            Assert.Contains("90 days", HeadquartersText.Waits(area, new IpoRules()));
        }
    }
}
