using Estoque.Domain.Entities;

namespace Estoque.Domain.Repositories;

public interface IStockMovementRepository
{
    Task doSave(StockMovement movement);
    Task<(List<StockMovement> Items, int TotalRecords)> doList(int pageNumber, int pageSize, Guid? productId);
}
