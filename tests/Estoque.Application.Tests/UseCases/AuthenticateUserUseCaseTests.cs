using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.Interfaces.Services;
using Estoque.Application.UseCases.User;
using Estoque.Domain.Entities;
using Estoque.Domain.Enums;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases;

public class AuthenticateUserUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGenerator = new();
    private readonly AuthenticateUserUseCase _useCase;

    public AuthenticateUserUseCaseTests()
    {
        _useCase = new AuthenticateUserUseCase(_userRepository.Object, _passwordHasher.Object, _jwtTokenGenerator.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnToken_WhenCredentialsAreValid()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria.silva@empresa.com",
            PasswordHash = "hashed",
            AccessType = AccessType.Operator
        };
        var request = new AuthenticateUserRequest { Email = user.Email, Password = "senha1234" };
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _userRepository.Setup(r => r.doGetByEmail(user.Email)).ReturnsAsync(user);
        _passwordHasher.Setup(p => p.doVerifyPassword(request.Password, user.PasswordHash)).Returns(true);
        _jwtTokenGenerator.Setup(j => j.doGenerateToken(user)).Returns(("token-123", expiresAt));

        var response = await _useCase.Execute(request);

        Assert.Equal("token-123", response.Token);
        Assert.Equal(expiresAt, response.ExpiresAt);
        Assert.Equal(user.Email, response.User.Email);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenUserDoesNotExist()
    {
        var request = new AuthenticateUserRequest { Email = "unknown@empresa.com", Password = "senha1234" };
        _userRepository.Setup(r => r.doGetByEmail(request.Email)).ReturnsAsync((User?)null);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(request));

        Assert.Contains("Invalid email or password", exception.Errors);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenPasswordIsIncorrect()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "maria.silva@empresa.com", PasswordHash = "hashed" };
        var request = new AuthenticateUserRequest { Email = user.Email, Password = "wrong-password" };

        _userRepository.Setup(r => r.doGetByEmail(user.Email)).ReturnsAsync(user);
        _passwordHasher.Setup(p => p.doVerifyPassword(request.Password, user.PasswordHash)).Returns(false);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(request));

        Assert.Contains("Invalid email or password", exception.Errors);
    }
}
