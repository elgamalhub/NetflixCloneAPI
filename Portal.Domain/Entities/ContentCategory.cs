using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class ContentCategory
    {
        public Guid Id { get; private set; }
        public Guid ContentId { get; private set; }
        public Guid CategoryId { get; private set; }

        private ContentCategory() { }

        public ContentCategory(Guid id, Guid contentId, Guid categoryId)
        {
            Id = id;
            ContentId = contentId;
            CategoryId = categoryId;
        }
    }
}
