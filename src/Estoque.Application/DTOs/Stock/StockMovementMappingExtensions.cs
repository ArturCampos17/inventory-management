namespace Estoque.Application.DTOs.Stock;

public static class StockMovementMappingExtensions
{
    public static StockMovementDto doToDto(this Domain.Entities.StockMovement movement) => new()
    {
        Id = movement.Id,
        ProductId = movement.ProductId,
        Type = movement.Type,
        Quantity = movement.Quantity,
        PreviousQuantity = movement.PreviousQuantity,
        NewQuantity = movement.NewQuantity,
        Reason = movement.Reason,
        PerformedByUserId = movement.PerformedByUserId,
        PerformedByUserName = movement.PerformedByUserName,
        CreatedAt = movement.CreatedAt
    };
}
