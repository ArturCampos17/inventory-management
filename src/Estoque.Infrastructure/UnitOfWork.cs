using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;

namespace Estoque.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly EstoqueDbContext _dbContext;

    public UnitOfWork(EstoqueDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> doCommit()
        => await _dbContext.SaveChangesAsync();
}
