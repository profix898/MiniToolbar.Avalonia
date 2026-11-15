using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace MiniToolbar.Avalonia.Converters;

/// <summary>Converts a value to a Boolean indicating whether it is non-null.</summary>
/// <remarks>Supports one-way bindings only.</remarks>
public class NullToBoolConverter : IValueConverter
{
    #region Implementation of IValueConverter

    /// <summary>Converts the source value.</summary>
    /// <param name="value">The source value.</param>
    /// <param name="targetType">The requested target type; ignored.</param>
    /// <param name="parameter">An optional converter parameter; ignored.</param>
    /// <param name="culture">The conversion culture; ignored.</param>
    /// <returns>True for any non-null value; otherwise false.</returns>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value != null;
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

    #endregion
}
