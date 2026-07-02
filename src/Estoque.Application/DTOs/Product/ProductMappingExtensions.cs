namespace Estoque.Application.DTOs.Product;

public static class ProductMappingExtensions
{
    public static ProductDto doToDto(this Domain.Entities.Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Code = product.Code,
        Description = product.Description,
        Price = product.Price,
        QuantityInStock = product.QuantityInStock,
        ReservedQuantity = product.ReservedQuantity,
        AvailableQuantity = product.AvailableQuantity,
        MinimumStock = product.MinimumStock,
        IsActive = product.IsActive,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}
