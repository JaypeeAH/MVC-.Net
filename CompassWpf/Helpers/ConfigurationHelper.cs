using System;
using System.IO;
using System.Text.Json;

namespace CompassWpf.Helpers
{
    public class AppSettings
    {
        public ConnectionStrings ConnectionStrings { get; set; } = new();
        public AppConfiguration AppConfiguration { get; set; } = new();
    }

    public class ConnectionStrings
    {
        public string DefaultConnection { get; set; } = string.Empty;
    }

    public class AppConfiguration
    {
        public bool AutoLoadDailyTasks { get; set; } = true;
        public int TaskRefreshIntervalMinutes { get; set; } = 5;
        public bool EnableNotifications { get; set; } = true;
    }

    public static class ConfigurationHelper
    {
        private static AppSettings? _settings;
        private static readonly string ConfigFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, 
            "appsettings.json");

        public static AppSettings GetSettings()
        {
            if (_settings == null)
            {
                LoadSettings();
            }
            return _settings ?? new AppSettings();
        }

        private static void LoadSettings()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    var json = File.ReadAllText(ConfigFilePath);
                    _settings = JsonSerializer.Deserialize<AppSettings>(json);
                }
                else
                {
                    // Create default settings file
                    _settings = new AppSettings
                    {
                        ConnectionStrings = new ConnectionStrings
                        {
                            DefaultConnection = "Data Source=WPEC5009SDSQL01;Initial Catalog=DBCompass;Persist Security Info=True;User ID=SA-CHIPCSSRp.WPSQL01;Password=KYM@fDm6BxAUWnWC;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=True;Application Name=CompassWpf;Command Timeout=0"
                        },
                        AppConfiguration = new AppConfiguration
                        {
                            AutoLoadDailyTasks = true,
                            TaskRefreshIntervalMinutes = 5,
                            EnableNotifications = true
                        }
                    };
                    SaveSettings(_settings);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
                _settings = new AppSettings();
            }
        }

        private static void SaveSettings(AppSettings settings)
        {
            try
            {
                var options = new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                };
                var json = JsonSerializer.Serialize(settings, options);
                File.WriteAllText(ConfigFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public static string GetConnectionString()
        {
            return GetSettings().ConnectionStrings.DefaultConnection;
        }
    }
}
