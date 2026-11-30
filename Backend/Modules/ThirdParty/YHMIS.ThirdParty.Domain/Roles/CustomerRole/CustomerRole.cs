using YHMIS.Shared.Abstractions;

namespace YHMIS.Thirdparty.Domain.Roles.CustomerRole;

public sealed class CustomerRole : IEntity<string>
{
    internal CustomerRole(ThirdpartyRole role)
    {
        Role = role;
        Key = Role.Key;
    }

    public ThirdpartyRole Role {get; private init;}


    /// <summary>
    /// Role-Code.
    /// </summary>
    public string Key {get;}
}