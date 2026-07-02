using Estoque.Application.Common;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.UseCases.Stock;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases.Stock;

public class StockEntryUseCaseTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IStockMovementRepository> _stockMovementRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly StockEntryUseCase _useCase;

    public StockEntryUseCaseTests()
    {
        _useCase = new StockEntryUseCase(_productRepository.Object, _stockMovementRepository.Object, _unitOfWork.Object);
    }

    private static Domain.Entities.Product doBuildProduct(bool isActive) => new()
    {
        Id = Guid.NewGuid(),
        Name = "Mouse Gamer",
        Code = "MOUSE-001",
        Price = 199.90m,
        QuantityInStock = 10,
        IsActive = isActive
    };

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenProductIsInactive()
    {
        var product = doBuildProduct(isActive: false);
        var request = new StockEntryRequest { ProductId = product.Id, Quantity = 5 };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _useCase.Execute(request, Guid.NewGuid(), "Operator One"));

        Assert.Contains("Cannot perform a stock movement on an inactive product", exception.Errors);
        _stockMovementRepository.Verify(r => r.doSave(It.IsAny<Domain.Entities.StockMovement>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ShouldIncreaseQuantityInStock_AndRecordPerformedByFromClaims()
    {
        var product = doBuildProduct(isActive: true);
        var request = new StockEntryRequest { ProductId = product.Id, Quantity = 5 };
        var userId = Guid.NewGuid();

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var response = await _useCase.Execute(request, userId, "Operator One");

        Assert.Equal(15, response.Product.QuantityInStock);
        Assert.Equal(userId, response.Movement.PerformedByUserId);
        Assert.Equal("Operator One", response.Movement.PerformedByUserName);
        _unitOfWork.Verify(u => u.doCommit(), Times.Once);
    }
}
