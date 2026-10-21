using System.Collections.ObjectModel;
using System.Windows.Input;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

/// <summary>Manajemen akun, hanya untuk Administrator.</summary>
public class PenggunaViewModel : PageViewModelBase
{
    private readonly UserService _service = new();
    private User? _selected;

    public PenggunaViewModel()
    {
        TambahCommand = new AsyncRelayCommand(TambahAsync);
        EditCommand = new AsyncRelayCommand(p => (p as User ?? Selected) is { } u ? EditAsync(u) : Task.CompletedTask);
        ResetPasswordCommand = new AsyncRelayCommand(p => (p as User ?? Selected) is { } u ? ResetAsync(u) : Task.CompletedTask);
    }

    public override string Title => "Manajemen Pengguna";
    public override string Subtitle => "Kelola akun, peran, dan status aktif pengguna SIP.";

    public ObservableCollection<User> Items { get; } = new();
    public User? Selected { get => _selected; set => SetProperty(ref _selected, value); }

    public ICommand TambahCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand ResetPasswordCommand { get; }

    protected override async Task OnLoadAsync()
    {
        var users = await _service.GetAllAsync();
        Items.Clear();
        foreach (var u in users) Items.Add(u);
    }

    private async Task TambahAsync()
    {
        var editor = new PenggunaEditorViewModel(new User());
        if (!DialogService.ShowEditor(editor)) return;
        NotificationService.Success($"Akun \"{editor.Username.Trim()}\" dibuat.");
        await LoadAsync();
    }

    private async Task EditAsync(User u)
    {
        if (!DialogService.ShowEditor(new PenggunaEditorViewModel(u))) return;
        NotificationService.Success("Perubahan akun disimpan.");
        await LoadAsync();
    }

    private Task ResetAsync(User u)
    {
        if (DialogService.ShowEditor(new ResetPasswordViewModel(u)))
            NotificationService.Success($"Password \"{u.Username}\" telah diatur ulang.");
        return Task.CompletedTask;
    }
}

public class PenggunaEditorViewModel : EditorViewModelBase
{
    private readonly UserService _service = new();
    private readonly User _asli;
    private string _username;
    private string _namaLengkap;
    private string _role;
    private bool _isActive;
    private string _password = string.Empty;
    private string _konfirmasi = string.Empty;

    public PenggunaEditorViewModel(User user)
    {
        _asli = user;
        _username = user.Username;
        _namaLengkap = user.NamaLengkap;
        _role = user.Role;
        _isActive = user.IsActive;
    }

    public override string Title => IsBaru ? "Tambah Pengguna" : "Ubah Pengguna";
    public bool IsBaru => _asli.UserId == 0;
    public IReadOnlyList<string> RoleOptions => Roles.All;

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string NamaLengkap { get => _namaLengkap; set => SetProperty(ref _namaLengkap, value); }
    public string Role { get => _role; set => SetProperty(ref _role, value); }
    public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string Konfirmasi { get => _konfirmasi; set => SetProperty(ref _konfirmasi, value); }

    protected override Task SaveAsync() => _service.SimpanAsync(new User
    {
        UserId = _asli.UserId,
        Username = IsBaru ? Username : _asli.Username,
        NamaLengkap = NamaLengkap,
        Role = Role,
        IsActive = IsActive,
    }, Password, Konfirmasi);
}

public class ResetPasswordViewModel : EditorViewModelBase
{
    private readonly UserService _service = new();
    private readonly User _user;
    private string _password = string.Empty;
    private string _konfirmasi = string.Empty;

    public ResetPasswordViewModel(User user) => _user = user;

    public override string Title => "Atur Ulang Password";
    public override string SaveLabel => "Atur Ulang";
    public string Keterangan => $"Password baru untuk akun \"{_user.Username}\" ({_user.NamaLengkap}). Sampaikan password ini kepada pemilik akun secara langsung.";

    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string Konfirmasi { get => _konfirmasi; set => SetProperty(ref _konfirmasi, value); }

    protected override Task SaveAsync() => _service.ResetPasswordAsync(_user, Password, Konfirmasi);
}
