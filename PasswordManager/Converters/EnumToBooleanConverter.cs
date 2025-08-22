using System;
using System.Globalization;
using System.Windows.Data;

namespace PasswordManager.Converters
{
    public class EnumToBooleanConverter : IValueConverter
    {
        // enum value -> bool (for IsChecked)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return false;
            string enumString = parameter.ToString();
            if (!Enum.IsDefined(value.GetType(), value))
                return false;
            object enumValue = Enum.Parse(value.GetType(), enumString);
            return enumValue.Equals(value);
        }

        // bool back to enum value
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter == null)
                return System.Windows.Data.Binding.DoNothing;
            string enumString = parameter.ToString();
            if ((bool)value)
                return Enum.Parse(targetType, enumString);
            return System.Windows.Data.Binding.DoNothing;
        }
    }
}
