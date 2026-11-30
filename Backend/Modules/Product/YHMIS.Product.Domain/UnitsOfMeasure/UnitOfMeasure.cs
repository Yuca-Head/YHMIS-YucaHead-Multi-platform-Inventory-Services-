using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Results;

namespace YHMIS.Product.Domain.UnitsOfMeasure;

public sealed class UnitOfMeasure : IEntity<int>
{
    internal UnitOfMeasure(int id, string name)
    {
        Key = id;
        Name = name;
    }

    private UnitOfMeasure() { }

    public int Key { get; private init; } = -1;

    public string Name
    {
        get;
        internal set => field = value.Trim();
    } = "";
}