using Estoque.Application.DTOs.Stock;

namespace Estoque.Application.Interfaces.UseCases;

public interface IStockExitUseCase
{
    Task<StockMovementResponse> Execute(StockExitRequest request, Guid performedByUserId, string performedByUserName);
}
