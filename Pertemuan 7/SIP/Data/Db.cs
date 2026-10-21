using Microsoft.Data.SqlClient;

namespace SIP.Data;

/// <summary>
/// Akses database berbasis ADO.NET. Semua nilai dari pengguna dikirim sebagai parameter (@nama),
/// tidak pernah digabung ke teks SQL, untuk mencegah SQL injection.
/// </summary>
public static class Db
{
    public static string ConnectionString { get; private set; } = string.Empty;

    public static void Configure(string connectionString) => ConnectionString = connectionString;

    public static string ServerName => new SqlConnectionStringBuilder(ConnectionString).DataSource;
    public static string DatabaseName => new SqlConnectionStringBuilder(ConnectionString).InitialCatalog;

    public static async Task<SqlConnection> OpenAsync()
    {
        var conn = new SqlConnection(ConnectionString);
        await conn.OpenAsync();
        return conn;
    }

    public static SqlCommand Command(SqlConnection conn, SqlTransaction? tx, string sql, params (string Name, object? Value)[] parameters)
    {
        var cmd = new SqlCommand(sql, conn, tx);
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static async Task<List<T>> QueryAsync<T>(string sql, Func<SqlDataReader, T> map, params (string Name, object? Value)[] parameters)
    {
        await using var conn = await OpenAsync();
        await using var cmd = Command(conn, null, sql, parameters);
        await using var reader = await cmd.ExecuteReaderAsync();
        var list = new List<T>();
        while (await reader.ReadAsync()) list.Add(map(reader));
        return list;
    }

    public static async Task<T?> QueryFirstAsync<T>(string sql, Func<SqlDataReader, T> map, params (string Name, object? Value)[] parameters)
        where T : class
        => (await QueryAsync(sql, map, parameters)).FirstOrDefault();

    public static async Task<object?> ScalarAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var conn = await OpenAsync();
        await using var cmd = Command(conn, null, sql, parameters);
        var value = await cmd.ExecuteScalarAsync();
        return value is DBNull ? null : value;
    }

    public static async Task<int> ExecuteAsync(SqlConnection conn, SqlTransaction tx, string sql, params (string Name, object? Value)[] parameters)
    {
        await using var cmd = Command(conn, tx, sql, parameters);
        return await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>Menjalankan INSERT yang memakai OUTPUT INSERTED.&lt;Id&gt; dan mengembalikan id baru.</summary>
    public static async Task<int> InsertAsync(SqlConnection conn, SqlTransaction tx, string sql, params (string Name, object? Value)[] parameters)
    {
        await using var cmd = Command(conn, tx, sql, parameters);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    /// <summary>Menjalankan beberapa perintah sebagai satu transaksi: semuanya berhasil atau semuanya dibatalkan.</summary>
    public static async Task<T> InTransactionAsync<T>(Func<SqlConnection, SqlTransaction, Task<T>> work)
    {
        await using var conn = await OpenAsync();
        await using var tx = (SqlTransaction)await conn.BeginTransactionAsync();
        try
        {
            var result = await work(conn, tx);
            await tx.CommitAsync();
            return result;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public static Task InTransactionAsync(Func<SqlConnection, SqlTransaction, Task> work)
        => InTransactionAsync<bool>(async (conn, tx) =>
        {
            await work(conn, tx);
            return true;
        });

    public static T? Get<T>(this SqlDataReader reader, string column)
    {
        var value = reader[column];
        return value is DBNull ? default : (T)value;
    }
}
