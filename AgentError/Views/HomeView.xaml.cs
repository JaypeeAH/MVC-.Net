using AgentError.Services;
using System.Windows;
using System.Windows.Controls;

namespace AgentError.Views
{
    public partial class HomeView : UserControl
    {
        private readonly DatabaseService _db = new();

        public HomeView()
        {
            InitializeComponent();
            Loaded += HomeView_Loaded;
        }

        private void HomeView_Loaded(object sender, RoutedEventArgs e)
        {
            var user = SessionService.CurrentUser;
            if (user == null) return;

            TxtGreeting.Text = $"Welcome back, {user.FirstName}! ??";
            TxtSubtitle.Text = $"{user.Position} · {user.Department}  |  {DateTime.Now:dddd, MMMM d yyyy}";

            try
            {
                int? supId = SessionService.IsSupervisor ? user.Id : user.SupervisorId;
                var (total, coached, amount) = _db.GetSummaryStats(supId);
                TxtTotalErrors.Text = total.ToString("N0");
                TxtCoached.Text = coached.ToString("N0");
                TxtAmount.Text = amount.ToString("C0");

                var errors = SessionService.IsSupervisor
                    ? _db.GetErrorsBySupervisor(user.Id)
                    : _db.GetErrorsByAgent(user.Id);

                DgRecent.ItemsSource = errors.Take(10).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data:\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            // Show add button only for supervisors
            BtnGoAdd.Visibility = SessionService.IsSupervisor ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnGoAdd_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mw)
                mw.NavigateTo("AddError");
        }

        private void BtnGoErrors_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mw)
                mw.NavigateTo("MyErrors");
        }

        private void BtnGoDashboard_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mw)
                mw.NavigateTo("Dashboard");
        }
    }
}
