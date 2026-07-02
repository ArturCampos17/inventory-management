namespace Estoque.Application.Interfaces.Services;

public interface IPasswordHasher
{
    string doHashPassword(string password);
    bool doVerifyPassword(string password, string passwordHash);
}
