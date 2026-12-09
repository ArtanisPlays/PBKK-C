using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace PBKKC.Pertemuan6;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var window = new MainWindow();
        MainWindow = window;

        var screenshotIdx = Array.IndexOf(e.Args, "--screenshot");
        if (screenshotIdx >= 0 && screenshotIdx + 1 < e.Args.Length)
        {
            var outPath = e.Args[screenshotIdx + 1];
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Left = -3200;
            window.Top = 0;
            window.ShowInTaskbar = false;
            window.Loaded += (_, _) =>
            {
                window.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () =>
                {
                    try
                    {
                        CaptureWindow(window, outPath);
                    }
                    finally
                    {
                        Shutdown(0);
                    }
                });
            };
            window.Show();
            return;
        }

        window.Show();
    }

    private static void CaptureWindow(Window window, string outputPath)
    {
        window.UpdateLayout();
        var root = (FrameworkElement)window.Content;
        var width = (int)Math.Ceiling(root.ActualWidth);
        var height = (int)Math.Ceiling(root.ActualHeight);
        if (width <= 0 || height <= 0) return;

        var rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(root);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(rtb));

        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        using var fs = File.Create(outputPath);
        encoder.Save(fs);
    }
}
