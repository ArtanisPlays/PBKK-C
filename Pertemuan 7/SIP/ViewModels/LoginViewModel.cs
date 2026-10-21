using System.Windows.Input;
using SIP.Data;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public class LoginViewModel : ObservableObject
{
    private readonly AuthService _auth = new();
    private bool _isRegisterMode;
    private bool _isBusy;
    private bool _isDatabaseReady;
    private string _statusMessage = "Menghubungkan ke database…";
    private string? _errorMessage;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _namaLengkap = string.Empty;
    private string _konfirmasiPassword = string.Empty;

    public LoginViewModel()
    {
        SubmitCommand = new AsyncRelayCommand(SubmitAsync, () => IsDatabaseReady && !IsBusy);
        ToggleModeCommand = new RelayCommand(() =>
        {
            IsRegisterMode = !IsRegisterMode;
            ErrorMessage = null;
        });
        RetryCommand = new AsyncRelayCommand(InitializeAsync, () => !IsBusy);
    }

    public event Action<User>? LoginSucceeded;

    public ICommand SubmitCommand { get; }
    public ICommand ToggleModeCommand { get; }
    public ICommand RetryCommand { get; }

    public bool IsRegisterMode
    {
        get => _isRegisterMode;
        set
        {
            if (!SetProperty(ref _isRegisterMode, value)) return;
            OnPropertyChanged(nameof(FormTitle));
            OnPropertyChanged(nameof(SubmitLabel));
            OnPropertyChanged(nameof(ToggleLabel));
        }
    }

    public string FormTitle => IsRegisterMode ? "Buat akun baru" : "Masuk ke SIP";
    public string SubmitLabel => IsRegisterMode ? "Daftar & Masuk" : "Masuk";
    public string ToggleLabel => IsRegisterMode ? "Sudah punya akun? Masuk" : "Belum punya akun? Daftar";

    public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }
    public bool IsDatabaseReady { get => _isDatabaseReady; set => SetProperty(ref _isDatabaseReady, value); }
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
    public string? ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string NamaLengkap { get => _namaLengkap; set => SetProperty(ref _namaLengkap, value); }
    public string KonfirmasiPassword { get => _konfirmasiPassword; set => SetProperty(ref _konfirmasiPassword, value); }

    /// <summary>Menyiapkan koneksi dan skema database sebelum login dapat dilakukan.</summary>
    public async Task InitializeAsync()
    {
        if (IsDatabaseReady) return;
        IsBusy = true;
        ErrorMessage = null;
        StatusMessage = "Menghubungkan ke database…";
        try
        {
            Db.Configure(AppConfig.LoadConnectionString());
            await DatabaseInitializer.InitializeAsync();
            IsDatabaseReady = true;
            StatusMessage = $"Terhubung ke {Db.DatabaseName} di {Db.ServerName}";
        }
        catch (Exception ex)
        {
            ErrorHandler.Log(ex);
            StatusMessage = "Database belum tersedia.";
            ErrorMessage = ex is InvalidOperationException { InnerException: null }
                ? ex.Message
                : ErrorHandler.FriendlyMessage(ex) + " Periksa ConnectionStrings:SipDb pada appsettings.json.";
        }
        finally
        {
            IsBusy = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private async Task SubmitAsync()
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var user = IsRegisterMode
                ? await _auth.RegisterAsync(NamaLengkap, Username, Password, KonfirmasiPassword)
                : await _auth.LoginAsync(Username, Password);
            Password = string.Empty;
            KonfirmasiPassword = string.Empty;
            LoginSucceeded?.Invoke(user);
        }
        catch (Exception ex)
        {
            if (ex is not AppValidationException) ErrorHandler.Log(ex);
            ErrorMessage = ErrorHandler.FriendlyMessage(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
