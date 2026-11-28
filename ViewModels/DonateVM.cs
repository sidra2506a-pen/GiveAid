using System.ComponentModel.DataAnnotations;

namespace GiveAID.ViewModels;

public class DonateVM
{
    [Required] public int CauseId { get; set; }
    [Required, Range(100, 10000000)] public decimal Amount { get; set; }
    public string DonationType { get; set; } = "one-time";
    public string? Message { get; set; }
    public bool IsAnonymous { get; set; }

    [Required] public string FirstName { get; set; } = "";
    [Required] public string LastName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string? City { get; set; }

    // Card (validated client-side, not stored)
    [Required] public string CardName { get; set; } = "";
    [Required] public string CardNumber { get; set; } = "";
    [Required] public string CardExpiry { get; set; } = "";
    [Required] public string CardCvv { get; set; } = "";
}
