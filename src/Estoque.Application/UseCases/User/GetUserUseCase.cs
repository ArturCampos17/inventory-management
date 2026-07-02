using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.User;

public class GetUserUseCase : IGetUserUseCase
{
    private readonly IUserRepository _userRepository;

    public GetUserUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> Execute(Guid id)
    {
        var user = await doGet(id);

        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            AccessType = user.AccessType
        };
    }

    private async Task<Domain.Entities.User> doGet(Guid id)
    {
        var user = await _userRepository.doGetById(id);

        if (user is null)
            throw new NotFoundException("User not found");

        return user;
    }
}
