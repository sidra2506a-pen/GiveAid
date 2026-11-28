namespace GiveAID.Models;

public class Programme
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Description { get; set; }
    public string Location { get; set; } = "";
    public string DateInfo { get; set; } = "";
    public string Status { get; set; } = "Active"; // Active / Upcoming / Completed
    public int InterestedCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProgrammeInterest> Interests { get; set; } = new List<ProgrammeInterest>();
}
