namespace Portal.Application.UseCases.Profile.ParentControl.UpdateParentControl;

public class UpdateParentControlResponseDto
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Guid ChosenProfileId { get; set; }
    public int AgeRate { get; set; }
    public string Restriction { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
