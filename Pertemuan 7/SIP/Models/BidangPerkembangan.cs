using System.Windows;

namespace SIP.Models;

/// <summary>Bidang (area) perkembangan yang didefinisikan sendiri oleh pengguna, misalnya Kesehatan atau Karier.</summary>
public class BidangPerkembangan
{
    public int BidangId { get; set; }
    public int UserId { get; set; }
    public string Nama { get; set; } = string.Empty;
    public string? Deskripsi { get; set; }
    public string Warna { get; set; } = "#3B82F6";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Statistik hasil query/perhitungan, tidak disimpan di tabel.
    public int JumlahMilestone { get; set; }
    public int JumlahTercapai { get; set; }
    public double RataRataProgres { get; set; }

    public string RingkasanText => $"{JumlahMilestone} milestone · {JumlahTercapai} tercapai";
    public string ProgresText => $"{RataRataProgres:0}%";
    public GridLength ProgresFilled => new(RataRataProgres, GridUnitType.Star);
    public GridLength ProgresRest => new(100 - RataRataProgres, GridUnitType.Star);
    public string StatusText => IsActive ? "Aktif" : "Nonaktif";
}
