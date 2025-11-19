using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Activation.ChoosePlan
{
    public class ChoosePlanCommand : IRequest<ApiResponse<ChoosePlanResponseDto>>
    {
        public Guid UserId { get; set; } // Will be populated from JWT claims
        public Guid SubscriptionPlanId { get; set; }
    }
}
