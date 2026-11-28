using Microsoft.AspNetCore.Identity;

namespace GiveAID.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Occupation { get; set; }
    public string? Organization { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public string FullName => $"{FirstName} {LastName}";
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<Query> Queries { get; set; } = new List<Query>();
    public ICollection<ProgrammeInterest> ProgrammeInterests { get; set; } = new List<ProgrammeInterest>();
}
