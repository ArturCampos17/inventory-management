using Estoque.Application.Common;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.UseCases.Stock;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases.Stock;

public class StockExitUseCaseTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IStockMovementRepository> _stockMovementRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly StockExitUseCase _useCase;

    public StockExitUseCaseTests()
    {
        _useCase = new StockExitUseCase(_productRepository.Object, _stockMovementRepository.Object, _unitOfWork.Object);
    }

    private static Domain.Entities.Product doBuildProduct(int quantityInStock, int reservedQuantity = 0, bool isActive = true) => new()
    {
        Id = Guid.NewGuid(),
        Name = "Mouse Gamer",
        Code = "MOUSE-001",
        Price = 199.90m,
        QuantityInStock = quantityInStock,
        ReservedQuantity = reservedQuantity,
        IsActive = isActive
    };

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenQuantityExceedsAvailableStock()
    {
        var product = doBuildProduct(quantityInStock: 5);
        var request = new StockExitRequest { ProductId = product.Id, Quantity = 10 };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _useCase.Execute(request, Guid.NewGuid(), "Admin Root"));

        Assert.Contains("Quantity exceeds the available stock", exception.Errors);
        _stockMovementRepository.Verify(r => r.doSave(It.IsAny<Domain.Entities.StockMovement>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenProductIsInactive()
    {
        var product = doBuildProduct(quantityInStock: 10, isActive: false);
        var request = new StockExitRequest { ProductId = product.Id, Quantity = 1 };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _useCase.Execute(request, Guid.NewGuid(), "Admin Root"));

        Assert.Contains("Cannot perform a stock movement on an inactive product", exception.Errors);
    }

    [Fact]
    public async Task Execute_ShouldReduceQuantityInStock_WhenQuantityIsAvailable()
    {
        var product = doBuildProduct(quantityInStock: 10, reservedQuantity: 2);
        var request = new StockExitRequest { ProductId = product.Id, Quantity = 5 };
        var userId = Guid.NewGuid();

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var response = await _useCase.Execute(request, userId, "Admin Root");

        Assert.Equal(5, response.Product.QuantityInStock);
        Assert.Equal(10, response.Movement.PreviousQuantity);
        Assert.Equal(5, response.Movement.NewQuantity);
        Assert.Equal(userId, response.Movement.PerformedByUserId);
        _unitOfWork.Verify(u => u.doCommit(), Times.Once);
    }
}
