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
    public class ContentTypeReportHandler
     : IRequestHandler<ContentTypeReportQuery, ApiResponse<List<ContentTypeReportDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public ContentTypeReportHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<ContentTypeReportDTO>>> Handle(
            ContentTypeReportQuery request, CancellationToken cancellationToken)
        {
            var contents = await unitOfWork.ContentRepository.GetAllAsync(cancellationToken);

            var result = new List<ContentTypeReportDTO>
        {
            new ContentTypeReportDTO
            {
                Type = "Movies",
                Count = contents.Count(c => !c.Episodes.Any())
            },
            new ContentTypeReportDTO
            {
                Type = "Series",
                Count = contents.Count(c => c.Episodes.Any())
            }
        };

            return ApiResponse<List<ContentTypeReportDTO>>.Success(result);
        }
    }

}
