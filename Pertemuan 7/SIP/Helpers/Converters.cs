using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using SIP.Models;

namespace SIP.Helpers;

/// <summary>Mengubah kode warna hex (#RRGGBB) menjadi brush.</summary>
public class HexToBrushConverter : IValueConverter
{
    private static readonly Dictionary<string, SolidColorBrush> Cache = new();

    public static SolidColorBrush ToBrush(string? hex)
    {
        hex = string.IsNullOrWhiteSpace(hex) ? "#3B82F6" : hex;
        if (Cache.TryGetValue(hex, out var brush)) return brush;
        try
        {
            brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        }
        catch (FormatException)
        {
            brush = new SolidColorBrush(Colors.SlateGray);
        }
        brush.Freeze();
        Cache[hex] = brush;
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => ToBrush(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => Binding.DoNothing;
}

/// <summary>Warna badge status milestone. Teks status tetap ditampilkan, jadi status tidak hanya dibedakan dengan warna.</summary>
public class StatusToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => (value as string) switch
    {
        MilestoneStatus.Berjalan => HexToBrushConverter.ToBrush("#2563EB"),
        MilestoneStatus.Tercapai => HexToBrushConverter.ToBrush("#16A34A"),
        MilestoneStatus.Dibatalkan => HexToBrushConverter.ToBrush("#DC2626"),
        "Nonaktif" => HexToBrushConverter.ToBrush("#DC2626"),
        "Aktif" => HexToBrushConverter.ToBrush("#16A34A"),
        Prioritas.Tinggi => HexToBrushConverter.ToBrush("#DC2626"),
        Prioritas.Sedang => HexToBrushConverter.ToBrush("#D97706"),
        _ => HexToBrushConverter.ToBrush("#64748B"),
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => Binding.DoNothing;
}

/// <summary>true → Visible. Dengan ConverterParameter="Invert", true → Collapsed.</summary>
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value switch
        {
            bool b => b,
            int i => i > 0,
            string s => !string.IsNullOrWhiteSpace(s),
            null => false,
            _ => true,
        };
        if (parameter as string == "Invert") flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => Binding.DoNothing;
}
