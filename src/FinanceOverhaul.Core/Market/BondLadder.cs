using System.Collections.Generic; // List
using System.Globalization; // CultureInfo

namespace FinanceOverhaul.Core
{
    /// <summary>What the market lets a city sell at one step of the ladder.</summary>
    public struct BondStep
    {
        /// <summary>The Stock Exchange level that opens this step (0: no Stock Exchange).</summary>
        public int Level;

        /// <summary>The debt limit in halves of the annual income (1 = 0.5×, 6 = 3×).</summary>
        public int LimitHalves;

        /// <summary>The longest term sold.</summary>
        public BondTerm Longest;

        /// <summary>The limit as the player reads it: "0.5", "1", "2", "3".</summary>
        public string LimitText
        {
            get
            {
                return LimitHalves % 2 == 0
                    ? (LimitHalves / 2).ToString(CultureInfo.InvariantCulture)
                    : (LimitHalves / 2m).ToString("0.0", CultureInfo.InvariantCulture);
            }
        }
    }

    /// <summary>
    /// The bond ladder (docs/features/bonds.md, Ladder): longer bonds and a higher debt limit as
    /// the city's Stock Exchange grows. A city without one sells 52-week bonds up to half its
    /// annual income; a Stock Exchange (level 1) adds 104 weeks and 1×; level 3 adds 260 weeks
    /// and 2×; level 5 adds 520 weeks and 3×. Only new sales are limited: a bond already sold
    /// keeps its terms, and covering a bond that falls due is open at every step.
    /// </summary>
    public static class BondLadder
    {
        /// <summary>The Stock Exchange's top level: every term and the full limit.</summary>
        public const int TopLevel = 5;

        private static readonly BondStep[] Steps =
        {
            new BondStep
            {
                Level = 0,
                LimitHalves = 1,
                Longest = BondTerm.OneYear,
            },
            new BondStep
            {
                Level = 1,
                LimitHalves = 2,
                Longest = BondTerm.TwoYears,
            },
            new BondStep
            {
                Level = 3,
                LimitHalves = 4,
                Longest = BondTerm.FiveYears,
            },
            new BondStep
            {
                Level = 5,
                LimitHalves = 6,
                Longest = BondTerm.TenYears,
            },
        };

        /// <summary>Every term the mod sells, shortest first.</summary>
        public static readonly BondTerm[] AllTerms =
        {
            BondTerm.OneYear,
            BondTerm.TwoYears,
            BondTerm.FiveYears,
            BondTerm.TenYears,
        };

        /// <summary>The step a city is on with a Stock Exchange at this level (0: none).</summary>
        public static BondStep At(int exchangeLevel)
        {
            BondStep step = Steps[0];
            foreach (BondStep s in Steps)
            {
                if (exchangeLevel >= s.Level)
                {
                    step = s;
                }
            }

            return step;
        }

        /// <summary>The step after this level's, or null at the top.</summary>
        public static BondStep? Next(int exchangeLevel)
        {
            foreach (BondStep s in Steps)
            {
                if (s.Level > exchangeLevel)
                {
                    return s;
                }
            }

            return null;
        }

        /// <summary>The Stock Exchange level that opens this term (0: sold from the start).</summary>
        public static int UnlockLevel(BondTerm term)
        {
            foreach (BondStep s in Steps)
            {
                if ((int)term <= (int)s.Longest)
                {
                    return s.Level;
                }
            }

            return int.MaxValue;
        }

        public static bool Sells(int exchangeLevel, BondTerm term)
        {
            return BondPricing.BaseRate(term) >= 0 && UnlockLevel(term) <= exchangeLevel;
        }

        /// <summary>The terms sold at this level, shortest first.</summary>
        public static List<BondTerm> Terms(int exchangeLevel)
        {
            var terms = new List<BondTerm>();
            foreach (BondTerm t in AllTerms)
            {
                if (Sells(exchangeLevel, t))
                {
                    terms.Add(t);
                }
            }

            return terms;
        }
    }
}
