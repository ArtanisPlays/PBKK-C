using Microsoft.Data.SqlClient;
using SIP.Data;
using SIP.Models;

namespace SIP.Repositories;

public class ProgresRepository
{
    private const string Select = @"
        SELECT p.ProgresId, p.MilestoneId, m.Judul AS MilestoneJudul, b.BidangId, b.Nama AS BidangNama,
               b.Warna AS BidangWarna, m.Satuan, p.Tanggal, p.Nilai, p.Catatan, p.Refleksi, p.CreatedAt
        FROM dbo.CatatanProgres p
        JOIN dbo.Milestone m ON m.MilestoneId = p.MilestoneId
        JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId";

    private static CatatanProgres Map(SqlDataReader r) => new()
    {
        ProgresId = r.Get<int>("ProgresId"),
        MilestoneId = r.Get<int>("MilestoneId"),
        MilestoneJudul = r.Get<string>("MilestoneJudul")!,
        BidangId = r.Get<int>("BidangId"),
        BidangNama = r.Get<string>("BidangNama")!,
        BidangWarna = r.Get<string>("BidangWarna")!,
        Satuan = r.Get<string>("Satuan"),
        Tanggal = r.Get<DateTime>("Tanggal"),
        Nilai = r.Get<decimal?>("Nilai"),
        Catatan = r.Get<string>("Catatan")!,
        Refleksi = r.Get<int?>("Refleksi"),
        CreatedAt = r.Get<DateTime>("CreatedAt"),
    };

    public Task<List<CatatanProgres>> GetByMilestoneAsync(int userId, int milestoneId)
        => Db.QueryAsync($"{Select} WHERE b.UserId = @u AND p.MilestoneId = @m ORDER BY p.Tanggal DESC, p.ProgresId DESC",
            Map, ("@u", userId), ("@m", milestoneId));

    /// <summary>Catatan progres seluruh milestone dalam rentang tanggal (untuk linimasa dan laporan).</summary>
    public Task<List<CatatanProgres>> GetTimelineAsync(int userId, DateTime? dari, DateTime? sampai, int? bidangId)
        => Db.QueryAsync($@"{Select}
            WHERE b.UserId = @u
              AND (@dari IS NULL OR p.Tanggal >= @dari)
              AND (@sampai IS NULL OR p.Tanggal <= @sampai)
              AND (@bidang IS NULL OR b.BidangId = @bidang)
            ORDER BY p.Tanggal DESC, p.ProgresId DESC",
            Map, ("@u", userId), ("@dari", dari?.Date), ("@sampai", sampai?.Date), ("@bidang", bidangId));

    public Task<CatatanProgres?> GetByIdAsync(int userId, int progresId)
        => Db.QueryFirstAsync($"{Select} WHERE b.UserId = @u AND p.ProgresId = @id", Map, ("@u", userId), ("@id", progresId));

    /// <summary>Jumlah catatan per tanggal (agregasi di database) untuk grafik dan streak.</summary>
    public Task<List<(DateTime Tanggal, int Jumlah)>> CountPerTanggalAsync(int userId, DateTime sejak)
        => Db.QueryAsync(@"
            SELECT p.Tanggal, COUNT(*) AS Jumlah
            FROM dbo.CatatanProgres p
            JOIN dbo.Milestone m ON m.MilestoneId = p.MilestoneId
            JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
            WHERE b.UserId = @u AND p.Tanggal >= @sejak
            GROUP BY p.Tanggal",
            r => (r.Get<DateTime>("Tanggal"), r.Get<int>("Jumlah")),
            ("@u", userId), ("@sejak", sejak.Date));

    public Task<int> InsertAsync(SqlConnection c, SqlTransaction tx, CatatanProgres p)
        => Db.InsertAsync(c, tx,
            "INSERT INTO dbo.CatatanProgres (MilestoneId, Tanggal, Nilai, Catatan, Refleksi, CreatedAt) OUTPUT INSERTED.ProgresId VALUES (@m, @tanggal, @nilai, @catatan, @refleksi, @createdAt)",
            ("@m", p.MilestoneId), ("@tanggal", p.Tanggal.Date), ("@nilai", p.Nilai), ("@catatan", p.Catatan), ("@refleksi", p.Refleksi), ("@createdAt", DateTime.Now));

    public Task<int> UpdateAsync(SqlConnection c, SqlTransaction tx, CatatanProgres p)
        => Db.ExecuteAsync(c, tx,
            "UPDATE dbo.CatatanProgres SET Tanggal = @tanggal, Nilai = @nilai, Catatan = @catatan, Refleksi = @refleksi WHERE ProgresId = @id AND MilestoneId = @m",
            ("@tanggal", p.Tanggal.Date), ("@nilai", p.Nilai), ("@catatan", p.Catatan), ("@refleksi", p.Refleksi), ("@id", p.ProgresId), ("@m", p.MilestoneId));

    public Task<int> DeleteAsync(SqlConnection c, SqlTransaction tx, int progresId, int milestoneId)
        => Db.ExecuteAsync(c, tx, "DELETE FROM dbo.CatatanProgres WHERE ProgresId = @id AND MilestoneId = @m", ("@id", progresId), ("@m", milestoneId));

    /// <summary>Nilai terbaru milestone dibaca di dalam transaksi yang sama dengan penyimpanan catatan.</summary>
    public async Task<decimal?> GetNilaiTerakhirAsync(SqlConnection c, SqlTransaction tx, int milestoneId)
    {
        await using var cmd = Db.Command(c, tx,
            "SELECT TOP 1 Nilai FROM dbo.CatatanProgres WHERE MilestoneId = @m AND Nilai IS NOT NULL ORDER BY Tanggal DESC, ProgresId DESC",
            ("@m", milestoneId));
        var value = await cmd.ExecuteScalarAsync();
        return value is null or DBNull ? null : (decimal)value;
    }
}
