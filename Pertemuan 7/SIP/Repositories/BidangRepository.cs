using Microsoft.Data.SqlClient;
using SIP.Data;
using SIP.Models;

namespace SIP.Repositories;

/// <summary>Semua query difilter dengan UserId sehingga pengguna hanya dapat mengakses bidang miliknya sendiri.</summary>
public class BidangRepository
{
    private const string Select = @"
        SELECT b.BidangId, b.UserId, b.Nama, b.Deskripsi, b.Warna, b.IsActive, b.CreatedAt,
               (SELECT COUNT(*) FROM dbo.Milestone m WHERE m.BidangId = b.BidangId) AS JumlahMilestone,
               (SELECT COUNT(*) FROM dbo.Milestone m WHERE m.BidangId = b.BidangId AND m.Status = N'Tercapai') AS JumlahTercapai
        FROM dbo.BidangPerkembangan b";

    private static BidangPerkembangan Map(SqlDataReader r) => new()
    {
        BidangId = r.Get<int>("BidangId"),
        UserId = r.Get<int>("UserId"),
        Nama = r.Get<string>("Nama")!,
        Deskripsi = r.Get<string>("Deskripsi"),
        Warna = r.Get<string>("Warna")!,
        IsActive = r.Get<bool>("IsActive"),
        CreatedAt = r.Get<DateTime>("CreatedAt"),
        JumlahMilestone = r.Get<int>("JumlahMilestone"),
        JumlahTercapai = r.Get<int>("JumlahTercapai"),
    };

    public Task<List<BidangPerkembangan>> GetAllAsync(int userId)
        => Db.QueryAsync($"{Select} WHERE b.UserId = @u ORDER BY b.IsActive DESC, b.Nama", Map, ("@u", userId));

    public Task<BidangPerkembangan?> GetByIdAsync(int userId, int bidangId)
        => Db.QueryFirstAsync($"{Select} WHERE b.UserId = @u AND b.BidangId = @id", Map, ("@u", userId), ("@id", bidangId));

    public async Task<bool> NamaExistsAsync(int userId, string nama, int excludeId)
        => Convert.ToInt32(await Db.ScalarAsync(
            "SELECT COUNT(*) FROM dbo.BidangPerkembangan WHERE UserId = @u AND Nama = @nama AND BidangId <> @id",
            ("@u", userId), ("@nama", nama), ("@id", excludeId))) > 0;

    public Task<int> InsertAsync(SqlConnection c, SqlTransaction tx, int userId, BidangPerkembangan b)
        => Db.InsertAsync(c, tx,
            "INSERT INTO dbo.BidangPerkembangan (UserId, Nama, Deskripsi, Warna, IsActive, CreatedAt) OUTPUT INSERTED.BidangId VALUES (@u, @nama, @deskripsi, @warna, @active, @createdAt)",
            ("@u", userId), ("@nama", b.Nama), ("@deskripsi", b.Deskripsi), ("@warna", b.Warna), ("@active", b.IsActive), ("@createdAt", DateTime.Now));

    public Task<int> UpdateAsync(SqlConnection c, SqlTransaction tx, int userId, BidangPerkembangan b)
        => Db.ExecuteAsync(c, tx,
            "UPDATE dbo.BidangPerkembangan SET Nama = @nama, Deskripsi = @deskripsi, Warna = @warna, IsActive = @active WHERE BidangId = @id AND UserId = @u",
            ("@nama", b.Nama), ("@deskripsi", b.Deskripsi), ("@warna", b.Warna), ("@active", b.IsActive), ("@id", b.BidangId), ("@u", userId));

    /// <summary>Menghapus bidang beserta milestone dan catatannya (ON DELETE CASCADE).</summary>
    public Task<int> DeleteAsync(SqlConnection c, SqlTransaction tx, int userId, int bidangId)
        => Db.ExecuteAsync(c, tx, "DELETE FROM dbo.BidangPerkembangan WHERE BidangId = @id AND UserId = @u", ("@id", bidangId), ("@u", userId));
}
