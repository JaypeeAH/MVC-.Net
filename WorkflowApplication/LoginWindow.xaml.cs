using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using WorkflowApplication.ViewModels;

namespace WorkflowApplication;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        
        // Set DataContext with login completion callback
        var app = (App)Application.Current;
        var userService = app.ServiceProvider.GetRequiredService<Services.UserService>();
        
        this.DataContext = new LoginViewModel(userService, OnLoginComplete);
    }

    private void OnLoginComplete(bool success)
    {
        if (success)
        {
            // Login successful - open main window
            var app = (App)Application.Current;
            var mainWindow = app.ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
            this.Close();
        }
        else
        {
            // Login cancelled or failed - close application
            Application.Current.Shutdown();
        }
    }
}
