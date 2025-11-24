namespace Portal.Application.UseCases.Profile.ParentControl.GetParentControl;

public class GetParentControlResponseDto
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Guid ChosenProfileId { get; set; }
    public int AgeRate { get; set; }
    public string Restriction { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
