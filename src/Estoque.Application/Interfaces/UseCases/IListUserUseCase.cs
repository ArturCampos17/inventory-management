using Estoque.Application.DTOs.User;

namespace Estoque.Application.Interfaces.UseCases;

public interface IListUserUseCase
{
    Task<(List<UserDto> Items, int TotalRecords)> Execute(int pageNumber, int pageSize);
}
