using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Product;

public class GetProductUseCase : IGetProductUseCase
{
    private readonly IProductRepository _productRepository;

    public GetProductUseCase(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> Execute(Guid id)
    {
        var product = await doGet(id);
        return product.doToDto();
    }

    private async Task<Domain.Entities.Product> doGet(Guid id)
    {
        var product = await _productRepository.doGetById(id);

        if (product is null)
            throw new NotFoundException("Product not found");

        return product;
    }
}
