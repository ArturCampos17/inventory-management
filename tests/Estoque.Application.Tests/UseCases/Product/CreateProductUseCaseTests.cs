using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.UseCases.Product;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases.Product;

public class CreateProductUseCaseTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly CreateProductUseCase _useCase;

    public CreateProductUseCaseTests()
    {
        _useCase = new CreateProductUseCase(_productRepository.Object, _unitOfWork.Object);
    }

    private static CreateProductRequest doBuildRequest() => new()
    {
        Name = "Mouse Gamer",
        Code = "MOUSE-001",
        Description = "Mouse gamer RGB",
        Price = 199.90m,
        MinimumStock = 5
    };

    [Fact]
    public async Task Execute_ShouldCreateProductWithZeroStock_WhenRequestIsValid()
    {
        var request = doBuildRequest();
        _productRepository.Setup(r => r.doExistsByCode(request.Code)).ReturnsAsync(false);

        var response = await _useCase.Execute(request);

        Assert.Equal(request.Code, response.Code);
        Assert.Equal(0, response.QuantityInStock);
        Assert.Equal(0, response.ReservedQuantity);
        Assert.True(response.IsActive);
        _productRepository.Verify(r => r.doSave(It.Is<Domain.Entities.Product>(p => p.Code == request.Code && p.QuantityInStock == 0)), Times.Once);
        _unitOfWork.Verify(u => u.doCommit(), Times.Once);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenCodeAlreadyInUse()
    {
        var request = doBuildRequest();
        _productRepository.Setup(r => r.doExistsByCode(request.Code)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(request));

        Assert.Contains("Code is already in use", exception.Errors);
        _productRepository.Verify(r => r.doSave(It.IsAny<Domain.Entities.Product>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenPriceIsNegative()
    {
        var request = doBuildRequest();
        request.Price = -10;
        _productRepository.Setup(r => r.doExistsByCode(request.Code)).ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(request));

        Assert.Contains("Price must be greater than or equal to zero", exception.Errors);
    }
}
