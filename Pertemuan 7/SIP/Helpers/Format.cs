using System.Globalization;

namespace SIP.Helpers;

public static class Format
{
    public static readonly CultureInfo Indonesia = CultureInfo.GetCultureInfo("id-ID");

    /// <summary>Tampilan angka gaya Indonesia: 5000000 → "5.000.000", 71.5 → "71,5".</summary>
    public static string Angka(decimal value) => value.ToString("#,##0.##", Indonesia);

    /// <summary>Angka untuk diisi ulang ke form (tanpa pemisah ribuan agar dapat diparse kembali).</summary>
    public static string AngkaInput(decimal? value) => value?.ToString("0.##", Indonesia) ?? string.Empty;

    /// <summary>
    /// Menerima koma atau titik sebagai pemisah desimal ("71,5" atau "71.5").
    /// Pemisah ribuan ditolak agar "1.500" tidak ditafsirkan berbeda-beda.
    /// </summary>
    public static bool TryParseAngka(string? text, out decimal value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        var normal = text.Trim().Replace(" ", string.Empty).Replace(',', '.');
        if (normal.Count(c => c == '.') > 1) return false;
        return decimal.TryParse(normal, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out value);
    }
}
