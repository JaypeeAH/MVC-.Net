using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace CompassWpf.Views
{
    public partial class NotificationWindow : Window
    {
        private DispatcherTimer? _autoCloseTimer;

        public enum NotificationType
        {
            Success,
            Error,
            Warning,
            Info
        }

        public NotificationWindow(string title, string message, NotificationType type = NotificationType.Success, int autoCloseDurationSeconds = 3)
        {
            InitializeComponent();

            TitleText.Text = title;
            MessageText.Text = message;

            ConfigureNotificationType(type);
            PositionWindow();
            AnimateIn();

            if (autoCloseDurationSeconds > 0)
            {
                _autoCloseTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(autoCloseDurationSeconds)
                };
                _autoCloseTimer.Tick += (s, e) =>
                {
                    _autoCloseTimer.Stop();
                    AnimateOut();
                };
                _autoCloseTimer.Start();
            }
        }

        private void ConfigureNotificationType(NotificationType type)
        {
            var border = (Border)this.Content;
            var gradientBrush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };

            switch (type)
            {
                case NotificationType.Success:
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(102, 187, 106), 0));
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(76, 175, 80), 1));
                    IconPath.Data = Geometry.Parse("M12,2A10,10 0 0,1 22,12A10,10 0 0,1 12,22A10,10 0 0,1 2,12A10,10 0 0,1 12,2M11,16.5L18,9.5L16.59,8.09L11,13.67L7.91,10.59L6.5,12L11,16.5Z");
                    break;

                case NotificationType.Error:
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(239, 83, 80), 0));
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(229, 57, 53), 1));
                    IconPath.Data = Geometry.Parse("M12,2C17.53,2 22,6.47 22,12C22,17.53 17.53,22 12,22C6.47,22 2,17.53 2,12C2,6.47 6.47,2 12,2M15.59,7L12,10.59L8.41,7L7,8.41L10.59,12L7,15.59L8.41,17L12,13.41L15.59,17L17,15.59L13.41,12L17,8.41L15.59,7Z");
                    break;

                case NotificationType.Warning:
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(255, 167, 38), 0));
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(251, 140, 0), 1));
                    IconPath.Data = Geometry.Parse("M13,14H11V10H13M13,18H11V16H13M1,21H23L12,2L1,21Z");
                    break;

                case NotificationType.Info:
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(66, 165, 245), 0));
                    gradientBrush.GradientStops.Add(new GradientStop(Color.FromRgb(33, 150, 243), 1));
                    IconPath.Data = Geometry.Parse("M13,9H11V7H13M13,17H11V11H13M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2Z");
                    break;
            }

            border.Background = gradientBrush;
        }

        private void PositionWindow()
        {
            var workArea = SystemParameters.WorkArea;
            Left = workArea.Right - Width - 20;
            Top = workArea.Bottom - Height - 20;
        }

        private void AnimateIn()
        {
            var slideIn = new DoubleAnimation
            {
                From = SystemParameters.WorkArea.Bottom,
                To = SystemParameters.WorkArea.Bottom - Height - 20,
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            BeginAnimation(TopProperty, slideIn);
            BeginAnimation(OpacityProperty, fadeIn);
        }

        private void AnimateOut()
        {
            var slideOut = new DoubleAnimation
            {
                To = SystemParameters.WorkArea.Bottom,
                Duration = TimeSpan.FromSeconds(0.4),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var fadeOut = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3)
            };

            slideOut.Completed += (s, e) => Close();

            BeginAnimation(TopProperty, slideOut);
            BeginAnimation(OpacityProperty, fadeOut);
        }

        public static void Show(string title, string message, NotificationType type = NotificationType.Success, int autoCloseDurationSeconds = 3)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var notification = new NotificationWindow(title, message, type, autoCloseDurationSeconds);
                notification.Show();
            });
        }
    }
}
