using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Results;

namespace YHMIS.Product.Domain.UnitsOfMeasure;

public sealed class UnitOfMeasure : IEntity<int>
{
    internal UnitOfMeasure(int id, string name,string abreviattion)
    {
        Key = id;
        Name = name;
        Abreviattion = abreviattion;
    }

    private UnitOfMeasure() { }

    public int Key { get; private init; } = -1;

    public string Name
    {
        get;
        internal set => field = value.Trim();
    } = "";

    public string? Abreviattion
    {
        get;
        internal set => field = value!.Trim();
    } = string.Empty;
}