using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.User;

public class UpdateUserUseCase : IUpdateUserUseCase
{
    private readonly IUserRepository _userRepository;

    public UpdateUserUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> Execute(Guid id, UpdateUserRequest request)
    {
        var user = await doGet(id);
        await doValidate(user, request);

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.AccessType = request.AccessType;
        user.UpdatedAt = DateTime.UtcNow;

        await doUpdate(user);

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

    private async Task doValidate(Domain.Entities.User user, UpdateUserRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.FirstName))
            errors.Add("First name is required");

        if (string.IsNullOrWhiteSpace(request.LastName))
            errors.Add("Last name is required");

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("Email is required");
        else if (!string.Equals(request.Email, user.Email, StringComparison.OrdinalIgnoreCase)
                 && await _userRepository.doExistsByEmail(request.Email))
            errors.Add("Email is already in use");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }

    private async Task doUpdate(Domain.Entities.User user)
        => await _userRepository.doUpdate(user);
}
