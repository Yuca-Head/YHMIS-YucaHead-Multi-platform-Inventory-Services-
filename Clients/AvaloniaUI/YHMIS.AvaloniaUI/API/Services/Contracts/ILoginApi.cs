using System.Threading;
using System.Threading.Tasks;
using YHMIS.AvaloniaUI.API.Results;

namespace YHMIS.AvaloniaUI.API.Services.Contracts;

public interface ILoginApi
{
    /// <summary>
    /// Login through email & password.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>AccessToken</returns>
    public Task<ApiResult<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}