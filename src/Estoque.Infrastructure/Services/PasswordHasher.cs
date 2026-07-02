using Estoque.Application.Interfaces.Services;

namespace Estoque.Infrastructure.Services;

public class PasswordHasher : IPasswordHasher
{
    public string doHashPassword(string password)
        => BCrypt.Net.BCrypt.HashPassword(password);

    public bool doVerifyPassword(string password, string passwordHash)
        => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
