namespace YHMIS.ThirdParty.Application.ThirdpartyRoles.UseCases.Supplier.AddProduct;


public sealed record AddProductCommand(int SupplierId, int ProductId, decimal Cost);