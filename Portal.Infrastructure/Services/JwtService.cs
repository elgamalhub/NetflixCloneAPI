using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Portal.Application.Interfaces;

namespace Portal.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly string _secretKey;
 private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessTokenExpiryMinutes;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
  _secretKey = _configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        _issuer = _configuration["Jwt:Issuer"] ?? "YourApp-auth-api";
        _audience = _configuration["Jwt:Audience"] ?? "YourApp-client";
        _accessTokenExpiryMinutes = int.Parse(_configuration["Jwt:AccessTokenExpiryMinutes"] ?? "60");
 }

    public string GenerateAccessToken(Guid userId, string email, string userName, string phoneNumber, string fullName, List<string> roles, List<string> permissions)
    {
        var claims = new List<Claim>
        {
     new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new("UserName", userName),
       new("PhoneNumber", phoneNumber),
         new("FullName", fullName),
    new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
};

      // Add roles
        claims.AddRange(roles.Select(role => new Claim("Role", role)));

      // Add permissions
        claims.AddRange(permissions.Select(permission => new Claim("Permissions", permission)));

 var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
  issuer: _issuer,
      audience: _audience,
  claims: claims,
   notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
         signingCredentials: credentials
        );

     return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
     using var rng = RandomNumberGenerator.Create();
      rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
      var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey);

            var validationParameters = new TokenValidationParameters
  {
  ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
       ValidateIssuer = true,
    ValidIssuer = _issuer,
    ValidateAudience = true,
            ValidAudience = _audience,
    ValidateLifetime = true,
          ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
        return principal;
        }
        catch
        {
   return null;
        }
    }

    public Guid? GetUserIdFromToken(string token)
    {
      var principal = ValidateToken(token);
        var userIdClaim = principal?.FindFirst(JwtRegisteredClaimNames.Sub);
        
        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
  {
            return userId;
    }

        return null;
    }
}
