using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace SIP.Data;

/// <summary>Membuat database, tabel, dan data awal bila belum ada.</summary>
public static class DatabaseInitializer
{
    public static async Task InitializeAsync()
    {
        var builder = new SqlConnectionStringBuilder(Db.ConnectionString);
        var databaseName = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "SIP_DB" : builder.InitialCatalog;

        // Nama database tidak dapat dikirim sebagai parameter pada CREATE DATABASE,
        // jadi hanya nama yang aman (huruf, angka, garis bawah) yang diizinkan.
        if (!Regex.IsMatch(databaseName, "^[A-Za-z0-9_]+$"))
            throw new InvalidOperationException("Nama database pada connection string hanya boleh berisi huruf, angka, dan garis bawah.");

        builder.InitialCatalog = "master";
        await using (var master = new SqlConnection(builder.ConnectionString))
        {
            await master.OpenAsync();
            await using var create = new SqlCommand($"IF DB_ID(N'{databaseName}') IS NULL CREATE DATABASE [{databaseName}];", master);
            await create.ExecuteNonQueryAsync();
        }

        await using (var conn = await Db.OpenAsync())
        {
            foreach (var batch in LoadSchemaBatches())
            {
                await using var cmd = new SqlCommand(batch, conn);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        var jumlahUser = Convert.ToInt32(await Db.ScalarAsync("SELECT COUNT(*) FROM dbo.Users"));
        if (jumlahUser == 0) await DemoSeeder.SeedAsync();
    }

    private static IEnumerable<string> LoadSchemaBatches()
    {
        using var stream = typeof(DatabaseInitializer).Assembly.GetManifestResourceStream("SIP.Database.SIP_DB.sql")
            ?? throw new InvalidOperationException("Script skema SIP_DB.sql tidak ditemukan di dalam aplikasi.");
        using var reader = new StreamReader(stream);
        var script = reader.ReadToEnd();

        return Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Where(batch => !string.IsNullOrWhiteSpace(batch));
    }
}
