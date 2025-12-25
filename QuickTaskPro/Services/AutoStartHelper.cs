using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QuickTaskPro.Services
{
    internal static class AutoStartHelper
    {
        private const string RunRegPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string AppName = "QuickTaskPro";

        public static bool IsEnabled()
        {
            using (RegistryKey runKey = Registry.CurrentUser.OpenSubKey(RunRegPath, writable: false))
            {
                if (runKey == null) return false;
                string currentValue = runKey.GetValue(AppName)?.ToString();
                if (string.IsNullOrWhiteSpace(currentValue)) return false;
                string exePath = Quote(Application.ExecutablePath);
                return string.Equals(currentValue, exePath, StringComparison.OrdinalIgnoreCase);
            }
        }

        public static void Enable()
        {
            using (RegistryKey runKey = Registry.CurrentUser.OpenSubKey(RunRegPath, writable: true) ?? Registry.CurrentUser.CreateSubKey(RunRegPath))
            {
                runKey?.SetValue(AppName, Quote(Application.ExecutablePath));
            }
        }

        public static void Disable()
        {
            using (RegistryKey runKey = Registry.CurrentUser.OpenSubKey(RunRegPath, writable: true))
            {
                runKey?.DeleteValue(AppName, throwOnMissingValue: false);
            }
        }

        private static string Quote(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return path;
            return path.StartsWith("\"") ? path : "\"" + path + "\"";
        }
    }
}
