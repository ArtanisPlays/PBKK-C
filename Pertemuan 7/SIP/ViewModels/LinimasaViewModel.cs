using System.Collections.ObjectModel;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public record GrupLinimasa(DateTime Tanggal, IReadOnlyList<CatatanProgres> Items)
{
    public string Hari => Tanggal.ToString("dd");
    public string Bulan => Tanggal.ToString("MMM yyyy");
    public string NamaHari => Tanggal == DateTime.Today ? "Hari ini"
        : Tanggal == DateTime.Today.AddDays(-1) ? "Kemarin"
        : Tanggal.ToString("dddd");
}

/// <summary>Riwayat seluruh catatan progres lintas milestone, dikelompokkan per tanggal.</summary>
public class LinimasaViewModel : PageViewModelBase
{
    private readonly ProgresService _service = new();
    private readonly BidangService _bidangService = new();
    private bool _filterSiap;
    private Pilihan<int?> _periode;
    private Pilihan<int?>? _bidangFilter;
    private int _jumlahCatatan;
    private int _hariAktif;
    private string _rataRefleksi = "—";

    public LinimasaViewModel()
    {
        _periode = PeriodeOptions[1];
    }

    public override string Title => "Linimasa Perkembangan";
    public override string Subtitle => "Jejak langkah kecil yang membentuk perkembanganmu dari waktu ke waktu.";

    public IReadOnlyList<Pilihan<int?>> PeriodeOptions { get; } = new List<Pilihan<int?>>
    {
        new(7, "7 hari terakhir"),
        new(30, "30 hari terakhir"),
        new(90, "90 hari terakhir"),
        new(365, "1 tahun terakhir"),
        new(null, "Semua waktu"),
    };

    public ObservableCollection<Pilihan<int?>> BidangOptions { get; } = new();
    public ObservableCollection<GrupLinimasa> Grup { get; } = new();

    public Pilihan<int?> Periode
    {
        get => _periode;
        set
        {
            if (SetProperty(ref _periode, value) && _filterSiap) _ = LoadAsync();
        }
    }

    public Pilihan<int?>? BidangFilter
    {
        get => _bidangFilter;
        set
        {
            if (SetProperty(ref _bidangFilter, value) && _filterSiap) _ = LoadAsync();
        }
    }

    public int JumlahCatatan { get => _jumlahCatatan; private set => SetProperty(ref _jumlahCatatan, value); }
    public int HariAktif { get => _hariAktif; private set => SetProperty(ref _hariAktif, value); }
    public string RataRefleksi { get => _rataRefleksi; private set => SetProperty(ref _rataRefleksi, value); }
    public bool IsEmpty => Grup.Count == 0 && !IsLoading;

    protected override async Task OnLoadAsync()
    {
        if (!_filterSiap)
        {
            BidangOptions.Add(new Pilihan<int?>(null, "Semua bidang"));
            foreach (var b in await _bidangService.GetAllAsync()) BidangOptions.Add(new Pilihan<int?>(b.BidangId, b.Nama));
            _bidangFilter = BidangOptions[0];
            OnPropertyChanged(nameof(BidangFilter));
            _filterSiap = true;
        }

        DateTime? dari = Periode.Value is { } hari ? DateTime.Today.AddDays(-(hari - 1)) : null;
        var catatan = await _service.GetTimelineAsync(dari, null, BidangFilter?.Value);

        Grup.Clear();
        foreach (var g in catatan.GroupBy(c => c.Tanggal.Date).OrderByDescending(g => g.Key))
            Grup.Add(new GrupLinimasa(g.Key, g.ToList()));

        JumlahCatatan = catatan.Count;
        HariAktif = Grup.Count;
        var refleksi = catatan.Where(c => c.Refleksi.HasValue).Select(c => c.Refleksi!.Value).ToList();
        RataRefleksi = refleksi.Count == 0 ? "—" : $"{refleksi.Average():0.0} / 5";
        OnPropertyChanged(nameof(IsEmpty));
    }
}
