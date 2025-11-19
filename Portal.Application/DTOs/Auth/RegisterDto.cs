namespace Portal.Application.DTOs.Auth;

public class RegisterRequestDto
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
    public bool RememberMe { get; set; }
    public string Role { get; set; } = null!; // "Customer" or "Seller"
}

public class RegisterResponseDto
{
    public string Message { get; set; } = null!;
    public Guid? UserId { get; set; }
    public string? Token { get; set; } // Add token for testing purposes
}
