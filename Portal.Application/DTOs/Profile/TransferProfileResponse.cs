
public class TransferProfileResponse
{
    public Guid ProfileId { get; set; }
    public Guid NewOwnerId { get; set; }
    public string? NewOwnerEmail { get; set; }
}