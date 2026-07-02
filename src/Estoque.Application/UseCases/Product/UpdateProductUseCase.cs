using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Product;

public class UpdateProductUseCase : IUpdateProductUseCase
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductUseCase(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductDto> Execute(Guid id, UpdateProductRequest request)
    {
        var product = await doGet(id);
        await doValidate(product, request);

        product.Name = request.Name;
        product.Code = request.Code;
        product.Description = request.Description;
        product.Price = request.Price;
        product.MinimumStock = request.MinimumStock;
        product.UpdatedAt = DateTime.UtcNow;

        await doUpdate(product);

        return product.doToDto();
    }

    private async Task<Domain.Entities.Product> doGet(Guid id)
    {
        var product = await _productRepository.doGetById(id);

        if (product is null)
            throw new NotFoundException("Product not found");

        return product;
    }

    private async Task doValidate(Domain.Entities.Product product, UpdateProductRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length < 2 || request.Name.Length > 200)
            errors.Add("Name must be between 2 and 200 characters");

        if (string.IsNullOrWhiteSpace(request.Code))
            errors.Add("Code is required");
        else if (await _productRepository.doExistsByCodeExcludingId(request.Code, product.Id))
            errors.Add("Code is already in use");

        if (request.Price < 0)
            errors.Add("Price must be greater than or equal to zero");

        if (request.MinimumStock < 0)
            errors.Add("MinimumStock must be greater than or equal to zero");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }

    private async Task doUpdate(Domain.Entities.Product product)
    {
        await _productRepository.doUpdate(product);
        await _unitOfWork.doCommit();
    }
}
