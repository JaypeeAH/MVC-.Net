using AgentError.Services;
using System.Windows;

namespace AgentError.Views
{
    public partial class LoginWindow : Window
    {
        private readonly DatabaseService _db = new();

        public LoginWindow()
        {
            InitializeComponent();
            TxtEmail.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;
            var email = TxtEmail.Text.Trim();
            var password = TxtPassword.Password;

            if (string.IsNullOrEmpty(email))
            {
                ShowError("Please enter your email.");
                return;
            }

            // DEV BYPASS: use admin@dev.local / admin to skip the database
            if (email == "admin@dev.local" && password == "admin")
            {
                SessionService.CurrentUser = new AgentError.Models.Employee
                {
                    Id = 0,
                    FirstName = "Dev",
                    LastName = "Admin",
                    Email = "admin@dev.local",
                    Position = "Supervisor",
                    Role = "Admin",
                    Department = "IT",
                    IsActive = true
                };
                var mainDev = new MainWindow();
                mainDev.Show();
                Close();
                return;
            }

            try
            {
                var user = _db.AuthenticateUser(email, password);
                if (user == null)
                {
                    ShowError("No active account found with this email.");
                    return;
                }
                SessionService.CurrentUser = user;
                var main = new MainWindow();
                main.Show();
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Connection error: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
