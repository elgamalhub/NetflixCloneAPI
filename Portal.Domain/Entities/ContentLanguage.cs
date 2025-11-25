using System;

namespace Portal.Domain.Entities
{
    public class ContentLanguage
    {
        public Guid Id { get; private set; }

        public Guid ContentId { get; private set; }
        public Content Content { get; private set; } = null!;

        public Guid LanguageId { get; private set; }
        public Language Language { get; private set; } = null!;

        /// <summary>
        /// Original / Dubbed / Subtitled
        /// </summary>
        public string Type { get; private set; } = string.Empty;

        private ContentLanguage() { } // For EF Core

        public ContentLanguage(Guid contentId, Guid languageId, string type)
        {
            Id = Guid.NewGuid();
            ContentId = contentId;
            LanguageId = languageId;
            Type = type;
        }

        public void UpdateType(string type)
        {
            Type = type;
        }
    }
}
