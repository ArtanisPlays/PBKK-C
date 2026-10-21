using System.Collections.ObjectModel;
using System.Windows;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

/// <summary>Satu batang pada grafik kolom catatan mingguan.</summary>
public record KolomGrafik(string Label, int Jumlah, int Maksimum, bool IsMingguIni)
{
    public GridLength Terisi => new(Jumlah, GridUnitType.Star);
    public GridLength Sisa => new(Maksimum == 0 ? 1 : Maksimum - Jumlah, GridUnitType.Star);
}

public class DashboardViewModel : PageViewModelBase
{
    private readonly DashboardService _service = new();
    private DashboardData _data = new();

    public override string Title => "Dashboard";
    public override string Subtitle => $"Halo, {Session.CurrentUser?.NamaLengkap}! Berikut ringkasan perkembanganmu.";

    public int BidangAktif => _data.BidangAktif;
    public int MilestoneAktif => _data.MilestoneAktif;
    public int MilestoneTercapai => _data.MilestoneTercapai;
    public int StreakHari => _data.StreakHari;
    public string StreakKeterangan => $"{_data.Catatan30Hari} catatan dalam 30 hari";

    public ObservableCollection<BidangPerkembangan> ProgresBidang { get; } = new();
    public ObservableCollection<KolomGrafik> GrafikMingguan { get; } = new();
    public ObservableCollection<Milestone> TenggatTerdekat { get; } = new();
    public ObservableCollection<Aktivitas> AktivitasTerbaru { get; } = new();

    public bool HasProgresBidang => ProgresBidang.Count > 0;
    public bool HasCatatan => GrafikMingguan.Any(k => k.Jumlah > 0);
    public bool HasTenggat => TenggatTerdekat.Count > 0;
    public bool HasAktivitas => AktivitasTerbaru.Count > 0;

    protected override async Task OnLoadAsync()
    {
        _data = await _service.GetAsync();

        Isi(ProgresBidang, _data.ProgresBidang);
        var maks = _data.CatatanMingguan.Count == 0 ? 0 : _data.CatatanMingguan.Max(x => x.Jumlah);
        Isi(GrafikMingguan, _data.CatatanMingguan.Select((x, i) =>
            new KolomGrafik(x.AwalMinggu.ToString("dd MMM"), x.Jumlah, maks, i == _data.CatatanMingguan.Count - 1)));
        Isi(TenggatTerdekat, _data.TenggatTerdekat);
        Isi(AktivitasTerbaru, _data.AktivitasTerbaru);

        foreach (var name in new[]
                 {
                     nameof(BidangAktif), nameof(MilestoneAktif), nameof(MilestoneTercapai), nameof(StreakHari),
                     nameof(StreakKeterangan), nameof(HasProgresBidang), nameof(HasCatatan), nameof(HasTenggat), nameof(HasAktivitas),
                 })
            OnPropertyChanged(name);
    }

    private static void Isi<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var item in items) target.Add(item);
    }
}
