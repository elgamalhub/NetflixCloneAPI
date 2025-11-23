using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Application.UseCases.Auth.Activation.ChoosePlan;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Commands.Account.UpdatePlan
{
    public class UpdatePlanCommand : IRequest<ApiResponse<UpdatePlanResponseDto>>
    {
        public Guid UserId { get; set; } // Will be populated from JWT claims
        public Guid SubscriptionPlanId { get; set; }
    }
}
