using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans
{
    public class GetAvailablePlansQuery : IRequest<ApiResponse<GetAvailablePlansResponseDto>>
    {
    }
}
