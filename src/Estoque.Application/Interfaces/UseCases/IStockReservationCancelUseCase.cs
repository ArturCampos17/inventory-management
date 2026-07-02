using Estoque.Application.DTOs.Stock;

namespace Estoque.Application.Interfaces.UseCases;

public interface IStockReservationCancelUseCase
{
    Task<StockMovementResponse> Execute(StockReservationCancelRequest request, Guid performedByUserId, string performedByUserName);
}
