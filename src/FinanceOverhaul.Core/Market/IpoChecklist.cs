using System; // Math

namespace FinanceOverhaul.Core
{
    /// <summary>
    /// The business of a kind closest to going public, as the Going public checklist shows it:
    /// one real building's numbers, so the ticks describe one place the player can look at.
    /// </summary>
    public struct ClosestBusiness
    {
        /// <summary>A business (or area, or factory) of the kind was read today.</summary>
        public bool Seen;

        /// <summary>How many of today's rules it meets (top level, problems, staffing, workers, land).</summary>
        public int Score;

        public int Workers;

        /// <summary>The workers its kind needs today (the larger employers' floor).</summary>
        public int WorkersFloor;
        public bool Staffed;
        public bool NoProblems;

        /// <summary>Land value high enough (always true where land value does not matter).</summary>
        public bool LandOk;

        /// <summary>An industry area or unique factory judged healthy today.</summary>
        public bool HealthyToday;

        /// <summary>Its healthy days so far (the candidate book's count).</summary>
        public int SteadyDays;
    }

    /// <summary>
    /// Picks each kind's closest business from the daily scan (design: Figma UI Map band 21,
    /// local-ipos.md "Going public checklist"). Cities-free.
    /// </summary>
    public static class IpoChecklist
    {
        /// <summary>A zoned business as the checklist reads it.</summary>
        public static ClosestBusiness FromBusiness(
            BusinessFacts facts,
            int steadyDays,
            IpoRules rules
        )
        {
            bool land =
                !BusinessKinds.LandValueMatters(facts.Kind)
                || facts.LandValue >= rules.LandValueFloor;
            bool workers = facts.Workers >= facts.WorkersFloor;
            return new ClosestBusiness
            {
                Seen = true,
                Score =
                    (facts.TopLevel ? 1 : 0)
                    + (facts.HasProblems ? 0 : 1)
                    + (facts.FullyStaffed ? 1 : 0)
                    + (workers ? 1 : 0)
                    + (land ? 1 : 0),
                Workers = Math.Max(0, facts.Workers),
                WorkersFloor = Math.Max(0, facts.WorkersFloor),
                Staffed = facts.FullyStaffed,
                NoProblems = !facts.HasProblems,
                LandOk = land,
                HealthyToday = CandidateBook.Healthy(facts, rules),
                SteadyDays = Math.Max(0, steadyDays),
            };
        }

        /// <summary>An industry area or unique factory as the checklist reads it.</summary>
        public static ClosestBusiness FromSite(bool healthy, int workers, int steadyDays)
        {
            return new ClosestBusiness
            {
                Seen = true,
                Score = healthy ? 1 : 0,
                Workers = Math.Max(0, workers),
                HealthyToday = healthy,
                Staffed = true,
                NoProblems = true,
                LandOk = true,
                SteadyDays = Math.Max(0, steadyDays),
            };
        }

        /// <summary>
        /// The closer of two: the one meeting more of today's rules, then the one with more
        /// healthy days, then the larger employer. One not seen loses to any seen.
        /// </summary>
        public static ClosestBusiness Closer(ClosestBusiness a, ClosestBusiness b)
        {
            if (!a.Seen)
            {
                return b;
            }

            if (!b.Seen)
            {
                return a;
            }

            if (a.Score != b.Score)
            {
                return a.Score > b.Score ? a : b;
            }

            if (a.SteadyDays != b.SteadyDays)
            {
                return a.SteadyDays > b.SteadyDays ? a : b;
            }

            return b.Workers > a.Workers ? b : a;
        }
    }
}
