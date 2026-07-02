using Estoque.Application.DTOs.Product;

namespace Estoque.Application.Interfaces.UseCases;

public interface IGetProductUseCase
{
    Task<ProductDto> Execute(Guid id);
}
