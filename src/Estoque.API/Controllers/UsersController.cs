using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Administrator")]
public class UsersController : ControllerBase
{
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly IGetUserUseCase _getUserUseCase;
    private readonly IListUserUseCase _listUserUseCase;
    private readonly IUpdateUserUseCase _updateUserUseCase;
    private readonly IDeleteUserUseCase _deleteUserUseCase;

    public UsersController(
        ICreateUserUseCase createUserUseCase,
        IGetUserUseCase getUserUseCase,
        IListUserUseCase listUserUseCase,
        IUpdateUserUseCase updateUserUseCase,
        IDeleteUserUseCase deleteUserUseCase)
    {
        _createUserUseCase = createUserUseCase;
        _getUserUseCase = getUserUseCase;
        _listUserUseCase = listUserUseCase;
        _updateUserUseCase = updateUserUseCase;
        _deleteUserUseCase = deleteUserUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> doPost([FromBody] CreateUserRequest request)
    {
        var response = await _createUserUseCase.Execute(request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<CreateUserResponse>.doSuccess(response, "User created successfully"));
    }

    [HttpGet]
    public async Task<IActionResult> doGetList([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalRecords) = await _listUserUseCase.Execute(pageNumber, pageSize);
        return Ok(PagedResponse<UserDto>.doSuccess(items, pageNumber, pageSize, totalRecords));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> doGetById(Guid id)
    {
        var response = await _getUserUseCase.Execute(id);
        return Ok(ApiResponse<UserDto>.doSuccess(response));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> doPut(Guid id, [FromBody] UpdateUserRequest request)
    {
        var response = await _updateUserUseCase.Execute(id, request);
        return Ok(ApiResponse<UserDto>.doSuccess(response, "User updated successfully"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> doDelete(Guid id)
    {
        await _deleteUserUseCase.Execute(id);
        return Ok(ApiResponse<object>.doSuccess(null!, "User deleted successfully"));
    }
}
