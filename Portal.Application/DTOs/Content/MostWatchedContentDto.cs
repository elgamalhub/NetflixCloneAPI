using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Application.DTOs.Content
{
    public class TrendingContentDto
    {
        public Guid ContentId { get; set; }
        public string TitleEn { get; set; } = "";
        public string TitleAr { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public DateTime ReleaseDate { get; set; }
        public string DescriptionEn { get; set; } = "";
        public string DescriptionAr { get; set; } = "";
        public string TypeEn { get; set; } = "";
        public string TypeAr { get; set; } = "";
        public int AgeRating { get; set; }
        public List<string> CategoriesEn { get; set; } = new();
        public List<string> CategoriesAr { get; set; } = new();
    }

}
