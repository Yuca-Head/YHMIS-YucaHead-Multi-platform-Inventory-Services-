namespace YHMIS.Inventory.Application.Inventories.Dtos;

public sealed record InventoryDto(
 int ProductId,
 decimal Stock,
 decimal MinStock,
 decimal MaxStock,
 decimal UnitCost
);

    

