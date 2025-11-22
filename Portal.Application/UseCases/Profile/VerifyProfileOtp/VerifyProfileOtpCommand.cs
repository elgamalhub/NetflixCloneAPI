using MediatR;
using Portal.Application.DTOs.Profile;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.VerifyProfileOtp;

public class VerifyProfileOtpCommand : IRequest<ApiResponse<VerifyProfileOtpResponseDto>>
{
    public Guid UserId { get; set; }
    public Guid ProfileId { get; set; }
    public string OtpCode { get; set; } = string.Empty;
}
