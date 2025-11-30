using System;

namespace Portal.Domain.Entities
{
    public class ContentView
    {
        public Guid Id { get; private set; }
        public Guid ContentId { get; private set; }
        public Guid ProfileId { get; private set; } // Changed from UserId to ProfileId
        public DateTime WatchedAt { get; private set; }
        public int WatchDuration { get; private set; }
        public bool IsCompleted { get; private set; }

        private ContentView() { }

        public ContentView(Guid id, Guid contentId, Guid profileId, int watchDuration, bool isCompleted)
        {
            Id = id;
            ContentId = contentId;
            ProfileId = profileId;
            WatchDuration = watchDuration;
            IsCompleted = isCompleted;
            WatchedAt = DateTime.UtcNow;
        }
        public void Update(int watchDuration, bool isCompleted)
        {
            WatchDuration = watchDuration;
            IsCompleted = isCompleted;
            WatchedAt = DateTime.UtcNow; // Update timestamp
        }
    }
}