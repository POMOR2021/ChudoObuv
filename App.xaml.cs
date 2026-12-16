using System.Windows;

namespace ChudoObuv;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += (_, e) =>
        {
            Message.Error($"{e.Exception.Message}\nПроверьте подключение к PostgreSQL и повторите действие.");
            e.Handled = true;
        };
    }
}
