using Estoque.Application.DTOs.Product;

namespace Estoque.Application.Interfaces.UseCases;

public interface ICreateProductUseCase
{
    Task<CreateProductResponse> Execute(CreateProductRequest request);
}
