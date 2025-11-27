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
    public class UsersStatusReportHandler
    : IRequestHandler<UsersStatusReportQuery, ApiResponse<List<UsersStatusReportDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public UsersStatusReportHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<UsersStatusReportDTO>>> Handle(
            UsersStatusReportQuery request, CancellationToken cancellationToken)
        {
            var users = await unitOfWork.UserRepository.GetAllAsync(cancellationToken);

            var result = new List<UsersStatusReportDTO>
        {
            new UsersStatusReportDTO
            {
                Status = "Active",
                Count = users.Count(u => u.IsActive)
            },
            new UsersStatusReportDTO
            {
                Status = "Inactive",
                Count = users.Count(u => !u.IsActive)
            }
        };

            return ApiResponse<List<UsersStatusReportDTO>>.Success(result);
        }
    }

}
