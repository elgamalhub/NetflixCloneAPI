using System;
using MediatR;
using Portal.Shared.DTOs;

namespace Portal.Application.UseCases.Profile.VerifyProfilePin
{
    public class VerifyProfilePinCommand : IRequest<ApiResponse<VerifyProfilePinResponseDto>>
    {
        public Guid ProfileId { get; set; }
        public string PinCode { get; set; } = string.Empty;
    }
}
