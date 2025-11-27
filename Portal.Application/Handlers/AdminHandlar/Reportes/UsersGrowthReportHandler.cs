using MediatR;
using Portal.Application.DTOs.AdminDTO;
using Portal.Application.Queries.AdminQuries;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

public class UsersGrowthReportHandler
    : IRequestHandler<UsersGrowthReportQuery, ApiResponse<List<UsersGrowthReportDTO>>>
{
    private readonly IUnitOfWork unitOfWork;

    public UsersGrowthReportHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<List<UsersGrowthReportDTO>>> Handle(
        UsersGrowthReportQuery request, CancellationToken cancellationToken)
    {
        var users = await unitOfWork.UserRepository.GetAllAsync(cancellationToken);

        var report = users
            .GroupBy(u => u.CreatedAt.Date)
            .Select(g => new UsersGrowthReportDTO
            {
                Date = g.Key,
                Count = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToList();

        return ApiResponse<List<UsersGrowthReportDTO>>.Success(report);
    }
}
