using System; // IEquatable, Math
using System.Collections.Generic; // Dictionary, HashSet, IEnumerable, IList, KeyValuePair, List

namespace FinanceOverhaul.Core
{
    /// <summary>
    /// The tuning values of Local IPOs (Options, while the feel is tuned). Defaults are the
    /// design's: a kind of business unlocks at 200 squares, earns listing slots as it grows, an
    /// open slot fills in about a year and a half, and at most two companies list in a year.
    /// </summary>
    public sealed class IpoRules
    {
        public const int DaysPerYear = 365;

        /// <summary>Squares of a kind of business the city needs before that kind can list (its first slot).</summary>
        public int GateSquares = 200;

        /// <summary>
        /// Top-level buildings of a kind at which its second slot comes; every doubling after
        /// that adds another (10 → 20, 40, 80…), so slots grow slowly in a city of any size.
        /// </summary>
        public int SlotDoublingBase = 10;

        /// <summary>Days an open slot waits for its IPO on average (548 = a year and a half).</summary>
        public int SlotFillDays = 548;

        /// <summary>Most IPOs in any 365 days, so a large city is not flooded.</summary>
        public int MaxIposPerYear = 2;

        /// <summary>Local listings the board holds for each map tile the city owns (up to <see cref="ListingCap"/>).</summary>
        public int ListingsPerTile = 2;

        /// <summary>The full period of healthy days a business can have to its name (a year).</summary>
        public int HealthyDays = 365;

        /// <summary>
        /// People a zoned farming, forestry, oil or ore business must have working in it
        /// before it can go public, whatever its neighbours have. A zoned plot of specialised
        /// industry is a shed with a handful of workers; a company on the Stock Exchange is a
        /// large operation. (The industry areas and unique factories are the natural companies
        /// of these kinds.)
        /// </summary>
        public int SpecialisedMinWorkers = 50;

        /// <summary>
        /// People any business, area or factory must have working in it today before it can go public,
        /// whatever its kind and whatever its neighbours have: a corner shop is never a listed
        /// company, even in a city where it is among the larger of its kind. Workers, not job
        /// slots: a half-empty building is not a large employer. Industry areas (all their
        /// buildings) and unique factories need as many.
        /// </summary>
        public int MinWorkers = 45;

        /// <summary>
        /// The draw picks from only this many candidates of a kind: the ones with the most
        /// workers today (ties: the older building). The largest businesses of the city go
        /// public, not whichever qualifying shop the dice land on.
        /// </summary>
        public int ShortlistSize = 10;

        /// <summary>
        /// How much a candidate's workers weigh in the draw, in percent: 100, its chance is in
        /// proportion to its workers (a 200-worker store twice as likely as a 100-worker one);
        /// 0, every shortlisted candidate is as likely as any other.
        /// </summary>
        public int SizeWeightPercent = 100;

        /// <summary>
        /// Healthy days a business loses for a day it is not healthy (staffing swings from day
        /// to day; a single bad day must not cost a whole year). At 4, a business that is
        /// healthy four days out of five holds its count; one that is healthy less often
        /// loses ground and never qualifies.
        /// </summary>
        public int BadDayCost = 4;

        /// <summary>
        /// A business is a candidate with this share of <see cref="HealthyDays"/> to its name:
        /// steady, not perfect. The count stops at the full period, so at 90 a business at the
        /// top can have about nine bad days in a row before it drops out.
        /// </summary>
        public int SteadyPercent = 90;

        /// <summary>
        /// A business must be among the larger employers of its kind in this city: in the top
        /// this-many percent by workers today (33 = the top third). Relative, so it holds in any city and
        /// for kinds whose buildings are all small (farming, oil).
        /// </summary>
        public int TopEmployersPercent = 33;

        /// <summary>
        /// Land value at a commercial or office building must be at least this: 41, the game's
        /// own threshold for a level-3 building. Not asked of industry, which lowers land value.
        /// </summary>
        public int LandValueFloor = 41;

        /// <summary>A business counts as fully staffed with at most this percent of its jobs unfilled.</summary>
        public int MaxVacancyPercent = 10;

        /// <summary>Most local companies listed at once.</summary>
        public int ListingCap = 12;

        /// <summary>
        /// How often the dice are rolled, in days: once a period it is decided whether an IPO
        /// (and, separately, a buy-out) happens in the coming period. 30 is once a month.
        /// </summary>
        public int DrawEveryDays = 30;

        /// <summary>Company value = annual earnings × this multiple.</summary>
        public int PriceToEarnings = 20;

        /// <summary>
        /// The most of a local company the city may hold, in percent: a passive public investor,
        /// like a sovereign fund's 10% limit. The game's full holding is this stake.
        /// </summary>
        public int CityStakePercent = 10;

        /// <summary>The first-day jump on average, in percent.</summary>
        public int PopAveragePercent = 15;

        /// <summary>How varied the first-day jump is (its standard deviation), in percent.</summary>
        public int PopSpreadPercent = 25;

        /// <summary>
        /// How much a listed company's price swings from one day to the next (the standard
        /// deviation of its daily move), in percent. With the pull below, a price stays within
        /// about 15% of what the business is worth most of the time: the size of the random
        /// variance the game gives its own stocks.
        /// </summary>
        public int DailySwingPercent = 2;

        /// <summary>
        /// A new listing swings more: on its first trading day its daily swing is this share of
        /// <see cref="DailySwingPercent"/> (200: twice as much), settling evenly to the normal
        /// swing over its first year of trading, like real new listings (decided 2026-11-25).
        /// </summary>
        public int NewListingVolatilityPercent = 200;

        /// <summary>
        /// How much of the gap to what the business is worth today (its earnings, priced as on
        /// the day it listed) a price closes each day, in percent. The game's own stocks
        /// follow a city figure; a local company follows its business.
        /// </summary>
        public int FairPullPercent = 1;

        /// <summary>The most a price moves in one day, up or down, in percent.</summary>
        public int MaxDailyMovePercent = 15;

        /// <summary>A listed company's chance of being bought out in a year, in percent.</summary>
        public int BuyoutPercentPerYear = 4;

        /// <summary>No buy-out until a company has been listed this many days.</summary>
        public int BuyoutMinDaysListed = 365;

        /// <summary>What a buyer pays above the price on average, in percent.</summary>
        public int BuyoutPremiumAveragePercent = 40;

        /// <summary>How varied that premium is (its standard deviation), in percent.</summary>
        public int BuyoutPremiumSpreadPercent = 15;

        /// <summary>
        /// Days a company that lost its headquarters, with nowhere to move, stays listed before
        /// it closes (the "Grace period after losing a home" option).
        /// </summary>
        public int HomeGraceDays = 90;

        /// <summary>How much such a company's price falls each day of that grace period, in percent.</summary>
        public int HomelessFallPercent = 2;

        /// <summary>
        /// The Stock Exchange level (the game's 1 to 5; 0 without one) the city needs before any
        /// local company goes public. Healthy days still count while the city waits.
        /// </summary>
        public int ExchangeLevel = 2;

        /// <summary>The level (the game's 1 to 5) an industry area needs before it can go public.</summary>
        public int AreaMinLevel = 3;

        /// <summary>A unique factory's production slider (percent of its budget) it needs to count as healthy.</summary>
        public int FactoryMinProductionPercent = 100;

        /// <summary>
        /// Weeks an industry area's or unique factory's profit is averaged over: healthy when
        /// the average is above zero, and its earnings are that average × 52. One bad week does
        /// not sink a strong area.
        /// </summary>
        public int ProfitWeeks = 4;

        /// <summary>Days the city can buy at the offering price before the first trading day.</summary>
        public int OfferDays = 7;

        /// <summary>The lowest first-day jump, in percent (−50: never opens below half the offering price).</summary>
        public int PopMinPercent = -50;

        /// <summary>The highest first-day jump, in percent (300: never opens above four times the offering price).</summary>
        public int PopMaxPercent = 300;

        /// <summary>The lowest buy-out premium, in percent.</summary>
        public int BuyoutPremiumMinPercent = 10;

        /// <summary>The highest buy-out premium, in percent.</summary>
        public int BuyoutPremiumMaxPercent = 150;
    }

    /// <summary>The kinds of business that list separately: the three zones and each specialisation.</summary>
    public enum BusinessKind
    {
        Commercial,
        Office,
        Industry,
        ItCluster,
        Leisure,
        Tourism,
        Organic,
        Farming,
        Forestry,
        Oil,
        Ore,

        /// <summary>The Industries unique factories (one company per factory).</summary>
        UniqueFactory,
    }

    /// <summary>What a company is: a zoned business, an industry area, or a unique factory.</summary>
    public enum BusinessSite
    {
        /// <summary>A zoned business: it can move to another business of its kind.</summary>
        Zoned,

        /// <summary>An industry area, headquartered in its main building.</summary>
        Area,

        /// <summary>A unique factory, headquartered in the factory.</summary>
        Factory,
    }

    /// <summary>What the mod reads from the game about one zoned business on one day.</summary>
    public struct BusinessFacts
    {
        public BusinessKind Kind;

        /// <summary>At the top level of its kind (level 3, or the only level of a specialisation).</summary>
        public bool TopLevel;

        /// <summary>Any problem icon on the building.</summary>
        public bool HasProblems;

        /// <summary>Every job filled.</summary>
        public bool FullyStaffed;

        /// <summary>Its job slots.</summary>
        public int Jobs;

        /// <summary>The people working in it today.</summary>
        public int Workers;

        /// <summary>The workers a business of this kind needs today to count among its larger employers.</summary>
        public int WorkersFloor;

        public int LandValue;
    }

    /// <summary>A building, told apart from a later one that reuses its id by its build index.</summary>
    public struct BuildingKey : IEquatable<BuildingKey>
    {
        public readonly ushort Id;
        public readonly uint BuildIndex;

        public BuildingKey(ushort id, uint buildIndex)
        {
            Id = id;
            BuildIndex = buildIndex;
        }

        public bool Equals(BuildingKey other)
        {
            return Id == other.Id && BuildIndex == other.BuildIndex;
        }

        public override bool Equals(object obj)
        {
            return obj is BuildingKey && Equals((BuildingKey)obj);
        }

        public override int GetHashCode()
        {
            return unchecked((int)(BuildIndex * 397) ^ Id);
        }
    }

    /// <summary>
    /// Which businesses could go public: the game does not count how long a business has been
    /// healthy, so this does. A business seen healthy today has one more healthy day, up to the
    /// full period; one seen unhealthy loses <see cref="IpoRules.BadDayCost"/> of them; one
    /// not seen at all (demolished, replaced) starts again from nothing. It is a candidate
    /// while it has <see cref="IpoRules.SteadyPercent"/> of <see cref="IpoRules.HealthyDays"/>
    /// to its name: steady, not perfect.
    /// </summary>
    public sealed class CandidateBook
    {
        private readonly Dictionary<BuildingKey, int> healthyDays =
            new Dictionary<BuildingKey, int>();
        private readonly HashSet<BuildingKey> seenToday = new HashSet<BuildingKey>();
        private readonly Dictionary<BuildingKey, BusinessKind> kinds =
            new Dictionary<BuildingKey, BusinessKind>();

        // Industry areas and unique factories; a building not here is a zoned business.
        private readonly Dictionary<BuildingKey, SiteNote> sites =
            new Dictionary<BuildingKey, SiteNote>();

        private struct SiteNote
        {
            public BusinessSite Site;
            public string Ref;
        }

        /// <summary>
        /// Healthy enough to count today: top level, staffed, no problems, among the larger
        /// employers of its kind, and (shops and offices) on
        /// land that still supports its level.
        /// </summary>
        public static bool Healthy(BusinessFacts facts, IpoRules rules)
        {
            return facts.TopLevel
                && !facts.HasProblems
                && facts.FullyStaffed
                && facts.Workers >= facts.WorkersFloor
                && (
                    !BusinessKinds.LandValueMatters(facts.Kind)
                    || facts.LandValue >= rules.LandValueFloor
                );
        }

        /// <summary>
        /// The one-time look behind has been done for this city (kept in the save). The mod
        /// can only count healthy days while it runs, so on its first scan of a city it gives
        /// every business that is healthy that day the benefit of the doubt: it is counted as
        /// healthy for the whole period the rules ask for, as if the mod had watched it for
        /// the past year. A city that already has businesses gets its first IPOs without a
        /// year's wait; a new city has no business to credit, and everything built later
        /// earns its days one at a time.
        /// </summary>
        public bool LookedBehind;

        /// <summary>
        /// The same one-time look behind for industry areas and unique factories (kept in the
        /// save). They were first read in 0.2.0, after a city's own look behind: one healthy on
        /// the first day they are read counts as healthy for the past year, so a city that
        /// already has them does not wait a year (decided 2026-11-25). One built later earns its
        /// days one at a time.
        /// </summary>
        public bool LookedBehindSites;

        /// <summary>
        /// The last day of that look behind (−1: not started). It stays open for
        /// <see cref="IpoRules.ProfitWeeks"/> weeks from the first read, so an area or factory
        /// is judged on its average over full weeks, not on the one week it happened to be read.
        /// </summary>
        public int SiteCreditUntilDay = -1;

        /// <summary>Industry areas' and unique factories' weekly profit over recent weeks.</summary>
        public readonly SiteProfits Profits = new SiteProfits();

        /// <summary>
        /// The host calls this before reading areas and factories each day: starts the look
        /// behind on the first day, and ends it once its weeks are over.
        /// </summary>
        public void StartSiteDay(int today, IpoRules rules)
        {
            if (LookedBehindSites)
            {
                return;
            }

            if (SiteCreditUntilDay < 0)
            {
                SiteCreditUntilDay = today + Math.Max(1, rules.ProfitWeeks) * 7;
            }

            if (today >= SiteCreditUntilDay)
            {
                LookedBehindSites = true;
            }
        }

        // The people working in each business, area or factory at its latest reading (not
        // saved: every scan reads them again).
        private readonly Dictionary<BuildingKey, int> workers = new Dictionary<BuildingKey, int>();

        /// <summary>One business as the game shows it today. Call once per business, then <see cref="EndDay"/>.</summary>
        public void Observe(BuildingKey building, BusinessFacts facts, IpoRules rules)
        {
            Observe(building, facts.Kind, Healthy(facts, rules), rules);
            SetWorkers(building, facts.Workers);
        }

        /// <summary>The people working in a business, area or factory at its latest reading.</summary>
        public void SetWorkers(BuildingKey building, int count)
        {
            if (healthyDays.ContainsKey(building))
            {
                workers[building] = Math.Max(0, count);
            }
            else
            {
                workers.Remove(building);
            }
        }

        /// <summary>The people working there at its latest reading (0 if never read).</summary>
        public int WorkersOf(BuildingKey building)
        {
            int count;
            return workers.TryGetValue(building, out count) ? count : 0;
        }

        /// <summary>
        /// The candidates of a kind the draw picks from, largest first: <paramref name="pool"/>
        /// (the kind's candidates the caller has left in) cut to
        /// <see cref="IpoRules.ShortlistSize"/> by <see cref="IpoShortlist.Rank"/>.
        /// </summary>
        public List<BuildingKey> Shortlist(IList<BuildingKey> pool, IpoRules rules)
        {
            return IpoShortlist.Rank(pool, WorkersOf, rules.ShortlistSize);
        }

        /// <summary>
        /// One business, industry area or unique factory as the game shows it today, already
        /// judged healthy or not (an area or factory by <see cref="IpoIndustry"/>).
        /// <paramref name="siteRef"/> is the host's own note of which area or factory it is,
        /// kept with the company so a rebuilt one can take it back.
        /// </summary>
        public void Observe(
            BuildingKey building,
            BusinessKind kind,
            bool healthy,
            IpoRules rules,
            BusinessSite site = BusinessSite.Zoned,
            string siteRef = null
        )
        {
            int days;
            healthyDays.TryGetValue(building, out days);
            if (!healthy)
            {
                // A bad day costs some of the count, not all of it: steady, not perfect.
                days -= Math.Max(1, rules.BadDayCost);
                if (days <= 0)
                {
                    Forget(building);
                    return;
                }

                healthyDays[building] = days;
                seenToday.Add(building); // still standing: only its count went down
                return;
            }

            kinds[building] = kind;
            SetSite(building, site, siteRef);
            bool lookBehind = site == BusinessSite.Zoned ? !LookedBehind : !LookedBehindSites;
            if (lookBehind && days < rules.HealthyDays)
            {
                days = rules.HealthyDays - 1; // today makes it the full period
            }

            // The count stops at the full period: a long healthy past is no licence for a
            // long unhealthy stretch.
            healthyDays[building] = Math.Max(days, Math.Min(days + 1, rules.HealthyDays));
            seenToday.Add(building);
        }

        /// <summary>Healthy days a business needs to its name to be a candidate.</summary>
        public static int DaysNeeded(IpoRules rules)
        {
            int percent = Math.Max(1, Math.Min(100, rules.SteadyPercent));
            return Math.Max(1, (int)Math.Ceiling(rules.HealthyDays * percent / 100.0));
        }

        /// <summary>Steady for long enough to go public.</summary>
        public bool IsCandidate(BuildingKey building, IpoRules rules)
        {
            return HealthyDaysOf(building) >= DaysNeeded(rules);
        }

        /// <summary>Closes the day: a business that was not observed healthy today is forgotten.</summary>
        public void EndDay()
        {
            var gone = new List<BuildingKey>();
            foreach (BuildingKey building in healthyDays.Keys)
            {
                if (!seenToday.Contains(building))
                {
                    gone.Add(building);
                }
            }

            foreach (BuildingKey building in gone)
            {
                Forget(building);
            }

            seenToday.Clear();
            LookedBehind = true; // only the first day of scanning looks behind
        }

        /// <summary>Healthy days in a row so far (0 if unknown).</summary>
        public int HealthyDaysOf(BuildingKey building)
        {
            int days;
            return healthyDays.TryGetValue(building, out days) ? days : 0;
        }

        /// <summary>Sets a count read from the save.</summary>
        public void Restore(
            BuildingKey building,
            int days,
            BusinessKind kind = BusinessKind.Commercial,
            BusinessSite site = BusinessSite.Zoned,
            string siteRef = null
        )
        {
            if (days > 0)
            {
                healthyDays[building] = days;
                kinds[building] = kind;
                SetSite(building, site, siteRef);
            }
        }

        /// <summary>Whether a counted building is a zoned business, an industry area or a unique factory.</summary>
        public BusinessSite SiteOf(BuildingKey building)
        {
            SiteNote s;
            return sites.TryGetValue(building, out s) ? s.Site : BusinessSite.Zoned;
        }

        /// <summary>The host's note of which area or factory a counted building is (null for a zoned business).</summary>
        public string SiteRefOf(BuildingKey building)
        {
            SiteNote s;
            return sites.TryGetValue(building, out s) ? s.Ref : null;
        }

        /// <summary>
        /// Forgets every industry area and unique factory (their healthy days and weekly
        /// profits) and opens their one-time credit again, as on the first read; zoned
        /// businesses keep their counts.
        /// </summary>
        public void ForgetSites()
        {
            foreach (BuildingKey building in new List<BuildingKey>(sites.Keys))
            {
                Forget(building);
            }

            Profits.KeepOnly(new List<BuildingKey>());
            LookedBehindSites = false;
            SiteCreditUntilDay = -1;
        }

        /// <summary>Sets a counted building's site read from the save (ignored for one not counted).</summary>
        public void RestoreSite(BuildingKey building, BusinessSite site, string siteRef)
        {
            if (healthyDays.ContainsKey(building))
            {
                SetSite(building, site, siteRef);
            }
        }

        private void SetSite(BuildingKey building, BusinessSite site, string siteRef)
        {
            if (site == BusinessSite.Zoned)
            {
                sites.Remove(building);
            }
            else
            {
                sites[building] = new SiteNote { Site = site, Ref = siteRef };
            }
        }

        private void Forget(BuildingKey building)
        {
            healthyDays.Remove(building);
            kinds.Remove(building);
            workers.Remove(building);
            sites.Remove(building);
        }

        /// <summary>The kind a counted business was last seen as.</summary>
        public BusinessKind KindOf(BuildingKey building)
        {
            BusinessKind kind;
            return kinds.TryGetValue(building, out kind) ? kind : BusinessKind.Commercial;
        }

        /// <summary>The candidates of one kind, in the same fixed order.</summary>
        public List<BuildingKey> Candidates(IpoRules rules, BusinessKind kind)
        {
            List<BuildingKey> all = Candidates(rules);
            all.RemoveAll(b => KindOf(b) != kind);
            return all;
        }

        /// <summary>Every business being counted, with its healthy days (for the save).</summary>
        public IEnumerable<KeyValuePair<BuildingKey, int>> Counted
        {
            get { return healthyDays; }
        }

        /// <summary>
        /// The candidates, in a fixed order (by building id, then build index) so the same day
        /// with the same dice picks the same business.
        /// </summary>
        public List<BuildingKey> Candidates(IpoRules rules)
        {
            var list = new List<BuildingKey>();
            foreach (KeyValuePair<BuildingKey, int> kv in healthyDays)
            {
                if (kv.Value >= DaysNeeded(rules))
                {
                    list.Add(kv.Key);
                }
            }

            list.Sort(
                (a, b) => a.Id != b.Id ? a.Id.CompareTo(b.Id) : a.BuildIndex.CompareTo(b.BuildIndex)
            );
            return list;
        }
    }

    /// <summary>
    /// A small repeatable random source (SplitMix64). Its state is one number saved with the
    /// city, so loading a save and playing the same days draws the same numbers.
    /// </summary>
    public sealed class IpoDice
    {
        public ulong State;

        public IpoDice(ulong seed)
        {
            State = seed;
        }

        /// <summary>
        /// A log-normal number with this mean and standard deviation (most near the mean, a few
        /// far above it, never below zero). Takes two numbers from the dice.
        /// </summary>
        public double LogNormal(double mean, double deviation)
        {
            double u1 = 1d - Next(); // (0, 1]: the logarithm below is finite
            double u2 = Next();
            if (mean <= 0d)
            {
                return 0d;
            }

            double sigma2 = Math.Log(1d + deviation * deviation / (mean * mean));
            double mu = Math.Log(mean) - sigma2 / 2d;
            double normal = Math.Sqrt(-2d * Math.Log(u1)) * Math.Cos(2d * Math.PI * u2);
            return Math.Exp(mu + Math.Sqrt(sigma2) * normal);
        }

        /// <summary>
        /// A number from the bell curve around 0 with standard deviation 1. Takes two numbers
        /// from the dice.
        /// </summary>
        public double Normal()
        {
            double u1 = 1d - Next(); // (0, 1]: the logarithm below is finite
            double u2 = Next();
            return Math.Sqrt(-2d * Math.Log(u1)) * Math.Cos(2d * Math.PI * u2);
        }

        /// <summary>The next number in [0, 1).</summary>
        public double Next()
        {
            unchecked
            {
                State += 0x9E3779B97F4A7C15UL;
                ulong z = State;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                z ^= z >> 31;
                return (z >> 11) * (1.0 / 9007199254740992.0); // 53 bits
            }
        }
    }

    /// <summary>What a draw decided: nothing, or who and on which day of the coming period.</summary>
    public struct PeriodDraw
    {
        /// <summary>Index of the one picked, or −1 for nothing this period.</summary>
        public int Index;

        /// <summary>Days from the draw to the event: 0 (the day of the draw) to the period's last day.</summary>
        public int DayOffset;

        public bool Happens
        {
            get { return Index >= 0; }
        }

        public static readonly PeriodDraw Nothing = new PeriodDraw { Index = -1 };
    }

    /// <summary>
    /// The dice cycle shared by IPOs and buy-outs: once a period (a month by default,
    /// <see cref="IpoRules.DrawEveryDays"/>) it is decided whether one happens in the coming
    /// period, which one, and on which day. What may list is <see cref="IpoBoard"/>'s rule.
    /// </summary>
    public static class IpoCalendar
    {
        /// <summary>Days between draws: at least 1.</summary>
        public static int PeriodDays(IpoRules rules)
        {
            return rules == null ? 1 : Math.Max(1, rules.DrawEveryDays);
        }

        /// <summary>The shared roll: happens with this chance, one of <paramref name="count"/>, on a day of the period.</summary>
        internal static PeriodDraw Roll(int count, double chance, int periodDays, IpoDice dice)
        {
            double roll = dice.Next();
            if (chance <= 0d || roll >= chance)
            {
                return PeriodDraw.Nothing;
            }

            // roll is uniform in [0, chance): spread it evenly over the choices.
            return new PeriodDraw
            {
                Index = Math.Min(count - 1, (int)(roll / chance * count)),
                DayOffset = Math.Min(periodDays - 1, (int)(dice.Next() * periodDays)),
            };
        }
    }
}
