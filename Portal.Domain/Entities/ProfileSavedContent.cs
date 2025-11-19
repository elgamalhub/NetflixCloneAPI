using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    /// <summary>
    /// Content saved by a profile (My List feature)
    /// Each profile has one list, items stored here
    /// </summary>
    public class ProfileSavedContent
    {
        public Guid Id { get; private set; }
        public Guid ProfileId { get; private set; }
        public Guid ContentId { get; private set; }
        public int DisplayOrder { get; private set; }
        public DateTime AddedAt { get; private set; }

        // Navigation properties
        public Profile Profile { get; set; } = null!;
        public Content Content { get; set; } = null!;

        private ProfileSavedContent() { }

        public ProfileSavedContent(Guid profileId, Guid contentId, int displayOrder)
        {
            Id = Guid.NewGuid();
            ProfileId = profileId;
            ContentId = contentId;
            DisplayOrder = displayOrder;
            AddedAt = DateTime.UtcNow;
        }

        public void UpdateOrder(int newOrder)
        {
            DisplayOrder = newOrder;
        }
    }
}
