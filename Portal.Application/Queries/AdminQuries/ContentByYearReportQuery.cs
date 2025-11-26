using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Queries.AdminQuries
{
    public class ContentByYearReportQuery
      : IRequest<ApiResponse<List<ContentByYearReportDTO>>>
    {
    }

}
