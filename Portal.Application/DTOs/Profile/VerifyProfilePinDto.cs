using System;

namespace Portal.Application.DTOs.Profile
{
    public class VerifyProfilePinDto
    {
        public Guid ProfileId { get; set; }
        public string PinCode { get; set; } = string.Empty;
    }
}
