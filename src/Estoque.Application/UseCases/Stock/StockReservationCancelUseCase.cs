using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Entities;
using Estoque.Domain.Enums;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Stock;

public class StockReservationCancelUseCase : IStockReservationCancelUseCase
{
    private readonly IProductRepository _productRepository;
    private readonly IStockMovementRepository _stockMovementRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StockReservationCancelUseCase(
        IProductRepository productRepository,
        IStockMovementRepository stockMovementRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _stockMovementRepository = stockMovementRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StockMovementResponse> Execute(StockReservationCancelRequest request, Guid performedByUserId, string performedByUserName)
    {
        var product = await doGet(request.ProductId);
        doValidate(product, request);

        var movement = doApply(product, request, performedByUserId, performedByUserName);

        await doSave(product, movement);

        return new StockMovementResponse
        {
            Movement = movement.doToDto(),
            Product = product.doToDto()
        };
    }

    private async Task<Domain.Entities.Product> doGet(Guid productId)
    {
        var product = await _productRepository.doGetById(productId);

        if (product is null)
            throw new NotFoundException("Product not found");

        return product;
    }

    private void doValidate(Domain.Entities.Product product, StockReservationCancelRequest request)
    {
        var errors = new List<string>();

        if (!product.IsActive)
            errors.Add("Cannot perform a stock movement on an inactive product");

        if (request.Quantity <= 0)
            errors.Add("Quantity must be greater than zero");
        else if (request.Quantity > product.ReservedQuantity)
            errors.Add("Quantity exceeds the current reserved quantity");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }

    private StockMovement doApply(Domain.Entities.Product product, StockReservationCancelRequest request, Guid performedByUserId, string performedByUserName)
    {
        var previousQuantity = product.ReservedQuantity;
        product.ReservedQuantity -= request.Quantity;
        product.UpdatedAt = DateTime.UtcNow;

        return new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = product.Id,
            Type = StockMovementType.ReservationCancellation,
            Quantity = request.Quantity,
            PreviousQuantity = previousQuantity,
            NewQuantity = product.ReservedQuantity,
            Reason = request.Reason,
            PerformedByUserId = performedByUserId,
            PerformedByUserName = performedByUserName,
            CreatedAt = DateTime.UtcNow
        };
    }

    private async Task doSave(Domain.Entities.Product product, StockMovement movement)
    {
        await _productRepository.doUpdate(product);
        await _stockMovementRepository.doSave(movement);
        await _unitOfWork.doCommit();
    }
}
