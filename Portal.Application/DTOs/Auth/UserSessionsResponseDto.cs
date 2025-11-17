using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Auth
{
    public class UserSessionsResponseDto
    {
        public List<SessionDto> ActiveSessions { get; set; } = new();
    }
}
