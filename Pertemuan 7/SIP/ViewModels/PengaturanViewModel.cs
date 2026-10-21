using System.Windows.Input;
using SIP.Data;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public class PengaturanViewModel : PageViewModelBase
{
    private readonly AuthService _auth = new();
    private readonly MainViewModel _main;
    private string _namaLengkap = string.Empty;
    private string _passwordLama = string.Empty;
    private string _passwordBaru = string.Empty;
    private string _konfirmasi = string.Empty;

    public PengaturanViewModel(MainViewModel main)
    {
        _main = main;
        SimpanProfilCommand = new AsyncRelayCommand(SimpanProfilAsync);
        UbahPasswordCommand = new AsyncRelayCommand(UbahPasswordAsync);
        PilihTemaCommand = new AsyncRelayCommand(p => p is string tema ? PilihTemaAsync(tema) : Task.CompletedTask);
    }

    public override string Title => "Pengaturan";
    public override string Subtitle => "Profil, keamanan akun, dan tampilan aplikasi.";

    public string Username => Session.CurrentUser?.Username ?? string.Empty;
    public string Role => Session.CurrentUser?.Role ?? string.Empty;
    public string NamaLengkap { get => _namaLengkap; set => SetProperty(ref _namaLengkap, value); }
    public string PasswordLama { get => _passwordLama; set => SetProperty(ref _passwordLama, value); }
    public string PasswordBaru { get => _passwordBaru; set => SetProperty(ref _passwordBaru, value); }
    public string Konfirmasi { get => _konfirmasi; set => SetProperty(ref _konfirmasi, value); }

    public bool IsTemaTerang => ThemeService.Current == Tema.Terang;
    public bool IsTemaGelap => ThemeService.Current == Tema.Gelap;

    public string InfoServer => $"{Db.DatabaseName} @ {Db.ServerName}";
    public string InfoVersi => $"SIP {typeof(PengaturanViewModel).Assembly.GetName().Version?.ToString(3)} · .NET {Environment.Version}";
    public string InfoLog => ErrorHandler.LogFolder;

    public ICommand SimpanProfilCommand { get; }
    public ICommand UbahPasswordCommand { get; }
    public ICommand PilihTemaCommand { get; }

    protected override Task OnLoadAsync()
    {
        NamaLengkap = Session.CurrentUser?.NamaLengkap ?? string.Empty;
        return Task.CompletedTask;
    }

    private async Task SimpanProfilAsync()
    {
        await _auth.UbahNamaAsync(NamaLengkap);
        _main.RefreshUser();
        NotificationService.Success("Profil disimpan.");
    }

    private async Task UbahPasswordAsync()
    {
        await _auth.UbahPasswordAsync(PasswordLama, PasswordBaru, Konfirmasi);
        PasswordLama = PasswordBaru = Konfirmasi = string.Empty;
        NotificationService.Success("Password berhasil diubah.");
    }

    private async Task PilihTemaAsync(string tema)
    {
        await _main.SetThemeAsync(tema);
        OnPropertyChanged(nameof(IsTemaTerang));
        OnPropertyChanged(nameof(IsTemaGelap));
        NotificationService.Success($"Tema {tema.ToLower()} diterapkan dan disimpan untuk akunmu.");
    }
}
