namespace GiveAID.Models;

public class NGO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ContactPerson { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public string? FocusArea { get; set; }
    public string Status { get; set; } = "active";
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
