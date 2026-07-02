using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly EstoqueDbContext _dbContext;

    public StockMovementRepository(EstoqueDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task doSave(StockMovement movement)
        => await _dbContext.StockMovements.AddAsync(movement);

    public async Task<(List<StockMovement> Items, int TotalRecords)> doList(int pageNumber, int pageSize, Guid? productId)
    {
        var query = _dbContext.StockMovements.AsQueryable();

        if (productId.HasValue)
            query = query.Where(m => m.ProductId == productId.Value);

        query = query.OrderByDescending(m => m.CreatedAt);

        var totalRecords = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalRecords);
    }
}
