using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace App_prueba_10.Converters;

public class InverseBoolConverter:IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue; // invierte el valor true/false

        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;

        return false;
    }
}