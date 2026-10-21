using System.Windows;
using SIP.Models;
using SIP.Services;
using SIP.ViewModels;

namespace SIP.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel = new();

    public LoginWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        _viewModel.LoginSucceeded += OnLoginSucceeded;
        Loaded += async (_, _) =>
        {
            UsernameBox.Focus();
            await _viewModel.InitializeAsync();
        };
    }

    private void OnLoginSucceeded(User user)
    {
        // Preferensi tema disimpan per pengguna.
        ThemeService.Apply(user.Tema);
        var main = new MainWindow();
        Application.Current.MainWindow = main;
        main.Show();
        Close();
    }
}
