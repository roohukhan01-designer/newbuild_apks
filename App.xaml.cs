using System.Windows;

namespace LiteEmu;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += (s, e) =>
        {
            Log.Write("Error: " + e.Exception.Message);
            e.Handled = true;
        };
    }
}
