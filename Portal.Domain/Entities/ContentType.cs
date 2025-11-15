using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class ContentType
    {
        public Guid Id { get; private set; }
        public string NameEn { get; private set; }
        public string NameAr { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private ContentType() { }

        public ContentType(string nameEn, string nameAr)
        {
            Id = Guid.NewGuid();
            NameEn = nameEn;
            NameAr = nameAr;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
