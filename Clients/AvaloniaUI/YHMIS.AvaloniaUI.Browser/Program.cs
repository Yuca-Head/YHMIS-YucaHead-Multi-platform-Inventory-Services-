using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using YHMIS.AvaloniaUI;
using YHMIS.AvaloniaUI.Browser;

internal sealed partial class Program
{
    private static Task Main(string[] args) => BuildAvaloniaApp()
        .WithInterFont()
        .StartBrowserAppAsync("out");
	
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}