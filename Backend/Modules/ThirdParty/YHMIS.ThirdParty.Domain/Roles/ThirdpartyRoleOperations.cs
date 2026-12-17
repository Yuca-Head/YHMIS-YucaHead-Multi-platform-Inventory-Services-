using YHMIS.Shared.Results;

namespace YHMIS.Thirdparty.Domain.Roles;

public static class ThirdpartyRoleOperations
{
    public static Result<ThirdpartyRole> Create(int id, string? code)
    {
        Error? codeRule = default; 
        
        if(!string.IsNullOrWhiteSpace(code))
            codeRule = Error.FromCodeRule(code, ThirdpartyRole.MinCodeLenth, ThirdpartyRole.MaxCodeLenght, nameof(ThirdpartyRole));

        if(codeRule.HasValue)
            return Result<ThirdpartyRole>.Failure(codeRule.Value);

        return Result<ThirdpartyRole>.Success(new(id, code));
    }

    public static ThirdpartyRole ChangeState(this ThirdpartyRole role, bool isActive)
    {
        role.IsActive = isActive;

        return role;
    }
}   
