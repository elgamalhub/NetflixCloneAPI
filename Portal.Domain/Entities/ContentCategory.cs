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
        public int CategoryId { get; private set; }

        private ContentCategory() { }

        public ContentCategory(Guid contentId, int categoryId)
        {
            Id = Guid.NewGuid();
            ContentId = contentId;
            CategoryId = categoryId;
        }
    }
}
