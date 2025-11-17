using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Activation.CheckOnboardingStatus
{
    /// <summary>
    /// Check if user needs to complete onboarding (set password + choose plan)
    /// </summary>
    public class CheckOnboardingStatusQuery : IRequest<ApiResponse<OnboardingStatusDto>>
    {
        public Guid UserId { get; set; }
    }
}
