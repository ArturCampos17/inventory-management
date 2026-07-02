using Estoque.Application.UseCases.User;
using Estoque.Domain.Entities;
using Estoque.Domain.Enums;
using Estoque.Domain.Repositories;
using Moq;
using Xunit;

namespace Estoque.Application.Tests.UseCases;

public class ListUserUseCaseTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly ListUserUseCase _useCase;

    public ListUserUseCaseTests()
    {
        _useCase = new ListUserUseCase(_userRepository.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnMappedItemsAndTotalRecords()
    {
        var users = new List<User>
        {
            new() { Id = Guid.NewGuid(), FirstName = "Maria", LastName = "Silva", Email = "maria@empresa.com", AccessType = AccessType.Operator },
            new() { Id = Guid.NewGuid(), FirstName = "Joao", LastName = "Souza", Email = "joao@empresa.com", AccessType = AccessType.Consultant }
        };

        _userRepository.Setup(r => r.doList(1, 10)).ReturnsAsync((users, 2));

        var (items, totalRecords) = await _useCase.Execute(1, 10);

        Assert.Equal(2, totalRecords);
        Assert.Equal(2, items.Count);
        Assert.Equal(users[0].Email, items[0].Email);
    }
}
