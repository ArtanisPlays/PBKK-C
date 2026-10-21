using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SIP.Helpers;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

/// <summary>Titik pada grafik garis perkembangan nilai.</summary>
public record TitikGrafik(double X, double Y, string Keterangan)
{
    public double Left => X - 5;
    public double Top => Y - 5;
}

public class MilestoneDetailViewModel : PageViewModelBase
{
    public const double LebarGrafik = 640;
    public const double TinggiGrafik = 200;
    private const double Padding = 14;

    private readonly int _milestoneId;
    private readonly MilestoneService _milestoneService = new();
    private readonly ProgresService _progresService = new();
    private readonly BidangService _bidangService = new();
    private Milestone? _milestone;
    private PointCollection _garis = new();
    private double _targetY;

    public MilestoneDetailViewModel(int milestoneId)
    {
        _milestoneId = milestoneId;
        KembaliCommand = new AsyncRelayCommand(() => Navigator.NavigateAsync(new MilestoneViewModel()));
        CatatProgresCommand = new AsyncRelayCommand(CatatAsync);
        EditCatatanCommand = new AsyncRelayCommand(p => p is CatatanProgres c ? EditCatatanAsync(c) : Task.CompletedTask);
        HapusCatatanCommand = new AsyncRelayCommand(p => p is CatatanProgres c ? HapusCatatanAsync(c) : Task.CompletedTask);
        EditMilestoneCommand = new AsyncRelayCommand(EditMilestoneAsync);
        TandaiTercapaiCommand = new AsyncRelayCommand(TandaiTercapaiAsync, () => Milestone is { Status: not MilestoneStatus.Tercapai });
    }

    public override string Title => Milestone?.Judul ?? "Detail Milestone";
    public override string Subtitle => Milestone is null ? string.Empty : $"{Milestone.BidangNama} · {Milestone.Tipe} · Prioritas {Milestone.Prioritas}";

    public Milestone? Milestone
    {
        get => _milestone;
        private set
        {
            SetProperty(ref _milestone, value);
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Subtitle));
        }
    }

    public ObservableCollection<CatatanProgres> Catatan { get; } = new();
    public ObservableCollection<TitikGrafik> Titik { get; } = new();

    public PointCollection Garis { get => _garis; private set => SetProperty(ref _garis, value); }
    public double TargetY { get => _targetY; private set => SetProperty(ref _targetY, value); }
    public double Lebar => LebarGrafik;
    public double Tinggi => TinggiGrafik;
    public string LabelAwal { get; private set; } = string.Empty;
    public string LabelTerakhir { get; private set; } = string.Empty;
    public string LabelTarget { get; private set; } = string.Empty;

    public bool HasGrafik => Milestone?.IsNumerik == true && Titik.Count >= 2;
    public bool HasCatatan => Catatan.Count > 0;
    public string RingkasanCatatan => Catatan.Count == 0
        ? "Belum ada catatan progres."
        : $"{Catatan.Count} catatan · terakhir {Catatan[0].Tanggal:dd MMM yyyy}";

    public ICommand KembaliCommand { get; }
    public ICommand CatatProgresCommand { get; }
    public ICommand EditCatatanCommand { get; }
    public ICommand HapusCatatanCommand { get; }
    public ICommand EditMilestoneCommand { get; }
    public ICommand TandaiTercapaiCommand { get; }

    protected override async Task OnLoadAsync()
    {
        Milestone = await _milestoneService.GetAsync(_milestoneId);
        var catatan = await _progresService.GetByMilestoneAsync(_milestoneId);
        Catatan.Clear();
        foreach (var c in catatan) Catatan.Add(c);
        BangunGrafik(Milestone, catatan);

        foreach (var name in new[] { nameof(HasGrafik), nameof(HasCatatan), nameof(RingkasanCatatan), nameof(LabelAwal), nameof(LabelTerakhir), nameof(LabelTarget) })
            OnPropertyChanged(name);
        CommandManager.InvalidateRequerySuggested();
    }

    /// <summary>Memetakan nilai awal dan setiap catatan bernilai ke koordinat kanvas 640×200.</summary>
    private void BangunGrafik(Milestone m, List<CatatanProgres> catatan)
    {
        Titik.Clear();
        if (!m.IsNumerik || m.NilaiAwal is not { } awal || m.NilaiTarget is not { } target)
        {
            Garis = new PointCollection();
            return;
        }

        var data = new List<(DateTime Tanggal, decimal Nilai, string Ket)> { (m.TanggalMulai, awal, "Nilai awal") };
        data.AddRange(catatan.Where(c => c.Nilai.HasValue)
            .OrderBy(c => c.Tanggal).ThenBy(c => c.ProgresId)
            .Select(c => (c.Tanggal, c.Nilai!.Value, c.Catatan)));

        var nilaiMin = (double)Math.Min(data.Min(d => d.Nilai), Math.Min(awal, target));
        var nilaiMax = (double)Math.Max(data.Max(d => d.Nilai), Math.Max(awal, target));
        if (Math.Abs(nilaiMax - nilaiMin) < 0.0001) nilaiMax = nilaiMin + 1;

        var tanggalAwal = data.Min(d => d.Tanggal);
        var rentangHari = Math.Max(1, (data.Max(d => d.Tanggal) - tanggalAwal).TotalDays);

        double X(DateTime t) => Padding + (t - tanggalAwal).TotalDays / rentangHari * (LebarGrafik - 2 * Padding);
        double Y(decimal v) => Padding + (1 - ((double)v - nilaiMin) / (nilaiMax - nilaiMin)) * (TinggiGrafik - 2 * Padding);

        var points = new PointCollection();
        foreach (var d in data)
        {
            var p = new Point(X(d.Tanggal), Y(d.Nilai));
            points.Add(p);
            Titik.Add(new TitikGrafik(p.X, p.Y, $"{d.Tanggal:dd MMM yyyy}: {Format.Angka(d.Nilai)} {m.Satuan}\n{d.Ket}"));
        }
        points.Freeze();
        Garis = points;
        TargetY = Y(target);

        var terakhir = data[^1];
        LabelAwal = $"Awal: {Format.Angka(awal)} {m.Satuan} ({m.TanggalMulai:dd MMM})";
        LabelTerakhir = $"Terakhir: {Format.Angka(terakhir.Nilai)} {m.Satuan} ({terakhir.Tanggal:dd MMM})";
        LabelTarget = $"Target: {Format.Angka(target)} {m.Satuan}";
    }

    private async Task CatatAsync()
    {
        if (Milestone is null) return;
        var editor = new ProgresEditorViewModel(Milestone, new CatatanProgres { MilestoneId = Milestone.MilestoneId, Tanggal = DateTime.Today });
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success(editor.BaruTercapai
            ? $"Selamat! Milestone \"{Milestone.Judul}\" tercapai."
            : "Catatan progres disimpan.");
        await LoadAsync();
    }

    private async Task EditCatatanAsync(CatatanProgres c)
    {
        if (Milestone is null) return;
        var editor = new ProgresEditorViewModel(Milestone, c);
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success("Catatan progres diperbarui.");
        await LoadAsync();
    }

    private async Task HapusCatatanAsync(CatatanProgres c)
    {
        if (!DialogService.Confirm($"Hapus catatan tanggal {c.Tanggal:dd MMM yyyy}?", "Hapus catatan")) return;
        await _progresService.HapusAsync(c);
        NotificationService.Success("Catatan progres dihapus.");
        await LoadAsync();
    }

    private async Task EditMilestoneAsync()
    {
        if (Milestone is null) return;
        var bidang = (await _bidangService.GetAllAsync()).Where(b => b.IsActive || b.BidangId == Milestone.BidangId).ToList();
        if (!DialogService.ShowEditor(new MilestoneEditorViewModel(Milestone, bidang))) return;
        NotificationService.Success("Perubahan milestone disimpan.");
        await LoadAsync();
    }

    private async Task TandaiTercapaiAsync()
    {
        if (Milestone is null) return;
        if (!DialogService.Confirm($"Tandai \"{Milestone.Judul}\" sebagai tercapai hari ini?", "Milestone tercapai")) return;
        await _milestoneService.TandaiTercapaiAsync(Milestone);
        NotificationService.Success($"Selamat! Milestone \"{Milestone.Judul}\" tercapai.");
        await LoadAsync();
    }
}

public class ProgresEditorViewModel : EditorViewModelBase
{
    private readonly ProgresService _service = new();
    private readonly Milestone _milestone;
    private readonly CatatanProgres _asli;
    private DateTime? _tanggal;
    private string _nilai;
    private string _catatan;
    private Pilihan<int?> _refleksi;

    public ProgresEditorViewModel(Milestone milestone, CatatanProgres catatan)
    {
        _milestone = milestone;
        _asli = catatan;
        _tanggal = catatan.Tanggal;
        _nilai = catatan.ProgresId == 0 ? string.Empty : Format.AngkaInput(catatan.Nilai);
        _catatan = catatan.Catatan;
        _refleksi = RefleksiOptions.First(o => o.Value == catatan.Refleksi);
    }

    public override string Title => _asli.ProgresId == 0 ? "Catat Progres" : "Ubah Catatan Progres";
    public string JudulMilestone => _milestone.Judul;
    public bool IsNumerik => _milestone.IsNumerik;
    public string LabelNilai => $"Nilai tercatat saat ini ({_milestone.Satuan ?? "angka"})";
    public string PetunjukNilai =>
        $"Isi posisimu sekarang, bukan selisihnya. Nilai awal {Format.Angka(_milestone.NilaiAwal ?? 0)}, " +
        $"terakhir {Format.Angka(_milestone.NilaiSaatIni)}, target {Format.Angka(_milestone.NilaiTarget ?? 0)} {_milestone.Satuan}.";

    public bool BaruTercapai { get; private set; }

    public IReadOnlyList<Pilihan<int?>> RefleksiOptions { get; } = new List<Pilihan<int?>>
    {
        new(null, "— Tidak diisi —"),
        new(1, "★☆☆☆☆  1 · Sangat berat"),
        new(2, "★★☆☆☆  2 · Kurang lancar"),
        new(3, "★★★☆☆  3 · Biasa saja"),
        new(4, "★★★★☆  4 · Baik"),
        new(5, "★★★★★  5 · Sangat baik"),
    };

    public DateTime? Tanggal { get => _tanggal; set => SetProperty(ref _tanggal, value); }
    public string Nilai { get => _nilai; set => SetProperty(ref _nilai, value); }
    public string Catatan { get => _catatan; set => SetProperty(ref _catatan, value); }
    public Pilihan<int?> Refleksi { get => _refleksi; set => SetProperty(ref _refleksi, value); }

    protected override async Task SaveAsync()
    {
        if (Tanggal is null) throw new AppValidationException("Tanggal wajib diisi.");
        decimal? nilai = null;
        if (IsNumerik)
        {
            if (!Format.TryParseAngka(Nilai, out var n))
                throw new AppValidationException("Nilai harus berupa angka (gunakan koma atau titik untuk desimal, tanpa pemisah ribuan).");
            nilai = n;
        }

        BaruTercapai = await _service.SimpanAsync(new CatatanProgres
        {
            ProgresId = _asli.ProgresId,
            MilestoneId = _milestone.MilestoneId,
            Tanggal = Tanggal.Value,
            Nilai = nilai,
            Catatan = Catatan,
            Refleksi = Refleksi?.Value,
        });
    }
}
