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

        

        public int TotalTenContentViews { get; set; }

  

        public int TotalTencontentUserReactions { get; set; }


        public List <LastpaymentsDto> LastTenpayments { get; set; } = new List <LastpaymentsDto>();



        public List<ContentSummaryDTO> TopTenContent { get; set; } = new();


        public List<ContentSummaryDTO> TopTenContentUserReactions { get; set; } = new();



    }
}
