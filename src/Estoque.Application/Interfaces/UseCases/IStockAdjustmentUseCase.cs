using Estoque.Application.DTOs.Stock;

namespace Estoque.Application.Interfaces.UseCases;

public interface IStockAdjustmentUseCase
{
    Task<StockMovementResponse> Execute(StockAdjustmentRequest request, Guid performedByUserId, string performedByUserName);
}
