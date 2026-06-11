using System;
using System.Globalization;
using System.Windows.Data;

namespace CompassWpf.Converters
{
    public class ProgressBarWidthConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 3 || 
                values[0] == null || 
                values[1] == null || 
                values[2] == null ||
                values[0] == System.Windows.DependencyProperty.UnsetValue ||
                values[1] == System.Windows.DependencyProperty.UnsetValue ||
                values[2] == System.Windows.DependencyProperty.UnsetValue)
            {
                return 0.0;
            }

            try
            {
                var currentValue = System.Convert.ToDouble(values[0]);
                var totalValue = System.Convert.ToDouble(values[1]);
                var actualWidth = System.Convert.ToDouble(values[2]);

                if (totalValue <= 0 || actualWidth <= 0)
                    return 0.0;

                var percentage = currentValue / totalValue;
                var width = actualWidth * percentage;

                return Math.Max(0, Math.Min(width, actualWidth));
            }
            catch
            {
                return 0.0;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
