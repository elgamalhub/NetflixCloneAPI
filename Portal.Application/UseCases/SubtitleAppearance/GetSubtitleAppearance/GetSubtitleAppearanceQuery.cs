using MediatR;
using Portal.Shared.DTOs;
using Portal.Application.DTOs.SubtitleAppearance;

namespace Portal.Application.UseCases.SubtitleAppearance.GetSubtitleAppearance;

public class GetSubtitleAppearanceQuery : IRequest<ApiResponse<SubtitleAppearanceDto>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
}
