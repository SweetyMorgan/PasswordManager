using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PasswordManager.Converters
{
    public class NullOrEmptyToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Возвращает Visibility.Collapsed, если строка null или пуста, иначе Visibility.Visible
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isVisible = value is string str && !string.IsNullOrWhiteSpace(str);
            return isVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
