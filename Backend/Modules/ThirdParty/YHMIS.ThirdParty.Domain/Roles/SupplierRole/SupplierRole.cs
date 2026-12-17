using YHMIS.Shared.Abstractions;
using YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;

namespace YHMIS.Thirdparty.Domain.Roles.SupplierRole;

public sealed partial record SupplierRole : IEntity<int>
{
    private SupplierRole(){}
    public SupplierRole(ThirdpartyRole role)
    {
        Role = role;
        Key = Role.Key;
    }

    public ThirdpartyRole Role {get; private init;}
    /// <summary>
    /// Third-party id.
    /// </summary>
    public int Key {get;}


}