using System.IO;
using System.Text;
using SIP.Models;
using SIP.Repositories;

namespace SIP.Services;

public class LaporanService
{
    private readonly MilestoneRepository _milestone = new();
    private readonly ProgresRepository _progres = new();
    private readonly BidangRepository _bidang = new();

    public async Task<LaporanData> GetAsync(DateTime dari, DateTime sampai, int? bidangId)
    {
        if (sampai.Date < dari.Date) throw new AppValidationException("Tanggal akhir tidak boleh sebelum tanggal awal.");
        var userId = Session.RequireUser().UserId;

        var bidang = (await _bidang.GetAllAsync(userId)).Where(b => bidangId is null || b.BidangId == bidangId).ToList();
        var milestones = await _milestone.GetAllAsync(userId, bidangId: bidangId);
        var catatan = await _progres.GetTimelineAsync(userId, dari, sampai, bidangId);

        bool DalamPeriode(DateTime? t) => t is { } d && d.Date >= dari.Date && d.Date <= sampai.Date;

        var laporan = new LaporanData
        {
            Dari = dari.Date,
            Sampai = sampai.Date,
            BidangFilter = bidangId is null ? "Semua bidang" : bidang.FirstOrDefault()?.Nama ?? "-",
            JumlahCatatan = catatan.Count,
            HariAktif = catatan.Select(c => c.Tanggal.Date).Distinct().Count(),
            MilestoneDibuat = milestones.Count(m => DalamPeriode(m.CreatedAt)),
            MilestoneTercapai = milestones.Count(m => DalamPeriode(m.TanggalTercapai)),
            RataRataRefleksi = catatan.Any(c => c.Refleksi.HasValue) ? catatan.Where(c => c.Refleksi.HasValue).Average(c => c.Refleksi!.Value) : null,
            DaftarTercapai = milestones.Where(m => DalamPeriode(m.TanggalTercapai)).OrderBy(m => m.TanggalTercapai).ToList(),
        };

        foreach (var b in bidang)
        {
            var ms = milestones.Where(m => m.BidangId == b.BidangId).ToList();
            var relevan = ms.Where(m => m.Status != MilestoneStatus.Dibatalkan).ToList();
            laporan.PerBidang.Add(new LaporanBidangRow
            {
                Bidang = b.Nama,
                Warna = b.Warna,
                TotalMilestone = ms.Count,
                Aktif = ms.Count(m => m.IsAktif),
                Tercapai = ms.Count(m => m.Status == MilestoneStatus.Tercapai),
                TercapaiPeriode = ms.Count(m => DalamPeriode(m.TanggalTercapai)),
                CatatanPeriode = catatan.Count(c => c.BidangId == b.BidangId),
                RataRataProgres = relevan.Count == 0 ? 0 : relevan.Average(m => m.Progres),
            });
        }

        return laporan;
    }

    /// <summary>Ekspor CSV (pemisah titik koma agar langsung terbaca oleh Excel berbahasa Indonesia).</summary>
    public static void EksporCsv(LaporanData laporan, string path)
    {
        static string Sel(object? value)
        {
            var text = value?.ToString() ?? string.Empty;
            return text.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0 ? $"\"{text.Replace("\"", "\"\"")}\"" : text;
        }

        var sb = new StringBuilder();
        sb.AppendLine("Laporan Perkembangan SIP");
        sb.AppendLine($"Periode;{laporan.Dari:dd/MM/yyyy} - {laporan.Sampai:dd/MM/yyyy}");
        sb.AppendLine($"Bidang;{Sel(laporan.BidangFilter)}");
        sb.AppendLine($"Catatan progres;{laporan.JumlahCatatan}");
        sb.AppendLine($"Hari aktif;{laporan.HariAktif}");
        sb.AppendLine($"Milestone dibuat;{laporan.MilestoneDibuat}");
        sb.AppendLine($"Milestone tercapai;{laporan.MilestoneTercapai}");
        sb.AppendLine($"Rata-rata refleksi;{(laporan.RataRataRefleksi is { } r ? r.ToString("0.0") : "-")}");
        sb.AppendLine();
        sb.AppendLine("Bidang;Total milestone;Aktif;Tercapai (total);Tercapai (periode);Catatan (periode);Rata-rata progres (%)");
        foreach (var row in laporan.PerBidang)
            sb.AppendLine($"{Sel(row.Bidang)};{row.TotalMilestone};{row.Aktif};{row.Tercapai};{row.TercapaiPeriode};{row.CatatanPeriode};{row.RataRataProgres:0}");
        sb.AppendLine();
        sb.AppendLine("Milestone tercapai dalam periode;Bidang;Tanggal tercapai");
        foreach (var m in laporan.DaftarTercapai)
            sb.AppendLine($"{Sel(m.Judul)};{Sel(m.BidangNama)};{m.TanggalTercapai:dd/MM/yyyy}");

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }
}
