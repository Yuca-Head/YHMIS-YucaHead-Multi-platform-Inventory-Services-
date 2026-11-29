using System;

namespace YHMIS.AvaloniaUI.API.Services.Contracts;

public readonly record struct LoginResponse(string AccessToken, DateTimeOffset ExpiresAt);