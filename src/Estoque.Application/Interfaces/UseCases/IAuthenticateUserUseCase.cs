using Estoque.Application.DTOs.User;

namespace Estoque.Application.Interfaces.UseCases;

public interface IAuthenticateUserUseCase
{
    Task<AuthenticateUserResponse> Execute(AuthenticateUserRequest request);
}
