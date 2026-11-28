namespace GiveAID.Models;

public class Donation
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public int CauseId { get; set; }
    public Cause Cause { get; set; } = null!;
    public decimal Amount { get; set; }
    public string DonationType { get; set; } = "one-time";
    public string? Message { get; set; }
    public bool IsAnonymous { get; set; }
    public string Status { get; set; } = "completed";
    public string ReceiptNumber { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string DonorFirstName { get; set; } = "";
    public string DonorLastName { get; set; } = "";
    public string DonorEmail { get; set; } = "";
    public string? DonorPhone { get; set; }
    public string? DonorCity { get; set; }
}
