using System; // Exception
using UnityEngine; // GameObject

// Game classes used without a using (global namespace, Assembly-CSharp): LoadingManager

namespace FinanceOverhaul
{
    /// <summary>
    /// The mod's one root object: it holds every surface's per-frame component (the LED boards
    /// on each Stock Exchange, fed from <see cref="TickerFeed.Current"/>, the Investments list
    /// and cards, the dialogs, the Stock Monitor). Hot-reload safe: a single root found by name
    /// and replaced, destroyed with its textures and materials on unload or disable. Named for
    /// the boards it began with.
    /// </summary>
    public static class TickerBoards
    {
        public const string RootName = "FinanceOverhaulTickerRoot";

        private static GameObject root;

        /// <summary>Main thread: after level load and after hot reload (PatchAll).</summary>
        public static void Ensure()
        {
            try
            {
                if (!LoadingManager.exists || !LoadingManager.instance.m_loadingComplete)
                {
                    return;
                }

                DestroyAll();
                root = new GameObject(RootName);
                root.AddComponent<TickerOverlay>();
                root.AddComponent<PortfolioOrders>();
                root.AddComponent<CityBondsSection>();
                root.AddComponent<CompanyCards>();
                root.AddComponent<InvestmentsList>();
                root.AddComponent<InvestmentsWheel>();
                root.AddComponent<WelcomeBackDialog>();
                root.AddComponent<BondDueDialog>();
                root.AddComponent<IpoDialog>();
                root.AddComponent<IpoIntroDialog>();
                root.AddComponent<HeadquartersDialog>();
                root.AddComponent<IpoFireworks>();
                root.AddComponent<CompanyBuildingPanel>();
                root.AddComponent<CompanySitePanels>();
                root.AddComponent<CompanyAreaTab>();
                root.AddComponent<ChirpNoticePoster>();
                root.AddComponent<StockMonitorHost>();
                if (BuildInfo.ShowDevBuildIdentity)
                {
                    root.AddComponent<DevCapture>();
                    root.AddComponent<FrameRecorder>();
                    root.AddComponent<UiTestRunner>();
                }
                ModLog.Info("ticker: overlay attached");
            }
            catch (Exception ex)
            {
                ModLog.Warn("ticker: overlay attach failed: " + ex.Message);
            }
        }

        /// <summary>Level unload, mod disable, hot reload. Also removes roots left by older assemblies.</summary>
        public static void DestroyAll()
        {
            try
            {
                VanillaBoards.RestoreAll();
                if (root != null)
                {
                    UnityEngine.Object.Destroy(root);
                    root = null;
                }

                GameObject stale;
                while ((stale = GameObject.Find(RootName)) != null)
                {
                    stale.name = RootName + " (destroying)";
                    UnityEngine.Object.Destroy(stale);
                }
            }
            catch
            {
                // fail soft
            }
        }
    }
}
