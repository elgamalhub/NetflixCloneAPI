using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.SubtitleAppearance.UpdateSubtitleAppearance;

public class UpdateSubtitleAppearanceCommand : IRequest<ApiResponse<object>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
 public Guid FontId { get; set; }
 public Guid TextSizeId { get; set; }
 public Guid ShadowId { get; set; }
 public Guid BackgroundId { get; set; }
 public Guid WindowId { get; set; }
}
