namespace YHMIS.Inventory.Application.Inventories.Contracts;

public interface IInventoryRepository
{
    Task<YHMIS.Inventory.Domain.Inventories.Inventory?> GetByProductId(
        int productId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        YHMIS.Inventory.Domain.Inventories.Inventory inventory,
        CancellationToken cancellationToken = default);
}