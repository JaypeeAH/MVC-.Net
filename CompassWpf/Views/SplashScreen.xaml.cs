using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace CompassWpf.Views
{
    public partial class SplashScreen : Window
    {
        public SplashScreen()
        {
            InitializeComponent();
            Loaded += SplashScreen_Loaded;
        }

        private async void SplashScreen_Loaded(object sender, RoutedEventArgs e)
        {
            await AnimateProgress();
        }

        private async Task AnimateProgress()
        {
            var steps = new[]
            {
                ("Loading configuration...", 20),
                ("Connecting to database...", 40),
                ("Authenticating user...", 60),
                ("Loading task data...", 80),
                ("Finalizing setup...", 100)
            };

            foreach (var (message, progress) in steps)
            {
                StatusText.Text = message;
                await AnimateProgressBar(progress);
                await Task.Delay(500); // Smooth transition between steps
            }
        }

        private Task AnimateProgressBar(double targetWidth)
        {
            var tcs = new TaskCompletionSource<bool>();
            
            var animation = new DoubleAnimation
            {
                To = targetWidth * 3.5, // 350px width = 100%
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            animation.Completed += (s, e) => tcs.SetResult(true);
            
            ProgressBar.BeginAnimation(WidthProperty, animation);
            
            return tcs.Task;
        }

        public void UpdateStatus(string message, int progress)
        {
            Dispatcher.Invoke(() =>
            {
                StatusText.Text = message;
                _ = AnimateProgressBar(progress);
            });
        }

        public void CloseWithFade()
        {
            var fadeOut = new DoubleAnimation
            {
                From = 1.0,
                To = 0.0,
                Duration = TimeSpan.FromMilliseconds(300)
            };

            fadeOut.Completed += (s, e) => Close();
            BeginAnimation(OpacityProperty, fadeOut);
        }
    }
}
