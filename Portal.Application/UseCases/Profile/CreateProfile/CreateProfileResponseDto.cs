public class CreateProfileResponseDto
{
    public Guid ProfileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid ProfileTypeId { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsLocked { get; set; }
    public string? Email { get; set; }
}
