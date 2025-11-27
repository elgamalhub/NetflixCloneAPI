using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Queries.AdminQuries;

namespace Portal.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly IMediator mediator;
        public ReportesController(IMediator _mediator)
        {
            mediator = _mediator;
            
        }




        /// <summary>
        /// Get users with pagination
        /// </summary>
        [HttpGet("getfilterdusers")]
     
        public async Task<IActionResult> GetAllUsers(
                    [ FromQuery] int pageNumber = 1,
                    [FromQuery] int pageSize = 10,
                    [FromQuery] string? searchTerm = null)
        {
            var query = new UserQueryRequst
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            var response = await mediator.Send(query);
            return Ok(response);
        }
        [HttpGet("summery-uesr-report")]
        public async Task<IActionResult> GetDashboardReport()
        {
            var result = await mediator.Send(new UsersDashboardReportQuery());
            return Ok(result);
        }


        [HttpGet("users-growth-report")]
        public async Task<IActionResult> GetUsersGrowthReport()
        {
            var result = await mediator.Send(new UsersGrowthReportQuery());
            return Ok(result);
        }

        [HttpGet("users-status-report")]
        public async Task<IActionResult> GetUsersStatusReport()
        {
            var result = await mediator.Send(new UsersStatusReportQuery());
            return Ok(result);
        }


        // POST: api/admin/ContentReport
        [HttpGet("getfilteredcontent")]
        public async Task<IActionResult> GetAllContent(
         [FromQuery] int pageNumber = 1,
         [FromQuery] int pageSize = 10,
         [FromQuery] string? searchTerm = null)
        {
            var query = new ContentQueryRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm
            };

            var response = await mediator.Send(query);
            return Ok(response);
        }

        [HttpGet("content-report")]
        public async Task<IActionResult> GetContentDashboardReport()
        {
            var result = await mediator.Send(new ContentDashboardReportQuery());
            return Ok(result);
        }


        [HttpGet("content-by-age-report")]
        public async Task<IActionResult> GetContentByAgeReport()
        {
            var result = await mediator.Send(new ContentByAgeReportQuery());
            return Ok(result);
        }
        [HttpGet("content-by-year-report")]
        public async Task<IActionResult> GetContentByYearReport()
        {
            var result = await mediator.Send(new ContentByYearReportQuery());
            return Ok(result);
        }
        [HttpGet("content-type-report")]
        public async Task<IActionResult> GetContentTypeReport()
        {
            var result = await mediator.Send(new ContentTypeReportQuery());
            return Ok(result);
        }
        /////ContentVeiw
        [HttpGet("content-views")]
        public async Task<IActionResult> GetContentWithViews(
     [FromQuery] int pageNumber = 1,
     [FromQuery] int pageSize = 10,
     [FromQuery] string? searchTerm = null,
     [FromQuery] DateTime? fromDate = null,
     [FromQuery] DateTime? toDate = null)
        {
            var query = new ContentWithViewsQueryRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                FromDate = fromDate,
                ToDate = toDate
            };

            var result = await mediator.Send(query);
            return Ok(result);
        }
     //payments
        [HttpGet("user-payments-paginated")]
        public async Task<IActionResult> GetUserPaymentsPaginated(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] DateTime? fromDate = null,
    [FromQuery] DateTime? toDate = null,
    [FromQuery] string? searchTerm = null)
        {
            var query = new UserPaymentsPaginatedQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                FromDate = fromDate,
                ToDate = toDate,
                SearchTerm = searchTerm
            };

            var result = await mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("user-card-payments-paginated")]
        public async Task<IActionResult> GetUserCardPaymentsPaginated(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] DateTime? fromDate = null,
    [FromQuery] DateTime? toDate = null,
    [FromQuery] string? searchTerm = null)
        {
            var query = new UserCardPaymentsPaginatedQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                FromDate = fromDate,
                ToDate = toDate,
                SearchTerm = searchTerm
            };

            var result = await mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("user-card-payments-with-type")]
        public async Task<IActionResult> GetUserCardPaymentsWithType(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] DateTime? fromDate = null,
    [FromQuery] DateTime? toDate = null,
    [FromQuery] string? searchTerm = null)
        {
            var query = new UserCardPaymentsWithTypeQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                FromDate = fromDate,
                ToDate = toDate,
                SearchTerm = searchTerm
            };

            var result = await mediator.Send(query);
            return Ok(result);
        }

    }
}
