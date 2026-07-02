using Estoque.Application.Common;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Product;

public class DeleteProductUseCase : IDeleteProductUseCase
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductUseCase(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid id)
    {
        var product = await doGet(id);
        doValidate(product);
        doApply(product);
        await doUpdate(product);
    }

    private async Task<Domain.Entities.Product> doGet(Guid id)
    {
        var product = await _productRepository.doGetById(id);

        if (product is null)
            throw new NotFoundException("Product not found");

        return product;
    }

    private void doValidate(Domain.Entities.Product product)
    {
        var errors = new List<string>();

        if (product.QuantityInStock > 0)
            errors.Add("Cannot delete a product with quantity in stock. Adjust the stock to zero first");

        if (product.ReservedQuantity > 0)
            errors.Add("Cannot delete a product with reserved quantity. Cancel the reservations first");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }

    private void doApply(Domain.Entities.Product product)
    {
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
    }

    private async Task doUpdate(Domain.Entities.Product product)
    {
        await _productRepository.doUpdate(product);
        await _unitOfWork.doCommit();
    }
}
