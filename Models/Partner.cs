namespace GiveAID.Models;

public class Partner
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Tier { get; set; } = "Silver"; // Platinum / Gold / Silver
    public string? LogoPath { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
