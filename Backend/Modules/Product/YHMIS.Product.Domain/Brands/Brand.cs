using YHMIS.Shared.Abstractions;

namespace YHMIS.Product.Domain.Brands;

public sealed class Brand : IEntity<int>
{
    internal Brand(int id, string name)
    {
        Key = id;
        Name = name;
    }
    
    private Brand(){}

    public int Key { get; private init; } = -1;
    public string Name { get; internal set => field = value.Trim(); } = "";
}
