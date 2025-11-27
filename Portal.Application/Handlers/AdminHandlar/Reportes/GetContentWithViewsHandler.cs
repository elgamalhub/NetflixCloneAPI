using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.AdminHandlar.Reportes
{
    public class GetContentWithViewsHandler
    : IRequestHandler<ContentWithViewsQueryRequest,
        ApiResponse<PaginatedResponse<ContentWithViewsSummaryDTO>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetContentWithViewsHandler(IUnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }

        public async Task<ApiResponse<PaginatedResponse<ContentWithViewsSummaryDTO>>> Handle(
            ContentWithViewsQueryRequest request,
            CancellationToken cancellationToken)
        {
            var contents = await unitOfWork.ContentRepository.GetAllAsync(cancellationToken);
            var views = await unitOfWork.ContentViewRepository.GetAllAsync(cancellationToken);

            contents ??= new List<Domain.Entities. Content>();
            views ??= new List<ContentView>();

            // ✅ فلترة بالتاريخ
            if (request.FromDate.HasValue)
                views = views.Where(v => v.WatchedAt >= request.FromDate.Value).ToList();

            if (request.ToDate.HasValue)
                views = views.Where(v => v.WatchedAt <= request.ToDate.Value).ToList();

            // ✅ GroupBy على المشاهدات
            var groupedViews = views
                .GroupBy(v => v.ContentId)
                .Select(g =>
                {
                    var content = contents.FirstOrDefault(c => c.Id == g.Key);

                    return new ContentWithViewsSummaryDTO
                    {
                        ContentId = g.Key,
                        TitleEn = content?.TitleEn ?? "",
                        TitleAr = content?.TitleAr ?? "",
                        ThumbnailUrl = content?.ThumbnailUrl ?? "",
                        ViewsCount = g.Count(),
                        TotalWatchDurationSeconds = g.Sum(x => x.WatchDuration),
                        LastWatchedAt = g.Max(x => (DateTime?)x.WatchedAt),
                        CompletedCount = g.Count(x => x.IsCompleted)
                    };
                }).ToList();

            // ✅ Contents بدون أي Views
            var contentsWithoutViews = contents
                .Where(c => !groupedViews.Any(g => g.ContentId == c.Id))
                .Select(c => new ContentWithViewsSummaryDTO
                {
                    ContentId = c.Id,
                    TitleEn = c.TitleEn,
                    TitleAr = c.TitleAr,
                    ThumbnailUrl = c.ThumbnailUrl,
                    ViewsCount = 0,
                    TotalWatchDurationSeconds = 0,
                    LastWatchedAt = null,
                    CompletedCount = 0
                });

            var finalList = groupedViews.Union(contentsWithoutViews).ToList();

            // ✅ Search
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();

                finalList = finalList.Where(x =>
                    x.ContentId.ToString().Contains(term) ||
                    (!string.IsNullOrEmpty(x.TitleEn) && x.TitleEn.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(x.TitleAr) && x.TitleAr.ToLower().Contains(term))
                ).ToList();
            }

            // ✅ Total Count قبل Pagination
            int totalCount = finalList.Count;

            // ✅ Pagination
            var pageData = finalList
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var response = new PaginatedResponse<ContentWithViewsSummaryDTO>
            {
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Data = pageData
            };

            return ApiResponse<PaginatedResponse<ContentWithViewsSummaryDTO>>.Success(response);
        }
    }

}
