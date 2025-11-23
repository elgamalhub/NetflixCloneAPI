using System;

namespace Portal.Domain.Entities
{
    public class ProfileParentControl
    {
        public Guid Id { get; set; }
        public Guid ProfileId { get; set; }
        public Guid ChosenProfileId { get; set; }
        public int AgeRate { get; set; }
        public string Restriction { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation properties
        public Profile Profile { get; set; }
        public Profile ChosenProfile { get; set; }
    }
}
