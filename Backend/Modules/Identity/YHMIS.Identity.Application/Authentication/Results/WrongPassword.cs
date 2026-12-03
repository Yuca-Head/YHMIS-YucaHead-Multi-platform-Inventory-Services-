namespace YHMIS.Identity.Application.Authentication.Results;

public readonly record struct WrongPassword()
{
    public string Message {get; init;} = "Contraseña incorrecta";
}