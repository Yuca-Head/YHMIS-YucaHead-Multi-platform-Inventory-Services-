using YHMIS.Inventory.Domain.Enums;
using YHMIS.Shared.Abstractions;

namespace YHMIS.Inventory.Domain.InventoryMovements;

public sealed class InventoryMovement : IEntity<int>
{
    internal InventoryMovement(int id, int transactionCode, 
    DateTimeOffset date, TransactionSource source, int quantity, decimal productCost)
    {
        Key = id;
        TransactionCode = transactionCode;
        SourceTransaction = source;
        Quantity = quantity;
        Cost = productCost;
        Date = date;
    }
    
    public int Key{get; internal init;} = -1;
    public int TransactionCode { get; internal init;}
    public TransactionSource SourceTransaction {get; internal set;}
    public TransactionStatus Status {get; internal set;}
    public DateTimeOffset Date {get; internal init;}
    public int Quantity {get; internal set;}
    public decimal Cost {get; internal set;}
}
