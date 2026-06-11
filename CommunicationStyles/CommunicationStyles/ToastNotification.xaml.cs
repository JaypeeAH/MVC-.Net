using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace CommunicationStyles
{
    public partial class ToastNotification : Window
    {
        private readonly DispatcherTimer _closeTimer;

        public enum ToastKind { Success, Error }

        public ToastNotification(string title, string typeLabel, string filePath, ToastKind kind = ToastKind.Success)
        {
            InitializeComponent();

            TitleText.Text = title;
            TypeText.Text  = typeLabel;
            PathText.Text  = filePath;

            // Palette: green for success, red for error
            if (kind == ToastKind.Error)
            {
                IconText.Text = "?";
                ApplyAccent(Color.FromRgb(0xC0, 0x39, 0x2B), Color.FromRgb(0xE7, 0x4C, 0x3C));
            }
            else
            {
                ApplyAccent(Color.FromRgb(0x27, 0xAE, 0x60), Color.FromRgb(0x2E, 0xCC, 0x71));
            }

            // Auto-close after animation completes (?2.7 s)
            _closeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2750) };
            _closeTimer.Tick += (_, _) => { _closeTimer.Stop(); Close(); };

            Loaded += OnLoaded;
        }

        private void ApplyAccent(Color c1, Color c2)
        {
            IconGrad1.Color   = c1;
            IconGrad2.Color   = c2;
            AccentStop1.Color = c1;
            AccentStop2.Color = c2;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Position: bottom-right corner above the taskbar
            var screen = SystemParameters.WorkArea;
            Left = screen.Right  - ActualWidth  - 20;
            Top  = screen.Bottom - ActualHeight - 20;

            // Play the slide-up + fade-in/out storyboard
            var sb = (Storyboard)Resources["ToastAnim"];
            sb.Completed += (_, _) => { _closeTimer.Stop(); Close(); };
            sb.Begin();

            _closeTimer.Start();
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            _closeTimer.Stop();
            Close();
        }

        // ?? Convenience factory ????????????????????????????????????????????
        public static void ShowSuccess(string typeLabel, string filePath)
        {
            var toast = new ToastNotification("Export Successful", typeLabel, filePath, ToastKind.Success);
            toast.Show();
        }

        public static void ShowError(string typeLabel, string message)
        {
            var toast = new ToastNotification("Export Failed", typeLabel, message, ToastKind.Error);
            toast.Show();
        }
    }
}
