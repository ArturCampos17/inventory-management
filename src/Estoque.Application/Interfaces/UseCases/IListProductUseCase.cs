using Estoque.Application.DTOs.Product;

namespace Estoque.Application.Interfaces.UseCases;

public interface IListProductUseCase
{
    Task<(List<ProductDto> Items, int TotalRecords)> Execute(int pageNumber, int pageSize, string? search);
}
