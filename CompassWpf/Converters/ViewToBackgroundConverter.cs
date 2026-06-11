using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CompassWpf.Converters
{
    public class ViewToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string currentView && parameter is string viewName)
            {
                if (currentView == viewName)
                {
                    // Active view - return highlight color
                    return new SolidColorBrush(Color.FromRgb(92, 107, 192)); // #5C6BC0
                }
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
