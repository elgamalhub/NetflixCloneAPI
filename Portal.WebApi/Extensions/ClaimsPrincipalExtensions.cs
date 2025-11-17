using System.Security.Claims;

namespace Portal.API.Extensions;

/// <summary>
/// Extension methods for extracting typed values from ClaimsPrincipal
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Gets the user ID from JWT claims
    /// </summary>
    public static Guid? GetUserId(this ClaimsPrincipal principal)
    {
        if (principal == null)
            return null;

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)
                       ?? principal.FindFirst("sub")
                       ?? principal.FindFirst("userId");

        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            return userId;

        return null;
    }

    /// <summary>
    /// Gets the user ID from JWT claims or throws if not found
    /// </summary>
    public static Guid GetUserIdOrThrow(this ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

        if (userId == null)
            throw new UnauthorizedAccessException("User ID not found in claims");

        return userId.Value;
    }

    /// <summary>
    /// Gets the user email from JWT claims
    /// </summary>
    public static string? GetEmail(this ClaimsPrincipal principal)
    {
        if (principal == null)
            return null;

        return principal.FindFirst(ClaimTypes.Email)?.Value
            ?? principal.FindFirst("email")?.Value;
    }

    /// <summary>
    /// Gets all user roles from JWT claims
    /// </summary>
    public static IEnumerable<string> GetRoles(this ClaimsPrincipal principal)
    {
        if (principal == null)
            return Enumerable.Empty<string>();

        return principal.FindAll(ClaimTypes.Role)
                       .Select(c => c.Value)
                       .ToList();
    }

    /// <summary>
    /// Checks if user has a specific role
    /// </summary>
    public static bool HasRole(this ClaimsPrincipal principal, string role)
    {
        if (principal == null || string.IsNullOrWhiteSpace(role))
            return false;

        return principal.IsInRole(role);
    }

    /// <summary>
    /// Checks if user has any of the specified roles
    /// </summary>
    public static bool HasAnyRole(this ClaimsPrincipal principal, params string[] roles)
    {
        if (principal == null || roles == null || roles.Length == 0)
            return false;

        return roles.Any(role => principal.IsInRole(role));
    }
}