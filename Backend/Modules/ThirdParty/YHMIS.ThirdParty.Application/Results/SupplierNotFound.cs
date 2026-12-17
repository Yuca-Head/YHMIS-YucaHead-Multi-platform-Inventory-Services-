namespace YHMIS.ThirdParty.Application.Results;

public readonly record struct SupplierNotFound(string Message)
{
    public readonly string? Id {get; init;}  
}