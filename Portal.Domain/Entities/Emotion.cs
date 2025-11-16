using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class Emotion
    {
        public Guid Id { get; private set; }
        public string NameEn { get; private set; }
        public string NameAr { get; private set; }
        public string Icon { get; private set; } // Emoji or icon path
        public int DisplayOrder { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Emotion() { }

        public Emotion(Guid id, string nameEn, string nameAr, string icon, int displayOrder)
        {
            Id = id;
            NameEn = nameEn;
            NameAr = nameAr;
            Icon = icon;
            DisplayOrder = displayOrder;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
