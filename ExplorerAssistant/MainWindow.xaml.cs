using System;
using System.Windows;
using System.ComponentModel; // Required for CancelEventArgs

namespace ExplorerAssistant
{
    public partial class MainWindow : Window
    {
        public MainWindow() : this(null) { } // <-- default constructor that calls the parameterized one

        public MainWindow(string path)
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(path))
                DirectoryTextBox.Text = DirectoryPrinter.GetDirectoryString(path);

            // Place window at right side of primary screen
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            this.Left = screenWidth - this.Width - 10;
            this.Top = (screenHeight - this.Height) / 2;
        }

        public void UpdateDirectory(string path)
        {
            DirectoryTextBox.Text = DirectoryPrinter.GetDirectoryString(path);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // **FIX:** When the Close button is clicked, hide the window instead of closing it.
            this.Hide();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            // **FIX:** Intercept the attempt to close the window (e.g., hitting the X button, Alt+F4).
            // Cancel the close operation and hide the window instead.
            e.Cancel = true;
            this.Hide();
        }
    }
}