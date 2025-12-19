using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Kursah.Converters
{
    public class WorkHoursToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double hours)
            {
                // Очень далеко от 160 (мало часов)
                if (hours < 40)
                    return Brushes.LightBlue;

                // Приближаемся к 160
                if (hours >= 140 && hours < 160)
                    return Brushes.LightCoral;

                // Переработка (>= 160)
                if (hours >= 160)
                    return Brushes.Red;
            }

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
