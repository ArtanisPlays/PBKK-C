using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PBKKC.Pertemuan5.Models;

namespace PBKKC.Pertemuan5.Data;

public class StudentDatabase
{
    private readonly string _connectionString;

    public StudentDatabase()
    {
        _connectionString = LoadConnectionString();
    }

    public string ConnectionString => _connectionString;

    private static string LoadConnectionString()
    {
        const string fallback = @"Server=(localdb)\MSSQLLocalDB;Database=StudentManagerDB;Integrated Security=True;TrustServerCertificate=True;";
        try
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(configPath)) return fallback;

            using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("StudentManagerDB", out var value) &&
                !string.IsNullOrWhiteSpace(value.GetString()))
            {
                return value.GetString()!;
            }
        }
        catch
        {
            // Fallback ke koneksi LocalDB default jika gagal membaca konfigurasi.
        }
        return fallback;
    }

    public void EnsureDatabaseReady()
    {
        var builder = new SqlConnectionStringBuilder(_connectionString);
        var dbName = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "StudentManagerDB" : builder.InitialCatalog;
        var masterBuilder = new SqlConnectionStringBuilder(_connectionString)
        {
            InitialCatalog = "master"
        };

        using (var masterConn = new SqlConnection(masterBuilder.ConnectionString))
        {
            masterConn.Open();
            using var createDbCmd = new SqlCommand(
                "IF DB_ID(@db) IS NULL BEGIN DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@db); EXEC(@sql); END",
                masterConn);
            createDbCmd.Parameters.AddWithValue("@db", dbName);
            createDbCmd.ExecuteNonQuery();
        }

        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        const string createTableSql = """
            IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Students (
                    Id         INT IDENTITY(1,1) PRIMARY KEY,
                    NIM        NVARCHAR(20)  NOT NULL UNIQUE,
                    Nama       NVARCHAR(100) NOT NULL,
                    Jurusan    NVARCHAR(60)  NOT NULL,
                    Gender     NVARCHAR(20)  NOT NULL,
                    Email      NVARCHAR(120) NOT NULL,
                    CreatedAt  DATETIME2     NOT NULL DEFAULT SYSDATETIME()
                );
            END
            """;

        using (var tableCmd = new SqlCommand(createTableSql, conn))
        {
            tableCmd.ExecuteNonQuery();
        }

        const string seedSql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Students)
            BEGIN
                INSERT INTO dbo.Students (NIM, Nama, Jurusan, Gender, Email) VALUES
                (N'5025241001', N'Dimas Pratama',     N'Teknik Informatika',  N'Laki-laki', N'dimas.pratama@student.ac.id'),
                (N'5025241014', N'Nadia Kusuma',      N'Teknik Informatika',  N'Perempuan', N'nadia.kusuma@student.ac.id'),
                (N'5026241008', N'Raka Wijaya',       N'Sistem Informasi',    N'Laki-laki', N'raka.wijaya@student.ac.id'),
                (N'5026241022', N'Aulia Rahmawati',   N'Sistem Informasi',    N'Perempuan', N'aulia.rahmawati@student.ac.id'),
                (N'5025241037', N'Fajar Nugroho',     N'Teknik Informatika',  N'Laki-laki', N'fajar.nugroho@student.ac.id'),
                (N'5027241011', N'Salsabila Putri',   N'Teknologi Informasi', N'Perempuan', N'salsabila.putri@student.ac.id');
            END
            """;

        using var seedCmd = new SqlCommand(seedSql, conn);
        seedCmd.ExecuteNonQuery();
    }

    public List<Student> GetAll(string? keyword = null)
    {
        var list = new List<Student>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var hasKeyword = !string.IsNullOrWhiteSpace(keyword);
        var sql = hasKeyword
            ? """
              SELECT Id, NIM, Nama, Jurusan, Gender, Email, CreatedAt
              FROM dbo.Students
              WHERE NIM LIKE @q OR Nama LIKE @q OR Jurusan LIKE @q OR Email LIKE @q
              ORDER BY Id DESC
              """
            : """
              SELECT Id, NIM, Nama, Jurusan, Gender, Email, CreatedAt
              FROM dbo.Students
              ORDER BY Id DESC
              """;

        using var cmd = new SqlCommand(sql, conn);
        if (hasKeyword)
        {
            cmd.Parameters.AddWithValue("@q", $"%{keyword!.Trim()}%");
        }

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Student
            {
                Id = reader.GetInt32(0),
                NIM = reader.GetString(1),
                Nama = reader.GetString(2),
                Jurusan = reader.GetString(3),
                Gender = reader.GetString(4),
                Email = reader.GetString(5),
                CreatedAt = reader.GetDateTime(6)
            });
        }

        return list;
    }

    public bool ExistsByNim(string nim, int? excludeId = null)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var sql = excludeId.HasValue
            ? "SELECT COUNT(1) FROM dbo.Students WHERE NIM = @nim AND Id <> @id"
            : "SELECT COUNT(1) FROM dbo.Students WHERE NIM = @nim";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nim", nim.Trim());
        if (excludeId.HasValue)
        {
            cmd.Parameters.AddWithValue("@id", excludeId.Value);
        }

        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void Insert(Student student)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        const string sql = """
            INSERT INTO dbo.Students (NIM, Nama, Jurusan, Gender, Email)
            VALUES (@nim, @nama, @jurusan, @gender, @email)
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nim", student.NIM.Trim());
        cmd.Parameters.AddWithValue("@nama", student.Nama.Trim());
        cmd.Parameters.AddWithValue("@jurusan", student.Jurusan.Trim());
        cmd.Parameters.AddWithValue("@gender", student.Gender.Trim());
        cmd.Parameters.AddWithValue("@email", student.Email.Trim());
        cmd.ExecuteNonQuery();
    }

    public void Update(Student student)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        const string sql = """
            UPDATE dbo.Students
            SET NIM = @nim,
                Nama = @nama,
                Jurusan = @jurusan,
                Gender = @gender,
                Email = @email
            WHERE Id = @id
            """;

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", student.Id);
        cmd.Parameters.AddWithValue("@nim", student.NIM.Trim());
        cmd.Parameters.AddWithValue("@nama", student.Nama.Trim());
        cmd.Parameters.AddWithValue("@jurusan", student.Jurusan.Trim());
        cmd.Parameters.AddWithValue("@gender", student.Gender.Trim());
        cmd.Parameters.AddWithValue("@email", student.Email.Trim());
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        const string sql = "DELETE FROM dbo.Students WHERE Id = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}
