using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace ExplorerAssistant
{
    public partial class MainWindow : Window
    {
        private const double AnimationDuration = 0.15;

        public MainWindow()
        {
            InitializeComponent();
            this.Opacity = 0;
            SetWindowPosition();
        }

        public void UpdateDirectory(string path)
        {
            DirectoryTextBox.Text = DirectoryPrinter.GetDirectoryString(path);
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e) => this.WindowState = WindowState.Minimized;

        private void MaximizeRestoreButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;
        }

        private void CloseButtonTop_Click(object sender, RoutedEventArgs e)
        {
            // Collapse instead of hiding
            this.Visibility = Visibility.Collapsed;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            this.Visibility = Visibility.Collapsed;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AnimateShow();
            StartGlowBorderAnimation();
        }

        private void SetWindowPosition()
        {
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            this.Left = screenWidth - this.Width - 50;
            this.Top = (screenHeight - this.Height) / 2;
        }

        private void AnimateShow()
        {
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(AnimationDuration))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            this.BeginAnimation(OpacityProperty, fadeIn);
        }

        private void StartGlowBorderAnimation()
        {
            var gradientBrush = GlowBorder.BorderBrush as LinearGradientBrush;
            if (gradientBrush == null) return;

            var storyboard = new Storyboard { RepeatBehavior = RepeatBehavior.Forever };
            for (int i = 0; i < gradientBrush.GradientStops.Count; i++)
            {
                var gs = gradientBrush.GradientStops[i];
                var anim = new DoubleAnimation(gs.Offset, gs.Offset + 1.0, TimeSpan.FromSeconds(5))
                {
                    RepeatBehavior = RepeatBehavior.Forever
                };
                Storyboard.SetTarget(anim, gs);
                Storyboard.SetTargetProperty(anim, new PropertyPath(GradientStop.OffsetProperty));
                storyboard.Children.Add(anim);
            }
            storyboard.Begin(GlowBorder, true);
        }
    }
}
