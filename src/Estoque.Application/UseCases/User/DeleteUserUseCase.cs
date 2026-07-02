using Estoque.Application.Common;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.User;

public class DeleteUserUseCase : IDeleteUserUseCase
{
    private readonly IUserRepository _userRepository;

    public DeleteUserUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Execute(Guid id)
    {
        var user = await doGet(id);
        await doDelete(user);
    }

    private async Task<Domain.Entities.User> doGet(Guid id)
    {
        var user = await _userRepository.doGetById(id);

        if (user is null)
            throw new NotFoundException("User not found");

        return user;
    }

    private async Task doDelete(Domain.Entities.User user)
        => await _userRepository.doDelete(user);
}
