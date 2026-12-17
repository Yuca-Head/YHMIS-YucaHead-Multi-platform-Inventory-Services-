using YHMIS.Shared.Abstractions;

namespace YHMIS.Thirdparty.Domain.Roles.SupplierRole.SupplierProducts;

public record SupplierProduct : IEntity<SupplierProductCode>
{
    public SupplierProduct(SupplierProductCode id, decimal cost)
    {
        SupplierId = id.SupplierId;
        ProductId = id.ProductId;
        Cost = cost is < 0 ? 0 : cost;
    }

    public SupplierProduct(){}
    public SupplierProductCode Key => new(ProductId, SupplierId);

    public int SupplierId {get;}
    public int ProductId {get;}
    public decimal Cost {get;}
}