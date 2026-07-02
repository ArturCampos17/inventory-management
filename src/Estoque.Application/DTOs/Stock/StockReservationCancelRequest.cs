namespace Estoque.Application.DTOs.Stock;

public class StockReservationCancelRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}
