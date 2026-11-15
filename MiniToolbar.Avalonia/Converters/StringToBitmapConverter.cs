using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Markup.Xaml.Converters;

namespace MiniToolbar.Avalonia.Converters;

public class StringToBitmapConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is string path && !string.IsNullOrWhiteSpace(path)
            ? new BitmapTypeConverter().ConvertFrom(null, culture, path)
            : null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
