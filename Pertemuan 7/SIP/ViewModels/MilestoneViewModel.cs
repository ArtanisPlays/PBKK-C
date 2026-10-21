using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using SIP.Helpers;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public class MilestoneViewModel : PageViewModelBase
{
    private const int UkuranHalaman = 10;

    private readonly MilestoneService _service = new();
    private readonly BidangService _bidangService = new();
    private readonly DispatcherTimer _debounce = new() { Interval = TimeSpan.FromMilliseconds(350) };
    private List<Milestone> _hasil = new();
    private bool _filterSiap;
    private string _keyword = string.Empty;
    private Pilihan<int?>? _bidangFilter;
    private Pilihan<string?>? _statusFilter;
    private Pilihan<string> _urutan;
    private int _halaman = 1;
    private Milestone? _selected;

    public MilestoneViewModel(int? bidangId = null)
    {
        _bidangAwal = bidangId;
        _statusFilter = StatusOptions[0];
        _urutan = UrutanOptions[0];

        _debounce.Tick += async (_, _) =>
        {
            _debounce.Stop();
            await LoadAsync();
        };

        TambahCommand = new AsyncRelayCommand(TambahAsync);
        EditCommand = new AsyncRelayCommand(p => (p as Milestone ?? Selected) is { } m ? EditAsync(m) : Task.CompletedTask);
        HapusCommand = new AsyncRelayCommand(p => (p as Milestone ?? Selected) is { } m ? HapusAsync(m) : Task.CompletedTask);
        DetailCommand = new AsyncRelayCommand(p => (p as Milestone ?? Selected) is { } m
            ? Navigator.NavigateAsync(new MilestoneDetailViewModel(m.MilestoneId))
            : Task.CompletedTask);
        HalamanSebelumnyaCommand = new RelayCommand(() => Halaman--, () => Halaman > 1);
        HalamanBerikutnyaCommand = new RelayCommand(() => Halaman++, () => Halaman < JumlahHalaman);
        ResetFilterCommand = new RelayCommand(ResetFilter);
    }

    private readonly int? _bidangAwal;

    public override string Title => "Milestone";
    public override string Subtitle => "Target perkembangan yang ingin kamu capai, lengkap dengan progresnya.";

    public ObservableCollection<Pilihan<int?>> BidangOptions { get; } = new();

    public IReadOnlyList<Pilihan<string?>> StatusOptions { get; } =
        new[] { new Pilihan<string?>(null, "Semua status") }
            .Concat(MilestoneStatus.All.Select(s => new Pilihan<string?>(s, s)))
            .ToList();

    public IReadOnlyList<Pilihan<string>> UrutanOptions { get; } = new List<Pilihan<string>>
    {
        new("terbaru", "Terbaru dibuat"),
        new("tenggat", "Tenggat terdekat"),
        new("progres-tinggi", "Progres tertinggi"),
        new("progres-rendah", "Progres terendah"),
        new("judul", "Judul (A–Z)"),
        new("prioritas", "Prioritas"),
    };

    public ObservableCollection<Milestone> Items { get; } = new();

    public ICommand TambahCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand HapusCommand { get; }
    public ICommand DetailCommand { get; }
    public ICommand HalamanSebelumnyaCommand { get; }
    public ICommand HalamanBerikutnyaCommand { get; }
    public ICommand ResetFilterCommand { get; }

    public Milestone? Selected { get => _selected; set => SetProperty(ref _selected, value); }

    public string Keyword
    {
        get => _keyword;
        set
        {
            if (!SetProperty(ref _keyword, value)) return;
            _debounce.Stop();
            _debounce.Start();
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

    public Pilihan<string?>? StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (SetProperty(ref _statusFilter, value) && _filterSiap) _ = LoadAsync();
        }
    }

    public Pilihan<string> Urutan
    {
        get => _urutan;
        set
        {
            if (!SetProperty(ref _urutan, value)) return;
            _halaman = 1;
            TampilkanHalaman();
        }
    }

    public int Halaman
    {
        get => _halaman;
        set
        {
            var baru = Math.Clamp(value, 1, JumlahHalaman);
            if (!SetProperty(ref _halaman, baru)) return;
            TampilkanHalaman();
        }
    }

    public int JumlahHalaman => Math.Max(1, (int)Math.Ceiling(_hasil.Count / (double)UkuranHalaman));

    public string InfoHalaman => _hasil.Count == 0
        ? "Tidak ada data"
        : $"Menampilkan {(Halaman - 1) * UkuranHalaman + 1}–{Math.Min(Halaman * UkuranHalaman, _hasil.Count)} dari {_hasil.Count} milestone · Halaman {Halaman}/{JumlahHalaman}";

    public bool IsEmpty => _hasil.Count == 0 && !IsLoading;

    public string EmptyMessage => string.IsNullOrWhiteSpace(Keyword) && BidangFilter?.Value is null && StatusFilter?.Value is null
        ? "Belum ada milestone. Klik \"Tambah Milestone\" untuk menetapkan target pertamamu."
        : "Tidak ada milestone yang cocok dengan pencarian atau filter. Coba kata kunci lain.";

    protected override async Task OnLoadAsync()
    {
        if (!_filterSiap)
        {
            var bidang = await _bidangService.GetAllAsync();
            BidangOptions.Add(new Pilihan<int?>(null, "Semua bidang"));
            foreach (var b in bidang) BidangOptions.Add(new Pilihan<int?>(b.BidangId, b.Nama));
            _bidangFilter = BidangOptions.FirstOrDefault(o => o.Value == _bidangAwal) ?? BidangOptions[0];
            OnPropertyChanged(nameof(BidangFilter));
            _filterSiap = true;
        }

        _hasil = await _service.GetAllAsync(Keyword, BidangFilter?.Value, StatusFilter?.Value);
        _halaman = 1;
        TampilkanHalaman();
    }

    private void TampilkanHalaman()
    {
        IEnumerable<Milestone> urut = Urutan.Value switch
        {
            "tenggat" => _hasil.OrderBy(m => m.TenggatWaktu is null).ThenBy(m => m.TenggatWaktu),
            "progres-tinggi" => _hasil.OrderByDescending(m => m.Progres),
            "progres-rendah" => _hasil.OrderBy(m => m.Progres),
            "judul" => _hasil.OrderBy(m => m.Judul, StringComparer.CurrentCultureIgnoreCase),
            "prioritas" => _hasil.OrderBy(m => Array.IndexOf(Prioritas.All, m.Prioritas)).ThenBy(m => m.TenggatWaktu ?? DateTime.MaxValue),
            _ => _hasil.OrderByDescending(m => m.CreatedAt),
        };

        Items.Clear();
        foreach (var m in urut.Skip((Halaman - 1) * UkuranHalaman).Take(UkuranHalaman)) Items.Add(m);

        OnPropertyChanged(nameof(Halaman));
        OnPropertyChanged(nameof(JumlahHalaman));
        OnPropertyChanged(nameof(InfoHalaman));
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(EmptyMessage));
    }

    private void ResetFilter()
    {
        _keyword = string.Empty;
        _bidangFilter = BidangOptions.FirstOrDefault();
        _statusFilter = StatusOptions[0];
        OnPropertyChanged(nameof(Keyword));
        OnPropertyChanged(nameof(BidangFilter));
        OnPropertyChanged(nameof(StatusFilter));
        _ = LoadAsync();
    }

    private async Task TambahAsync()
    {
        var bidang = (await _bidangService.GetAllAsync()).Where(b => b.IsActive).ToList();
        if (bidang.Count == 0)
            throw new AppValidationException("Buat minimal satu bidang perkembangan aktif sebelum menambahkan milestone.");

        var baru = new Milestone { BidangId = BidangFilter?.Value ?? bidang[0].BidangId };
        var editor = new MilestoneEditorViewModel(baru, bidang);
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success($"Milestone \"{editor.Judul.Trim()}\" ditambahkan.");
        await LoadAsync();
    }

    private async Task EditAsync(Milestone m)
    {
        var bidang = (await _bidangService.GetAllAsync()).Where(b => b.IsActive || b.BidangId == m.BidangId).ToList();
        var editor = new MilestoneEditorViewModel(m, bidang);
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success("Perubahan milestone disimpan.");
        await LoadAsync();
    }

    private async Task HapusAsync(Milestone m)
    {
        var pesan = $"Hapus milestone \"{m.Judul}\"?" +
                    (m.JumlahCatatan > 0 ? $"\n\n{m.JumlahCatatan} catatan progres di dalamnya juga akan terhapus." : string.Empty);
        if (!DialogService.Confirm(pesan, "Hapus milestone")) return;
        await _service.HapusAsync(m);
        NotificationService.Success($"Milestone \"{m.Judul}\" dihapus.");
        await LoadAsync();
    }
}

public class MilestoneEditorViewModel : EditorViewModelBase
{
    private readonly MilestoneService _service = new();
    private readonly Milestone _asli;
    private int _bidangId;
    private string _judul;
    private string _deskripsi;
    private string _tipe;
    private string _nilaiAwal;
    private string _nilaiTarget;
    private string _satuan;
    private string _prioritas;
    private string _status;
    private DateTime? _tanggalMulai;
    private DateTime? _tenggatWaktu;

    public MilestoneEditorViewModel(Milestone m, IEnumerable<BidangPerkembangan> bidang)
    {
        _asli = m;
        BidangOptions = bidang.ToList();
        _bidangId = m.BidangId;
        _judul = m.Judul;
        _deskripsi = m.Deskripsi ?? string.Empty;
        _tipe = m.Tipe;
        _nilaiAwal = m.MilestoneId == 0 && m.NilaiAwal is null ? "0" : Format.AngkaInput(m.NilaiAwal);
        _nilaiTarget = Format.AngkaInput(m.NilaiTarget);
        _satuan = m.Satuan ?? string.Empty;
        _prioritas = m.Prioritas;
        _status = m.Status;
        _tanggalMulai = m.TanggalMulai;
        _tenggatWaktu = m.TenggatWaktu;
    }

    public override string Title => _asli.MilestoneId == 0 ? "Tambah Milestone" : "Ubah Milestone";

    public List<BidangPerkembangan> BidangOptions { get; }
    public IReadOnlyList<string> TipeOptions => MilestoneTipe.All;
    public IReadOnlyList<string> PrioritasOptions => Prioritas.All;
    public IReadOnlyList<string> StatusOptions => MilestoneStatus.All;

    public int BidangId { get => _bidangId; set => SetProperty(ref _bidangId, value); }
    public string Judul { get => _judul; set => SetProperty(ref _judul, value); }
    public string Deskripsi { get => _deskripsi; set => SetProperty(ref _deskripsi, value); }

    public string Tipe
    {
        get => _tipe;
        set
        {
            if (SetProperty(ref _tipe, value)) OnPropertyChanged(nameof(IsNumerik));
        }
    }

    public bool IsNumerik => Tipe == MilestoneTipe.Numerik;
    public string NilaiAwal { get => _nilaiAwal; set => SetProperty(ref _nilaiAwal, value); }
    public string NilaiTarget { get => _nilaiTarget; set => SetProperty(ref _nilaiTarget, value); }
    public string Satuan { get => _satuan; set => SetProperty(ref _satuan, value); }
    public string PrioritasDipilih { get => _prioritas; set => SetProperty(ref _prioritas, value); }
    public string Status { get => _status; set => SetProperty(ref _status, value); }
    public DateTime? TanggalMulai { get => _tanggalMulai; set => SetProperty(ref _tanggalMulai, value); }
    public DateTime? TenggatWaktu { get => _tenggatWaktu; set => SetProperty(ref _tenggatWaktu, value); }

    protected override Task SaveAsync()
    {
        decimal? awal = null, target = null;
        if (IsNumerik)
        {
            if (!Format.TryParseAngka(NilaiAwal, out var a))
                throw new AppValidationException("Nilai awal harus berupa angka (gunakan koma atau titik untuk desimal, tanpa pemisah ribuan).");
            if (!Format.TryParseAngka(NilaiTarget, out var t))
                throw new AppValidationException("Nilai target harus berupa angka (gunakan koma atau titik untuk desimal, tanpa pemisah ribuan).");
            awal = a;
            target = t;
        }
        if (TanggalMulai is null) throw new AppValidationException("Tanggal mulai wajib diisi.");

        return _service.SimpanAsync(new Milestone
        {
            MilestoneId = _asli.MilestoneId,
            BidangId = BidangId,
            Judul = Judul,
            Deskripsi = Deskripsi,
            Tipe = Tipe,
            NilaiAwal = awal,
            NilaiTarget = target,
            Satuan = Satuan,
            Prioritas = PrioritasDipilih,
            Status = Status,
            TanggalMulai = TanggalMulai.Value,
            TenggatWaktu = TenggatWaktu,
            TanggalTercapai = Status == _asli.Status ? _asli.TanggalTercapai : null,
        });
    }
}
