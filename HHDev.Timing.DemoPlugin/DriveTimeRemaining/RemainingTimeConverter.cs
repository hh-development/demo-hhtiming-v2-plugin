using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HHDev.Timing.DemoPlugin.DriveTimeRemaining;

// A car's drive time remaining, which reaches the view as seconds, in seconds or in minutes; empty for a car without one.
public sealed class RemainingTimeConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values[0] is not IConvertible remaining || values[0] is string)
        {
            return string.Empty;
        }

        var seconds = remaining.ToDouble(culture);
        return values[1] is true ? string.Format(culture, "{0:0.0} min", seconds / 60) : string.Format(culture, "{0:0} s", seconds);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => [DependencyProperty.UnsetValue, DependencyProperty.UnsetValue];
}
