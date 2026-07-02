using Estoque.Application.Common;
using Estoque.Application.UseCases.User;
using Estoque.Domain.Entities;
using Estoque.Domain.Enums;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases;

public class GetUserUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly GetUserUseCase _useCase;

    public GetUserUseCaseTests()
    {
        _useCase = new GetUserUseCase(_userRepository.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnUser_WhenUserExists()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria.silva@empresa.com",
            AccessType = AccessType.Operator
        };

        _userRepository.Setup(r => r.doGetById(user.Id)).ReturnsAsync(user);

        var response = await _useCase.Execute(user.Id);

        Assert.Equal(user.Id, response.Id);
        Assert.Equal(user.Email, response.Email);
    }

    [Fact]
    public async Task Execute_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        var id = Guid.NewGuid();
        _userRepository.Setup(r => r.doGetById(id)).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _useCase.Execute(id));
    }
}
