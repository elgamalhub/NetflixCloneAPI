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
    public class UserCardPaymentsPaginatedQuery
     : IRequest<ApiResponse<PaginatedResponsepaymentUser<UserCardPaymentsReportDTO>>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? SearchTerm { get; set; } // بحث حسب HolderName أو Last4Digits
    }
}
