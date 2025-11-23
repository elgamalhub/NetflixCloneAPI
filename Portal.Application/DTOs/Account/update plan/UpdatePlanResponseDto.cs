using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Account
{
    public class UpdatePlanResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
    }
}
