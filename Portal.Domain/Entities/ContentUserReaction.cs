namespace Portal.Domain.Entities
{
    public class ContentUserReaction
    {
        public Guid Id { get; private set; }
        public Guid ContentId { get; private set; }
        public Guid ProfileId { get; private set; }
        public Guid EmotionId { get; private set; }
        public DateTime ReactedAt { get; private set; }
        // Navigation properties
        public Content Content { get; set; } = null!;
        public Profile Profile { get; set; } = null!;
        public Emotion Emotion { get; set; } = null!;
        private ContentUserReaction() { }
        public ContentUserReaction(Guid id, Guid contentId, Guid profileId, Guid emotionId)
        {
            Id = id;
            ContentId = contentId;
            ProfileId = profileId;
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