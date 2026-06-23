using System;
using System.Globalization;
using System.Windows.Data;
using AlalaevaTasks.Core;

namespace AlalaevaTasks.Desktop.Converters
{
    public class PriorityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TaskPriority priority)
            {
                return priority switch
                {
                    TaskPriority.Низкий => "🟢 Низкий",
                    TaskPriority.Средний => "🔵 Средний",
                    TaskPriority.Высокий => "🔶 Высокий",
                    TaskPriority.Критический => "🔴 Критический",
                    _ => priority.ToString()
                };
            }
            return value?.ToString() ?? "Неизвестно";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}