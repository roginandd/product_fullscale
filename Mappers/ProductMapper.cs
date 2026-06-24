using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Mappers;

public static class ProductMapper
{
    public static Product ToEntity(CreateProductRequest request) => new()
    {
        Name = request.Name,
        Price = request.Price,
        Stock = request.Stock
    };

    public static void ApplyUpdate(Product entity, UpdateProductRequest request)
    {
        entity.Name = request.Name;
        entity.Price = request.Price;
        entity.Stock = request.Stock;
    }

    public static ProductResponse ToResponse(Product entity)
        => new(entity.Id, entity.Name, entity.Price, entity.Stock);
}
