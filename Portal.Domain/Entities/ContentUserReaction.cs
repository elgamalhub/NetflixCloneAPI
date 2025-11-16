namespace Portal.Domain.Entities
{
    public class ContentUserReaction
    {
        public Guid Id { get; private set; }
        public Guid ContentId { get; private set; }
        public Guid UserId { get; private set; }
        public Guid EmotionId { get; private set; }
        public DateTime ReactedAt { get; private set; }

        private ContentUserReaction() { }

        public ContentUserReaction(Guid id, Guid contentId, Guid userId, Guid emotionId)
        {
            Id = id;
            ContentId = contentId;
            UserId = userId;
            EmotionId = emotionId;
            ReactedAt = DateTime.UtcNow;
        }

        public void UpdateReaction(Guid newEmotionId)
        {
            EmotionId = newEmotionId;
            ReactedAt = DateTime.UtcNow;
        }
    }
}