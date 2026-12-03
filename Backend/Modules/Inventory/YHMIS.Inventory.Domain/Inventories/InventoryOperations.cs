using YHMIS.Shared.Results;

namespace YHMIS.Inventory.Domain.Inventories;


public static class InventoryOperations
{
    public static Result<Inventory> Create(int productId, decimal stock, decimal? minStock, decimal? maxStock, decimal cost)
    {
        if (productId < 0)
            return Result<Inventory>.Failure(new("Inventory.Invalid.Id", "ProductId cannot be negative"));
        if (stock < 0)
            return Result<Inventory>.Failure(new("Inventory.Invalid.Stock", "Stock cannot be negative"));
        if (cost < 0)
            return Result<Inventory>.Failure(new("Inventory.Invalid.Cost", "Cost cannot be negative"));
        if (maxStock.HasValue && minStock.HasValue && minStock > maxStock)
            return Result<Inventory>.Failure(new("Inventory.Invalid.StockLimits", "Minimun Stock cannot exceed maximun Stock"));

        return Result<Inventory>.Success(new(productId, stock, minStock, maxStock, cost));
    }

    /// <summary>
    /// Reduces Inventory safely.
    /// </summary>
    /// <param name="inventory"></param>
    /// <param name="amount">Amount to remove from inventory.</param>
    /// <returns></returns>
    public static Result<Inventory> Out(this Inventory inventory, int amount)
    {
        var invalidAmount = ValidateAmount(amount);

        if(invalidAmount.HasValue)
            return Result<Inventory>.Failure(invalidAmount.Value);

        var newStock = inventory.Stock - amount;
        if(newStock < inventory.MinStock)
            return Result<Inventory>.Failure(new Error("Inventory.InvalidOperation.MinStock",
            $"Amount ({amount}) reduces inventory stock ({inventory.Stock}) lower than minimal ({inventory.MinStock})"));

        if(newStock < 0)
            return Result<Inventory>.Failure(new ("Inventory.InvalidOperation.Stock",
            $"Amount ({amount}) is higher than current stock ({inventory.Stock})"));

        inventory.Stock = newStock;

        return Result<Inventory>.Success(inventory);
    }


    /// <summary>
    /// Reduces Inventory stock without stock validations.
    /// </summary>
    /// <param name="inventory"></param>
    /// <param name="amount">Amount to reduce from inventory.</param>
    /// <returns></returns>
    public static Result<Inventory> OutUnsafe(this Inventory inventory, int amount)
    {
        var invalidAmount = ValidateAmount(amount);

        if(invalidAmount.HasValue)
            return Result<Inventory>.Failure(invalidAmount.Value);
        
        var newStock = inventory.Stock - amount;

        if(newStock < 0)
            return Result<Inventory>.Failure(new ("Inventory.InvalidOperation.Stock",
            $"Amount ({amount}) is higher than current stock ({inventory.Stock})"));


        inventory.Stock = newStock;
        return Result<Inventory>.Success(inventory);
    }

    public static Result<Inventory> In(this Inventory inventory, int amount)
    {
        var invalidAmount = ValidateAmount(amount);

        if(invalidAmount.HasValue)
            return Result<Inventory>.Failure(invalidAmount.Value);

        var newStock = inventory.Stock + amount;

        if(newStock > inventory.MaxStock)
            return Result<Inventory>.Failure(new Error("Inventory.InvalidOperation.MaxStock",
            $"Amount ({amount}) increases inventory stock ({inventory.Stock}) higher than maximum"));

        inventory.Stock = newStock;
        
        return Result<Inventory>.Success(inventory);
    }

    public static Result<Inventory> InUnsafe(this Inventory inventory, int amount)
    {
        var invalidAmount = ValidateAmount(amount);

        if(invalidAmount.HasValue)
            return Result<Inventory>.Failure(invalidAmount.Value);
        inventory.Stock += amount;

        return Result<Inventory>.Success(inventory);
    }

    private static Error? ValidateAmount(int amount)
    => amount <= 0 ? null : 
    new("Inventory.Operation.Invalid.Amount", "Amount must be positive");
}
