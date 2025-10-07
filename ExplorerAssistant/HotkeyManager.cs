using System;
using System.Windows;
using System.Windows.Interop;

namespace ExplorerAssistant
{
    public class HotkeyManager
    {
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const int VK_SPACE = 0x20;
        private const int HOTKEY_ID = 9000;
        private const int WM_HOTKEY = 0x0312;

        private readonly Window _window;
        private HwndSource _source;
        private MainWindow _popup;

        public HotkeyManager(Window window)
        {
            _window = window ?? throw new ArgumentNullException(nameof(window));
        }

        public void Register()
        {
            var helper = new WindowInteropHelper(_window);
            _source = HwndSource.FromHwnd(helper.Handle);
            _source.AddHook(HwndHook);

            NativeMethods.RegisterHotKey(helper.Handle, HOTKEY_ID, MOD_CONTROL | MOD_SHIFT, VK_SPACE);
        }

        public void Unregister()
        {
            if (_source != null)
            {
                _source.RemoveHook(HwndHook);
                NativeMethods.UnregisterHotKey(new WindowInteropHelper(_window).Handle, HOTKEY_ID);
            }
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                TogglePopup();
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void TogglePopup()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                string path = ExplorerTracker.GetCurrentFocusedExplorerPath();
                if (string.IsNullOrEmpty(path)) return;

                if (_popup == null)
                {
                    _popup = new MainWindow();
                    _popup.Topmost = true;
                    _popup.Closing += (s, e) => e.Cancel = true; // Prevent permanent close
                }

                _popup.UpdateDirectory(path);

                // Toggle visibility
                if (_popup.Visibility != Visibility.Visible)
                {
                    _popup.Visibility = Visibility.Visible;
                    _popup.Activate();
                }
                else
                {
                    _popup.Visibility = Visibility.Collapsed;
                }
            });
        }

        private static class NativeMethods
        {
            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, int vk);

            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        }
    }
}
