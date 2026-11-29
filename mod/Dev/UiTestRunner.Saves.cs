using System.Collections; // IEnumerator
using System.Collections.Generic; // HashSet, List
using System.IO; // Directory, File, Path
using System.Text; // StringBuilder
using ColossalFramework.UI; // UIView
using FinanceOverhaul.Core; // BondBook, IssuedBond, LocalCompany, MonitorQuote, TradeOrder
using UnityEngine; // Time, WaitForSeconds

// Game classes used without a using (global namespace, Assembly-CSharp): LoadPanel, SavePanel

namespace FinanceOverhaul
{
    /// <summary>
    /// Game UI test commands: a save round trip inside the game (Road to 0.2.0 #10). A snapshot
    /// of what the mod keeps in the save (holdings and their cost, open orders, bonds, local
    /// companies), saving to a file of its own, loading it back (which ends the scenario), and
    /// comparing after the load. Nothing of the player's saves is overwritten.
    /// </summary>
    public partial class UiTestRunner
    {
        private static string SnapshotPath(string name)
        {
            return Path.Combine(DevCapture.Folder, "FinanceOverhaul-snapshot-" + name + ".txt");
        }

        /// <summary>What the mod keeps in the save, one fact per line, sorted.</summary>
        private static string Snapshot()
        {
            var lines = new List<string>();
            foreach (MonitorQuote q in MarketQuotes.Read(true))
            {
                if (q.Owned > 0 || q.Spent != 0)
                {
                    lines.Add("holding " + q.Symbol + " owned=" + q.Owned + " spent=" + q.Spent);
                }
            }

            foreach (TradeOrder o in OrderDesk.Snapshot())
            {
                lines.Add(
                    "order " + o.Id + " " + o.Kind + " " + o.InvestmentKey + " shares=" + o.Shares
                );
            }

            BondBook bonds = BondDesk.Snapshot();
            foreach (IssuedBond bond in bonds.Bonds)
            {
                lines.Add(
                    "bond "
                        + bond.Id
                        + " "
                        + bond.Name
                        + " issued="
                        + bond.IssueDay
                        + " coupons="
                        + bond.CouponsPaid
                );
            }

            foreach (LocalCompany c in CompanyDesk.Companies())
            {
                lines.Add(
                    "company "
                        + c.Id
                        + " "
                        + c.Name
                        + " "
                        + c.Status
                        + " home="
                        + c.Home.Id
                        + "/"
                        + c.Home.BuildIndex
                        + " held="
                        + CompanyListing.Owned(c.Id)
                );
            }

            lines.Sort(System.StringComparer.Ordinal);
            return string.Join("\n", lines.ToArray());
        }

        private IEnumerator SaveSteps(
            string line,
            string cmd,
            string a,
            string b,
            Context ctx,
            StepResult r
        )
        {
            switch (cmd)
            {
                case "probe-uiview":
                {
                    foreach (System.Reflection.MethodInfo m in typeof(UIView).GetMethods())
                    {
                        if (
                            m.Name.Contains("Hit")
                            || m.Name.Contains("Raycast")
                            || m.Name.Contains("Pick")
                        )
                        {
                            var ps = new System.Text.StringBuilder();
                            foreach (System.Reflection.ParameterInfo pi in m.GetParameters())
                            {
                                ps.Append(pi.ParameterType.Name).Append(' ');
                            }

                            ModLog.Info(
                                "probe: UIView." + m.Name + "(" + ps + ") static=" + m.IsStatic
                            );
                        }
                    }

                    yield return null;
                    break;
                }
                case "save-snapshot":
                {
                    // save-snapshot NAME — writes what the mod keeps in the save to a file.
                    string text = Snapshot();
                    File.WriteAllText(SnapshotPath(a), text);
                    ModLog.Info("uitest: snapshot " + a + ":\n" + text);
                    yield return null;
                    break;
                }
                case "expect-snapshot":
                {
                    // expect-snapshot NAME — what the mod keeps now matches that snapshot.
                    string path = SnapshotPath(a);
                    if (!File.Exists(path))
                    {
                        r.Error = "no snapshot " + a;
                        break;
                    }

                    string then = File.ReadAllText(path);
                    string now = Snapshot();
                    if (then != now)
                    {
                        var missing = new StringBuilder();
                        var seen = new HashSet<string>(now.Split('\n'));
                        foreach (string l in then.Split('\n'))
                        {
                            if (!seen.Contains(l))
                            {
                                missing.Append(l).Append("; ");
                            }
                        }

                        r.Error =
                            "after the load these differ: "
                            + missing
                            + " now: "
                            + now.Replace("\n", "; ");
                    }
                    else
                    {
                        ModLog.Info(
                            "uitest: snapshot "
                                + a
                                + " matches ("
                                + then.Split('\n').Length
                                + " facts)"
                        );
                    }

                    break;
                }
                case "save-game":
                {
                    // save-game NAME — saves the city as NAME (a file of its own), and waits
                    // until the file is written.
                    string name = line.Substring(cmd.Length).Trim();
                    SavePanel save = UIView.library.Get<SavePanel>("SavePanel");
                    if (save == null)
                    {
                        r.Error = "no save panel";
                        break;
                    }

                    // The game's quick save adds the time to the name: the newest file that
                    // starts with it, written after now.
                    string folder = Path.Combine(DevCapture.Folder, "Saves");
                    System.DateTime start = System.DateTime.Now.AddSeconds(-1);
                    save.QuickSave(name);
                    string written = null;
                    float end = Time.unscaledTime + 60f;
                    while (Time.unscaledTime < end && written == null)
                    {
                        yield return new WaitForSeconds(0.5f);
                        foreach (string f in Directory.GetFiles(folder, name + "*.crp"))
                        {
                            if (File.GetLastWriteTime(f) >= start)
                            {
                                written = f;
                            }
                        }
                    }

                    yield return new WaitForSeconds(2f); // let the writer finish
                    if (written == null)
                    {
                        r.Error = "the save " + name + " was not written";
                    }
                    else
                    {
                        ModLog.Info("uitest: saved " + written);
                    }

                    break;
                }
                case "quick-load":
                {
                    // quick-load — loads the save just made (the game's quick load); the city
                    // reloads and this scenario ends with it.
                    LoadPanel load = UIView.library.Get<LoadPanel>("LoadPanel");
                    if (load == null)
                    {
                        r.Error = "no load panel";
                        break;
                    }

                    ModLog.Info("uitest: quick load");
                    load.QuickLoad();
                    yield return new WaitForSeconds(1f);
                    break;
                }
                default:
                    r.Unknown = true; // not one of this group's commands
                    yield break;
            }
        }
    }
}
