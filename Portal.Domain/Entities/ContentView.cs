using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Domain.Entities
{
    public class ContentView
    {
        public Guid Id { get; private set; }
        public Guid ContentId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime WatchedAt { get; private set; }
        public int WatchDuration { get; private set; }
        public bool IsCompleted { get; private set; }

        private ContentView() { }

        public ContentView(Guid contentId, Guid userId, int watchDuration, bool isCompleted)
        {
            Id = Guid.NewGuid();
            ContentId = contentId;
            UserId = userId;
            WatchDuration = watchDuration;
            IsCompleted = isCompleted;
            WatchedAt = DateTime.UtcNow;
        }
    }
}
