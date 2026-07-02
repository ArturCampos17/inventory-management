using Estoque.Application.Common;
using Estoque.Application.UseCases.Product;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases.Product;

public class DeleteProductUseCaseTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly DeleteProductUseCase _useCase;

    public DeleteProductUseCaseTests()
    {
        _useCase = new DeleteProductUseCase(_productRepository.Object, _unitOfWork.Object);
    }

    private static Domain.Entities.Product doBuildProduct(int quantityInStock, int reservedQuantity) => new()
    {
        Id = Guid.NewGuid(),
        Name = "Mouse Gamer",
        Code = "MOUSE-001",
        Price = 199.90m,
        QuantityInStock = quantityInStock,
        ReservedQuantity = reservedQuantity,
        IsActive = true
    };

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenProductHasQuantityInStock()
    {
        var product = doBuildProduct(quantityInStock: 10, reservedQuantity: 0);
        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(product.Id));

        Assert.Contains("Cannot delete a product with quantity in stock. Adjust the stock to zero first", exception.Errors);
        _productRepository.Verify(r => r.doUpdate(It.IsAny<Domain.Entities.Product>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenProductHasReservedQuantity()
    {
        var product = doBuildProduct(quantityInStock: 0, reservedQuantity: 5);
        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(product.Id));

        Assert.Contains("Cannot delete a product with reserved quantity. Cancel the reservations first", exception.Errors);
    }

    [Fact]
    public async Task Execute_ShouldSoftDeleteProduct_WhenStockIsZeroed()
    {
        var product = doBuildProduct(quantityInStock: 0, reservedQuantity: 0);
        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        await _useCase.Execute(product.Id);

        Assert.False(product.IsActive);
        _productRepository.Verify(r => r.doUpdate(product), Times.Once);
        _unitOfWork.Verify(u => u.doCommit(), Times.Once);
    }
}
