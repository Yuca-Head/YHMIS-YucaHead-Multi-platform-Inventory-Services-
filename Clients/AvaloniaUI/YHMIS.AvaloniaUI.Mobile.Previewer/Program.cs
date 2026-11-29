using Avalonia;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using YHMIS.AvaloniaUI.Abstractions;
using YHMIS.AvaloniaUI.Mobile.Views;
using static YHMIS.AvaloniaUI.HostAppBuilder;

namespace YHMIS.AvaloniaUI.Mobile.Previewer;

public static class Program
{

    public static void Main()
    {
    }
    public static AppBuilder BuildAvaloniaApp()
    {
        //For Previewer
        HostAppBuilder.ViewLocator = new ViewLocator();
        CreateBuilder([]);
        ConfigureServices(services => services.AddTransient<IMainView, MainView>());
        Build();
        
        return AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .WithInterFont()
        .LogToTrace();
    }
}