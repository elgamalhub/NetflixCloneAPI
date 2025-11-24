using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.Handlers.AdminHandlar
{
    public class LastpaymentsDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = "EGP";
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
