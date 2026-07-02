using Estoque.Domain.Entities;
using Estoque.Domain.Enums;
using Xunit;

namespace Estoque.Domain.Tests.Entities;

public class UserTests
{
    [Theory]
    [InlineData(AccessType.Administrator, 1)]
    [InlineData(AccessType.Operator, 2)]
    [InlineData(AccessType.Consultant, 3)]
    public void AccessType_ShouldHaveExpectedValue(AccessType accessType, int expectedValue)
    {
        Assert.Equal(expectedValue, (int)accessType);
    }

    [Fact]
    public void User_ShouldStoreAssignedProperties()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;

        var user = new User
        {
            Id = id,
            FirstName = "Maria",
            LastName = "Silva",
            Email = "maria.silva@empresa.com",
            PasswordHash = "hashed",
            AccessType = AccessType.Operator,
            CreatedAt = createdAt
        };

        Assert.Equal(id, user.Id);
        Assert.Equal("Maria", user.FirstName);
        Assert.Equal("Silva", user.LastName);
        Assert.Equal("maria.silva@empresa.com", user.Email);
        Assert.Equal("hashed", user.PasswordHash);
        Assert.Equal(AccessType.Operator, user.AccessType);
        Assert.Equal(createdAt, user.CreatedAt);
        Assert.Null(user.UpdatedAt);
    }
}
