using System;
using System.Windows.Forms;

namespace ExplorerAssistant
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // We still use a hidden window (now a Form) to listen for the global hotkey.
            // Application.Run() with a context makes the app stay alive without a visible form.
            Application.Run(new MyCustomApplicationContext());
        }
    }

    public class MyCustomApplicationContext : ApplicationContext
    {
        private HotkeyManager _hotkeyManager;
        private Form _hiddenForm;

        public MyCustomApplicationContext()
        {
            // Create a hidden form to own the hotkey registration
            _hiddenForm = new Form
            {
                Width = 0,
                Height = 0,
                ShowInTaskbar = false,
                FormBorderStyle = FormBorderStyle.None,
                WindowState = FormWindowState.Minimized
            };
            _hiddenForm.Load += HiddenForm_Load;
            _hiddenForm.FormClosed += HiddenForm_FormClosed;

            // This is important to create the window handle
            _hiddenForm.Show();
            _hiddenForm.Hide();


        }

        private void HiddenForm_Load(object sender, EventArgs e)
        {
            _hotkeyManager = new HotkeyManager(_hiddenForm);
            _hotkeyManager.Register();
        }

        private void HiddenForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _hotkeyManager?.Unregister();
            ExitThread(); // Ensure the application exits
        }
    }
}
