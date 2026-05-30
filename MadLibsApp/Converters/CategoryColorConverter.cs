using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MadLibsApp.Converters;

public class CategoryColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        var category = value as string;

        return category switch
        {
            "Animals" => Color.FromRgb(0x5B, 0x8C, 0x5A),
            "Adventure" => Color.FromRgb(0x4A, 0x90, 0xD9),
            "Fantasy" => Color.FromRgb(0x7B, 0x68, 0xAE),
            "School" => Color.FromRgb(0xE8, 0x85, 0x3D),
            "Food" => Color.FromRgb(0xD4, 0x62, 0x6E),
            "Sports" => Color.FromRgb(0xB2, 0x22, 0x34),
            _ => Color.FromRgb(0xB2, 0x22, 0x34)
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter,
        System.Globalization.CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}