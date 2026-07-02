using Estoque.Domain.Entities;

namespace Estoque.Application.Interfaces.Services;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) doGenerateToken(User user);
}
