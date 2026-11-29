using System; // Math
using System.Collections.Generic; // IList, List
using System.Globalization; // CultureInfo

namespace FinanceOverhaul.Core
{
    /// <summary>One line of a Going public checklist: a rule, met or not.</summary>
    public struct CheckItem
    {
        public bool Met;
        public string Text;
    }

    /// <summary>
    /// The Going public cards' checklist (Figma UI Map band 21): the rules a business of a kind
    /// must meet to go public, ticked from the kind's closest business, a folded card's one-line
    /// summary, and the city-wide rules under the cards. Cities-free.
    /// </summary>
    public static class IpoCheckText
    {
        /// <summary>
        /// The rules for a kind: squares, top level, workers, staffing and problem icons, land
        /// value (shops and offices) and steady days; for unique factories: a factory, running
        /// well, workers and steady days.
        /// </summary>
        public static List<CheckItem> Items(KindStatus status, IpoRules rules)
        {
            rules = rules ?? new IpoRules();
            var items = new List<CheckItem>();
            int need = CandidateBook.DaysNeeded(rules);
            int days = Math.Max(status.Closest.SteadyDays, status.Site.SteadyDays);
            if (status.Kind == BusinessKind.UniqueFactory)
            {
                ClosestBusiness f = status.Site;
                items.Add(
                    Item(
                        status.ExtraSlots > 0,
                        Strings.Plural(
                            "ipo.check.factory",
                            status.ExtraSlots,
                            Number(status.ExtraSlots)
                        )
                    )
                );
                items.Add(Item(f.Seen && f.HealthyToday, Strings.Get("ipo.check.runningWell")));
                items.Add(
                    Item(
                        f.Seen && f.Workers >= rules.MinWorkers,
                        Strings.Format(
                            "ipo.check.workers",
                            Number(rules.MinWorkers),
                            Number(f.Workers)
                        )
                    )
                );
                items.Add(Steady(days, need));
                return items;
            }

            ClosestBusiness b = Leading(status, rules);
            items.Add(
                Item(
                    status.Squares >= rules.GateSquares,
                    Strings.Format(
                        "ipo.check.squares",
                        Number(rules.GateSquares),
                        Number(status.Squares)
                    )
                )
            );
            items.Add(
                Item(
                    status.TopLevelBuildings > 0,
                    Strings.Plural(
                        "ipo.check.topLevel",
                        status.TopLevelBuildings,
                        Number(status.TopLevelBuildings)
                    )
                )
            );
            int floor = b.Seen ? b.WorkersFloor : DefaultFloor(status.Kind, rules);
            items.Add(
                Item(
                    b.Seen && b.Workers >= floor,
                    Strings.Format("ipo.check.workers", Number(floor), Number(b.Workers))
                )
            );
            items.Add(Item(b.Seen && b.Staffed && b.NoProblems, Strings.Get("ipo.check.staffed")));
            if (BusinessKinds.LandValueMatters(status.Kind))
            {
                items.Add(Item(b.Seen && b.LandOk, Strings.Get("ipo.check.land")));
            }

            items.Add(Steady(days, need));
            return items;
        }

        /// <summary>
        /// The note kept on a card besides its checklist: when a listing can happen, why it
        /// waits (the year's IPOs, a full board), or the Stock Exchange level. Empty otherwise:
        /// the checklist says what is missing.
        /// </summary>
        public static string ListingNote(
            KindStatus status,
            BoardView board,
            string nextAllowedDate,
            IpoRules rules
        )
        {
            bool exchange =
                !board.ExchangeAllows
                && status.State != KindState.Locked
                && status.State != KindState.Full;
            return exchange || status.State == KindState.Open || status.State == KindState.Paused
                ? IpoCardText.Note(status, board, nextAllowedDate, rules)
                : string.Empty;
        }

        /// <summary>
        /// A folded card's line: "3 of 6 met · next: At least 45 workers (best: 28)", or when
        /// every rule is met "All 5 met · " and the listing note.
        /// </summary>
        public static string Summary(IList<CheckItem> items, string note)
        {
            int met = 0;
            string next = null;
            foreach (CheckItem i in items)
            {
                if (i.Met)
                {
                    met++;
                }
                else if (next == null)
                {
                    next = i.Text;
                }
            }

            if (next != null)
            {
                return Strings.Format("ipo.check.summary", Number(met), Number(items.Count), next);
            }

            return string.IsNullOrEmpty(note)
                ? Strings.Format("ipo.check.allMet", Number(items.Count))
                : Strings.Format("ipo.check.allMetNote", Number(items.Count), note);
        }

        /// <summary>The rules for the whole city: the Stock Exchange's level, the year's IPOs, room on the board.</summary>
        public static List<CheckItem> BoardItems(BoardView board, IpoRules rules)
        {
            rules = rules ?? new IpoRules();
            return new List<CheckItem>
            {
                Item(
                    board.ExchangeAllows,
                    Strings.Format("ipo.check.exchange", Number(board.ExchangeNeeded))
                ),
                Item(
                    board.PacingAllows,
                    Strings.Format(
                        "ipo.check.iposYear",
                        Number(board.IposThisYear),
                        Number(rules.MaxIposPerYear)
                    )
                ),
                Item(
                    board.Listed < board.Cap,
                    Strings.Format("ipo.check.board", Number(board.Listed), Number(board.Cap))
                ),
            };
        }

        /// <summary>"2 listings per map tile (9 owned)"</summary>
        public static string PerTile(BoardView board, IpoRules rules)
        {
            rules = rules ?? new IpoRules();
            return Strings.Plural(
                "ipo.check.perTile",
                rules.ListingsPerTile,
                Number(rules.ListingsPerTile),
                Number(board.Tiles)
            );
        }

        /// <summary>
        /// The business the checklist reads: the closest zoned one, or for farms, forests, oil
        /// and ore an industry area doing better (healthy today, or steadier), as an area is
        /// often what lists there. An area counts as staffed and without problems when healthy,
        /// and needs <see cref="IpoRules.MinWorkers"/>.
        /// </summary>
        public static ClosestBusiness Leading(KindStatus status, IpoRules rules)
        {
            ClosestBusiness zoned = status.Closest;
            ClosestBusiness area = status.Site;
            bool areaLeads =
                area.Seen
                && BusinessKinds.IsSpecialisedIndustry(status.Kind)
                && (
                    !zoned.Seen
                    || (area.HealthyToday && !zoned.HealthyToday)
                    || area.SteadyDays > zoned.SteadyDays
                );
            if (!areaLeads)
            {
                return zoned;
            }

            return new ClosestBusiness
            {
                Seen = true,
                Workers = area.Workers,
                WorkersFloor = (rules ?? new IpoRules()).MinWorkers,
                Staffed = area.HealthyToday,
                NoProblems = area.HealthyToday,
                LandOk = true,
                HealthyToday = area.HealthyToday,
                SteadyDays = area.SteadyDays,
            };
        }

        private static int DefaultFloor(BusinessKind kind, IpoRules rules)
        {
            return BusinessKinds.WorkersFloor(kind, new List<int>(), rules);
        }

        private static CheckItem Steady(int days, int need)
        {
            return Item(
                days >= need,
                Strings.Format("ipo.check.steady", Number(Math.Min(days, need)), Number(need))
            );
        }

        private static CheckItem Item(bool met, string text)
        {
            return new CheckItem { Met = met, Text = text };
        }

        private static string Number(int value)
        {
            return value.ToString("#,0", CultureInfo.InvariantCulture);
        }
    }
}
