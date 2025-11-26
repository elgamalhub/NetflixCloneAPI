using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class UserWithCountDTO
    {
        public List<UserDTO> Users { get; set; } = new List<UserDTO>();

      
        public int TotalCount { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
