using YHMIS.Identity.Application;
using YHMIS.Identity.Application.Authentication.Dtos;

namespace YHMIS.API.Features.Authentication;

public sealed record GeneratedToken(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    UserDto User);