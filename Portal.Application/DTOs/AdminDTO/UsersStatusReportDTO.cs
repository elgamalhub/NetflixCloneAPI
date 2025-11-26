using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class UsersStatusReportDTO
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

}
