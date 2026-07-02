using Estoque.Domain.Entities;

namespace Estoque.Domain.Repositories;

public interface IProductRepository
{
    Task<Product?> doGetById(Guid id);
    Task<bool> doExistsByCode(string code);
    Task<bool> doExistsByCodeExcludingId(string code, Guid id);
    Task<(List<Product> Items, int TotalRecords)> doList(int pageNumber, int pageSize, string? search);
    Task doSave(Product product);
    Task doUpdate(Product product);
}
