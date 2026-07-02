using Estoque.Application.DTOs.Stock;

namespace Estoque.Application.Interfaces.UseCases;

public interface IStockReservationUseCase
{
    Task<StockMovementResponse> Execute(StockReservationRequest request, Guid performedByUserId, string performedByUserName);
}
