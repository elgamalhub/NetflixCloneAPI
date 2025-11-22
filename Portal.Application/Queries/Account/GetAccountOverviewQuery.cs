using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.Account
{
    public record GetAccountOverviewQuery(Guid UserId) : IRequest<ApiResponse<AccountOverviewResponseDto>>;

}
