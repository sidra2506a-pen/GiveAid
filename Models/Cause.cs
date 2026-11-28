namespace GiveAID.Models;

public class Cause
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public decimal GoalAmount { get; set; }
    public decimal RaisedAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int FundedPercent => GoalAmount > 0
        ? (int)Math.Min(100, Math.Round(RaisedAmount / GoalAmount * 100))
        : 0;

    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
