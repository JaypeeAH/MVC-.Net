using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using WorkflowApplication.Data;
using WorkflowApplication.Services;
using WorkflowApplication.ViewModels;

namespace WorkflowApplication
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost? _host;
        public IServiceProvider ServiceProvider { get; private set; } = null!;
        public IConfiguration Configuration { get; private set; } = null!;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .WriteTo.File(
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                    "WorkflowApp", "Logs", "app-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30)
                .CreateLogger();

            // Build configuration
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            // Build host with dependency injection
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(services);
                })
                .UseSerilog()
                .Build();

            ServiceProvider = _host.Services;

            // Initialize database
            await InitializeDatabaseAsync();

            // TESTING MODE - Skip Graph Authentication
            // This version uses MOCK emails for testing without Microsoft login
            try
            {
                Log.Information("Starting in TESTING MODE (no authentication required)");

                // Create a scope for initial setup
                using (var scope = ServiceProvider.CreateScope())
                {
                    var userService = scope.ServiceProvider.GetRequiredService<UserService>();
                    await EnsureAdminUserAsync(userService);
                }
                
                // Create MainViewModel with proper service resolution
                var mainViewModel = CreateMainViewModel();
                
                // Show main window
                var mainWindow = new MainWindow
                {
                    DataContext = mainViewModel
                };
                mainWindow.Show();
                
                // Load dashboard after window is shown
                await mainViewModel.LoadDashboardCommand.ExecuteAsync(null);
                
                Log.Information("Application started in TESTING MODE - Use 'Generate Test Emails' button to create fake cases");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to initialize application");
                MessageBox.Show($"Failed to initialize: {ex.Message}\n\nPlease check logs at: %AppData%\\WorkflowApp\\Logs\\", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private MainViewModel CreateMainViewModel()
        {
            // Create services directly for the ViewModel
            var userService = ServiceProvider.GetRequiredService<UserService>();
            var caseService = ServiceProvider.GetRequiredService<CaseService>();
            var mockEmailService = ServiceProvider.GetRequiredService<MockEmailService>();
            
            return new MainViewModel(userService, caseService, mockEmailService);
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Configuration
            services.AddSingleton(Configuration);

            // Database Context
            var connectionString = Configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<WorkflowDbContext>(options =>
                options.UseSqlServer(connectionString), ServiceLifetime.Transient);

            // Logger
            services.AddSingleton(Log.Logger);

            // Services - Using Mock Service for Testing (No Authentication Required!)
            services.AddSingleton<GraphServiceInteractive>();
            services.AddTransient<UserService>();
            services.AddTransient<CaseService>();
            services.AddTransient<AssignmentRulesService>();
            services.AddTransient<SettingsService>();
            
            // Mock Email Service for Testing
            services.AddTransient<MockEmailService>();
            
            // Email Sync Service with Interactive Auth
            services.AddSingleton<EmailSyncServiceInteractive>(provider =>
            {
                var graphService = provider.GetRequiredService<GraphServiceInteractive>();
                var caseService = provider.GetRequiredService<CaseService>();
                var rulesService = provider.GetRequiredService<AssignmentRulesService>();
                var context = provider.GetRequiredService<WorkflowDbContext>();
                var logger = provider.GetRequiredService<Serilog.ILogger>();
                var attachmentsPath = Configuration["FileStorage:AttachmentsPath"] 
                    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
                        "WorkflowApp", "Attachments");

                return new EmailSyncServiceInteractive(graphService, caseService, rulesService, context, logger, attachmentsPath);
            });

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<LoginViewModel>();

            // Windows
            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                using var scope = ServiceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<WorkflowDbContext>();
                
                // Create database if it doesn't exist
                await context.Database.EnsureCreatedAsync();
                
                Log.Information("Database initialized successfully");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to initialize database");
                MessageBox.Show($"Failed to initialize database: {ex.Message}", "Database Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task EnsureAdminUserAsync(UserService userService)
        {
            try
            {
                // Try to find admin user
                var adminUser = await userService.GetUserByUsernameAsync("admin");
                
                if (adminUser == null)
                {
                    // Create default admin user
                    adminUser = new Models.User
                    {
                        Username = "admin",
                        Email = "admin@local",
                        FirstName = "System",
                        LastName = "Administrator",
                        Role = "Admin",
                        IsActive = true,
                        CreatedDate = DateTime.Now
                    };
                    
                    await userService.CreateUserAsync("admin", "admin@local", "System", "Administrator", "Admin");
                    Log.Information("Default admin user created");
                }
                
                // Auto-login
                await userService.LoginAsync("admin", "admin");
                Log.Information("Auto-login successful");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to ensure admin user");
                throw;
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }

            Log.CloseAndFlush();
            base.OnExit(e);
        }
    }
}
