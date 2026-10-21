namespace SIP.Models;

/// <summary>Jejak perubahan data milik pengguna (tanpa menyimpan password atau rahasia).</summary>
public class Aktivitas
{
    public int AktivitasId { get; set; }
    public int UserId { get; set; }
    public string JenisAksi { get; set; } = string.Empty;
    public string Entitas { get; set; } = string.Empty;
    public int? EntitasId { get; set; }
    public string Keterangan { get; set; } = string.Empty;
    public DateTime Waktu { get; set; }

    public string WaktuText
    {
        get
        {
            var selisih = DateTime.Now - Waktu;
            if (selisih.TotalMinutes < 1) return "Baru saja";
            if (selisih.TotalHours < 1) return $"{(int)selisih.TotalMinutes} menit lalu";
            if (selisih.TotalDays < 1) return $"{(int)selisih.TotalHours} jam lalu";
            if (selisih.TotalDays < 7) return $"{(int)selisih.TotalDays} hari lalu";
            return Waktu.ToString("dd MMM yyyy");
        }
    }

    public string Glyph => JenisAksi switch
    {
        "Tambah" => "\uE710",
        "Ubah" => "\uE70F",
        "Hapus" => "\uE74D",
        "Tercapai" => "\uE73E",
        _ => "\uE946",
    };
}
