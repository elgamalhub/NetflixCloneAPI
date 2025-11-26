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
    public class ContentByYearReportHandler
    : IRequestHandler<ContentByYearReportQuery, ApiResponse<List<ContentByYearReportDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public ContentByYearReportHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<ContentByYearReportDTO>>> Handle(
            ContentByYearReportQuery request, CancellationToken cancellationToken)
        {
            var contents = await unitOfWork.ContentRepository.GetAllAsync(cancellationToken);

            var report = contents
                .GroupBy(c => c.ReleaseDate.Year)
                .Select(g => new ContentByYearReportDTO
                {
                    Year = g.Key,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)
                .ToList();

            return ApiResponse<List<ContentByYearReportDTO>>.Success(report);
        }
    }

}
