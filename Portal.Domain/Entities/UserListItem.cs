using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class UserListItem
    {
        public Guid Id { get; private set; }
        public Guid UserListId { get; private set; }
        public Guid ContentId { get; private set; }
        public int DisplayOrder { get; private set; }
        public string? Notes { get; private set; }
        public DateTime AddedAt { get; private set; }

        private UserListItem() { }

        public UserListItem(Guid id, Guid userListId, Guid contentId, int displayOrder, string? notes = null)
        {
            Id = id;
            UserListId = userListId;
            ContentId = contentId;
            DisplayOrder = displayOrder;
            Notes = notes;
            AddedAt = DateTime.UtcNow;
        }

        public void UpdateOrder(int newOrder)
        {
            DisplayOrder = newOrder;
        }

        public void UpdateNotes(string? notes)
        {
            Notes = notes;
        }
    }
}
