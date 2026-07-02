using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Product;

public class ListProductUseCase : IListProductUseCase
{
    private readonly IProductRepository _productRepository;

    public ListProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<(List<ProductDto> Items, int TotalRecords)> Execute(int pageNumber, int pageSize, string? search)
    {
        (pageNumber, pageSize) = PaginationHelper.doClamp(pageNumber, pageSize);

        var (items, totalRecords) = await _productRepository.doList(pageNumber, pageSize, search);
        var dtos = items.Select(p => p.doToDto()).ToList();

        return (dtos, totalRecords);
    }
}
