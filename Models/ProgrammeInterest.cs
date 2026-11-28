namespace GiveAID.Models;

public class ProgrammeInterest
{
    public int Id { get; set; }
    public int ProgrammeId { get; set; }
    public Programme Programme { get; set; } = null!;
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
