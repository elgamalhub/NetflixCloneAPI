using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Auth
{
    public record SetPasswordResponseDto
    {
        public string Message { get; set; } = string.Empty;
        public string NextStep { get; set; } = string.Empty; // "choose_plan"
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
