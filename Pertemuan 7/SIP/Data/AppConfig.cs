using System.IO;
using System.Text.Json;

namespace SIP.Data;

public static class AppConfig
{
    public const string ConnectionEnvironmentVariable = "SIP_CONNECTION";

    /// <summary>
    /// Membaca connection string dari variabel lingkungan SIP_CONNECTION (bila ada),
    /// atau dari ConnectionStrings:SipDb pada appsettings.json di folder aplikasi.
    /// </summary>
    public static string LoadConnectionString()
    {
        var fromEnv = Environment.GetEnvironmentVariable(ConnectionEnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(fromEnv)) return fromEnv;

        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            throw new InvalidOperationException("File appsettings.json tidak ditemukan di folder aplikasi.");

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs)
            && cs.TryGetProperty("SipDb", out var value)
            && value.GetString() is { Length: > 0 } connectionString)
        {
            return connectionString;
        }

        throw new InvalidOperationException("ConnectionStrings:SipDb belum diisi pada appsettings.json.");
    }
}
