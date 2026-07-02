using Estoque.Domain.Enums;

namespace Estoque.Application.DTOs.User;

public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public AccessType AccessType { get; set; }
}
