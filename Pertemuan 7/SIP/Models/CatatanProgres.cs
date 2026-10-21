using SIP.Helpers;

namespace SIP.Models;

/// <summary>Satu catatan perkembangan pada sebuah milestone.</summary>
public class CatatanProgres
{
    public int ProgresId { get; set; }
    public int MilestoneId { get; set; }
    public string MilestoneJudul { get; set; } = string.Empty;
    public int BidangId { get; set; }
    public string BidangNama { get; set; } = string.Empty;
    public string BidangWarna { get; set; } = "#3B82F6";
    public string? Satuan { get; set; }
    public DateTime Tanggal { get; set; } = DateTime.Today;
    /// <summary>Nilai yang tercatat saat itu (misalnya total km atau berat badan). Kosong untuk milestone Checklist.</summary>
    public decimal? Nilai { get; set; }
    public string Catatan { get; set; } = string.Empty;
    /// <summary>Skor refleksi diri 1–5 (opsional).</summary>
    public int? Refleksi { get; set; }
    public DateTime CreatedAt { get; set; }

    public string TanggalText => Tanggal.ToString("dd MMM yyyy");
    public string NilaiText => Nilai is { } n ? $"{Format.Angka(n)} {Satuan}".Trim() : string.Empty;
    public bool HasNilai => Nilai.HasValue;
    public string RefleksiText => Refleksi is { } r ? new string('★', r) + new string('☆', 5 - r) : string.Empty;
    public bool HasRefleksi => Refleksi.HasValue;
}
