using YHMIS.Product.Application.Categories.Dtos;
using YHMIS.Product.Application.UnitsOfMeasure.Dtos;

namespace YHMIS.Product.Application.Mappers;

public static class UnitOfMeasureMappers
{
    public static UnitOfMeasureDto ToDto(this Domain.UnitsOfMeasure.UnitOfMeasure UM)
    => new(UM.Key, UM.Name, UM.Abbreviation ?? "");
    
}