using Estoque.Application.DTOs.User;

namespace Estoque.Application.Interfaces.UseCases;

public interface IGetUserUseCase
{
    Task<UserDto> Execute(Guid id);
}
