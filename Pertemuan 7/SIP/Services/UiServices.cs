using System.Windows;
using Microsoft.Win32;
using SIP.Models;
using SIP.ViewModels;
using SIP.Views;

namespace SIP.Services;

/// <summary>Mengganti tema terang/gelap: tema Fluent bawaan WPF untuk kontrol standar dan token warna SIP.</summary>
public static class ThemeService
{
    public static string Current { get; private set; } = Tema.Terang;

    public static void Apply(string tema)
    {
        Current = tema == Tema.Gelap ? Tema.Gelap : Tema.Terang;
        var app = Application.Current;
        app.ThemeMode = Current == Tema.Gelap ? ThemeMode.Dark : ThemeMode.Light;

        var source = new Uri($"pack://application:,,,/SIP;component/Themes/{(Current == Tema.Gelap ? "Dark" : "Light")}.xaml");
        var merged = app.Resources.MergedDictionaries;
        // Dikenali lewat token milik SIP, bukan nama file, agar kamus Fluent.Light.xaml bawaan WPF tidak ikut terganti.
        var existing = merged.FirstOrDefault(d => d.Contains("SidebarBrush"));
        var baru = new ResourceDictionary { Source = source };
        if (existing is null) merged.Insert(0, baru);
        else merged[merged.IndexOf(existing)] = baru;
    }
}

/// <summary>Membuka dialog dari ViewModel tanpa ViewModel perlu mengenal kelas Window.</summary>
public static class DialogService
{
    private static Window? Owner
        => Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive) ?? Application.Current.MainWindow;

    public static bool ShowEditor(EditorViewModelBase editor)
    {
        var window = new DialogWindow { DataContext = editor, Title = editor.Title };
        if (Owner is { IsVisible: true } owner && owner != window) window.Owner = owner;
        editor.CloseRequested += result => window.DialogResult = result;
        return window.ShowDialog() == true;
    }

    public static bool Confirm(string message, string title = "Konfirmasi")
    {
        var result = Owner is { } owner
            ? MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No)
            : MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        return result == MessageBoxResult.Yes;
    }

    public static string? SaveFile(string defaultName, string filter)
    {
        var dialog = new SaveFileDialog { FileName = defaultName, Filter = filter, AddExtension = true };
        return dialog.ShowDialog(Owner) == true ? dialog.FileName : null;
    }
}

/// <summary>Navigasi antarhalaman di dalam jendela utama.</summary>
public static class Navigator
{
    public static Func<PageViewModelBase, Task>? Handler { get; set; }

    public static Task NavigateAsync(PageViewModelBase page) => Handler?.Invoke(page) ?? Task.CompletedTask;
}
