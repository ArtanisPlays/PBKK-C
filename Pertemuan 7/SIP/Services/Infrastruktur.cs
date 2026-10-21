using System.IO;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using SIP.Models;

namespace SIP.Services;

/// <summary>Kesalahan input yang pesannya aman dan layak ditampilkan langsung kepada pengguna.</summary>
public class AppValidationException(string message) : Exception(message);

/// <summary>Hash password PBKDF2-SHA256 dengan salt acak. Password tidak pernah disimpan sebagai teks biasa.</summary>
public static class PasswordHasher
{
    private const int Iterasi = 100_000;
    private const int PanjangSalt = 16;
    private const int PanjangHash = 32;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(PanjangSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterasi, HashAlgorithmName.SHA256, PanjangHash);
        return $"PBKDF2${Iterasi}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out var iterasi)) return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterasi, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

/// <summary>Pengguna yang sedang login. Service memeriksa sesi ini sebelum membaca atau mengubah data.</summary>
public static class Session
{
    public static User? CurrentUser { get; set; }

    public static User RequireUser()
        => CurrentUser ?? throw new UnauthorizedAccessException("Sesi telah berakhir. Silakan login kembali.");

    public static User RequireAdmin()
    {
        var user = RequireUser();
        if (!user.IsAdmin) throw new UnauthorizedAccessException("Fitur ini hanya untuk Administrator.");
        return user;
    }
}

/// <summary>Notifikasi toast berhasil/gagal yang ditampilkan oleh jendela utama.</summary>
public static class NotificationService
{
    public static event Action<string, bool>? Raised;

    public static void Success(string message) => Raised?.Invoke(message, false);
    public static void Error(string message) => Raised?.Invoke(message, true);
}

/// <summary>Mencatat error teknis ke file log lokal dan menerjemahkannya menjadi pesan yang dapat dipahami pengguna.</summary>
public static class ErrorHandler
{
    public static string LogFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SIP", "logs");

    public static void Handle(Exception ex)
    {
        if (ex is not AppValidationException) Log(ex);
        NotificationService.Error(FriendlyMessage(ex));
    }

    public static string FriendlyMessage(Exception ex) => ex switch
    {
        AppValidationException => ex.Message,
        UnauthorizedAccessException => "Akses ditolak. " + ex.Message,
        SqlException { Number: 2627 or 2601 } => "Data yang sama sudah ada di database.",
        SqlException { Number: 547 } => "Perubahan ditolak karena melanggar aturan relasi atau batasan data.",
        SqlException => "Tidak dapat terhubung ke database SQL Server. Pastikan server berjalan dan connection string benar.",
        InvalidOperationException when ex.InnerException is SqlException => "Tidak dapat terhubung ke database SQL Server.",
        _ => "Terjadi kesalahan tak terduga. Detail teknis telah dicatat di log aplikasi.",
    };

    /// <summary>Log hanya berisi jenis dan pesan error serta stack trace, tanpa password atau connection string.</summary>
    public static void Log(Exception ex)
    {
        try
        {
            Directory.CreateDirectory(LogFolder);
            var file = Path.Combine(LogFolder, $"sip-{DateTime.Now:yyyyMMdd}.log");
            File.AppendAllText(file, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // Gagal menulis log tidak boleh membuat aplikasi berhenti.
        }
    }
}
