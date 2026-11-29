using Android.App;
using Android.Runtime;
using Avalonia;
using Android.Util;
using Avalonia.Android;
using System;
using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using YHMIS.AvaloniaUI.Mobile;
using Microsoft.Extensions.DependencyInjection;
using YHMIS.AvaloniaUI.Mobile.Views;
using YHMIS.AvaloniaUI.Abstractions;
using Host = YHMIS.AvaloniaUI.HostAppBuilder;
using System.Threading.Tasks;
using YHMIS.AvaloniaUI.Messages;

namespace YHMIS.AvaloniaUI.Android
{
    [Application]
    public class Application : AvaloniaAndroidApplication<App>
    {
        protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
            AppInitializationFailed.OnFailure += LogMessage;
            

            Host.ViewLocator = new ViewLocator();
            Host.CreateBuilder([]);
            Host.ConfigureServices(RegisterServices);
            Host.Build();

        }

        private static void LogMessage(AppInitializationFailed initializationFailed)
        => Log.Debug("YHMIS", initializationFailed.GetMessage);

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddTransient<IMainView, MainView>();
        }
        

        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        {
            return base.CustomizeAppBuilder(builder)
                .WithInterFont();;
        }
    }
}
