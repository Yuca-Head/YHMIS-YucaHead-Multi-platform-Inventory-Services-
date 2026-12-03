namespace YHMIS.Inventory.Application.Inventories.Commands;
    public readonly record struct CreateInventoryCommand(
        int ProductId,
        decimal Stock,
        decimal? MinStock,
        decimal? MaxStock,
        decimal UnitCost
    );

