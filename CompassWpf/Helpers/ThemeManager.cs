using System;
using System.Windows;
using System.Windows.Media;

namespace CompassWpf.Helpers
{
    public enum ThemeMode
    {
        Light,
        Dark
    }

    public class ThemeManager
    {
        private static ThemeManager? _instance;
        public static ThemeManager Instance => _instance ??= new ThemeManager();

        private ThemeMode _currentTheme = ThemeMode.Light;

        public event EventHandler<ThemeMode>? ThemeChanged;

        public ThemeMode CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    ApplyTheme(value);
                    ThemeChanged?.Invoke(this, value);
                }
            }
        }

        private ThemeManager()
        {
            ApplyTheme(_currentTheme);
        }

        public void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == ThemeMode.Light ? ThemeMode.Dark : ThemeMode.Light;
        }

        private void ApplyTheme(ThemeMode theme)
        {
            var resources = Application.Current.Resources;

            if (theme == ThemeMode.Dark)
            {
                // Dark theme colors
                resources["BackgroundColor"] = Color.FromRgb(18, 18, 18);          // #121212
                resources["SurfaceColor"] = Color.FromRgb(30, 30, 30);             // #1E1E1E
                resources["CardColor"] = Color.FromRgb(42, 42, 42);                // #2A2A2A
                resources["PrimaryTextColor"] = Color.FromRgb(255, 255, 255);      // #FFFFFF
                resources["SecondaryTextColor"] = Color.FromRgb(176, 176, 176);    // #B0B0B0
                resources["BorderColor"] = Color.FromRgb(60, 60, 60);              // #3C3C3C
                resources["HoverColor"] = Color.FromRgb(50, 50, 50);               // #323232
                
                // Convert to Brushes
                resources["BackgroundBrush"] = new SolidColorBrush((Color)resources["BackgroundColor"]);
                resources["SurfaceBrush"] = new SolidColorBrush((Color)resources["SurfaceColor"]);
                resources["CardBrush"] = new SolidColorBrush((Color)resources["CardColor"]);
                resources["PrimaryTextBrush"] = new SolidColorBrush((Color)resources["PrimaryTextColor"]);
                resources["SecondaryTextBrush"] = new SolidColorBrush((Color)resources["SecondaryTextColor"]);
                resources["BorderBrush"] = new SolidColorBrush((Color)resources["BorderColor"]);
                resources["HoverBrush"] = new SolidColorBrush((Color)resources["HoverColor"]);
            }
            else
            {
                // Light theme colors
                resources["BackgroundColor"] = Color.FromRgb(245, 247, 250);       // #F5F7FA
                resources["SurfaceColor"] = Color.FromRgb(255, 255, 255);          // #FFFFFF
                resources["CardColor"] = Color.FromRgb(255, 255, 255);             // #FFFFFF
                resources["PrimaryTextColor"] = Color.FromRgb(55, 71, 79);         // #37474F
                resources["SecondaryTextColor"] = Color.FromRgb(120, 144, 156);    // #78909C
                resources["BorderColor"] = Color.FromRgb(224, 224, 224);           // #E0E0E0
                resources["HoverColor"] = Color.FromRgb(245, 245, 245);            // #F5F5F5
                
                // Convert to Brushes
                resources["BackgroundBrush"] = new SolidColorBrush((Color)resources["BackgroundColor"]);
                resources["SurfaceBrush"] = new SolidColorBrush((Color)resources["SurfaceColor"]);
                resources["CardBrush"] = new SolidColorBrush((Color)resources["CardColor"]);
                resources["PrimaryTextBrush"] = new SolidColorBrush((Color)resources["PrimaryTextColor"]);
                resources["SecondaryTextBrush"] = new SolidColorBrush((Color)resources["SecondaryTextColor"]);
                resources["BorderBrush"] = new SolidColorBrush((Color)resources["BorderColor"]);
                resources["HoverBrush"] = new SolidColorBrush((Color)resources["HoverColor"]);
            }
        }
    }
}
