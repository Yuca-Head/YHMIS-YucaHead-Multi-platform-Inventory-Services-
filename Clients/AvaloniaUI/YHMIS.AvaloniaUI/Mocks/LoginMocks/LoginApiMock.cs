using System.Threading;
using System.Threading.Tasks;
using YHMIS.AvaloniaUI.API.Results;
using YHMIS.AvaloniaUI.API.Services.Contracts;

namespace YHMIS.AvaloniaUI.Mocks.LoginMocks;

internal sealed class LoginApiMock : ILoginApi
{
    public Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        return default!;
    }
}