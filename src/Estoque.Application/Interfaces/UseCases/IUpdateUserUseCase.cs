using Estoque.Application.DTOs.User;

namespace Estoque.Application.Interfaces.UseCases;

public interface IUpdateUserUseCase
{
    Task<UserDto> Execute(Guid id, UpdateUserRequest request);
}
