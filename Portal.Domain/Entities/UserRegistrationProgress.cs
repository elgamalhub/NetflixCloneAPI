using Portal.Domain.Enums;

namespace Portal.Domain.Entities;

/// <summary>
/// Tracks user's progress through registration flow
/// </summary>
public class UserRegistrationProgress
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public RegistrationStep CurrentStep { get; set; } = RegistrationStep.EmailVerificationPending;

    // Track completion of each step
    public bool EmailVerified { get; set; } = false;
    public DateTime? EmailVerifiedAt { get; set; }

    public bool PasswordSet { get; set; } = false;
    public DateTime? PasswordSetAt { get; set; }

    public bool PlanChosen { get; set; } = false;
    public DateTime? PlanChosenAt { get; set; }
    public Guid? ChosenPlanId { get; set; }

    public bool PaymentCompleted { get; set; } = false;
    public DateTime? PaymentCompletedAt { get; set; }
    public string? PaymentTransactionId { get; set; }

    public bool RegistrationCompleted { get; set; } = false;
    public DateTime? RegistrationCompletedAt { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Methods
    public void MarkEmailVerified()
    {
        EmailVerified = true;
        EmailVerifiedAt = DateTime.UtcNow;
        CurrentStep = RegistrationStep.PasswordSetupPending;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPasswordSet()
    {
        PasswordSet = true;
        PasswordSetAt = DateTime.UtcNow;
        CurrentStep = RegistrationStep.PlanSelectionPending;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPlanChosen(Guid planId)
    {
        PlanChosen = true;
        PlanChosenAt = DateTime.UtcNow;
        ChosenPlanId = planId;
        CurrentStep = RegistrationStep.PaymentPending;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPaymentCompleted(string transactionId)
    {
        PaymentCompleted = true;
        PaymentCompletedAt = DateTime.UtcNow;
        PaymentTransactionId = transactionId;
        CurrentStep = RegistrationStep.Completed;
        RegistrationCompleted = true;
        RegistrationCompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string GetNextStepUrl()
    {
        return CurrentStep switch
        {
            RegistrationStep.EmailVerificationPending => "/activate",
            RegistrationStep.PasswordSetupPending => "/set-password",
            RegistrationStep.PlanSelectionPending => "/choose-plan",
            RegistrationStep.PaymentPending => "/payment",
            RegistrationStep.Completed => "/dashboard",
            _ => "/register"
        };
    }

    public string GetCurrentStepDescription()
    {
        return CurrentStep switch
        {
            RegistrationStep.EmailVerificationPending => "Please verify your email",
            RegistrationStep.PasswordSetupPending => "Set your password",
            RegistrationStep.PlanSelectionPending => "Choose your subscription plan",
            RegistrationStep.PaymentPending => "Complete payment",
            RegistrationStep.Completed => "Registration completed",
            _ => "Unknown step"
        };
    }
}