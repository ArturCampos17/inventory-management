using Estoque.Application.Common;
using Estoque.Application.DTOs.User;
using Estoque.Application.UseCases.User;
using Estoque.Domain.Entities;
using Estoque.Domain.Enums;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases;

public class UpdateUserUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly UpdateUserUseCase _useCase;

    public UpdateUserUseCaseTests()
    {
        _useCase = new UpdateUserUseCase(_userRepository.Object);
    }

    private static User doBuildUser() => new()
    {
        Id = Guid.NewGuid(),
        FirstName = "Maria",
        LastName = "Silva",
        Email = "maria.silva@empresa.com",
        AccessType = AccessType.Operator
    };

    [Fact]
    public async Task Execute_ShouldUpdateUser_WhenRequestIsValid()
    {
        var user = doBuildUser();
        var request = new UpdateUserRequest
        {
            FirstName = "Maria",
            LastName = "Souza",
            Email = user.Email,
            AccessType = AccessType.Consultant
        };

        _userRepository.Setup(r => r.doGetById(user.Id)).ReturnsAsync(user);

        var response = await _useCase.Execute(user.Id, request);

        Assert.Equal("Souza", response.LastName);
        Assert.Equal(AccessType.Consultant, response.AccessType);
        _userRepository.Verify(r => r.doUpdate(It.Is<User>(u => u.LastName == "Souza")), Times.Once);
    }

    [Fact]
    public async Task Execute_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        var id = Guid.NewGuid();
        _userRepository.Setup(r => r.doGetById(id)).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _useCase.Execute(id, new UpdateUserRequest { FirstName = "A", LastName = "B", Email = "a@b.com" }));
    }

    [Fact]
    public async Task Execute_ShouldThrowBusinessRuleException_WhenNewEmailAlreadyInUseByAnotherUser()
    {
        var user = doBuildUser();
        var request = new UpdateUserRequest
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = "other@empresa.com",
            AccessType = user.AccessType
        };

        _userRepository.Setup(r => r.doGetById(user.Id)).ReturnsAsync(user);
        _userRepository.Setup(r => r.doExistsByEmail(request.Email)).ReturnsAsync(true);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => _useCase.Execute(user.Id, request));

        Assert.Contains("Email is already in use", exception.Errors);
    }
}
