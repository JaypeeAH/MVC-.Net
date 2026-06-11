using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CompassWpf.Converters
{
    public class TaskStatusToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Yes" => new SolidColorBrush(Color.FromRgb(232, 245, 233)), // Light green #E8F5E9
                    "No" => new SolidColorBrush(Color.FromRgb(255, 243, 224)),  // Light orange #FFF3E0
                    "Pending" => new SolidColorBrush(Colors.White),             // White
                    _ => new SolidColorBrush(Colors.White)
                };
            }
            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
