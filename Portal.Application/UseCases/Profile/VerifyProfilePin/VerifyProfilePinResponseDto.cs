using System;

namespace Portal.Application.UseCases.Profile.VerifyProfilePin
{
    public class VerifyProfilePinResponseDto
    {
        public bool IsAuthenticated { get; set; }
        public string? Message { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public Guid? ProfileId { get; set; }
        public string? ProfileName { get; set; }
        public string? ProfileType { get; set; }
    }
}
