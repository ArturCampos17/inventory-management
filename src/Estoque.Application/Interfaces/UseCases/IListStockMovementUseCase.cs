using Estoque.Application.DTOs.Stock;

namespace Estoque.Application.Interfaces.UseCases;

public interface IListStockMovementUseCase
{
    Task<(List<StockMovementDto> Items, int TotalRecords)> Execute(int pageNumber, int pageSize, Guid? productId);
}
