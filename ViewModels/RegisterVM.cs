using System.ComponentModel.DataAnnotations;

namespace GiveAID.ViewModels;

public class RegisterVM
{
    [Required] public string FirstName { get; set; } = "";
    [Required] public string LastName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Occupation { get; set; }
    public string? Organization { get; set; }
    [Required] public string Username { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
    [Required, Compare("Password")] public string ConfirmPassword { get; set; } = "";
}
