using System;
using System.Globalization;
using System.Windows.Data;

namespace AlalaevaTasks.Desktop.Converters
{
    public class OverdueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isOverdue && isOverdue)
            {
                return "⚠️ Просрочено";
            }
            return "✅ В срок";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}