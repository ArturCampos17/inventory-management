using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly EstoqueDbContext _dbContext;

    public ProductRepository(EstoqueDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> doGetById(Guid id)
        => await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<bool> doExistsByCode(string code)
        => await _dbContext.Products.AnyAsync(p => p.Code.ToLower() == code.ToLower());

    public async Task<bool> doExistsByCodeExcludingId(string code, Guid id)
        => await _dbContext.Products.AnyAsync(p => p.Code.ToLower() == code.ToLower() && p.Id != id);

    public async Task<(List<Product> Items, int TotalRecords)> doList(int pageNumber, int pageSize, string? search)
    {
        var query = _dbContext.Products.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = search.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(pattern) || p.Code.ToLower().Contains(pattern));
        }

        query = query.OrderBy(p => p.Name);

        var totalRecords = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalRecords);
    }

    public async Task doSave(Product product)
        => await _dbContext.Products.AddAsync(product);

    public Task doUpdate(Product product)
    {
        _dbContext.Products.Update(product);
        return Task.CompletedTask;
    }
}
