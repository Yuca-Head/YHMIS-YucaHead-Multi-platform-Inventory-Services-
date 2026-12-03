using YHMIS.Inventory.Application.Inventories.Contracts;
using YHMIS.Inventory.Application.Inventories.Dtos;
using YHMIS.Inventory.Domain.Inventories;
using YHMIS.Shared.Results;

namespace YHMIS.Inventory.Application.Inventories.Commands.Handlers;

public sealed class CreateInventoryHandler(
    IInventoryRepository inventoryRepository)
{
    public async Task<Result<InventoryDto>> Handle(
        CreateInventoryCommand command,
        CancellationToken cancellationToken = default)
    {
        var inventoryResult = InventoryOperations.Create(
            command.ProductId,
            command.Stock,
            command.MinStock,
            command.MaxStock,
            command.UnitCost);

        if (inventoryResult.Error is { } error)
            return Result<InventoryDto>.Failure(error);

        var inventory = inventoryResult.Value!;

        await inventoryRepository.AddAsync(inventory, cancellationToken);

        var result = new InventoryDto(
            inventory.Key,
            inventory.Stock,
            inventory.MinStock,
            inventory.MaxStock,
            inventory.UnitCost);

        return Result<InventoryDto>.Success(result);
    }
}