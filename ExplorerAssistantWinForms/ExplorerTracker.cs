using System;
using System.IO;
using System.Runtime.InteropServices;
using SHDocVw;

namespace ExplorerAssistant
{
    public static class ExplorerTracker
    {
        // This file requires no changes, just the COM reference.
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public static string GetCurrentFocusedExplorerPath()
        {
            IntPtr hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero) return null;

            var shellWindows = new SHDocVw.ShellWindows();
            foreach (SHDocVw.InternetExplorer ie in shellWindows)
            {
                if ((IntPtr)ie.HWND == hwnd)
                {
                    try
                    {
                        dynamic doc = ie.Document;
                        string path = doc?.Folder?.Self?.Path;
                        if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                            return path;
                    }
                    catch { }
                }
            }
            return null;
        }
    }
}
