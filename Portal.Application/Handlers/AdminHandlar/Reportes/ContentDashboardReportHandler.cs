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
    public class ContentDashboardReportHandler
     : IRequestHandler<ContentDashboardReportQuery, ApiResponse<ContentDashboardReportDTO>>
    {
        private readonly IUnitOfWork unitOfWork;

        public ContentDashboardReportHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<ContentDashboardReportDTO>> Handle(
            ContentDashboardReportQuery request, CancellationToken cancellationToken)
        {
            var contents = await unitOfWork.ContentRepository.GetAllAsync(cancellationToken);

            var result = new ContentDashboardReportDTO
            {
                TotalContent = contents.Count(),
                KidsContent = contents.Count(c => c.AgeRating <= 12),
                AdultContent = contents.Count(c => c.AgeRating > 12),
                MoviesCount = contents.Count(c => !c.Episodes.Any()),
                SeriesCount = contents.Count(c => c.Episodes.Any())
            };

            return ApiResponse<ContentDashboardReportDTO>.Success(result);
        }
    }

}
