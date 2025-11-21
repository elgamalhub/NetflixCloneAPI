using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.SelectProfile;

public class SelectProfileCommand : IRequest<ApiResponse<SelectProfileResponseDto>>
{
 public Guid UserId { get; set; }
    public Guid ProfileId { get; set; }
    public string? OtpCode { get; set; } // Optional OTP for locked profiles
}
