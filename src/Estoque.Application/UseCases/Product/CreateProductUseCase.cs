using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Product;

public class CreateProductUseCase : ICreateProductUseCase
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductUseCase(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateProductResponse> Execute(CreateProductRequest request)
    {
        await doValidate(request);

        var product = new Domain.Entities.Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            Description = request.Description,
            Price = request.Price,
            QuantityInStock = 0,
            ReservedQuantity = 0,
            MinimumStock = request.MinimumStock,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await doSave(product);

        return new CreateProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Code = product.Code,
            Description = product.Description,
            Price = product.Price,
            QuantityInStock = product.QuantityInStock,
            ReservedQuantity = product.ReservedQuantity,
            AvailableQuantity = product.AvailableQuantity,
            MinimumStock = product.MinimumStock,
            IsActive = product.IsActive
        };
    }

    private async Task doValidate(CreateProductRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length < 2 || request.Name.Length > 200)
            errors.Add("Name must be between 2 and 200 characters");

        if (string.IsNullOrWhiteSpace(request.Code))
            errors.Add("Code is required");
        else if (await _productRepository.doExistsByCode(request.Code))
            errors.Add("Code is already in use");

        if (request.Price < 0)
            errors.Add("Price must be greater than or equal to zero");

        if (request.MinimumStock < 0)
            errors.Add("MinimumStock must be greater than or equal to zero");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }

    private async Task doSave(Domain.Entities.Product product)
    {
        await _productRepository.doSave(product);
        await _unitOfWork.doCommit();
    }
}
