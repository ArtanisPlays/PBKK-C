using SIP.Data;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

public class DashboardService
{
    public const int JumlahMinggu = 8;

    private readonly BidangService _bidang = new();
    private readonly MilestoneRepository _milestone = new();
    private readonly ProgresRepository _progres = new();
    private readonly AktivitasRepository _aktivitas = new();

    public async Task<DashboardData> GetAsync()
    {
        var userId = Session.RequireUser().UserId;
        var today = DateTime.Today;

        // Kartu statistik dihitung dengan query agregasi, bukan angka statis.
        var ringkasan = await Db.QueryFirstAsync(@"
            SELECT
                (SELECT COUNT(*) FROM dbo.BidangPerkembangan WHERE UserId = @u AND IsActive = 1) AS BidangAktif,
                (SELECT COUNT(*) FROM dbo.Milestone m JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
                  WHERE b.UserId = @u AND m.Status IN (N'Direncanakan', N'Berjalan')) AS MilestoneAktif,
                (SELECT COUNT(*) FROM dbo.Milestone m JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
                  WHERE b.UserId = @u AND m.Status = N'Tercapai') AS MilestoneTercapai,
                (SELECT COUNT(*) FROM dbo.CatatanProgres p JOIN dbo.Milestone m ON m.MilestoneId = p.MilestoneId
                  JOIN dbo.BidangPerkembangan b ON b.BidangId = m.BidangId
                  WHERE b.UserId = @u AND p.Tanggal >= @sejak30) AS Catatan30Hari",
            r => new DashboardData
            {
                BidangAktif = r.Get<int>("BidangAktif"),
                MilestoneAktif = r.Get<int>("MilestoneAktif"),
                MilestoneTercapai = r.Get<int>("MilestoneTercapai"),
                Catatan30Hari = r.Get<int>("Catatan30Hari"),
            },
            ("@u", userId), ("@sejak30", today.AddDays(-29)));
        var data = ringkasan ?? new DashboardData();

        var perTanggal = await _progres.CountPerTanggalAsync(userId, today.AddDays(-400));
        data.StreakHari = HitungStreak(perTanggal.Select(x => x.Tanggal.Date).ToHashSet(), today);

        var awalMingguIni = today.AddDays(-(((int)today.DayOfWeek + 6) % 7)); // Senin
        for (var i = JumlahMinggu - 1; i >= 0; i--)
        {
            var awal = awalMingguIni.AddDays(-7 * i);
            var jumlah = perTanggal.Where(x => x.Tanggal >= awal && x.Tanggal < awal.AddDays(7)).Sum(x => x.Jumlah);
            data.CatatanMingguan.Add((awal, jumlah));
        }

        data.ProgresBidang = (await _bidang.GetAllAsync()).Where(b => b.IsActive).ToList();

        var milestones = await _milestone.GetAllAsync(userId);
        data.TenggatTerdekat = milestones
            .Where(m => m.IsAktif && m.TenggatWaktu is { } t && t <= today.AddDays(30))
            .OrderBy(m => m.TenggatWaktu)
            .Take(5)
            .ToList();

        data.AktivitasTerbaru = await _aktivitas.GetTerbaruAsync(userId, 8);
        return data;
    }

    /// <summary>Jumlah hari berturut-turut (sampai hari ini atau kemarin) yang memiliki minimal satu catatan.</summary>
    public static int HitungStreak(ISet<DateTime> tanggal, DateTime today)
    {
        var hari = tanggal.Contains(today) ? today : today.AddDays(-1);
        var streak = 0;
        while (tanggal.Contains(hari))
        {
            streak++;
            hari = hari.AddDays(-1);
        }
        return streak;
    }
}
