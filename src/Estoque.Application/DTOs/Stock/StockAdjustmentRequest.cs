namespace Estoque.Application.DTOs.Stock;

public class StockAdjustmentRequest
{
    public Guid ProductId { get; set; }
    public int NewQuantity { get; set; }
    public string Reason { get; set; } = string.Empty;
}
