using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Activation.CheckOnboardingStatus
{
    public class OnboardingStatusDto
    {
        public bool IsEmailVerified { get; set; }
        public bool HasPassword { get; set; }
        public bool HasChosenPlan { get; set; }
        public bool HasCompletedOnboarding { get; set; }
        public string NextStep { get; set; } = string.Empty; // "set_password", "choose_plan", "completed"
        public string? CurrentPlanName { get; set; }
    }
}
