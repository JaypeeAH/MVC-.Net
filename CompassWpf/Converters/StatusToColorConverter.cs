using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CompassWpf.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status.ToLower() switch
                {
                    "yes" or "completed" or "complete" => new SolidColorBrush(Color.FromRgb(102, 187, 106)), // Green
                    "pending" => new SolidColorBrush(Color.FromRgb(255, 167, 38)), // Orange
                    "incomplete" or "no" => new SolidColorBrush(Color.FromRgb(239, 83, 80)), // Red
                    _ => new SolidColorBrush(Color.FromRgb(149, 165, 166)) // Gray
                };
            }
            return new SolidColorBrush(Color.FromRgb(149, 165, 166));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
