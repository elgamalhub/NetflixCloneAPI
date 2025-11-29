using System;

namespace Portal.Shared.DTOs
{
    /// <summary>
    /// DTO for ContentView responses
    /// </summary>
    public class ContentViewDto
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid ProfileId { get; set; }
        public DateTime WatchedAt { get; set; }
        public int WatchDuration { get; set; }
        public bool IsCompleted { get; set; }
    }
}