using System.ComponentModel;
using System.Diagnostics;

namespace QLKS.Helpes
{
    internal static class DesignTimeHelper
    {
        public static bool IsInDesignMode(Control? control = null)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return true;
            }

            for (Control? current = control; current != null; current = current.Parent)
            {
                if (current.Site?.DesignMode == true)
                {
                    return true;
                }
            }

            string processName = Process.GetCurrentProcess().ProcessName;
            return processName.Equals("devenv", StringComparison.OrdinalIgnoreCase) ||
                   processName.Contains("XDesProc", StringComparison.OrdinalIgnoreCase) ||
                   processName.Contains("DesignToolsServer", StringComparison.OrdinalIgnoreCase);
        }
    }
}
