using Portal.Application.Handlers.AdminHandlar;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.AdminDTO
{
    public class DashboredDTO
    {

        public int TotalUsers { get; set; }
       public int TotalProfiles { get; set; }

        public int TotalAdults { get; set; }
         
        public int TotalslKids { get; set; }

        public List<Domain.Entities.Content> TopTenContent { get; set; } = new List<Domain.Entities.Content>();

        public int TotalTenContentViews { get; set; }

        public List<Domain.Entities.Content> ContentUserReactions { get; set; }= new List<Domain.Entities.Content>();

        public int TotalTencontentUserReactions { get; set; }


        public List <LastpaymentsDto> LastTenpayments { get; set; } = new List <LastpaymentsDto>(); 



    }
}
