using System.Windows;



namespace ExplorerAssistant
{
    public partial class App : Application
    {
        private HotkeyManager _hotkeyManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Hidden window for hotkey listening
            var hiddenWindow = new Window
            {
                Width = 0,
                Height = 0,
                ShowInTaskbar = false,
                WindowStyle = WindowStyle.None,
                Visibility = Visibility.Hidden
            };
            hiddenWindow.Show();

            _hotkeyManager = new HotkeyManager(hiddenWindow);
            _hotkeyManager.Register();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _hotkeyManager?.Unregister(); // Unregister hotkey cleanly
            base.OnExit(e);
        }
    }
}
