using System.Threading;
using System.Threading.Tasks;
using YHMIS.AvaloniaUI.Abstractions;
using YHMIS.AvaloniaUI.Api.Client;
using YHMIS.AvaloniaUI.API.Results;
using YHMIS.AvaloniaUI.API.Services.Contracts;

namespace YHMIS.AvaloniaUI.API.Services.Login;


public sealed class LoginApi(YhmisApiClient api) : ILoginApi
{   

    /// <summary>
    /// Login through email & password.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>AccessToken</returns>
    public Task<ApiResult<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        return api.PostAsync<LoginRequest, LoginResponse>(
            "api/auth/login",
            request,
            cancellationToken);
    }

    public static LoginResponse CurrentUser {get; set;}

}
