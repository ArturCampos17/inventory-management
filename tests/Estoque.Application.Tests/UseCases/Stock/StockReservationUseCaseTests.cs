using Estoque.Application.Common;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.UseCases.Stock;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases.Stock;

public class StockReservationUseCaseTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IStockMovementRepository> _stockMovementRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly StockReservationUseCase _useCase;

    public StockReservationUseCaseTests()
    {
        _useCase = new StockReservationUseCase(_productRepository.Object, _stockMovementRepository.Object, _unitOfWork.Object);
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
    public async Task Execute_ShouldThrowBusinessRuleException_WhenQuantityExceedsAvailableStock()
    {
        var product = doBuildProduct(quantityInStock: 10, reservedQuantity: 8);
        var request = new StockReservationRequest { ProductId = product.Id, Quantity = 5 };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(
            () => _useCase.Execute(request, Guid.NewGuid(), "Operator One"));

        Assert.Contains("Quantity exceeds the available stock", exception.Errors);
    }

    [Fact]
    public async Task Execute_ShouldIncreaseReservedQuantity_WhenQuantityIsAvailable()
    {
        var product = doBuildProduct(quantityInStock: 10, reservedQuantity: 2);
        var request = new StockReservationRequest { ProductId = product.Id, Quantity = 5 };

        _productRepository.Setup(r => r.doGetById(product.Id)).ReturnsAsync(product);

        var response = await _useCase.Execute(request, Guid.NewGuid(), "Operator One");

        Assert.Equal(7, response.Product.ReservedQuantity);
        Assert.Equal(10, response.Product.QuantityInStock);
        _unitOfWork.Verify(u => u.doCommit(), Times.Once);
    }
}
