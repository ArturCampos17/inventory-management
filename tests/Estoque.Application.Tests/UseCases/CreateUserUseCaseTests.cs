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

public class CreateUserUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly CreateUserUseCase _useCase;

    public CreateUserUseCaseTests()
    {
        _useCase = new CreateUserUseCase(_userRepository.Object, _passwordHasher.Object);
    }

    [Fact]
    public async Task Execute_ShouldCreateUser_WhenRequestIsValid()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria.silva@empresa.com",
            Password = "senha1234",
            AccessType = AccessType.Operator
        };

        _userRepository.Setup(r => r.doExistsByEmail(request.Email)).ReturnsAsync(false);
        _passwordHasher.Setup(p => p.doHashPassword(request.Password)).Returns("hashed-password");

        var response = await _useCase.Execute(request);

        Assert.Equal(request.FirstName, response.FirstName);
        Assert.Equal(request.Email, response.Email);
        Assert.Equal(AccessType.Operator, response.AccessType);
        _userRepository.Verify(r => r.doSave(It.Is<User>(u =>
            u.Email == request.Email && u.PasswordHash == "hashed-password")), Times.Once);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenEmailAlreadyInUse()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria.silva@empresa.com",
            Password = "senha1234",
            AccessType = AccessType.Operator
        };

        _userRepository.Setup(r => r.doExistsByEmail(request.Email)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(request));

        Assert.Contains("Email is already in use", exception.Errors);
        _userRepository.Verify(r => r.doSave(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenPasswordIsTooShort()
    {
        var request = new CreateUserRequest
        {
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria.silva@empresa.com",
            Password = "123",
            AccessType = AccessType.Operator
        };

        _userRepository.Setup(r => r.doExistsByEmail(request.Email)).ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(request));

        Assert.Contains("Password must be at least 8 characters long", exception.Errors);
    }
}
