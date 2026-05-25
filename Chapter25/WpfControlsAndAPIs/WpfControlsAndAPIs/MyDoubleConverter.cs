using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfControlsAndAPIs
{
    class MyDoubleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Преобразовать значение double в int.
            double doubleValue = (double)value;
            int intValue = (int)doubleValue;
            return intValue;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Поскольку заботиться о "двунаправленной" привязке не нужно, просто возвратить значение value.
            return value;
        }
    }
}
