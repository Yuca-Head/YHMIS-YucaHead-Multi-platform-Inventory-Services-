using System;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml.Templates;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YHMIS.AvaloniaUI.Api.Client;
using YHMIS.AvaloniaUI.API.Services.Contracts;
using YHMIS.AvaloniaUI.API.Services.Login;
using YHMIS.AvaloniaUI.Messages;
using YHMIS.AvaloniaUI.Mocks.LoginMocks;
using YHMIS.AvaloniaUI.ViewModels;
using YHMIS.AvaloniaUI.ViewModels.Login;
using LibHost = Microsoft.Extensions.Hosting;

namespace YHMIS.AvaloniaUI;

public static class HostAppBuilder
{
    public static bool Initialized {get; private set;} = false;
    public static LibHost.IHost Host {get; private set; } = null!;
    private static LibHost.HostApplicationBuilder? Builder {get; set;}
    public static IDataTemplate? ViewLocator{get; set
        {
            if(Initialized)
                return;
            
            field = value;
        }
    } = null;

    public static void CreateBuilder(string[] args)
    {
        Operation(() =>
        {
            if (Builder is not null || Initialized)
                throw new InvalidOperationException(
                    "The application builder has already been created.");
            Builder = LibHost.Host.CreateApplicationBuilder(args);
        });
    }
    private static void ConfigureServices(IServiceCollection services)
    {
        Operation( () =>
        {
            if(Initialized)
                return;

            //ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<LoginViewModel>();
        });
        
    }

    private static void ConfigureHttp(IServiceCollection services)
    {
        if(!Design.IsDesignMode)
            Operation( () =>
            {
                services.AddHttpClient<YhmisApiClient>(client =>
                {   
                    //Address for testing
                    //https://localhost:7125/ 
                    //Real address
                    //https://yhmis-hugcewbka5h0frau.mexicocentral-01.azurewebsites.net/
                    client.BaseAddress = new Uri("https://localhost:7125/"); //Se eliminó temporalmente el serivdor de azure
                    client.Timeout = TimeSpan.FromSeconds(30);
                }); 
                
                services.AddTransient<ILoginApi, LoginApi>();
            });

        else
        {
            //Mocks
            Operation(() =>
            {
                services.AddTransient<ILoginApi, LoginApiMock>();
            });
        }
    }
    

    /// <summary>
    /// Creates external services.
    /// </summary>
    /// <param name="action"></param>
    /// <exception cref="InvalidOperationException">When builder hasn't built yet.</exception>
    public static void ConfigureServices(Action<IServiceCollection> action)
    {
        Operation( () =>
        {
            if(Builder is null)
                throw new InvalidOperationException("Must create builder to build the app");
        
            action(Builder.Services);
        });
    }

    private static void Operation(Action action)
    {
        AppInitializationFailed.ExecuteOperation(nameof(HostAppBuilder), action);
    }

    public static void Build()
    {
        Operation( () =>
        {
            if(Initialized)
                throw new InvalidOperationException("Cannot build the app once built.");
            if(Builder is null)
                throw new InvalidOperationException("Must create builder to build the app");

            ConfigureServices(Builder.Services);

            ConfigureHttp(Builder.Services);

            Host = Builder.Build();
            
            Initialized = true;
        });
    }



}