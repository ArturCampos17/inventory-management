using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Estoque.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Estoque.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly EstoqueDbContext _dbContext;

    public UserRepository(EstoqueDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> doGetById(Guid id)
        => await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> doGetByEmail(string email)
        => await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<(List<User> Items, int TotalRecords)> doList(int pageNumber, int pageSize)
    {
        var query = _dbContext.Users.OrderBy(u => u.FirstName);

        var totalRecords = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalRecords);
    }

    public async Task doSave(User user)
    {
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
    }

    public async Task doUpdate(User user)
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync();
    }

    public async Task doDelete(User user)
    {
        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> doExistsByEmail(string email)
        => await _dbContext.Users.AnyAsync(u => u.Email == email);
}
