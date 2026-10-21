using System.Collections.ObjectModel;
using System.Windows.Input;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public class LaporanViewModel : PageViewModelBase
{
    private readonly LaporanService _service = new();
    private readonly BidangService _bidangService = new();
    private bool _filterSiap;
    private DateTime? _dari = DateTime.Today.AddDays(-29);
    private DateTime? _sampai = DateTime.Today;
    private Pilihan<int?>? _bidangFilter;
    private LaporanData? _laporan;

    public LaporanViewModel()
    {
        TampilkanCommand = new AsyncRelayCommand(LoadAsync);
        EksporCommand = new RelayCommand(Ekspor, () => _laporan is not null);
        PresetCommand = new AsyncRelayCommand(p =>
        {
            if (p is string s && int.TryParse(s, out var hari))
            {
                Sampai = DateTime.Today;
                Dari = DateTime.Today.AddDays(-(hari - 1));
            }
            return LoadAsync();
        });
    }

    public override string Title => "Laporan";
    public override string Subtitle => "Ringkasan perkembangan dalam periode tertentu.";

    public ObservableCollection<Pilihan<int?>> BidangOptions { get; } = new();
    public ObservableCollection<LaporanBidangRow> PerBidang { get; } = new();
    public ObservableCollection<Milestone> DaftarTercapai { get; } = new();

    public DateTime? Dari { get => _dari; set => SetProperty(ref _dari, value); }
    public DateTime? Sampai { get => _sampai; set => SetProperty(ref _sampai, value); }
    public Pilihan<int?>? BidangFilter { get => _bidangFilter; set => SetProperty(ref _bidangFilter, value); }

    public int JumlahCatatan => _laporan?.JumlahCatatan ?? 0;
    public int HariAktif => _laporan?.HariAktif ?? 0;
    public int MilestoneDibuat => _laporan?.MilestoneDibuat ?? 0;
    public int MilestoneTercapai => _laporan?.MilestoneTercapai ?? 0;
    public string RataRefleksi => _laporan?.RataRataRefleksi is { } r ? $"{r:0.0}" : "—";
    public string PeriodeText => _laporan is null ? string.Empty : $"{_laporan.Dari:dd MMM yyyy} – {_laporan.Sampai:dd MMM yyyy} · {_laporan.BidangFilter}";
    public bool HasTercapai => DaftarTercapai.Count > 0;

    public ICommand TampilkanCommand { get; }
    public ICommand EksporCommand { get; }
    public ICommand PresetCommand { get; }

    protected override async Task OnLoadAsync()
    {
        if (!_filterSiap)
        {
            BidangOptions.Add(new Pilihan<int?>(null, "Semua bidang"));
            foreach (var b in await _bidangService.GetAllAsync()) BidangOptions.Add(new Pilihan<int?>(b.BidangId, b.Nama));
            BidangFilter = BidangOptions[0];
            _filterSiap = true;
        }

        if (Dari is null || Sampai is null) throw new AppValidationException("Isi tanggal awal dan akhir periode laporan.");
        _laporan = await _service.GetAsync(Dari.Value, Sampai.Value, BidangFilter?.Value);

        PerBidang.Clear();
        foreach (var row in _laporan.PerBidang) PerBidang.Add(row);
        DaftarTercapai.Clear();
        foreach (var m in _laporan.DaftarTercapai) DaftarTercapai.Add(m);

        foreach (var name in new[] { nameof(JumlahCatatan), nameof(HariAktif), nameof(MilestoneDibuat), nameof(MilestoneTercapai), nameof(RataRefleksi), nameof(PeriodeText), nameof(HasTercapai) })
            OnPropertyChanged(name);
        CommandManager.InvalidateRequerySuggested();
    }

    private void Ekspor()
    {
        if (_laporan is null) return;
        var path = DialogService.SaveFile($"Laporan-SIP-{_laporan.Dari:yyyyMMdd}-{_laporan.Sampai:yyyyMMdd}.csv", "File CSV (*.csv)|*.csv");
        if (path is null) return;
        try
        {
            LaporanService.EksporCsv(_laporan, path);
            NotificationService.Success("Laporan berhasil diekspor ke CSV.");
        }
        catch (Exception ex)
        {
            ErrorHandler.Log(ex);
            NotificationService.Error("Gagal menyimpan file. Pastikan file tidak sedang dibuka aplikasi lain.");
        }
    }
}
