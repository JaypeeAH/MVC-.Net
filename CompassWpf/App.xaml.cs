using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using CompassWpf.Data;
using CompassWpf.Services;
using CompassWpf.ViewModels;
using CompassWpf.Helpers;
using CompassWpf.Models;
using CompassWpf.Views;
using System;
using System.Threading.Tasks;

namespace CompassWpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Set up unhandled exception handling
            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
            {
                var ex = args.ExceptionObject as Exception;
                ShowError("Unhandled Exception", 
                    $"An unhandled exception occurred:\n\n{ex?.Message}\n\nStack Trace:\n{ex?.StackTrace}");
            };

            DispatcherUnhandledException += (s, args) =>
            {
                ShowError("Application Error", 
                    $"An error occurred:\n\n{args.Exception.Message}\n\nStack Trace:\n{args.Exception.StackTrace}");
                args.Handled = true;
            };

            // Show splash screen
            var splashScreen = new Views.SplashScreen();
            splashScreen.Show();

            // Initialize application in background
            await Task.Run(async () => await Task.Delay(500)); // Initial delay for splash to render
            await InitializeApplicationAsync(splashScreen);
            
            // Close splash screen with fade animation
            splashScreen.CloseWithFade();
        }

        private async Task InitializeApplicationAsync(Views.SplashScreen splashScreen)
        {
            try
            {
                splashScreen.UpdateStatus("Loading configuration...", 20);
                await Task.Delay(300);
                
                var serviceCollection = new ServiceCollection();
                ConfigureServices(serviceCollection);
                _serviceProvider = serviceCollection.BuildServiceProvider();

                splashScreen.UpdateStatus("Authenticating user...", 40);
                await Task.Delay(300);
                
                // Automatically get current Windows user email
                string userEmail;
                try
                {
                    userEmail = CurrentUserHelper.GetCurrentUserEmail();
                    System.Diagnostics.Debug.WriteLine($"Detected user email: {userEmail}");
                }
                catch (Exception ex)
                {
                    ShowError("Authentication Error",
                        $"Error detecting current user:\n\n{ex.Message}\n\n" +
                        $"Please ensure you are on the corporate domain network.\n\n" +
                        $"Exception Type: {ex.GetType().Name}\n" +
                        $"Stack Trace:\n{ex.StackTrace}");
                    Shutdown();
                    return;
                }
                
                splashScreen.UpdateStatus("Connecting to database...", 60);
                await Task.Delay(300);
                
                // Verify user exists in database
                LSW_Supervisor? supervisor = null;
                try
                {
                System.Diagnostics.Debug.WriteLine("[App] Attempting to connect to database...");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        // Use the factory (registered via AddDbContextFactory) to create
                        // a short-lived context solely for the startup connection test.
                        var contextFactory = scope.ServiceProvider
                            .GetRequiredService<IDbContextFactory<CompassDbContext>>();

                        await using var dbContext = await contextFactory.CreateDbContextAsync();
                        System.Diagnostics.Debug.WriteLine("[App] Testing database connection...");

                        if (!dbContext.TestConnection())
                        {
                            throw new Exception("Database connection test failed. Cannot connect to database.");
                        }

                        System.Diagnostics.Debug.WriteLine("[App] Database connection successful!");

                        var supervisorService = scope.ServiceProvider.GetRequiredService<ISupervisorService>();
                        System.Diagnostics.Debug.WriteLine($"[App] Looking up supervisor: {userEmail}");

                        supervisor = await supervisorService.GetSupervisorByEmailAsync(userEmail);
                        System.Diagnostics.Debug.WriteLine($"[App] Supervisor lookup result: {(supervisor != null ? $"Found - {supervisor.LSW_SupervisorName}" : "Not found")}");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ERROR] App database connection: {ex.Message}");
                    
                    var innerEx = ex.InnerException;
                    var errorMessage = $"Error connecting to database:\n\n{ex.Message}";
                    
                    if (innerEx != null)
                    {
                        errorMessage += $"\n\nInner Exception:\n{innerEx.Message}";
                        System.Diagnostics.Debug.WriteLine($"[ERROR] Inner exception: {innerEx.Message}");
                    }
                    
                    errorMessage += "\n\nPlease verify:\n" +
                                   "1. Database server is accessible: WPEC5009SDSQL01\n" +
                                   "2. Database 'DBCompassWpf' exists\n" +
                                   "3. You have network access to the server\n" +
                                   "4. Connection credentials are correct\n\n" +
                                   $"Exception Type: {ex.GetType().Name}\n" +
                                   $"Stack Trace:\n{ex.StackTrace}";
                    
                    if (innerEx != null)
                    {
                        errorMessage += $"\n\nInner Stack Trace:\n{innerEx.StackTrace}";
                    }
                    
                    ShowError("Database Connection Error", errorMessage);
                    Shutdown();
                    return;
                }
                
                if (supervisor == null)
                {
                    ShowError("Access Denied",
                        $"User '{userEmail}' not found in the system.\n\n" +
                        $"Please contact your administrator to be added to the supervisor list.\n\n" +
                        $"Detected email: {userEmail}\n" +
                        $"Windows user: {CurrentUserHelper.GetCurrentUsername()}\n\n" +
                        $"To add yourself, run this SQL:\n\n" +
                        $"INSERT INTO LSW_Supervisor (Title, LSW_SupervisorName, LSW_IsActive)\n" +
                        $"VALUES ('{userEmail}', 'Your Name', 'Yes');");
                    Shutdown();
                    return;
                }

                splashScreen.UpdateStatus("Loading task data...", 80);
                await Task.Delay(300);

                // Show main window
                System.Diagnostics.Debug.WriteLine("[App] Creating main window...");
                try
                {
                    var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
                    System.Diagnostics.Debug.WriteLine("[App] MainViewModel created");
                    
                    System.Diagnostics.Debug.WriteLine("[App] Initializing MainViewModel...");
                    await mainViewModel.InitializeAsync(userEmail);
                    System.Diagnostics.Debug.WriteLine("[App] MainViewModel initialized!");
                    
                    splashScreen.UpdateStatus("Finalizing setup...", 100);
                    await Task.Delay(300);
                    
                    var mainWindow = new MainWindow(mainViewModel, userEmail);
                    System.Diagnostics.Debug.WriteLine("[App] MainWindow instance created");
                    
                    mainWindow.Show();
                    System.Diagnostics.Debug.WriteLine("[App] Main window shown successfully!");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ERROR] Failed to create/show main window: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                    if (ex.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                        System.Diagnostics.Debug.WriteLine($"[ERROR] Inner stack trace: {ex.InnerException.StackTrace}");
                    }
                    
                    ShowError("Main Window Error", 
                        $"Failed to create or initialize main window:\n\n{ex.Message}\n\n" +
                        $"Exception: {ex.GetType().Name}\n\n" +
                        $"Stack Trace:\n{ex.StackTrace}");
                    Shutdown();
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowError("Application Error",
                    $"Unexpected error during application startup:\n\n" +
                    $"{ex.GetType().Name}: {ex.Message}\n\n" +
                    $"Stack Trace:\n{ex.StackTrace}\n\n" +
                    "Please contact support with this error message.");
                Shutdown();
            }
        }

        private void ShowError(string title, string message)
        {
            try
            {
                var errorWindow = new ErrorWindow(title, message);
                errorWindow.ShowDialog();
            }
            catch
            {
                // Fallback to MessageBox if ErrorWindow fails
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Register as a factory so every operation gets its own short-lived DbContext,
            // preventing "second operation started before previous completed" errors.
            services.AddDbContextFactory<CompassDbContext>(options =>
            {
                var connectionString = Helpers.ConfigurationHelper.GetConnectionString();
                options.UseSqlServer(connectionString);

                #if DEBUG
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
                options.LogTo(message => System.Diagnostics.Debug.WriteLine($"[EF Core] {message}"));
                #endif
            });

            // Services
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<ISupervisorService, SupervisorService>();
            services.AddScoped<IDashboardService, DashboardService>();

            // ViewModels
            services.AddTransient<MainViewModel>(sp =>
            {
                var taskService       = sp.GetRequiredService<ITaskService>();
                var supervisorService = sp.GetRequiredService<ISupervisorService>();
                var dashboardService  = sp.GetRequiredService<IDashboardService>();
                var contextFactory    = sp.GetRequiredService<IDbContextFactory<CompassDbContext>>();
                return new MainViewModel(taskService, supervisorService, dashboardService, contextFactory);
            });
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
