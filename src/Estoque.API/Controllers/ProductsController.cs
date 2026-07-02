using Estoque.Application.Common;
using Estoque.Application.DTOs.Product;
using Estoque.Application.Interfaces.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ICreateProductUseCase _createProductUseCase;
    private readonly IGetProductUseCase _getProductUseCase;
    private readonly IListProductUseCase _listProductUseCase;
    private readonly IUpdateProductUseCase _updateProductUseCase;
    private readonly IDeleteProductUseCase _deleteProductUseCase;

    public ProductsController(
        ICreateProductUseCase createProductUseCase,
        IGetProductUseCase getProductUseCase,
        IListProductUseCase listProductUseCase,
        IUpdateProductUseCase updateProductUseCase,
        IDeleteProductUseCase deleteProductUseCase)
    {
        _createProductUseCase = createProductUseCase;
        _getProductUseCase = getProductUseCase;
        _listProductUseCase = listProductUseCase;
        _updateProductUseCase = updateProductUseCase;
        _deleteProductUseCase = deleteProductUseCase;
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> doPost([FromBody] CreateProductRequest request)
    {
        var response = await _createProductUseCase.Execute(request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<CreateProductResponse>.doSuccess(response, "Product created successfully"));
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Operator,Consultant")]
    public async Task<IActionResult> doGetList([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        var (items, totalRecords) = await _listProductUseCase.Execute(pageNumber, pageSize, search);
        return Ok(PagedResponse<ProductDto>.doSuccess(items, pageNumber, pageSize, totalRecords));
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Administrator,Operator,Consultant")]
    public async Task<IActionResult> doGetById(Guid id)
    {
        var response = await _getProductUseCase.Execute(id);
        return Ok(ApiResponse<ProductDto>.doSuccess(response));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> doPut(Guid id, [FromBody] UpdateProductRequest request)
    {
        var response = await _updateProductUseCase.Execute(id, request);
        return Ok(ApiResponse<ProductDto>.doSuccess(response, "Product updated successfully"));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> doDelete(Guid id)
    {
        await _deleteProductUseCase.Execute(id);
        return Ok(ApiResponse<object>.doSuccess(null!, "Product deleted successfully"));
    }
}
