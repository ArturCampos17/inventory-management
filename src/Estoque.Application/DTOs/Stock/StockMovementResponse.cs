using Estoque.Application.DTOs.Product;

namespace Estoque.Application.DTOs.Stock;

public class StockMovementResponse
{
    public StockMovementDto Movement { get; set; } = null!;
    public ProductDto Product { get; set; } = null!;
}
