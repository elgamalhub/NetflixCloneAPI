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
    public class ContentByAgeReportHandler
      : IRequestHandler<ContentByAgeReportQuery, ApiResponse<List<ContentByAgeReportDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public ContentByAgeReportHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<ContentByAgeReportDTO>>> Handle(
            ContentByAgeReportQuery request, CancellationToken cancellationToken)
        {
            var contents = await unitOfWork.ContentRepository.GetAllAsync(cancellationToken);

            var report = contents
                .GroupBy(c => c.AgeRating)
                .Select(g => new ContentByAgeReportDTO
                {
                    AgeRating = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.AgeRating)
                .ToList();

            return ApiResponse<List<ContentByAgeReportDTO>>.Success(report);
        }
    }

}
