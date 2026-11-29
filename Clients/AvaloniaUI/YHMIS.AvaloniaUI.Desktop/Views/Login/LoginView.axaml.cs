using Avalonia.Controls;
using YHMIS.AvaloniaUI.Resources.ResultManager;
using YHMIS.AvaloniaUI.ViewModels.Login;

namespace YHMIS.AvaloniaUI.Desktop.Views.Login;

public partial class LoginView : UserControl
{
    private readonly ResultManagerSubscription<LoginViewModel> _subscriber;
    public LoginView()
    {
        InitializeComponent();
        _subscriber = new(this, this.ResultTextBlock);
        _subscriber.Subscribe();
    }

}