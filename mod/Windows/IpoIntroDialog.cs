using System; // Action, Exception
using FinanceOverhaul.Core; // IpoRules, ModSettings, Strings
using UnityEngine; // Mathf, MonoBehaviour, Time

// Game classes used without a using (global namespace, Assembly-CSharp): LoadingManager

namespace FinanceOverhaul
{
    /// <summary>
    /// Local IPOs, introduced once to a player updating from 0.1.0 (Figma UI Map band 22 B,
    /// decided 2026-11-25): what can go public, when IPOs start, where to follow them, and the
    /// choice to keep them on (also Esc and ×) or turn them off. Either answer is the Options
    /// preference, and the dialog does not come back. A new player never sees it.
    /// </summary>
    public class IpoIntroDialog : MonoBehaviour
    {
        public const string PanelName = "FinanceOverhaulIpoIntro";
        private const float Width = 520f;
        private const float FadeSeconds = 0.15f;

        private FoBannerDialog dialog;
        private float shownAt;
        private float nextCheck;

        public static IpoIntroDialog Current { get; private set; }

        /// <summary>Game UI tests: show it now, whatever the settings say (once).</summary>
        public static bool ShowForTest;

        /// <summary>Game UI tests: not on its own while a scenario runs.</summary>
        public static bool Silenced;

        public bool IsShown
        {
            get { return dialog != null && dialog.Panel != null && dialog.Panel.isVisible; }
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

            nextCheck = Time.unscaledTime + 1f;
            try
            {
                ModSettings settings = Mod.Settings;
                bool due = ShowForTest || (settings != null && !settings.LocalIposIntroduced);
                if (!due || (Silenced && !ShowForTest))
                {
                    return;
                }

                // Once the city is up, and never over another full-screen dialog.
                if (
                    !LoadingManager.exists
                    || !LoadingManager.instance.m_loadingComplete
                    || (WelcomeBackDialog.Current != null && WelcomeBackDialog.Current.IsShown)
                    || (IpoDialog.Current != null && IpoDialog.Current.IsShown)
                    || (HeadquartersDialog.Current != null && HeadquartersDialog.Current.IsShown)
                )
                {
                    return;
                }

                ShowForTest = false;
                Build();
            }
            catch (Exception ex)
            {
                ModLog.Warn("ipo intro: show failed: " + ex);
                nextCheck = Time.unscaledTime + 10f;
            }
        }

        /// <summary>Esc, before the game acts on it: keeps Local IPOs on. False if not open.</summary>
        public bool HandleEscape()
        {
            if (!IsShown)
            {
                return false;
            }

            Answer(true);
            return true;
        }

        /// <summary>The player's answer: Local IPOs on or off, and the introduction done.</summary>
        public void Answer(bool keepOn)
        {
            ModSettings settings = Mod.EnsureSettings();
            settings.LocalIposEnabled = keepOn;
            settings.LocalIposIntroduced = true;
            Mod.SaveSettings();
            ModLog.Info("ipo intro: answered, local ipos enabled=" + keepOn);
            Close();
        }

        private void Close()
        {
            if (dialog != null && dialog.Panel != null)
            {
                Destroy(dialog.Panel.gameObject);
            }

            dialog = null;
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

        private void Build()
        {
            IpoRules rules = CompanyDesk.Current ?? new IpoRules();
            dialog = FoBannerDialog.Open(
                PanelName,
                Width,
                FoTheme.GameLoanOffer,
                Strings.Get("ipo.intro.headline"),
                Strings.Get("ipo.intro.subtitle"),
                "MoneyThumb", // not shown: a game sprite name
                Strings.Get("ipo.intro.keep"),
                () => Answer(true)
            );
            dialog.Text(
                PanelName + "Point1",
                Strings.Get("ipo.intro.point1"),
                0.875f,
                FoTheme.TextPrimary,
                8f
            );
            dialog.Text(
                PanelName + "Point2",
                Strings.Format("ipo.intro.point2", rules.ExchangeLevel, rules.MaxIposPerYear),
                0.875f,
                FoTheme.TextPrimary,
                8f
            );
            dialog.Text(
                PanelName + "Point3",
                Strings.Get("ipo.intro.point3"),
                0.875f,
                FoTheme.TextPrimary,
                16f
            );
            dialog.Buttons(
                new[] { PanelName + "Keep", PanelName + "Off" },
                new[] { Strings.Get("ipo.intro.keep"), Strings.Get("ipo.intro.off") },
                new Action[] { () => Answer(true), () => Answer(false) }
            );
            dialog.Text(
                PanelName + "Later",
                Strings.Get("ipo.intro.later"),
                0.75f,
                FoTheme.TextMuted,
                0f
            );
            dialog.Finish(16f);
            dialog.Panel.opacity = 0f;
            shownAt = Time.unscaledTime;
            ModLog.Info("ipo intro: shown");
        }
    }
}
