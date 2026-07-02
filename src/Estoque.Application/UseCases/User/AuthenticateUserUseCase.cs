using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.Services;
using Estoque.Application.Interfaces.UseCases;
using Estoque.Domain.Repositories;

namespace Estoque.Application.UseCases.User;

public class AuthenticateUserUseCase : IAuthenticateUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthenticateUserUseCase(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthenticateUserResponse> Execute(AuthenticateUserRequest request)
    {
        var user = await doAuthenticate(request);
        var (token, expiresAt) = _jwtTokenGenerator.doGenerateToken(user);

        return new AuthenticateUserResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                AccessType = user.AccessType
            }
        };
    }

    private async Task<Domain.Entities.User> doAuthenticate(AuthenticateUserRequest request)
    {
        var user = await _userRepository.doGetByEmail(request.Email);

        if (user is null || !_passwordHasher.doVerifyPassword(request.Password, user.PasswordHash))
            throw new BusinessRuleException("Invalid email or password");

        return user;
    }
}
