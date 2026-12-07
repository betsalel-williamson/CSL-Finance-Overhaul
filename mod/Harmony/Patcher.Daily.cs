using System; // Exception
using HarmonyLib; // AccessTools, Harmony

// Game classes used without a using (global namespace, Assembly-CSharp): EconomyManager

namespace FinanceOverhaul
{
    /// <summary>Hooks on the game's daily steps: ticker feed and open orders on the investments step, bond payments on the economy step.</summary>
    public static partial class Patcher
    {
        private static int ApplyDailyPatches(Harmony harmony)
        {
            int ticker = TryPatch(
                harmony,
                AccessTools.Method(typeof(EconomyManager), "SimulationStepInvestments"),
                null,
                nameof(TickerSimulationStepPostfix)
            );
            TryPatch(
                harmony,
                AccessTools.Method(typeof(EconomyManager), "SimulationStepInvestments"),
                nameof(StressStepPrefix),
                nameof(StressStepPostfix)
            );
            // Bonds are paid on the economy step: the game skips the investments step until the
            // Stock Exchange is unlocked (scenario 89).
            TryPatch(
                harmony,
                AccessTools.Method(typeof(EconomyManager), "SimulationStepImpl"),
                null,
                nameof(EconomyStepPostfix)
            );
            // Game bug: a loaded investment table lists used slots as free (scenario 51).
            TryPatch(
                harmony,
                AccessTools.Method(typeof(EconomyManager), "DeserializeInvestments"),
                null,
                nameof(RepairFreeSlotsPostfix)
            );
            return ticker;
        }

        /// <summary>
        /// Game UI tests: act as if the game never ran its investments step, as in a city
        /// without the Stock Exchange unlocked.
        /// </summary>
        internal static bool TestInvestmentsLocked;

        // __0 is the game's subStep: 0 while the simulation is paused and 1000 while a city
        // loads, when the game's own economy step does nothing either.
        private static void EconomyStepPostfix(int __0)
        {
            if (__0 == 0 || __0 == 1000)
            {
                return;
            }

            try
            {
                BondDesk.OnEconomyStepped();
            }
            catch (Exception ex)
            {
                ModLog.Warn("bonds: daily payments failed: " + ex.Message);
            }
        }

        private static void TickerSimulationStepPostfix()
        {
            if (TestInvestmentsLocked)
            {
                return;
            }

            try
            {
                TickerFeed.OnInvestmentsStepped();
            }
            catch
            {
                // fail soft — never break simulation ticks
            }

            try
            {
                OrderDesk.OnInvestmentsStepped();
            }
            catch (Exception ex)
            {
                ModLog.Warn("orders: daily check failed: " + ex.Message);
            }

            try
            {
                CompanyDesk.OnInvestmentsStepped();
            }
            catch (Exception ex)
            {
                ModLog.Warn("ipo: daily scan failed: " + ex.Message);
            }
        }
    }
}
