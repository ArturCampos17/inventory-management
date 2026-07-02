using Estoque.API.Extensions;
using Estoque.Application.Common;
using Estoque.Application.DTOs.Stock;
using Estoque.Application.Interfaces.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.API.Controllers;

[ApiController]
[Route("api/stock")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly IStockEntryUseCase _stockEntryUseCase;
    private readonly IStockExitUseCase _stockExitUseCase;
    private readonly IStockReservationUseCase _stockReservationUseCase;
    private readonly IStockReservationCancelUseCase _stockReservationCancelUseCase;
    private readonly IStockAdjustmentUseCase _stockAdjustmentUseCase;
    private readonly IListStockMovementUseCase _listStockMovementUseCase;

    public StockController(
        IStockEntryUseCase stockEntryUseCase,
        IStockExitUseCase stockExitUseCase,
        IStockReservationUseCase stockReservationUseCase,
        IStockReservationCancelUseCase stockReservationCancelUseCase,
        IStockAdjustmentUseCase stockAdjustmentUseCase,
        IListStockMovementUseCase listStockMovementUseCase)
    {
        _stockEntryUseCase = stockEntryUseCase;
        _stockExitUseCase = stockExitUseCase;
        _stockReservationUseCase = stockReservationUseCase;
        _stockReservationCancelUseCase = stockReservationCancelUseCase;
        _stockAdjustmentUseCase = stockAdjustmentUseCase;
        _listStockMovementUseCase = listStockMovementUseCase;
    }

    [HttpPost("entry")]
    [Authorize(Roles = "Administrator,Operator")]
    public async Task<IActionResult> doPostEntry([FromBody] StockEntryRequest request)
    {
        var response = await _stockEntryUseCase.Execute(request, User.doGetUserId(), User.doGetUserName());
        return Ok(ApiResponse<StockMovementResponse>.doSuccess(response, "Stock entry recorded successfully"));
    }

    [HttpPost("exit")]
    [Authorize(Roles = "Administrator,Operator")]
    public async Task<IActionResult> doPostExit([FromBody] StockExitRequest request)
    {
        var response = await _stockExitUseCase.Execute(request, User.doGetUserId(), User.doGetUserName());
        return Ok(ApiResponse<StockMovementResponse>.doSuccess(response, "Stock exit recorded successfully"));
    }

    [HttpPost("reservation")]
    [Authorize(Roles = "Administrator,Operator")]
    public async Task<IActionResult> doPostReservation([FromBody] StockReservationRequest request)
    {
        var response = await _stockReservationUseCase.Execute(request, User.doGetUserId(), User.doGetUserName());
        return Ok(ApiResponse<StockMovementResponse>.doSuccess(response, "Stock reservation recorded successfully"));
    }

    [HttpPost("reservation/cancel")]
    [Authorize(Roles = "Administrator,Operator")]
    public async Task<IActionResult> doPostReservationCancel([FromBody] StockReservationCancelRequest request)
    {
        var response = await _stockReservationCancelUseCase.Execute(request, User.doGetUserId(), User.doGetUserName());
        return Ok(ApiResponse<StockMovementResponse>.doSuccess(response, "Stock reservation cancelled successfully"));
    }

    [HttpPost("adjustment")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> doPostAdjustment([FromBody] StockAdjustmentRequest request)
    {
        var response = await _stockAdjustmentUseCase.Execute(request, User.doGetUserId(), User.doGetUserName());
        return Ok(ApiResponse<StockMovementResponse>.doSuccess(response, "Stock adjustment recorded successfully"));
    }

    [HttpGet("history")]
    [Authorize(Roles = "Administrator,Operator,Consultant")]
    public async Task<IActionResult> doGetHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] Guid? productId = null)
    {
        var (items, totalRecords) = await _listStockMovementUseCase.Execute(pageNumber, pageSize, productId);
        return Ok(PagedResponse<StockMovementDto>.doSuccess(items, pageNumber, pageSize, totalRecords));
    }
}
