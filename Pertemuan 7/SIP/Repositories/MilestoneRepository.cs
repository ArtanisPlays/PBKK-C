using Microsoft.Data.SqlClient;
using SIP.Data;
using SIP.Models;

namespace SIP.Repositories;

public class MilestoneRepository
{
    private const string Select = @"
        SELECT m.MilestoneId, m.BidangId, b.Nama AS BidangNama, b.Warna AS BidangWarna, m.Judul, m.Deskripsi, m.Tipe,
               m.NilaiAwal, m.NilaiTarget, m.Satuan, m.Prioritas, m.Status, m.TanggalMulai, m.TenggatWaktu,
               m.TanggalTercapai, m.CreatedAt, terakhir.Nilai AS NilaiTerakhir,
               (SELECT COUNT(*) FROM dbo.CatatanProgres p WHERE p.MilestoneId = m.MilestoneId) AS JumlahCatatan,
               (SELECT MAX(p.Tanggal) FROM dbo.CatatanProgres p WHERE p.MilestoneId = m.MilestoneId) AS CatatanTerakhir
        FROM dbo.Milestone m
        JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
        OUTER APPLY (SELECT TOP 1 p.Nilai FROM dbo.CatatanProgres p
                     WHERE p.MilestoneId = m.MilestoneId AND p.Nilai IS NOT NULL
                     ORDER BY p.Tanggal DESC, p.ProgresId DESC) terakhir";

    private static Milestone Map(SqlDataReader r) => new()
    {
        MilestoneId = r.Get<int>("MilestoneId"),
        BidangId = r.Get<int>("BidangId"),
        BidangNama = r.Get<string>("BidangNama")!,
        BidangWarna = r.Get<string>("BidangWarna")!,
        Judul = r.Get<string>("Judul")!,
        Deskripsi = r.Get<string>("Deskripsi"),
        Tipe = r.Get<string>("Tipe")!,
        NilaiAwal = r.Get<decimal?>("NilaiAwal"),
        NilaiTarget = r.Get<decimal?>("NilaiTarget"),
        Satuan = r.Get<string>("Satuan"),
        Prioritas = r.Get<string>("Prioritas")!,
        Status = r.Get<string>("Status")!,
        TanggalMulai = r.Get<DateTime>("TanggalMulai"),
        TenggatWaktu = r.Get<DateTime?>("TenggatWaktu"),
        TanggalTercapai = r.Get<DateTime?>("TanggalTercapai"),
        CreatedAt = r.Get<DateTime>("CreatedAt"),
        NilaiTerakhir = r.Get<decimal?>("NilaiTerakhir"),
        JumlahCatatan = r.Get<int>("JumlahCatatan"),
        CatatanTerakhir = r.Get<DateTime?>("CatatanTerakhir"),
    };

    /// <summary>Daftar milestone milik pengguna dengan pencarian dan filter opsional.</summary>
    public Task<List<Milestone>> GetAllAsync(int userId, string? keyword = null, int? bidangId = null, string? status = null)
        => Db.QueryAsync($@"{Select}
            WHERE b.UserId = @u
              AND (@keyword IS NULL OR m.Judul LIKE @keyword OR m.Deskripsi LIKE @keyword)
              AND (@bidang IS NULL OR m.BidangId = @bidang)
              AND (@status IS NULL OR m.Status = @status)
            ORDER BY m.CreatedAt DESC",
            Map,
            ("@u", userId),
            ("@keyword", string.IsNullOrWhiteSpace(keyword) ? null : $"%{EscapeLike(keyword.Trim())}%"),
            ("@bidang", bidangId),
            ("@status", status));

    public Task<Milestone?> GetByIdAsync(int userId, int milestoneId)
        => Db.QueryFirstAsync($"{Select} WHERE b.UserId = @u AND m.MilestoneId = @id", Map, ("@u", userId), ("@id", milestoneId));

    public Task<int> InsertAsync(SqlConnection c, SqlTransaction tx, Milestone m)
        => Db.InsertAsync(c, tx,
            @"INSERT INTO dbo.Milestone (BidangId, Judul, Deskripsi, Tipe, NilaiAwal, NilaiTarget, Satuan, Prioritas, Status, TanggalMulai, TenggatWaktu, TanggalTercapai, CreatedAt)
              OUTPUT INSERTED.MilestoneId
              VALUES (@bidang, @judul, @deskripsi, @tipe, @awal, @target, @satuan, @prioritas, @status, @mulai, @tenggat, @tercapai, @createdAt)",
            [.. Parameters(m), ("@createdAt", DateTime.Now)]);

    /// <summary>Hanya memperbarui milestone yang berada di bidang milik pengguna.</summary>
    public Task<int> UpdateAsync(SqlConnection c, SqlTransaction tx, int userId, Milestone m)
        => Db.ExecuteAsync(c, tx,
            @"UPDATE m SET BidangId = @bidang, Judul = @judul, Deskripsi = @deskripsi, Tipe = @tipe, NilaiAwal = @awal,
                     NilaiTarget = @target, Satuan = @satuan, Prioritas = @prioritas, Status = @status,
                     TanggalMulai = @mulai, TenggatWaktu = @tenggat, TanggalTercapai = @tercapai
              FROM dbo.Milestone m
              JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
              WHERE m.MilestoneId = @id AND b.UserId = @u",
            [.. Parameters(m), ("@id", m.MilestoneId), ("@u", userId)]);

    public Task<int> UpdateStatusAsync(SqlConnection c, SqlTransaction tx, int milestoneId, string status, DateTime? tanggalTercapai)
        => Db.ExecuteAsync(c, tx,
            "UPDATE dbo.Milestone SET Status = @status, TanggalTercapai = @tercapai WHERE MilestoneId = @id",
            ("@status", status), ("@tercapai", tanggalTercapai), ("@id", milestoneId));

    public Task<int> DeleteAsync(SqlConnection c, SqlTransaction tx, int userId, int milestoneId)
        => Db.ExecuteAsync(c, tx,
            @"DELETE m FROM dbo.Milestone m
              JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
              WHERE m.MilestoneId = @id AND b.UserId = @u",
            ("@id", milestoneId), ("@u", userId));

    private static (string, object?)[] Parameters(Milestone m) =>
    [
        ("@bidang", m.BidangId), ("@judul", m.Judul), ("@deskripsi", m.Deskripsi), ("@tipe", m.Tipe),
        ("@awal", m.NilaiAwal), ("@target", m.NilaiTarget), ("@satuan", m.Satuan), ("@prioritas", m.Prioritas),
        ("@status", m.Status), ("@mulai", m.TanggalMulai.Date), ("@tenggat", m.TenggatWaktu?.Date), ("@tercapai", m.TanggalTercapai?.Date),
    ];

    /// <summary>Karakter %, _ dan [ diperlakukan sebagai huruf biasa saat pencarian.</summary>
    private static string EscapeLike(string text)
        => text.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
}
