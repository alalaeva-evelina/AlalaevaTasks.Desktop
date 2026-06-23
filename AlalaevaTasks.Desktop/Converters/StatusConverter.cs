using System;
using System.Globalization;
using System.Windows.Data;
using AlalaevaTasks.Core;

namespace AlalaevaTasks.Desktop.Converters
{
    public class StatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TaskItemStatus status)
            {
                return status switch
                {
                    TaskItemStatus.Новая => "Новая",
                    TaskItemStatus.Процесс => "В процессе",
                    TaskItemStatus.Завершена => "Завершена",
                    _ => status.ToString()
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