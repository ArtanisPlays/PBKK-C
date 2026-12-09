using System.Data;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using PBKKC.Pertemuan6.Models;

namespace PBKKC.Pertemuan6.Data;

public class RegistrationRepository
{
    private readonly string _connectionString;

    public RegistrationRepository()
    {
        _connectionString = LoadConnectionString();
    }

    private static string LoadConnectionString()
    {
        const string fallback = @"Server=(localdb)\MSSQLLocalDB;Database=StudentRegistrationDB;Integrated Security=True;TrustServerCertificate=True;";
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path)) return fallback;

            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("StudentRegistrationDB", out var val) &&
                !string.IsNullOrWhiteSpace(val.GetString()))
            {
                return val.GetString()!;
            }
        }
        catch
        {
            // Fallback ke koneksi LocalDB default.
        }
        return fallback;
    }

    public void EnsureDatabaseReady()
    {
        var builder = new SqlConnectionStringBuilder(_connectionString);
        var dbName = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "StudentRegistrationDB" : builder.InitialCatalog;
        var masterCs = new SqlConnectionStringBuilder(_connectionString) { InitialCatalog = "master" }.ConnectionString;

        using (var masterConn = new SqlConnection(masterCs))
        {
            masterConn.Open();
            using var cmd = new SqlCommand(
                "IF DB_ID(@db) IS NULL BEGIN DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@db); EXEC(@sql); END",
                masterConn);
            cmd.Parameters.AddWithValue("@db", dbName);
            cmd.ExecuteNonQuery();
        }

        ExecuteSqlScriptFile(Path.Combine(AppContext.BaseDirectory, "Database", "01_CreateDatabase.sql"));
        ExecuteSqlScriptFile(Path.Combine(AppContext.BaseDirectory, "Database", "02_SeedData.sql"));
    }

    private void ExecuteSqlScriptFile(string scriptPath)
    {
        if (!File.Exists(scriptPath)) return;
        var script = File.ReadAllText(scriptPath);
        var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        foreach (var rawBatch in batches)
        {
            var batch = rawBatch.Trim();
            if (string.IsNullOrWhiteSpace(batch)) continue;
            if (batch.StartsWith("CREATE DATABASE", StringComparison.OrdinalIgnoreCase) ||
                batch.StartsWith("IF DB_ID", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            using var cmd = new SqlCommand(batch, conn);
            cmd.ExecuteNonQuery();
        }
    }

    public List<Department> GetDepartments()
    {
        var list = new List<Department>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("SELECT DepartmentId, Code, DepartmentName, Faculty FROM dbo.Departments ORDER BY DepartmentName", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Department
            {
                DepartmentId = reader.GetInt32(0),
                Code = reader.GetString(1),
                DepartmentName = reader.GetString(2),
                Faculty = reader.GetString(3)
            });
        }
        return list;
    }

    public List<StudentRecord> GetStudents(string? search = null, int? departmentId = null)
    {
        var list = new List<StudentRecord>();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();

        var clauses = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
            clauses.Add("(NIM LIKE @q OR FullName LIKE @q OR Email LIKE @q OR DepartmentName LIKE @q)");
        if (departmentId.HasValue && departmentId.Value > 0)
            clauses.Add("DepartmentId = @deptId");

        var where = clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty;
        var sql = $"""
            SELECT StudentId, NIM, FullName, DepartmentId, DepartmentCode, DepartmentName,
                   Gender, DateOfBirth, Email, ISNULL(Phone,''), ISNULL(Address,''),
                   EnrollmentYear, GPA, RegisteredAt
            FROM dbo.vw_StudentDirectory
            {where}
            ORDER BY StudentId DESC
            """;

        using var cmd = new SqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(search))
            cmd.Parameters.AddWithValue("@q", $"%{search.Trim()}%");
        if (departmentId.HasValue && departmentId.Value > 0)
            cmd.Parameters.AddWithValue("@deptId", departmentId.Value);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new StudentRecord
            {
                StudentId = reader.GetInt32(0),
                NIM = reader.GetString(1),
                FullName = reader.GetString(2),
                DepartmentId = reader.GetInt32(3),
                DepartmentCode = reader.GetString(4),
                DepartmentName = reader.GetString(5),
                Gender = reader.GetString(6),
                DateOfBirth = reader.GetDateTime(7),
                Email = reader.GetString(8),
                Phone = reader.GetString(9),
                Address = reader.GetString(10),
                EnrollmentYear = reader.GetInt32(11),
                GPA = reader.GetDecimal(12),
                RegisteredAt = reader.GetDateTime(13)
            });
        }
        return list;
    }

    public void RegisterUsingStoredProcedure(StudentRecord s)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("dbo.sp_RegisterStudent", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.AddWithValue("@NIM", s.NIM.Trim());
        cmd.Parameters.AddWithValue("@FullName", s.FullName.Trim());
        cmd.Parameters.AddWithValue("@DepartmentId", s.DepartmentId);
        cmd.Parameters.AddWithValue("@Gender", s.Gender);
        cmd.Parameters.AddWithValue("@DateOfBirth", s.DateOfBirth.Date);
        cmd.Parameters.AddWithValue("@Email", s.Email.Trim());
        cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(s.Phone) ? DBNull.Value : s.Phone.Trim());
        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(s.Address) ? DBNull.Value : s.Address.Trim());
        cmd.Parameters.AddWithValue("@EnrollmentYear", s.EnrollmentYear);
        cmd.Parameters.AddWithValue("@GPA", s.GPA);
        cmd.ExecuteNonQuery();
    }

    public void UpdateStudent(StudentRecord s)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        const string sql = """
            UPDATE dbo.Students
            SET NIM = @NIM,
                FullName = @FullName,
                DepartmentId = @DepartmentId,
                Gender = @Gender,
                DateOfBirth = @DateOfBirth,
                Email = @Email,
                Phone = @Phone,
                Address = @Address,
                EnrollmentYear = @EnrollmentYear,
                GPA = @GPA
            WHERE StudentId = @StudentId
            """;
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@StudentId", s.StudentId);
        cmd.Parameters.AddWithValue("@NIM", s.NIM.Trim());
        cmd.Parameters.AddWithValue("@FullName", s.FullName.Trim());
        cmd.Parameters.AddWithValue("@DepartmentId", s.DepartmentId);
        cmd.Parameters.AddWithValue("@Gender", s.Gender);
        cmd.Parameters.AddWithValue("@DateOfBirth", s.DateOfBirth.Date);
        cmd.Parameters.AddWithValue("@Email", s.Email.Trim());
        cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(s.Phone) ? DBNull.Value : s.Phone.Trim());
        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(s.Address) ? DBNull.Value : s.Address.Trim());
        cmd.Parameters.AddWithValue("@EnrollmentYear", s.EnrollmentYear);
        cmd.Parameters.AddWithValue("@GPA", s.GPA);
        cmd.ExecuteNonQuery();
    }

    public void DeleteStudent(int studentId)
    {
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var cmd = new SqlCommand("DELETE FROM dbo.Students WHERE StudentId = @id", conn);
        cmd.Parameters.AddWithValue("@id", studentId);
        cmd.ExecuteNonQuery();
    }

    public DataTable RunChallengeQuery(int challengeNumber, out string queryText)
    {
        queryText = challengeNumber switch
        {
            1 => """
                SELECT NIM, FullName AS Nama, DepartmentName AS Departemen, EnrollmentYear AS Angkatan, GPA AS IPK
                FROM dbo.vw_StudentDirectory
                WHERE GPA >= 3.70
                ORDER BY GPA DESC, FullName ASC;
                """,
            2 => """
                SELECT
                    d.Code AS Kode,
                    d.DepartmentName AS Departemen,
                    COUNT(s.StudentId) AS TotalMahasiswa,
                    CAST(AVG(s.GPA) AS DECIMAL(3,2)) AS RataRataIPK,
                    SUM(CASE WHEN s.Gender = N'Laki-laki' THEN 1 ELSE 0 END) AS LakiLaki,
                    SUM(CASE WHEN s.Gender = N'Perempuan' THEN 1 ELSE 0 END) AS Perempuan
                FROM dbo.Departments d
                LEFT JOIN dbo.Students s ON s.DepartmentId = d.DepartmentId
                GROUP BY d.Code, d.DepartmentName
                ORDER BY TotalMahasiswa DESC;
                """,
            3 => """
                BEGIN TRANSACTION;
                UPDATE dbo.Students
                SET GPA = CASE WHEN GPA + 0.05 <= 4.00 THEN GPA + 0.05 ELSE 4.00 END
                WHERE EnrollmentYear = 2024;
                SELECT NIM, FullName AS Nama, EnrollmentYear AS Angkatan, GPA AS SimulasiIPK
                FROM dbo.Students
                WHERE EnrollmentYear = 2024
                ORDER BY GPA DESC;
                ROLLBACK TRANSACTION;
                """,
            _ => """
                SELECT s.NIM, s.FullName AS Nama, d.DepartmentName AS Departemen, d.Faculty AS Fakultas, s.Email, s.GPA AS IPK
                FROM dbo.Students s
                INNER JOIN dbo.Departments d ON d.DepartmentId = s.DepartmentId
                WHERE d.Code = N'IF' AND s.EnrollmentYear = 2024
                ORDER BY s.NIM ASC;
                """
        };

        var table = new DataTable();
        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var adapter = new SqlDataAdapter(queryText, conn);
        adapter.Fill(table);
        return table;
    }
}
