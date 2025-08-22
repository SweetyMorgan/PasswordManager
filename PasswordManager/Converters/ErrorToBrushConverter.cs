using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PasswordManager.Converters
{
    public class ErrorToBrushConverter : IValueConverter
    {
        public System.Windows.Media.Brush ErrorBrush { get; set; } = System.Windows.Media.Brushes.Red;
        public System.Windows.Media.Brush InfoBrush { get; set; } = System.Windows.Media.Brushes.Green;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isError)
            {
                return isError ? ErrorBrush : InfoBrush;
            }
            return InfoBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
