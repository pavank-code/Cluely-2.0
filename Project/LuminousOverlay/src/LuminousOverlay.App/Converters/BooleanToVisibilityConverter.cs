using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace LuminousOverlay.Converters;

public sealed class BooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool flag)
        {
            var inversionRequested = string.Equals(parameter as string, "Invert", StringComparison.OrdinalIgnoreCase);
            var valueToUse = inversionRequested ? !flag : flag;
            return valueToUse ? Visibility.Visible : Visibility.Collapsed;
        }

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) => value is Visibility visibility && visibility == Visibility.Visible;
}
