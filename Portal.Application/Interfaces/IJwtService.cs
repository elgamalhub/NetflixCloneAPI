using System.Security.Claims;

namespace Portal.Application.Interfaces;

public interface IJwtService
{
    public string GenerateActivationToken(string email);
    string GenerateResetPasswordToken(string email);
    string GenerateAccessToken(Guid userId, string email, string role);
    string GenerateAccessTokenWithProfile(Guid userId, string email, List<string> roles, Guid profileId, string profileName, string profileType);
    string GenerateRefreshToken();
    TokenValidationResult ValidateActivationToken(string token);
    TokenValidationResult ValidateResetPasswordToken(string token);
    //Guid? GetUserIdFromToken(string token);
}

public class TokenValidationResult
{
    public bool IsValid { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}

#region Old IJwtService
//using System.Security.Claims;

//namespace Portal.Application.Interfaces;

//public interface IJwtService
//{
//    string GenerateAccessToken(Guid userId, string email, string userName, string phoneNumber, string fullName, List<string> roles, List<string> permissions);
//    string GenerateRefreshToken();
//    ClaimsPrincipal? ValidateToken(string token);
//    Guid? GetUserIdFromToken(string token);
//}
#endregion