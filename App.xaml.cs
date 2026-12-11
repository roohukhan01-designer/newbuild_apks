using System.Windows;

namespace LiteEmu;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var splash = new SplashWindow();
        splash.Show();

        var main = new MainWindow();
        MainWindow = main;
        main.Loaded += (_, _) =>
        {
            if (splash.IsVisible) splash.Close();
            main.Activate();
        };
        main.Show();
    }

    public App()
    {
        DispatcherUnhandledException += (s, e) =>
        {
            Log.Write("Error: " + e.Exception);
            MessageBox.Show("LiteEmu encountered an error:\n\n" + e.Exception.Message,
                "LiteEmu", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        };
    }
}
