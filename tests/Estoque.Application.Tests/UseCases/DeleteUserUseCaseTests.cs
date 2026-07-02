using Estoque.Application.Common;
using Estoque.Application.UseCases.User;
using Estoque.Domain.Entities;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases;

public class DeleteUserUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly DeleteUserUseCase _useCase;

    public DeleteUserUseCaseTests()
    {
        _useCase = new DeleteUserUseCase(_userRepository.Object);
    }

    [Fact]
    public async Task Execute_ShouldDeleteUser_WhenUserExists()
    {
        var user = new User { Id = Guid.NewGuid() };
        _userRepository.Setup(r => r.doGetById(user.Id)).ReturnsAsync(user);

        await _useCase.Execute(user.Id);

        _userRepository.Verify(r => r.doDelete(user), Times.Once);
    }

    [Fact]
    public async Task Execute_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        var id = Guid.NewGuid();
        _userRepository.Setup(r => r.doGetById(id)).ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _useCase.Execute(id));
    }
}
