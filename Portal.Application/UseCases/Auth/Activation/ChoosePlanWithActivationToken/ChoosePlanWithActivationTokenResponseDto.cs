namespace Portal.Application.UseCases.Auth.Activation.ChoosePlanWithActivationToken;

public class ChoosePlanWithActivationTokenResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public bool AccountActivated { get; set; }
    public bool RequiresPayment { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    
    // NEW: Return proper access token for subsequent API calls
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpiresAt { get; set; }
}
