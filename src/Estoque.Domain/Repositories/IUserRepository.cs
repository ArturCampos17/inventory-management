using Estoque.Domain.Entities;

namespace Estoque.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> doGetById(Guid id);
    Task<User?> doGetByEmail(string email);
    Task<(List<User> Items, int TotalRecords)> doList(int pageNumber, int pageSize);
    Task doSave(User user);
    Task doUpdate(User user);
    Task doDelete(User user);
    Task<bool> doExistsByEmail(string email);
}
