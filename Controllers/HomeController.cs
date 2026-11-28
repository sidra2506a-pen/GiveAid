using GiveAID.Data;
using GiveAID.Models;
using GiveAID.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly IEmailService _email;

    public HomeController(AppDbContext db, IEmailService email)
    {
        _db = db;
        _email = email;
    }

    public async Task<IActionResult> Index()
    {
        var causes = await _db.Causes.Where(c => c.IsActive).ToListAsync();
        ViewBag.Causes = causes;
        ViewBag.TotalDonations = await _db.Donations.CountAsync();
        ViewBag.TotalMembers = await _db.Users.CountAsync();
        ViewBag.TotalNGOs = await _db.NGOs.CountAsync();
        ViewBag.Partners = await _db.Partners.Where(p => p.IsActive).Take(6).ToListAsync();
        ViewBag.Programmes = await _db.Programmes.Take(3).ToListAsync();
        return View();
    }

    public async Task<IActionResult> About() => View();

    public async Task<IActionResult> Gallery()
    {
        var images = await _db.GalleryImages.Where(g => g.IsActive).ToListAsync();
        return View(images);
    }

    public async Task<IActionResult> Partners()
    {
        var partners = await _db.Partners.Where(p => p.IsActive).OrderBy(p => p.Tier).ToListAsync();
        return View(partners);
    }

    public async Task<IActionResult> Programmes()
    {
        var programmes = await _db.Programmes.ToListAsync();
        return View(programmes);
    }

    public IActionResult HelpCentre() => View();

    public IActionResult Contact() => View();

    [HttpPost]
    public async Task<IActionResult> Contact(string name, string email, string subject, string message)
    {
        var query = new Query
        {
            Name = name,
            Email = email,
            Subject = subject,
            Message = message,
            UserId = User.Identity!.IsAuthenticated
                ? _db.Users.FirstOrDefault(u => u.Email == email)?.Id
                : null
        };
        _db.Queries.Add(query);
        await _db.SaveChangesAsync();

        // Email confirmation to sender
        await _email.SendAsync(email, name, "We received your message — Give-AID",
            $"<p>Hi {name},</p><p>Thank you for contacting Give-AID. We received your message about <strong>{subject}</strong> and will reply within 2 business days.</p><p>— Give-AID Team</p>");

        TempData["ContactSuccess"] = "Your message was sent successfully!";
        return RedirectToAction("Contact");
    }

    [HttpPost]
    public async Task<IActionResult> InviteFriend(string friendEmail)
    {
        if (string.IsNullOrWhiteSpace(friendEmail))
            return Json(new { success = false, message = "Invalid email." });

        await _email.SendAsync(friendEmail, "Friend", "You've been invited to Give-AID 🌍",
            "<p>Your friend invites you to join <strong>Give-AID</strong> — a platform connecting NGOs and donors to fund causes that matter.</p>" +
            "<p><a href='https://giveaid.org/register'>Register Now and Start Donating →</a></p>");

        return Json(new { success = true, message = $"Invitation sent to {friendEmail}!" });
    }
}
