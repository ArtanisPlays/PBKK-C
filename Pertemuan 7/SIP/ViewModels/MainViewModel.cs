using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using SIP.Models;
using SIP.Services;

namespace SIP.ViewModels;

public class NavItem : ObservableObject
{
    private bool _isActive;

    private NavItem(string title, string glyph, Type pageType, Func<PageViewModelBase> factory)
    {
        Title = title;
        Glyph = glyph;
        PageType = pageType;
        Factory = factory;
    }

    public static NavItem Create<T>(string title, string glyph, Func<T> factory) where T : PageViewModelBase
        => new(title, glyph, typeof(T), factory);

    public string Title { get; }
    public string Glyph { get; }
    public Type PageType { get; }
    public Func<PageViewModelBase> Factory { get; }
    public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }
}

public class MainViewModel : ObservableObject
{
    private readonly AuthService _auth = new();
    private readonly Func<PageViewModelBase, Task> _navigationHandler;
    private readonly DispatcherTimer _toastTimer = new() { Interval = TimeSpan.FromSeconds(3.5) };
    private PageViewModelBase? _currentPage;
    private string? _toastMessage;
    private bool _isToastError;
    private bool _isToastVisible;

    public MainViewModel()
    {
        var user = Session.RequireUser();
        NavItems.Add(NavItem.Create("Dashboard", "\uE80F", () => new DashboardViewModel()));
        NavItems.Add(NavItem.Create("Bidang", "\uE8EC", () => new BidangViewModel()));
        NavItems.Add(NavItem.Create("Milestone", "\uE7C1", () => new MilestoneViewModel()));
        NavItems.Add(NavItem.Create("Linimasa", "\uE81C", () => new LinimasaViewModel()));
        NavItems.Add(NavItem.Create("Laporan", "\uE9D2", () => new LaporanViewModel()));
        if (user.IsAdmin) NavItems.Add(NavItem.Create("Pengguna", "\uE716", () => new PenggunaViewModel()));
        NavItems.Add(NavItem.Create("Pengaturan", "\uE713", () => new PengaturanViewModel(this)));

        NavigateCommand = new AsyncRelayCommand(p => p is NavItem item ? OpenAsync(item) : Task.CompletedTask);
        ToggleThemeCommand = new AsyncRelayCommand(() => SetThemeAsync(IsDarkTheme ? Tema.Terang : Tema.Gelap));
        LogoutCommand = new RelayCommand(Logout);
        CloseToastCommand = new RelayCommand(() => IsToastVisible = false);

        _toastTimer.Tick += (_, _) =>
        {
            _toastTimer.Stop();
            IsToastVisible = false;
        };
        NotificationService.Raised += ShowToast;
        _navigationHandler = NavigateToAsync;
        Navigator.Handler = _navigationHandler;
    }

    public event Action? LogoutRequested;

    public ObservableCollection<NavItem> NavItems { get; } = new();
    public ICommand NavigateCommand { get; }
    public ICommand ToggleThemeCommand { get; }
    public ICommand LogoutCommand { get; }
    public ICommand CloseToastCommand { get; }

    public PageViewModelBase? CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    public string NamaPengguna => Session.CurrentUser?.NamaLengkap ?? string.Empty;
    public string RolePengguna => Session.CurrentUser?.Role ?? string.Empty;
    public string Inisial => string.Concat(NamaPengguna.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(s => char.ToUpper(s[0])));
    public bool IsDarkTheme => ThemeService.Current == Tema.Gelap;
    public string ThemeLabel => IsDarkTheme ? "Mode terang" : "Mode gelap";
    public string ThemeGlyph => IsDarkTheme ? "\uE706" : "\uE708";
    public string TanggalHariIni => DateTime.Today.ToString("dddd, dd MMMM yyyy");

    public string? ToastMessage { get => _toastMessage; private set => SetProperty(ref _toastMessage, value); }
    public bool IsToastError { get => _isToastError; private set => SetProperty(ref _isToastError, value); }
    public bool IsToastVisible { get => _isToastVisible; private set => SetProperty(ref _isToastVisible, value); }

    public Task StartAsync() => OpenAsync(NavItems[0]);

    public async Task SetThemeAsync(string tema)
    {
        ThemeService.Apply(tema);
        OnPropertyChanged(nameof(IsDarkTheme));
        OnPropertyChanged(nameof(ThemeLabel));
        OnPropertyChanged(nameof(ThemeGlyph));
        await _auth.SimpanTemaAsync(tema);
    }

    public void RefreshUser()
    {
        OnPropertyChanged(nameof(NamaPengguna));
        OnPropertyChanged(nameof(Inisial));
    }

    private Task OpenAsync(NavItem item)
    {
        foreach (var nav in NavItems) nav.IsActive = nav == item;
        return NavigateToAsync(item.Factory());
    }

    private async Task NavigateToAsync(PageViewModelBase page)
    {
        // Saat membuka halaman detail, menu induknya tetap ditandai aktif.
        var induk = page switch
        {
            MilestoneDetailViewModel => "Milestone",
            _ => NavItems.FirstOrDefault(n => n.PageType == page.GetType())?.Title,
        };
        if (induk is not null)
            foreach (var nav in NavItems) nav.IsActive = nav.Title == induk;

        CurrentPage = page;
        await page.LoadAsync();
    }

    private void ShowToast(string message, bool isError)
    {
        ToastMessage = message;
        IsToastError = isError;
        IsToastVisible = true;
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    private void Logout()
    {
        if (!DialogService.Confirm("Keluar dari SIP?", "Logout")) return;
        Cleanup();
        _auth.Logout();
        LogoutRequested?.Invoke();
    }

    public void Cleanup()
    {
        NotificationService.Raised -= ShowToast;
        _toastTimer.Stop();
        if (Navigator.Handler == _navigationHandler) Navigator.Handler = null;
    }
}
