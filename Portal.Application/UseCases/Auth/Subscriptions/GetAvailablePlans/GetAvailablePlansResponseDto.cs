using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans
{
    public class GetAvailablePlansResponseDto
    {
        public List<SubscriptionPlanDto> Plans { get; set; } = new();
    }
}
