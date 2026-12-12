using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Results;

namespace YHMIS.Thirdparty.Domain.Roles;

public sealed class ThirdpartyRole : IEntity<int>
{
    internal const int MinCodeLenth = 4;

    internal const int MaxCodeLenght = 18;
    
    internal ThirdpartyRole(int thirdPartyId, string? code)
    {
        Code = code;
        Key = thirdPartyId;
    }

    private ThirdpartyRole(){}

    /// <summary>
    /// Third-Party code.
    /// </summary>
    public string? Code {get; private init;}

    /// <summary>
    /// Third-party id.
    /// </summary>
    public int Key {get; private init;}

    public bool IsActive {get; internal set;} = true;
}