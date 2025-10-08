using System;
using System.Windows.Forms;

namespace ExplorerAssistant
{
    public class HotkeyManager
    {
        private const int MOD_CONTROL = 0x0002;
        private const int MOD_SHIFT = 0x0004;
        private const int VK_SPACE = 0x20;
        private const int HOTKEY_ID = 9000;
        private const int WM_HOTKEY = 0x0312;

        private readonly Form _window;
        private MainForm _popup;
        private NativeWindowHooker _hooker; // Field to hold onto the hooker

        public HotkeyManager(Form window)
        {
            _window = window ?? throw new ArgumentNullException(nameof(window));
        }

        // A helper class to get the WndProc messages from our hidden form
        private class NativeWindowHooker : NativeWindow
        {
            public event EventHandler HotkeyPressed;

            public NativeWindowHooker(Form form)
            {
                // Assign the form's handle to this NativeWindow instance
                // so we can intercept its messages.
                AssignHandle(form.Handle);
            }

            protected override void WndProc(ref Message m)
            {
                // Let the base class process the message
                base.WndProc(ref m);

                // Check if the message is our specific hotkey press
                if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
                {
                    // Raise the event if it is
                    HotkeyPressed?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public void Register()
        {
            // Create an instance of our hooker, which will start listening to
            // the hidden form's window messages.
            _hooker = new NativeWindowHooker(_window);
            _hooker.HotkeyPressed += OnHotkeyPressed;

            NativeMethods.RegisterHotKey(_window.Handle, HOTKEY_ID, MOD_CONTROL | MOD_SHIFT, VK_SPACE);
        }

        private void OnHotkeyPressed(object sender, EventArgs e)
        {
            TogglePopup();
        }

        public void Unregister()
        {
            NativeMethods.UnregisterHotKey(_window.Handle, HOTKEY_ID);
            _hooker?.ReleaseHandle(); // Clean up the handle hook
        }

        private void TogglePopup()
        {
            // Use Invoke to ensure this runs on the UI thread
            _window.Invoke(new Action(() =>
            {
                string path = ExplorerTracker.GetCurrentFocusedExplorerPath();
                if (string.IsNullOrEmpty(path)) return;

                if (_popup == null || _popup.IsDisposed)
                {
                    _popup = new MainForm();
                    _popup.TopMost = true;
                }

                _popup.UpdateDirectory(path);

                if (!_popup.Visible)
                {
                    _popup.Show();
                    _popup.Activate();
                }
                else
                {
                    _popup.Hide();
                }
            }));
        }

        private static class NativeMethods
        {
            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        }
    }
}

