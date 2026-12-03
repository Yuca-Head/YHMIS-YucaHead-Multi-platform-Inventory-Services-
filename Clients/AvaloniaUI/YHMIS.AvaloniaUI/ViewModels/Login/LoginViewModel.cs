using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YHMIS.AvaloniaUI.Abstractions;
using YHMIS.AvaloniaUI.API.Results;
using YHMIS.AvaloniaUI.API.Services.Contracts;
using YHMIS.AvaloniaUI.API.Services.Login;
using YHMIS.AvaloniaUI.Resources.ResultManager;

namespace YHMIS.AvaloniaUI.ViewModels.Login;

public partial class LoginViewModel(ILoginApi api) : ViewModelBase, IResultProvider
{   

    [ObservableProperty]
    public partial string Email { get; set; }

    [ObservableProperty]
    public partial string Password{get; set;}

    [ObservableProperty]
    public partial ResultManager ResultManager {get; private set;} = new();

    [RelayCommand]
    async Task Login()
    {
        ResultManager.Clear();

        if(string.IsNullOrWhiteSpace(Email) || !new EmailAddressAttribute().IsValid(Email))
        {
            ResultManager.MarkError("Introduzca un correo valido");
            return;
        }
        if(string.IsNullOrWhiteSpace(Password))
        {
            ResultManager.MarkError("Debe introducir una contraseña");
            return; //lo olvidé
        }

        var response = await api.LoginAsync(new(Email, Password));

        response.WhenSuccess(x => ResultManager.Success("Inicio de sesión exitoso"))
        .WhenBadRequest(ResultManager.MarkError)
        .WhenFailure(ResultManager.MarkError)
        .WhenNotFound(() => ResultManager.MarkError("Usuario no existe"))
        .WhenUnauthorized(() => ResultManager.MarkError("Usuario no permitido"))
        .WhenNotSuccess(x => ResultManager.MarkUnexpected(x.ToString()));

        System.Console.WriteLine(response);
    }
}
