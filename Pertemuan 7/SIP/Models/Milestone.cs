using System.Windows;
using SIP.Helpers;

namespace SIP.Models;

/// <summary>Target perkembangan di dalam satu bidang.</summary>
public class Milestone
{
    public int MilestoneId { get; set; }
    public int BidangId { get; set; }
    public string BidangNama { get; set; } = string.Empty;
    public string BidangWarna { get; set; } = "#3B82F6";
    public string Judul { get; set; } = string.Empty;
    public string? Deskripsi { get; set; }
    public string Tipe { get; set; } = MilestoneTipe.Numerik;
    public decimal? NilaiAwal { get; set; }
    public decimal? NilaiTarget { get; set; }
    public string? Satuan { get; set; }
    public string Prioritas { get; set; } = Models.Prioritas.Sedang;
    public string Status { get; set; } = MilestoneStatus.Direncanakan;
    public DateTime TanggalMulai { get; set; } = DateTime.Today;
    public DateTime? TenggatWaktu { get; set; }
    public DateTime? TanggalTercapai { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>Nilai dari catatan progres terbaru (hanya untuk tipe Numerik).</summary>
    public decimal? NilaiTerakhir { get; set; }
    public int JumlahCatatan { get; set; }
    public DateTime? CatatanTerakhir { get; set; }

    public bool IsNumerik => Tipe == MilestoneTipe.Numerik;
    public bool IsAktif => MilestoneStatus.IsAktif(Status);
    public decimal NilaiSaatIni => NilaiTerakhir ?? NilaiAwal ?? 0;

    public double Progres => ProgressCalculator.Hitung(Tipe, Status, NilaiAwal, NilaiTarget, NilaiTerakhir);
    public string ProgresText => $"{Progres:0}%";
    public GridLength ProgresFilled => new(Progres, GridUnitType.Star);
    public GridLength ProgresRest => new(100 - Progres, GridUnitType.Star);

    public string NilaiText => IsNumerik
        ? $"{Format.Angka(NilaiSaatIni)} / {Format.Angka(NilaiTarget ?? 0)} {Satuan}".Trim()
        : Status == MilestoneStatus.Tercapai ? "Selesai" : "Belum selesai";

    public bool IsTerlambat => IsAktif && TenggatWaktu is { } t && t.Date < DateTime.Today;

    public string TenggatText => TenggatWaktu?.ToString("dd MMM yyyy") ?? "—";

    public string SisaWaktuText
    {
        get
        {
            if (Status == MilestoneStatus.Tercapai) return "Tercapai " + (TanggalTercapai?.ToString("dd MMM yyyy") ?? "");
            if (!IsAktif) return Status;
            if (TenggatWaktu is not { } t) return "Tanpa tenggat";
            var sisa = (t.Date - DateTime.Today).Days;
            return sisa switch
            {
                < 0 => $"Terlambat {-sisa} hari",
                0 => "Tenggat hari ini",
                _ => $"{sisa} hari lagi",
            };
        }
    }
}
