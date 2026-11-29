using System; // Action, Exception
using System.Collections.Generic; // List, Queue
using ColossalFramework.UI; // UIButton, UILabel, UIPanel
// FinanceOverhaul.Core: BuildingKey, BusinessSite, HeadquartersText, LocalCompany, ModSettings
using FinanceOverhaul.Core;
using UnityEngine; // Mathf, MonoBehaviour, Time, Vector2, Vector3

// Game classes used without a using (global namespace, Assembly-CSharp): LoadingManager,
//   SimulationManager

namespace FinanceOverhaul
{
    /// <summary>
    /// A local company lost its headquarters (Figma UI Map band 22 A, decided 2026-11-25): the
    /// game pauses and the player chooses where it moves (the businesses of its kind, best
    /// first, each with View and Move here), lets it find a home on its own (also Esc and ×),
    /// or closes it at today's price. An industry area or unique factory has no other building
    /// (A2): Wait for it, or Close it. Shown while the dialogs for local companies are on.
    /// </summary>
    public class HeadquartersDialog : MonoBehaviour
    {
        public const string PanelName = "FinanceOverhaulHqDialog";
        private const float Width = 600f;
        private const float FadeSeconds = 0.15f;

        private static readonly object Sync = new object();
        private static readonly Queue<int> Waiting = new Queue<int>();

        private FoBannerDialog dialog;
        private int shownCompany;
        private bool zoned;
        private float shownAt;
        private float nextCheck;

        public static HeadquartersDialog Current { get; private set; }

        public bool IsShown
        {
            get { return dialog != null && dialog.Panel != null && dialog.Panel.isVisible; }
        }

        /// <summary>The company the dialog is about (game UI tests).</summary>
        public int ShownCompany
        {
            get { return shownCompany; }
        }

        /// <summary>Any thread: ask the player about this company; the game pauses at once.</summary>
        public static void Ask(int companyId)
        {
            lock (Sync)
            {
                Waiting.Enqueue(companyId);
            }

            SimulationManager.instance.SimulationPaused = true;
        }

        /// <summary>Level unload: nothing waits for the next city.</summary>
        public static void Reset()
        {
            lock (Sync)
            {
                Waiting.Clear();
            }
        }

        private void Awake()
        {
            Current = this;
        }

        private void Update()
        {
            if (dialog != null && dialog.Panel.opacity < 1f)
            {
                dialog.Panel.opacity = Mathf.Clamp01((Time.unscaledTime - shownAt) / FadeSeconds);
            }

            if (dialog != null || Time.unscaledTime < nextCheck)
            {
                return;
            }

            nextCheck = Time.unscaledTime + 0.5f;
            try
            {
                if (!LoadingManager.exists || !LoadingManager.instance.m_loadingComplete)
                {
                    return;
                }

                int id;
                lock (Sync)
                {
                    if (Waiting.Count == 0)
                    {
                        return;
                    }

                    id = Waiting.Dequeue();
                }

                LocalCompany company = CompanyDesk.CompanyOf(id);
                if (company != null && (company.AwaitingHome || company.HomeLostDay >= 0))
                {
                    Build(company);
                }
            }
            catch (Exception ex)
            {
                ModLog.Warn("hq dialog: show failed: " + ex);
                nextCheck = Time.unscaledTime + 10f;
            }
        }

        /// <summary>Esc, before the game acts on it: Let it find a home (or Wait). False if not open.</summary>
        public bool HandleEscape()
        {
            if (!IsShown)
            {
                return false;
            }

            OnDefault();
            return true;
        }

        /// <summary>The default answer: Let it find a home (zoned), Wait for it (area, factory).</summary>
        public void OnDefault()
        {
            int id = shownCompany;
            bool move = zoned;
            Close();
            if (move)
            {
                CompanyDesk.AnswerFindHome(id);
            }
        }

        /// <summary>Move here: the company moves to that building at once.</summary>
        public void OnMove(BuildingKey to)
        {
            int id = shownCompany;
            Close();
            CompanyDesk.AnswerMove(id, to);
        }

        /// <summary>Close it: delisted at today's price, the city paid for its shares.</summary>
        public void OnCloseCompany()
        {
            int id = shownCompany;
            Close();
            CompanyDesk.AnswerClose(id);
        }

        /// <summary>Game UI tests: closes the dialog without answering.</summary>
        public void Dismiss()
        {
            Close();
        }

        private void Close()
        {
            if (dialog != null && dialog.Panel != null)
            {
                Destroy(dialog.Panel.gameObject);
            }

            dialog = null;
            nextCheck = Time.unscaledTime + 0.5f;
        }

        private void OnDestroy()
        {
            try
            {
                Close();
            }
            catch
            {
                // fail soft on unload
            }

            if (Current == this)
            {
                Current = null;
            }
        }

        private void Build(LocalCompany company)
        {
            shownCompany = company.Id;
            zoned = company.Site == BusinessSite.Zoned;
            SimulationManager.instance.SimulationPaused = true;
            string symbol = CompanyListing.SymbolOf(company.Id);
            uint held = CompanyListing.Owned(company.Id);
            dialog = FoBannerDialog.Open(
                PanelName,
                Width,
                FoTheme.BannerWarning,
                HeadquartersText.Headline(company),
                HeadquartersText.Subtitle(company, symbol, held),
                null,
                zoned ? HeadquartersText.FindHome : HeadquartersText.Wait,
                OnDefault
            );
            dialog.Card(
                PanelName + "What",
                HeadquartersText.What(CompanyHome.Loss(company), CompanyHome.Place(company.Home)),
                FoTheme.GameValue
            );
            string closeAt = HeadquartersText.CloseAt(company.PriceCents);
            if (!zoned)
            {
                dialog.Text(
                    PanelName + "Waits",
                    HeadquartersText.Waits(company, CompanyDesk.Current),
                    0.875f,
                    FoTheme.TextPrimary,
                    16f
                );
                dialog.Buttons(
                    new[] { PanelName + "Wait", PanelName + "Close" },
                    new[] { HeadquartersText.Wait, closeAt },
                    new Action[] { OnDefault, OnCloseCompany }
                );
            }
            else
            {
                dialog.Text(
                    PanelName + "Lead",
                    HeadquartersText.Lead,
                    0.875f,
                    FoTheme.TextPrimary,
                    10f
                );
                List<BuildingKey> choices = CompanyDesk.HomeChoices(company.Id);
                if (choices.Count == 0)
                {
                    dialog.Text(
                        PanelName + "Nobody",
                        HeadquartersText.Nobody(CompanyDesk.Current),
                        0.8125f,
                        FoTheme.TextMuted,
                        12f
                    );
                }
                else
                {
                    dialog.Text(
                        PanelName + "List",
                        HeadquartersText.ListHeading,
                        0.75f,
                        FoTheme.TextMuted,
                        6f
                    );
                    for (int i = 0; i < choices.Count; i++)
                    {
                        AddChoice(i, choices[i]);
                    }

                    dialog.Y += 6f;
                }

                dialog.Buttons(
                    new[] { PanelName + "FindHome", PanelName + "Close" },
                    new[] { HeadquartersText.FindHome, closeAt },
                    new Action[] { OnDefault, OnCloseCompany }
                );
            }

            // The checkbox is the Options preference for local company dialogs, read the other way.
            UIPanel dont = dialog.Panel.AddUIComponent<UIPanel>();
            dont.name = PanelName + "DontShow";
            Action<bool> tick = FoCheckbox.AddBox(dont, 0f, 2f);
            tick(false);
            UILabel dontLabel = dont.AddUIComponent<UILabel>();
            dontLabel.textScale = 0.875f;
            dontLabel.textColor = FoTheme.GameValue;
            dontLabel.text = HeadquartersText.DontShow;
            dontLabel.relativePosition = new Vector3(FoCheckbox.Size + 8f, 2f);
            dont.size = new Vector2(FoCheckbox.Size + 8f + dontLabel.width, 20f);
            dont.relativePosition = new Vector3((Width - dont.width) / 2f, dialog.Y);
            dont.eventClick += (c, p) =>
            {
                ModSettings settings = Mod.EnsureSettings();
                settings.IpoDialogEnabled = !settings.IpoDialogEnabled;
                Mod.SaveSettings();
                tick(!settings.IpoDialogEnabled);
            };
            dialog.Y += dont.height;
            dialog.Finish(14f);
            dialog.Panel.opacity = 0f;
            shownAt = Time.unscaledTime;
            ModLog.Info("hq dialog: shown for " + company.Name);
        }

        /// <summary>One building that can take the company in: name, place and earnings, View and Move here.</summary>
        private void AddChoice(int index, BuildingKey key)
        {
            string name = PanelName + "Choice-" + index;
            float inner = dialog.Inner;
            UIPanel row = dialog.Panel.AddUIComponent<UIPanel>();
            row.name = name;
            row.backgroundSprite = "GenericPanelWhite"; // not shown: a game sprite name
            row.color = FoTheme.PanelAlt;
            row.width = inner;
            row.relativePosition = new Vector3(FoBannerDialog.Pad, dialog.Y);

            UIButton move = FoButton.Add(
                row,
                name + "Move",
                HeadquartersText.MoveHere,
                new Vector2(104f, 28f),
                0.8f
            );
            UIButton look = FoButton.Add(
                row,
                name + "View",
                HeadquartersText.View,
                new Vector2(64f, 28f),
                0.8f
            );
            float textWidth = inner - 12f - 96f - 56f - 6f - 8f - 12f;
            UILabel title = FoText.Label(
                row,
                name + "Name",
                CompanyDesk.Source.NameOf(key),
                0.85f,
                FoTheme.TextPrimary
            );
            title.relativePosition = new Vector3(12f, 7f);
            UILabel detail = FoText.Label(
                row,
                name + "Detail",
                HeadquartersText.Candidate(
                    CompanyHome.Place(key),
                    CompanyDesk.Source.AnnualEarningsCents(key),
                    BuildingStaff.Workers(key.Id)
                ),
                0.7f,
                FoTheme.GameValue
            );
            detail.relativePosition = new Vector3(12f, 26f);
            FoText.Shrink(title, title.text, 0.85f, 0.6f);
            title.autoSize = false;
            title.width = textWidth;
            detail.autoSize = false;
            detail.width = textWidth;
            FoText.Shrink(detail, detail.text, 0.7f, 0.55f);
            row.height = 46f;
            move.relativePosition = new Vector3(inner - 12f - 96f, 9f);
            look.relativePosition = new Vector3(move.relativePosition.x - 6f - 56f, 9f);
            move.eventClick += (c, p) => OnMove(key);
            look.eventClick += (c, p) => CompanyHome.ShowBuilding(key);
            dialog.Y += row.height + 6f;
        }
    }
}
