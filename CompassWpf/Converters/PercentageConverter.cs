using System;
using System.Globalization;
using System.Windows.Data;

namespace CompassWpf.Converters
{
    public class PercentageConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2 && 
                values[0] is int completed && 
                values[1] is int total)
            {
                if (total == 0)
                    return "0";

                double percentage = ((double)completed / total) * 100;
                return percentage.ToString("F0");
            }

            return "0";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
