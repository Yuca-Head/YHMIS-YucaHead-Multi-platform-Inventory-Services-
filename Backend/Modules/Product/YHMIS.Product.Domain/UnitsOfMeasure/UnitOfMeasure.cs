using YHMIS.Shared.Abstractions;
using YHMIS.Shared.Results;

namespace YHMIS.Product.Domain.UnitsOfMeasure;

public sealed class UnitOfMeasure : IEntity<int>
{
    internal UnitOfMeasure(int id, string name, string? abbreviation)
    {
        Key = id;
        Name = name;
        Abbreviation = abbreviation;
    }

    private UnitOfMeasure() { }

    public int Key { get; private init; } = -1;

    public string Name
    {
        get;
        internal set => field = value.Trim();
    } = "";

    public string? Abbreviation
    {
        get;
        internal set => field = value!.Trim();
    } = string.Empty;
}