using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Markup.Xaml.Converters;

namespace MiniToolbar.Avalonia.Converters;

/// <summary>Converts image path strings using Avalonia bitmap conversion.</summary>
/// <remarks>Supports one-way bindings only.</remarks>
public class StringToBitmapConverter : IValueConverter
{
    /// <summary>Converts the source value.</summary>
    /// <param name="value">The source value.</param>
    /// <param name="targetType">The requested target type; ignored.</param>
    /// <param name="parameter">An optional converter parameter; ignored.</param>
    /// <param name="culture">The culture passed to Avalonia bitmap conversion.</param>
    /// <returns>The image returned by Avalonia bitmap conversion, or null for non-string, empty, or whitespace input.</returns>
    /// <remarks>Use absolute avares:// URIs for embedded resources. Image loading and invalid-path exceptions from Avalonia propagate to the caller.</remarks>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is string path && !string.IsNullOrWhiteSpace(path)
            ? new BitmapTypeConverter().ConvertFrom(null, culture, path)
            : null;
    }

    /// <summary>Rejects reverse conversion.</summary>
    /// <param name="value">The target value; ignored.</param>
    /// <param name="targetType">The requested target type; ignored.</param>
    /// <param name="parameter">An optional converter parameter; ignored.</param>
    /// <param name="culture">The conversion culture; ignored.</param>
    /// <returns>This method always throws.</returns>
    /// <exception cref="NotSupportedException">Reverse conversion is not supported.</exception>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
