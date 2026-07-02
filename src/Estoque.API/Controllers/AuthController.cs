using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque.API.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthenticateUserUseCase _authenticateUserUseCase;

    public AuthController(IAuthenticateUserUseCase authenticateUserUseCase)
    {
        _authenticateUserUseCase = authenticateUserUseCase;
    }

    [HttpPost("login")]
    public async Task<IActionResult> doPost([FromBody] AuthenticateUserRequest request)
    {
        var response = await _authenticateUserUseCase.Execute(request);
        return Ok(ApiResponse<AuthenticateUserResponse>.doSuccess(response));
    }
}
