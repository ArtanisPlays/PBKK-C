using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using SIP.Models;
using SIP.Services;
using SIP.Views;

namespace SIP;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Format tanggal dan angka mengikuti bahasa Indonesia di seluruh aplikasi.
        var indonesia = CultureInfo.GetCultureInfo("id-ID");
        CultureInfo.DefaultThreadCurrentCulture = indonesia;
        CultureInfo.DefaultThreadCurrentUICulture = indonesia;
        Thread.CurrentThread.CurrentCulture = indonesia;
        Thread.CurrentThread.CurrentUICulture = indonesia;
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(indonesia.IetfLanguageTag)));

        // Teks petunjuk DatePicker bawaan WPF berbahasa Inggris ("Select a date").
        EventManager.RegisterClassHandler(typeof(DatePicker), FrameworkElement.LoadedEvent, new RoutedEventHandler(TerjemahkanDatePicker));
        EventManager.RegisterClassHandler(typeof(DatePicker), DatePicker.SelectedDateChangedEvent,
            new EventHandler<SelectionChangedEventArgs>((s, _) => TerjemahkanDatePicker(s, null)));

        // Error tak terduga dicatat dan ditampilkan sebagai pesan, bukan menutup aplikasi.
        DispatcherUnhandledException += (_, args) =>
        {
            ErrorHandler.Log(args.Exception);
            MessageBox.Show(ErrorHandler.FriendlyMessage(args.Exception), "SIP", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        ThemeService.Apply(Tema.Terang);
        new LoginWindow().Show();
    }

    private static readonly DependencyProperty? WatermarkProperty =
        typeof(DatePickerTextBox).GetField("WatermarkProperty", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null) as DependencyProperty;

    private static void TerjemahkanDatePicker(object? sender, RoutedEventArgs? e)
    {
        if (sender is DatePicker picker && WatermarkProperty is not null
            && picker.Template?.FindName("PART_TextBox", picker) is DatePickerTextBox box)
        {
            box.SetValue(WatermarkProperty, "Pilih tanggal");
        }
    }
}
