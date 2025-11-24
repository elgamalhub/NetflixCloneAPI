using Microsoft.Extensions.Configuration;

namespace Portal.Infrastructure;

public class StripeSettings
{
    public string PublishableKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public bool IsTestMode { get; set; } = true;

    public StripeSettings()
    {
    }

    public StripeSettings(IConfiguration configuration)
    {
        PublishableKey = configuration["STRIPE_PUBLISHABLE_KEY"] ?? string.Empty;
        SecretKey = configuration["STRIPE_SECRET_KEY"] ?? string.Empty;
        WebhookSecret = configuration["STRIPE_WEBHOOK_SECRET"] ?? string.Empty;
        IsTestMode = configuration["STRIPE_IS_TEST_MODE"] == "true";
    }
}
