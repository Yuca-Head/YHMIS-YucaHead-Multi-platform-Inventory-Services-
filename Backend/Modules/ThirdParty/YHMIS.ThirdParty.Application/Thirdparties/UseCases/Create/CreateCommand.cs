namespace YHMIS.Thirdparty.Application.Thirdparties.UseCases.Create;

public readonly record struct CreateCommand(string Name, string? RUC, string? Code)
{
    public bool IsCustomer {get; init;} = false;
    public bool IsSupplier {get; init;} = false;
}