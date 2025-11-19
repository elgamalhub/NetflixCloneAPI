namespace Portal.Application.DTOs.Auth
{
    public class EmailStatusResponseDto
    {
        public bool UserExists { get; set; }
        public string CurrentStep { get; set; } = string.Empty; // "new_user", "set_password", "choose_plan", "payment", "completed"
        public string Message { get; set; } = string.Empty;
        public string NextAction { get; set; } = string.Empty; // "register", "set_password", "choose_plan", "payment", "login"
        
        // Additional info
        public bool IsEmailVerified { get; set; }
        public bool HasPassword { get; set; }
        public bool HasChosenPlan { get; set; }
        public bool HasCompletedPayment { get; set; }
        public string? CurrentPlanName { get; set; }
        public Guid? SubscriptionPlanId { get; set; } // NEW: Subscription plan ID
        
        // Token for mid-registration users (choose_plan or payment steps)
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? TokenExpiresAt { get; set; }
        
        // NEW: For password-less users who need to resume registration
        public bool IsPasswordlessUser { get; set; }
        public string? ActivationToken { get; set; }  // NEW: Activation token to resume flow
    }
}
