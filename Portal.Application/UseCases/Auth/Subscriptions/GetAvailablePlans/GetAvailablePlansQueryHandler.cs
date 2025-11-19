using MediatR;
using Microsoft.Extensions.Logging;
using Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Subscriptions.GetAvailablePlans;

public class GetAvailablePlansQueryHandler
    : IRequestHandler<GetAvailablePlansQuery, ApiResponse<GetAvailablePlansResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetAvailablePlansQueryHandler> _logger;

    public GetAvailablePlansQueryHandler(
        IUnitOfWork unitOfWork,
        ILogger<GetAvailablePlansQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<GetAvailablePlansResponseDto>> Handle(
        GetAvailablePlansQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Get all active subscription plans
            var plans = await _unitOfWork.SubscriptionPlanRepository
                .FindAsync(p => p.IsActive, cancellationToken);

            var planDtos = plans
                .OrderBy(p => p.MonthlyPrice)
                .Select(p => new SubscriptionPlanDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    DisplayName = p.DisplayName,
                    Description = p.DescriptionEn, // Use multilingual description
                    MonthlyPrice = p.MonthlyPrice,
                    Currency = p.Currency,
                    Resolution = p.Resolution,
                    VideoQuality = p.VideoQuality,
                    HasHDR = p.HasHDR,
                    HasSpatialAudio = p.HasSpatialAudio,
                    MaxConcurrentStreams = p.MaxConcurrentStreams,
                    MaxDownloadDevices = p.MaxDownloadDevices,
                    IsPopular = p.Name == "Standard" // Mark Standard as most popular
                })
                .ToList();

            _logger.LogInformation("Retrieved {Count} subscription plans", planDtos.Count);

            return ApiResponse<GetAvailablePlansResponseDto>.Success(
                new GetAvailablePlansResponseDto
                {
                    Plans = planDtos
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving subscription plans");
            return ApiResponse<GetAvailablePlansResponseDto>.Failure(
                "SERVER_ERROR",
                "An error occurred while retrieving plans.");
        }
    }
}