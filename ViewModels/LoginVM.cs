using System.ComponentModel.DataAnnotations;

namespace GiveAID.ViewModels;

public class LoginVM
{
    [Required] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? Role { get; set; } = "User";
}
