using System.ComponentModel;
using System.Windows;
using SIP.ViewModels;

namespace SIP.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();
    private bool _logout;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        _viewModel.LogoutRequested += () =>
        {
            _logout = true;
            new LoginWindow().Show();
            Close();
        };
        Loaded += async (_, _) => await _viewModel.StartAsync();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_logout) _viewModel.Cleanup();
        base.OnClosing(e);
    }
}
