using System.Security.Claims;

namespace Portal.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(Guid userId, string email, string userName, string phoneNumber, string fullName, List<string> roles, List<string> permissions);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
    Guid? GetUserIdFromToken(string token);
}
