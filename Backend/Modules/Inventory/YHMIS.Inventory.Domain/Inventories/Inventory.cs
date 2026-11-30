using YHMIS.Shared.Abstractions;

namespace YHMIS.Inventory.Domain.Inventories;

public sealed class Inventory : IEntity<int>
{
    internal Inventory(int productId, decimal stock, decimal minStock, decimal maxStock, decimal cost)
    {
        Key = productId;
        Stock = stock;
        MinStock = minStock;
        MaxStock = maxStock;
        UnitCost = cost;
    }
    
    /// <summary>
    /// Same as its product.
    /// </summary>
    public int Key {get; private init;} = -1;
    public decimal Stock {get; internal init;}
    public decimal MinStock {get; internal init;}
    public decimal MaxStock {get; internal init;}
    public decimal UnitCost {get; internal init;}
}