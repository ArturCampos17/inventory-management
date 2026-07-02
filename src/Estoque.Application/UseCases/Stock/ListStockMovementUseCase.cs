using Estoque.Application.Common;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.Stock;

public class ListStockMovementUseCase : IListStockMovementUseCase
{
    private readonly IStockMovementRepository _stockMovementRepository;

    public ListStockMovementUseCase(IStockMovementRepository stockMovementRepository)
    {
        _stockMovementRepository = stockMovementRepository;
    }

    public async Task<(List<StockMovementDto> Items, int TotalRecords)> Execute(int pageNumber, int pageSize, Guid? productId)
    {
        (pageNumber, pageSize) = PaginationHelper.doClamp(pageNumber, pageSize);

        var (items, totalRecords) = await _stockMovementRepository.doList(pageNumber, pageSize, productId);
        var dtos = items.Select(m => m.doToDto()).ToList();

        return (dtos, totalRecords);
    }
}
