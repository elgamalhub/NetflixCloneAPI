using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.AdminHandlar.Reportes
{
    public class UsersDashboardReportHandler
      : IRequestHandler<UsersDashboardReportQuery, ApiResponse<UsersDashboardReportDTO>>
    {
        private readonly IUnitOfWork unitOfWork;

        public UsersDashboardReportHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<UsersDashboardReportDTO>> Handle(
            UsersDashboardReportQuery request, CancellationToken cancellationToken)
        {
            var users = await unitOfWork.UserRepository.GetAllAsync(cancellationToken);

            var result = new UsersDashboardReportDTO
            {
                TotalUsers = users.Count(),
                ActiveUsers = users.Count(u => u.IsActive),
                InactiveUsers = users.Count(u => !u.IsActive),
                UsersWithPhone = users.Count(u => u.phoneNumber != null),
                UsersWithoutPhone = users.Count(u => u.phoneNumber == null)
            };

            return ApiResponse<UsersDashboardReportDTO>.Success(result);
        }
    }

}
