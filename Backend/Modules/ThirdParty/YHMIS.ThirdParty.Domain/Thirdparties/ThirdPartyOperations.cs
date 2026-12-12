using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Results;

namespace YHMIS.Thirdparty.Domain.Thirdparties;

public static class ThirdpartyOperations
{
    public static Result<Thirdparty> Create(int id, string name, string? ruc = null)
    {
        var rucRule = RucRule(ruc);

        if(rucRule.HasValue)
            return Result<Thirdparty>.Failure(rucRule.Value);

        var nameRule = Error.FromCodeRule(name, 3, 250, nameof(Thirdparty), nameof(Thirdparty.Name));

        return nameRule.HasValue ? Result<Thirdparty>.Failure(nameRule.Value)
        : Result<Thirdparty>.Success(new Thirdparty(id, name, ruc));
    }
    
    public static Result<Thirdparty> ChangeName(
        this Thirdparty thirdParty, string newName)
    {
        var nameRule = Error.FromNameRule(newName, nameof(Thirdparty));

        thirdParty.Name = newName;

        return nameRule.HasValue ? Result<Thirdparty>.Failure(nameRule.Value) : Result<Thirdparty>.Success(
        thirdParty);
    }

    private static Error? RucRule(string? ruc)
    {
        if(ruc is null)
            return null;

        if(ruc.Length != Thirdparty.RucLenth)
            return new Error("SupplierRole.Invalid.RUC.Lenth", $"RUC lenght must be {Thirdparty.RucLenth}");
        
        if(!char.IsLetter(ruc.First()))
            return new Error("SupplierRole.Invalid.RUC", "RUC first character must be a letter");
        
        return null;
    }
}
