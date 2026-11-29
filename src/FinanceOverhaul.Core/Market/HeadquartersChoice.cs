using System.Collections.Generic; // IEnumerable, KeyValuePair, List

namespace FinanceOverhaul.Core
{
    /// <summary>
    /// The buildings the lost headquarters dialog offers (Figma UI Map band 22 A): any business
    /// of the company's kind, whatever its size or age, that is not already a company's
    /// headquarters nor picked for the coming IPO, best first (highest yearly earnings).
    /// Cities-free: the host finds the standing businesses of the kind and their earnings.
    /// </summary>
    public static class HeadquartersChoice
    {
        /// <summary>How many the dialog lists.</summary>
        public const int Shown = 5;

        public static List<BuildingKey> Rank(
            IEnumerable<KeyValuePair<BuildingKey, long>> businesses,
            CompanyRegistry registry,
            int max = Shown
        )
        {
            var open = new List<KeyValuePair<BuildingKey, long>>();
            foreach (KeyValuePair<BuildingKey, long> b in businesses)
            {
                if (
                    registry.IsHome(b.Key)
                    || (registry.IpoScheduled && registry.IpoBusiness.Equals(b.Key))
                )
                {
                    continue;
                }

                open.Add(b);
            }

            // Highest earnings first; equal earnings keep the order they came in.
            var order = new List<int>();
            for (int i = 0; i < open.Count; i++)
            {
                order.Add(i);
            }

            order.Sort(
                (x, y) =>
                {
                    int byEarnings = open[y].Value.CompareTo(open[x].Value);
                    return byEarnings != 0 ? byEarnings : x.CompareTo(y);
                }
            );
            var ranked = new List<BuildingKey>();
            for (int i = 0; i < order.Count && ranked.Count < max; i++)
            {
                ranked.Add(open[order[i]].Key);
            }

            return ranked;
        }
    }
}
