using Microsoft.Data.SqlClient;
using SIP.Data;
using SIP.Models;

namespace SIP.Repositories;

public class UserRepository
{
    private const string Kolom = "UserId, Username, PasswordHash, NamaLengkap, Role, Tema, IsActive, CreatedAt";

    private static User Map(SqlDataReader r) => new()
    {
        UserId = r.Get<int>("UserId"),
        Username = r.Get<string>("Username")!,
        PasswordHash = r.Get<string>("PasswordHash")!,
        NamaLengkap = r.Get<string>("NamaLengkap")!,
        Role = r.Get<string>("Role")!,
        Tema = r.Get<string>("Tema")!,
        IsActive = r.Get<bool>("IsActive"),
        CreatedAt = r.Get<DateTime>("CreatedAt"),
    };

    public Task<User?> GetByUsernameAsync(string username)
        => Db.QueryFirstAsync($"SELECT {Kolom} FROM dbo.Users WHERE Username = @username", Map, ("@username", username));

    public Task<User?> GetByIdAsync(int userId)
        => Db.QueryFirstAsync($"SELECT {Kolom} FROM dbo.Users WHERE UserId = @id", Map, ("@id", userId));

    public Task<List<User>> GetAllAsync()
        => Db.QueryAsync($"SELECT {Kolom} FROM dbo.Users ORDER BY Role, NamaLengkap", Map);

    public async Task<bool> UsernameExistsAsync(string username)
        => Convert.ToInt32(await Db.ScalarAsync("SELECT COUNT(*) FROM dbo.Users WHERE Username = @username", ("@username", username))) > 0;

    public Task<int> InsertAsync(SqlConnection c, SqlTransaction tx, User user)
        => Db.InsertAsync(c, tx,
            "INSERT INTO dbo.Users (Username, PasswordHash, NamaLengkap, Role, IsActive, CreatedAt) OUTPUT INSERTED.UserId VALUES (@username, @hash, @nama, @role, @active, @createdAt)",
            ("@username", user.Username), ("@hash", user.PasswordHash), ("@nama", user.NamaLengkap), ("@role", user.Role), ("@active", user.IsActive), ("@createdAt", DateTime.Now));

    public Task<int> UpdateAsync(SqlConnection c, SqlTransaction tx, User user)
        => Db.ExecuteAsync(c, tx,
            "UPDATE dbo.Users SET NamaLengkap = @nama, Role = @role, IsActive = @active WHERE UserId = @id",
            ("@nama", user.NamaLengkap), ("@role", user.Role), ("@active", user.IsActive), ("@id", user.UserId));

    public Task<int> UpdateNamaAsync(SqlConnection c, SqlTransaction tx, int userId, string nama)
        => Db.ExecuteAsync(c, tx, "UPDATE dbo.Users SET NamaLengkap = @nama WHERE UserId = @id", ("@nama", nama), ("@id", userId));

    public Task<int> UpdatePasswordAsync(SqlConnection c, SqlTransaction tx, int userId, string passwordHash)
        => Db.ExecuteAsync(c, tx, "UPDATE dbo.Users SET PasswordHash = @hash WHERE UserId = @id", ("@hash", passwordHash), ("@id", userId));

    public Task<int> UpdateTemaAsync(SqlConnection c, SqlTransaction tx, int userId, string tema)
        => Db.ExecuteAsync(c, tx, "UPDATE dbo.Users SET Tema = @tema WHERE UserId = @id", ("@tema", tema), ("@id", userId));
}
