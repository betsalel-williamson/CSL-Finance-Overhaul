using System; // DateTime, Environment
using System.IO; // File, Path
using FinanceOverhaul.Core; // ModSettings

namespace FinanceOverhaul
{
    public static class ModLog
    {
        private static readonly object Gate = new object();
        private static string _path;

        public static string LogPath
        {
            get
            {
                if (_path != null)
                {
                    return _path;
                }

                string tmp = Environment.GetEnvironmentVariable("TMPDIR");
                if (string.IsNullOrEmpty(tmp))
                {
                    tmp = Path.GetTempPath();
                }

                _path = Path.Combine(tmp, "finance-overhaul.log");
                return _path;
            }
        }

        /// <summary>
        /// Detailed logging: always in dev builds; in release builds only with Options →
        /// "Detailed log (for bug reports)", so a player's game spends no time on it otherwise.
        /// </summary>
        public static bool Detailed
        {
            get
            {
                ModSettings settings = Mod.Settings;
                return BuildInfo.ShowDevBuildIdentity || (settings != null && settings.DetailedLog);
            }
        }

        /// <summary>A detailed line (see <see cref="Detailed"/>): what the mod did and why.</summary>
        public static void Info(string message)
        {
            if (Detailed)
            {
                Write("INFO", message);
            }
        }

        /// <summary>
        /// A line every build writes, rarely: the version, a city loaded, what its save holds, a
        /// setting changed. Kept to a handful a session.
        /// </summary>
        public static void Key(string message)
        {
            Write("INFO", message);
        }

        public static void Warn(string message)
        {
            Write("WARN", message);
        }

        private static void Write(string level, string message)
        {
            string line =
                DateTime.UtcNow.ToString("o") + " [" + level + "] " + (message ?? string.Empty);
            lock (Gate)
            {
                try
                {
                    File.AppendAllText(LogPath, line + Environment.NewLine);
                }
                catch
                {
                    // fail soft
                }
            }

            try
            {
                UnityEngine.Debug.Log("[FinanceOverhaul] " + message);
            }
            catch
            {
                // fail soft
            }
        }
    }
}
