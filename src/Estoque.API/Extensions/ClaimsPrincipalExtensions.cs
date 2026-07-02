using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Estoque.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid doGetUserId(this ClaimsPrincipal user)
        => Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    public static string doGetUserName(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.Name)!;
}
