using YHMIS.Inventory.Application.Inventories.Contracts;
using YHMIS.Inventory.Application.Inventories.Dtos;
using YHMIS.Shared.Results;

namespace YHMIS.Inventory.Application.Inventories.Queries.Handlers;

public sealed class GetInventoryByProductIdHandler(
    IInventoryRepository inventoryRepository)
{
    public async Task<Result<InventoryDto>> Handle(
        GetInventoryByProductIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var inventory = await inventoryRepository.GetByProductId(
            query.ProductId,
            cancellationToken);

        if (inventory is null)
            return Result<InventoryDto>.Failure(
                new("Inventory.NotFound", "Inventory was not found"));

        var result = new InventoryDto(
            inventory.Key,
            inventory.Stock,
            inventory.MinStock,
            inventory.MaxStock,
            inventory.UnitCost);

        return Result<InventoryDto>.Success(result);
    }
}