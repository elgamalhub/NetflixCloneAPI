using MediatR;
using Portal.Application.DTOs.Account;
using Portal.Shared.DTOs;


public record UpdateMobileNumberCommand(Guid userId,string MobileNumber)
    : IRequest<ApiResponse<UpdateMobileNumberResponseDto>>;