using System;
using System.IO;
using System.Runtime.InteropServices;
using SHDocVw;

namespace ExplorerAssistant
{
    public static class ExplorerTracker
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public static string GetFocusedExplorerPath()
        {
            IntPtr foregroundHwnd = GetForegroundWindow();
            if (foregroundHwnd == IntPtr.Zero) return null;

            var shellWindows = new ShellWindows();

            foreach (InternetExplorer window in shellWindows)
            {
                if ((IntPtr)window.HWND != foregroundHwnd) continue;

                try
                {
                    dynamic doc = window.Document;
                    string path = doc?.Folder?.Self?.Path;

                    if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                        return path;
                }
                catch (COMException) { /* not a folder window, ignore */ }
                catch { /* other exceptions ignored */ }

                break; // we already matched foreground window
            }

            return null;
        }
    }
}
