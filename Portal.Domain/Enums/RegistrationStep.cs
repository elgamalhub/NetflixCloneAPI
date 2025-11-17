namespace Portal.Domain.Enums;

public enum RegistrationStep
{
    EmailVerificationPending = 1,    // Just registered, email not verified
    PasswordSetupPending = 2,         // Email verified, need to set password
    PlanSelectionPending = 3,         // Password set, need to choose plan
    PaymentPending = 4,               // Plan chosen, need to pay
    Completed = 5                     // Everything done
}