using System;
using Avalonia;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using YHMIS.AvaloniaUI.Abstractions;
using YHMIS.AvaloniaUI.Desktop.Views;
using static YHMIS.AvaloniaUI.HostAppBuilder;

namespace YHMIS.AvaloniaUI.Desktop;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        Init(args);


        BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddTransient<IMainView, MainView>();
        services.AddTransient<IMainWindow, MainWindow>();
    }



    private static void Init(string[] args)
    {
        HostAppBuilder.ViewLocator = new ViewLocator();
        CreateBuilder(args);

        ConfigureServices(RegisterServices);
        Build();
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        
        if (Design.IsDesignMode)
        {
            Init([]);
        }
        
        return AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .WithInterFont()
        .LogToTrace();
}
}
