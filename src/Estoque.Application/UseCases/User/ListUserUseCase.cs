using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.User;

public class ListUserUseCase : IListUserUseCase
{
    private readonly IUserRepository _userRepository;

    public ListUserUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<(List<UserDto> Items, int TotalRecords)> Execute(int pageNumber, int pageSize)
    {
        (pageNumber, pageSize) = PaginationHelper.doClamp(pageNumber, pageSize);
        var (items, totalRecords) = await doList(pageNumber, pageSize);

        var dtos = items.Select(user => new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            AccessType = user.AccessType
        }).ToList();

        return (dtos, totalRecords);
    }

    private async Task<(List<Domain.Entities.User> Items, int TotalRecords)> doList(int pageNumber, int pageSize)
        => await _userRepository.doList(pageNumber, pageSize);
}
