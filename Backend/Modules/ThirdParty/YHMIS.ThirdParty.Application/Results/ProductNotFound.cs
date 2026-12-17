namespace YHMIS.ThirdParty.Application.Results;

public readonly record struct ProductNotFound(string Message)
{
    public readonly string? Id {get; init;}  
}