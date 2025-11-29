using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PolytechActive.Converters
{

    public class HighlightConverter : IMultiValueConverter
    {

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2 || values[0] == null || values[1] == null)
                return Brushes.Transparent;

            string cellText = values[0].ToString();
            string searchText = values[1].ToString();

            if (string.IsNullOrEmpty(searchText))
                return Brushes.Transparent;

            if (cellText.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return Brushes.Blue;
            }

            return Brushes.Transparent;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}