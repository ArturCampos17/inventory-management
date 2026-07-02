using Estoque.Application.DTOs.User;

namespace Estoque.Application.Interfaces.UseCases;

public interface ICreateUserUseCase
{
    Task<CreateUserResponse> Execute(CreateUserRequest request);
}
