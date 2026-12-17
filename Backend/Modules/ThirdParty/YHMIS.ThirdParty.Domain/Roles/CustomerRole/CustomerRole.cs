using YHMIS.Shared.Abstractions;

namespace YHMIS.Thirdparty.Domain.Roles.CustomerRole;

public sealed class CustomerRole : IEntity<int>
{
    internal CustomerRole(ThirdpartyRole role)
    {
        Role = role;
        Key = Role.Key;
    }

    private CustomerRole(){}

    public ThirdpartyRole Role {get; private init;}


    /// <summary>
    /// Third-party id.
    /// </summary>
    public int Key {get;}
}   