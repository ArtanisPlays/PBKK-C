namespace SIP.Models;

public class DashboardData
{
    public int BidangAktif { get; set; }
    public int MilestoneAktif { get; set; }
    public int MilestoneTercapai { get; set; }
    public int Catatan30Hari { get; set; }
    public int StreakHari { get; set; }
    public List<BidangPerkembangan> ProgresBidang { get; set; } = new();
    public List<(DateTime AwalMinggu, int Jumlah)> CatatanMingguan { get; set; } = new();
    public List<Milestone> TenggatTerdekat { get; set; } = new();
    public List<Aktivitas> AktivitasTerbaru { get; set; } = new();
}

public class LaporanBidangRow
{
    public string Bidang { get; set; } = string.Empty;
    public string Warna { get; set; } = "#3B82F6";
    public int TotalMilestone { get; set; }
    public int Aktif { get; set; }
    public int Tercapai { get; set; }
    public int TercapaiPeriode { get; set; }
    public int CatatanPeriode { get; set; }
    public double RataRataProgres { get; set; }
    public string RataRataProgresText => $"{RataRataProgres:0}%";
}

public class LaporanData
{
    public DateTime Dari { get; set; }
    public DateTime Sampai { get; set; }
    public string BidangFilter { get; set; } = "Semua bidang";
    public int JumlahCatatan { get; set; }
    public int HariAktif { get; set; }
    public int MilestoneDibuat { get; set; }
    public int MilestoneTercapai { get; set; }
    public double? RataRataRefleksi { get; set; }
    public List<LaporanBidangRow> PerBidang { get; set; } = new();
    public List<Milestone> DaftarTercapai { get; set; } = new();
}
