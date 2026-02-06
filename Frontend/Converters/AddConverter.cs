using System.Globalization;
using System.Windows.Data;

namespace Frontend.Converters;

public class AddConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (!TryGetDouble(value, out var baseValue) ||
            !TryGetDouble(parameter, out var offset))
        {
            return value;
        }

        return baseValue + offset;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (!TryGetDouble(value, out var baseValue) ||
            !TryGetDouble(parameter, out var offset))
        {
            return value;
        }

        return baseValue - offset;
    }

    private static bool TryGetDouble(object? input, out double result)
    {
        result = 0;

        if (input == null)
            return false;

        switch (input)
        {
            case double d when !double.IsNaN(d):
                result = d;
                return true;

            case int i:
                result = i;
                return true;

            case float f:
                result = f;
                return true;

            case long l:
                result = l;
                return true;

            case decimal m:
                result = (double)m;
                return true;

            case string s:
                return double.TryParse(
                    s,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out result);

            default:
                return false;
        }
    }
}