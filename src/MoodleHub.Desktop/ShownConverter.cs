using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MoodleHub.Desktop
{
    /// <summary>Visible for true and for any value that != null, zero or an empty string.</summary>
    public class ShownConverter : IValueConverter
    {
        public bool Invert { get; set; }

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var shown = value switch
            {
                null => false,
                bool flag => flag,
                string text => text.Length > 0,
                int count => count > 0,
                _ => true,
            };
            return shown != Invert ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
