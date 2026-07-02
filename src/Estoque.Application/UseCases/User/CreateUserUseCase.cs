using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.Services;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.User;

public class CreateUserUseCase : ICreateUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserUseCase(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<CreateUserResponse> Execute(CreateUserRequest request)
    {
        await doValidate(request);

        var user = new Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = doHashPassword(request.Password),
            AccessType = request.AccessType,
            CreatedAt = DateTime.UtcNow
        };

        await doSave(user);

        return new CreateUserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            AccessType = user.AccessType
        };
    }

    private async Task doValidate(CreateUserRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.FirstName))
            errors.Add("First name is required");

        if (string.IsNullOrWhiteSpace(request.LastName))
            errors.Add("Last name is required");

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("Email is required");
        else if (await _userRepository.doExistsByEmail(request.Email))
            errors.Add("Email is already in use");

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            errors.Add("Password must be at least 8 characters long");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }

    private string doHashPassword(string password)
        => _passwordHasher.doHashPassword(password);

    private async Task doSave(Domain.Entities.User user)
        => await _userRepository.doSave(user);
}
