using Avalonia;
using System;
using Serilog;

namespace Task3App;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        Serilog.Log.Logger = new Serilog.LoggerConfiguration()
            .WriteTo.File("logs.txt", rollingInterval: Serilog.RollingInterval.Day)
            .CreateLogger();
            
        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            Serilog.Log.CloseAndFlush();
        }
    }
    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
