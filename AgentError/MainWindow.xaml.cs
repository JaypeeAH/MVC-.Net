using AgentError.Services;
using AgentError.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AgentError
{
    public partial class MainWindow : Window
    {
        private readonly Button[] _navButtons;

        public MainWindow()
        {
            InitializeComponent();
            _navButtons = new[] { BtnNavHome, BtnNavAddError, BtnNavMyErrors, BtnNavDashboard };
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user != null)
            {
                TxtUserBadge.Text = $"{user.FullName}\n{user.Position} · {user.Department}";
                BtnNavAddError.Visibility = SessionService.IsSupervisor
                    ? Visibility.Visible : Visibility.Collapsed;
            }
            NavigateTo("Home");
        }

        public void NavigateTo(string page)
        {
            foreach (var btn in _navButtons)
            {
                bool isActive = btn.Tag?.ToString() == page;
                btn.Background = isActive
                    ? new SolidColorBrush(Color.FromRgb(59, 130, 246))
                    : new SolidColorBrush(Colors.Transparent);
                btn.Foreground = isActive
                    ? new SolidColorBrush(Colors.White)
                    : new SolidColorBrush(Color.FromRgb(148, 163, 184));
                btn.FontWeight = isActive ? FontWeights.SemiBold : FontWeights.Normal;
            }

            MainContent.Content = page switch
            {
                "Home" => new HomeView(),
                "AddError" => new AddErrorView(),
                "MyErrors" => new MyErrorsView(),
                "Dashboard" => new DashboardView(),
                _ => new HomeView()
            };
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string page)
                NavigateTo(page);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionService.CurrentUser = null;
            var login = new LoginWindow();
            login.Show();
            Close();
        }
    }
}