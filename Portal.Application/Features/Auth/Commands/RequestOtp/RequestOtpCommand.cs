using MediatR;
using Portal.Shared.DTOs;

public record RequestOtpCommand(string Email) : IRequest<ApiResponse<string>>;
