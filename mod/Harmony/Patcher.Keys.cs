using System; // Exception
using ColossalFramework.UI; // UIMouseEventParameter, UISlider
using HarmonyLib; // Harmony

namespace FinanceOverhaul
{
    /// <summary>
    /// Hooks on the game's input: Esc closes the mod's open window or dialog (the Stock Monitor, the
    /// IPO and Headquarters dialogs), and the wheel over an unclicked Options slider scrolls the page.
    /// </summary>
    public static partial class Patcher
    {
        private static int ApplyKeyPatches(Harmony harmony)
        {
            // The game's Esc closes one thing per press and opens the pause menu when nothing is
            // left to close; the Stock Monitor takes its turn before that. SteamEscape is the
            // same list for a controller's menu button.
            return TryPatch(harmony, GameInternals.Keys.Escape, nameof(EscapePrefix), null)
                + TryPatch(harmony, GameInternals.Keys.SteamEscape, nameof(EscapePrefix), null)
                + TryPatch(harmony, GameInternals.Ui.SliderWheel, nameof(SliderWheelPrefix), null);
        }

        /// <summary>
        /// False skips the slider's own wheel handling: one of the mod's Options sliders, not
        /// clicked, lets the wheel scroll the page instead (<see cref="IpoOptions.WheelOverSlider"/>).
        /// </summary>
        private static bool SliderWheelPrefix(UISlider __instance, UIMouseEventParameter p)
        {
            try
            {
                return !IpoOptions.WheelOverSlider(__instance, p);
            }
            catch (Exception ex)
            {
                ModLog.Warn("keys: slider wheel handling failed: " + ex.Message);
                return true;
            }
        }

        /// <summary>False skips the game's own handling: the press closed the IPO dialog or the Stock Monitor.</summary>
        private static bool EscapePrefix()
        {
            try
            {
                // The dialog on top closes first.
                if (IpoDialog.Current != null && IpoDialog.Current.HandleEscape())
                {
                    return false;
                }

                if (IpoIntroDialog.Current != null && IpoIntroDialog.Current.HandleEscape())
                {
                    return false;
                }

                if (HeadquartersDialog.Current != null && HeadquartersDialog.Current.HandleEscape())
                {
                    return false;
                }

                StockMonitorHost monitor = StockMonitorHost.Current;
                return monitor == null || !monitor.HandleEscape();
            }
            catch (Exception ex)
            {
                ModLog.Warn("keys: Esc handling failed: " + ex.Message);
                return true;
            }
        }
    }
}
