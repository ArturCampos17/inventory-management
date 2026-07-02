using Estoque.Application.DTOs.Stock;

namespace Estoque.Application.Interfaces.UseCases;

public interface IStockEntryUseCase
{
    Task<StockMovementResponse> Execute(StockEntryRequest request, Guid performedByUserId, string performedByUserName);
}
