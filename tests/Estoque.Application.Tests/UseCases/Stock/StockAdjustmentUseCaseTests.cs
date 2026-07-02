using Estoque.Application.Common;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.UseCases.Stock;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases.Stock;

public class StockAdjustmentUseCaseTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IStockMovementRepository> _stockMovementRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly StockAdjustmentUseCase _useCase;

    public StockAdjustmentUseCaseTests()
    {
        _useCase = new StockAdjustmentUseCase(_productRepository.Object, _stockMovementRepository.Object, _unitOfWork.Object);
    }

    private static Domain.Entities.Product doBuildProduct(int quantityInStock, int reservedQuantity = 0) => new()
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
    public async Task Execute_ShouldThrowBusinessRuleException_WhenReasonIsMissing()
    {
        var product = doBuildProduct(quantityInStock: 10);
        var request = new StockAdjustmentRequest { ProductId = product.Id, NewQuantity = 20, Reason = "" };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _useCase.Execute(request, Guid.NewGuid(), "Admin Root"));

        Assert.Contains("Reason is required for a manual adjustment", exception.Errors);
        _stockMovementRepository.Verify(r => r.doSave(It.IsAny<Domain.Entities.StockMovement>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenNewQuantityIsLowerThanReservedQuantity()
    {
        var product = doBuildProduct(quantityInStock: 10, reservedQuantity: 8);
        var request = new StockAdjustmentRequest { ProductId = product.Id, NewQuantity = 5, Reason = "Inventory count" };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _useCase.Execute(request, Guid.NewGuid(), "Admin Root"));

        Assert.Contains("NewQuantity cannot be lower than the reserved quantity", exception.Errors);
    }

    [Fact]
    public async Task Execute_ShouldAdjustQuantityInStock_WhenReasonIsProvidedAndQuantityIsValid()
    {
        var product = doBuildProduct(quantityInStock: 10, reservedQuantity: 2);
        var request = new StockAdjustmentRequest { ProductId = product.Id, NewQuantity = 15, Reason = "Inventory count" };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var response = await _useCase.Execute(request, Guid.NewGuid(), "Admin Root");

        Assert.Equal(15, response.Product.QuantityInStock);
        Assert.Equal("Inventory count", response.Movement.Reason);
        _unitOfWork.Verify(u => u.doCommit(), Times.Once);
    }
}
