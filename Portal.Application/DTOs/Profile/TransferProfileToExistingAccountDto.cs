namespace Portal.Application.DTOs.Profile;

public class TransferProfileToExistingAccountDto
{
 public string Email { get; set; } = string.Empty;
 public string Password { get; set; } = string.Empty;
 public Guid ProfileId { get; set; }
}
