using System.Collections.ObjectModel;
using System.Windows.Input;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public class BidangViewModel : PageViewModelBase
{
    private readonly BidangService _service = new();
    private List<BidangPerkembangan> _semua = new();
    private string _keyword = string.Empty;
    private bool _tampilkanNonaktif = true;

    public BidangViewModel()
    {
        TambahCommand = new AsyncRelayCommand(TambahAsync);
        EditCommand = new AsyncRelayCommand(p => p is BidangPerkembangan b ? EditAsync(b) : Task.CompletedTask);
        HapusCommand = new AsyncRelayCommand(p => p is BidangPerkembangan b ? HapusAsync(b) : Task.CompletedTask);
        LihatMilestoneCommand = new AsyncRelayCommand(p => p is BidangPerkembangan b
            ? Navigator.NavigateAsync(new MilestoneViewModel(b.BidangId))
            : Task.CompletedTask);
    }

    public override string Title => "Bidang Perkembangan";
    public override string Subtitle => "Tentukan sendiri area hidup yang ingin kamu kembangkan.";

    public ObservableCollection<BidangPerkembangan> Items { get; } = new();
    public ICommand TambahCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand HapusCommand { get; }
    public ICommand LihatMilestoneCommand { get; }

    public string Keyword
    {
        get => _keyword;
        set
        {
            if (SetProperty(ref _keyword, value)) Terapkan();
        }
    }

    public bool TampilkanNonaktif
    {
        get => _tampilkanNonaktif;
        set
        {
            if (SetProperty(ref _tampilkanNonaktif, value)) Terapkan();
        }
    }

    public bool IsEmpty => Items.Count == 0 && !IsLoading;
    public string EmptyMessage => _semua.Count == 0
        ? "Belum ada bidang perkembangan. Mulai dengan menambahkan bidang seperti Kesehatan, Karier, atau Keterampilan."
        : "Tidak ada bidang yang cocok dengan pencarian.";

    protected override async Task OnLoadAsync()
    {
        _semua = await _service.GetAllAsync();
        Terapkan();
    }

    private void Terapkan()
    {
        var kata = Keyword.Trim();
        Items.Clear();
        foreach (var b in _semua.Where(b => (TampilkanNonaktif || b.IsActive)
                                            && (kata.Length == 0
                                                || b.Nama.Contains(kata, StringComparison.CurrentCultureIgnoreCase)
                                                || (b.Deskripsi?.Contains(kata, StringComparison.CurrentCultureIgnoreCase) ?? false))))
            Items.Add(b);
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(EmptyMessage));
    }

    private async Task TambahAsync()
    {
        var warna = BidangService.PaletWarna.FirstOrDefault(w => _semua.All(b => !b.Warna.Equals(w, StringComparison.OrdinalIgnoreCase)))
                    ?? BidangService.PaletWarna[_semua.Count % BidangService.PaletWarna.Length];
        var editor = new BidangEditorViewModel(new BidangPerkembangan { Warna = warna });
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success($"Bidang \"{editor.Nama.Trim()}\" ditambahkan.");
        await LoadAsync();
    }

    private async Task EditAsync(BidangPerkembangan b)
    {
        var editor = new BidangEditorViewModel(b);
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success("Perubahan bidang disimpan.");
        await LoadAsync();
    }

    private async Task HapusAsync(BidangPerkembangan b)
    {
        var pesan = b.JumlahMilestone > 0
            ? $"Hapus bidang \"{b.Nama}\"?\n\n{b.JumlahMilestone} milestone beserta seluruh catatan progresnya juga akan terhapus. Tindakan ini tidak dapat dibatalkan.\n\nTip: nonaktifkan bidang bila hanya ingin menyembunyikannya."
            : $"Hapus bidang \"{b.Nama}\"?";
        if (!DialogService.Confirm(pesan, "Hapus bidang")) return;
        await _service.HapusAsync(b);
        NotificationService.Success($"Bidang \"{b.Nama}\" dihapus.");
        await LoadAsync();
    }
}

public class BidangEditorViewModel : EditorViewModelBase
{
    private readonly BidangService _service = new();
    private readonly BidangPerkembangan _asli;
    private string _nama;
    private string _deskripsi;
    private string _warna;
    private bool _isActive;

    public BidangEditorViewModel(BidangPerkembangan bidang)
    {
        _asli = bidang;
        _nama = bidang.Nama;
        _deskripsi = bidang.Deskripsi ?? string.Empty;
        _warna = bidang.Warna;
        _isActive = bidang.IsActive;
    }

    public override string Title => _asli.BidangId == 0 ? "Tambah Bidang Perkembangan" : "Ubah Bidang Perkembangan";
    public IReadOnlyList<string> PaletWarna => BidangService.PaletWarna;

    public string Nama { get => _nama; set => SetProperty(ref _nama, value); }
    public string Deskripsi { get => _deskripsi; set => SetProperty(ref _deskripsi, value); }
    public string Warna { get => _warna; set => SetProperty(ref _warna, value); }
    public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

    protected override Task SaveAsync() => _service.SimpanAsync(new BidangPerkembangan
    {
        BidangId = _asli.BidangId,
        Nama = Nama,
        Deskripsi = Deskripsi,
        Warna = Warna,
        IsActive = IsActive,
    });
}
