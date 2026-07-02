using Estoque.Application.DTOs.Product;

namespace Estoque.Application.Interfaces.UseCases;

public interface IUpdateProductUseCase
{
    Task<ProductDto> Execute(Guid id, UpdateProductRequest request);
}
