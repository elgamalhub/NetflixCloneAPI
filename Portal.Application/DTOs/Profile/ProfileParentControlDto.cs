using System;

namespace Portal.Application.DTOs.Profile
{
    public class ProfileParentControlDto
    {
        public Guid ProfileId { get; set; }
        public Guid ChosenProfileId { get; set; }
        public int AgeRate { get; set; }
        public string Restriction { get; set; }
    }
}
