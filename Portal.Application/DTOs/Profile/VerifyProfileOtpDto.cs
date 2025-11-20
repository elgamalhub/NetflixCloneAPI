public class VerifyProfileOtpDto
{
    public Guid ProfileId { get; set; }
    public string OtpCode { get; set; } = string.Empty;
}
