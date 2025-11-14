using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;

namespace Portal.Application.Commands.Auth
{
    public class RegisterUserCommand : IRequest<ApiResponse<RegisterResponseDto>>
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
    }
}
