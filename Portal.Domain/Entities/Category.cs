using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class Category
    {
        public Guid Id { get; private set; }
        public string NameEn { get; private set; }
        public string NameAr { get; private set; }
        public string? DescriptionEn { get; private set; }
        public string? DescriptionAr { get; private set; }

        public Guid ContentTypeId { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        private Category() { }

        public Category(Guid id, string nameEn, string nameAr , string? descEn = null, string? descAr = null, Guid? contentTypeId = null)
        {
            Id = id;
            NameEn = nameEn;
            NameAr = nameAr;
            DescriptionEn = descEn;
            DescriptionAr = descAr;
            ContentTypeId = contentTypeId ?? Guid.Empty;
            CreatedAt = DateTime.UtcNow;    
            UpdatedAt = DateTime.UtcNow;
        }
        public void Update(string nameEn, string nameAr , string? descEn = null, string? descAr = null)
        {
            NameEn = nameEn;
            NameAr = nameAr;
            DescriptionEn = descEn;
            DescriptionAr = descAr;
            UpdatedAt = DateTime.UtcNow;
        }
    }

}
