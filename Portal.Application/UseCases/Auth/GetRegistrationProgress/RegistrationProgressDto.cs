using Portal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.GetRegistrationProgress
{
    public class RegistrationProgressDto
    {
        public RegistrationStep CurrentStep { get; set; }
        public string CurrentStepName { get; set; } = string.Empty;
        public string CurrentStepDescription { get; set; } = string.Empty;
        public string NextStepUrl { get; set; } = string.Empty;

        // Completion flags
        public bool EmailVerified { get; set; }
        public bool PasswordSet { get; set; }
        public bool PlanChosen { get; set; }
        public bool PaymentCompleted { get; set; }
        public bool RegistrationCompleted { get; set; }

        // Timestamps
        public DateTime? EmailVerifiedAt { get; set; }
        public DateTime? PasswordSetAt { get; set; }
        public DateTime? PlanChosenAt { get; set; }
        public DateTime? PaymentCompletedAt { get; set; }

        // For UI
        public int ProgressPercentage { get; set; }
        public bool ShowFinishUpButton { get; set; }

        // Selected plan info (if chosen)
        public Guid? ChosenPlanId { get; set; }
        public string? ChosenPlanName { get; set; }
    }
}
