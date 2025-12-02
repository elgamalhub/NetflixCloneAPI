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
        PublishableKey = "pk_test_51SVc5URPhlIrXzW4gybVB9qAJAf8Grqc9xxwTuPeMe0Tzas8HtwJkAKXayHWXk37LJIT6YGDwZGWGSxEjDJ3WHFP007AVJOQy1" ?? string.Empty;
        SecretKey = "sk_test_51SVc5URPhlIrXzW4dJHPGlRlgqUby1OTrE8erOYEp5kkxR3KrZt3W1VlaiOLKRxzj9xeXdCun13vMYOsLxK0k9Y300PeGCgO8Q" ?? string.Empty;
        WebhookSecret = configuration["STRIPE_WEBHOOK_SECRET"] ?? string.Empty;
        IsTestMode =  true;
    }
}
