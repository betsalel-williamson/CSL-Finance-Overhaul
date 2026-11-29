using System.Globalization; // CultureInfo

namespace FinanceOverhaul.Core
{
    /// <summary>How a company's headquarters was lost, as the host reads it from the building.</summary>
    public enum HomeLoss
    {
        /// <summary>Demolished, deleted or replaced: the building is gone.</summary>
        Demolished,
        BurnedDown,
        Collapsed,
        Abandoned,

        /// <summary>An industry area's main building or a factory switched off.</summary>
        SwitchedOff,
    }

    /// <summary>
    /// The lost headquarters dialog's wording (Figma UI Map band 22 A and A2): the company, what
    /// happened where, the buildings that can take it in, and the answers. Cities-free.
    /// </summary>
    public static class HeadquartersText
    {
        /// <summary>"Goldwoman Investments lost its headquarters"</summary>
        public static string Headline(LocalCompany company)
        {
            return Strings.Format("ipo.hq.headline", company.Name);
        }

        /// <summary>"GWI · Office · the city holds 320 shares" (no holding: "GWI · Office").</summary>
        public static string Subtitle(LocalCompany company, string symbol, uint held)
        {
            string kind = IpoDialogText.KindLabel(company);
            return held == 0
                ? Strings.Format("ipo.hq.subtitle", symbol, kind)
                : Strings.Plural(
                    "ipo.hq.subtitleHeld",
                    held,
                    symbol,
                    kind,
                    held.ToString("#,0", CultureInfo.InvariantCulture)
                );
        }

        /// <summary>"Burned down · 14 Elm Street, Riverside" (no place: "Burned down").</summary>
        public static string What(HomeLoss loss, string place)
        {
            string how = Strings.Get("ipo.hq.loss." + loss);
            return string.IsNullOrEmpty(place) ? how : Strings.Format("ipo.hq.what", how, place);
        }

        /// <summary>The line under it: choose, and what the company keeps.</summary>
        public static string Lead
        {
            get { return Strings.Get("ipo.hq.lead"); }
        }

        /// <summary>"Offices that can take it in, best first" (the kind's own word).</summary>
        public static string ListHeading
        {
            get { return Strings.Get("ipo.hq.list"); }
        }

        /// <summary>"Maple Avenue, Downtown · earns ₡182,000 a year · 64 workers"</summary>
        public static string Candidate(string place, long yearlyCents, int workers)
        {
            string earns = Strings.Format("ipo.hq.earns", BondText.WholeMoney(yearlyCents));
            string staff = Strings.Plural(
                "ipo.hq.workers",
                workers,
                workers.ToString("#,0", CultureInfo.InvariantCulture)
            );
            return string.IsNullOrEmpty(place)
                ? Strings.Format("ipo.hq.candidateNoPlace", earns, staff)
                : Strings.Format("ipo.hq.candidate", place, earns, staff);
        }

        /// <summary>No business of its kind can take it in: it keeps looking for the grace period.</summary>
        public static string Nobody(IpoRules rules)
        {
            return Strings.Format("ipo.hq.nobody", (rules ?? new IpoRules()).HomeGraceDays);
        }

        /// <summary>An industry area or factory has no other building: it waits, its price falling.</summary>
        public static string Waits(LocalCompany company, IpoRules rules)
        {
            rules = rules ?? new IpoRules();
            return Strings.Format(
                company.Site == BusinessSite.Factory ? "ipo.hq.waitsFactory" : "ipo.hq.waitsArea",
                rules.HomeGraceDays,
                rules.HomelessFallPercent
            );
        }

        public static string MoveHere
        {
            get { return Strings.Get("ipo.hq.moveHere"); }
        }

        public static string View
        {
            get { return Strings.Get("ipo.hq.view"); }
        }

        public static string FindHome
        {
            get { return Strings.Get("ipo.hq.findHome"); }
        }

        public static string Wait
        {
            get { return Strings.Get("ipo.hq.wait"); }
        }

        /// <summary>"Close it at ₡412 a share"</summary>
        public static string CloseAt(long priceCents)
        {
            return Strings.Format("ipo.hq.close", BondText.WholeMoney(priceCents));
        }

        public static string DontShow
        {
            get { return Strings.Get("ipo.hq.dontShow"); }
        }
    }
}
