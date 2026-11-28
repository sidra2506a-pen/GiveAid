using GiveAID.Data;
using GiveAID.Models;
using GiveAID.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _email;
    private readonly IWebHostEnvironment _env;

    public AdminController(AppDbContext db, UserManager<ApplicationUser> userManager,
        IEmailService email, IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _email = email;
        _env = env;
    }

    // Dashboard
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalMembers = await _db.Users.CountAsync();
        ViewBag.TotalDonations = await _db.Donations.CountAsync();
        ViewBag.TotalAmount = await _db.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0;
        ViewBag.TotalNGOs = await _db.NGOs.CountAsync();
        ViewBag.TotalCauses = await _db.Causes.CountAsync();
        ViewBag.PendingQueries = await _db.Queries.CountAsync(q => q.Status == "pending");
        ViewBag.RecentDonations = await _db.Donations
            .Include(d => d.Cause)
            .OrderByDescending(d => d.CreatedAt)
            .Take(5)
            .ToListAsync();
        ViewBag.RecentMembers = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .ToListAsync();
        return View();
    }

    // Members
    public async Task<IActionResult> Members()
    {
        var members = await _db.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
        return View(members);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleMember(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user != null)
        {
            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
        }
        return RedirectToAction("Members");
    }

    // Donations
    public async Task<IActionResult> Donations()
    {
        var donations = await _db.Donations
            .Include(d => d.Cause)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
        return View(donations);
    }

    // Causes
    public async Task<IActionResult> Causes()
    {
        var causes = await _db.Causes.OrderBy(c => c.Name).ToListAsync();
        return View(causes);
    }

    [HttpPost]
    public async Task<IActionResult> SaveCause(Cause model)
    {
        if (model.Id == 0)
        {
            model.CreatedAt = DateTime.UtcNow;
            _db.Causes.Add(model);
        }
        else
        {
            var existing = await _db.Causes.FindAsync(model.Id);
            if (existing != null)
            {
                existing.Name = model.Name;
                existing.Description = model.Description;
                existing.Icon = model.Icon;
                existing.GoalAmount = model.GoalAmount;
                existing.IsActive = model.IsActive;
            }
        }
        await _db.SaveChangesAsync();
        return RedirectToAction("Causes");
    }

    // NGOs
    public async Task<IActionResult> NGOs()
    {
        var ngos = await _db.NGOs.OrderByDescending(n => n.RegisteredAt).ToListAsync();
        return View(ngos);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateNGOStatus(int id, string status)
    {
        var ngo = await _db.NGOs.FindAsync(id);
        if (ngo != null)
        {
            ngo.Status = status;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("NGOs");
    }

    // Partners
    public async Task<IActionResult> Partners()
    {
        var partners = await _db.Partners.OrderBy(p => p.Tier).ToListAsync();
        return View(partners);
    }

    [HttpPost]
    public async Task<IActionResult> SavePartner(Partner model, IFormFile? logo)
    {
        if (logo != null && logo.Length > 0)
        {
            var uploads = Path.Combine(_env.WebRootPath, "images", "partners");
            Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid() + Path.GetExtension(logo.FileName);
            using var stream = new FileStream(Path.Combine(uploads, fileName), FileMode.Create);
            await logo.CopyToAsync(stream);
            model.LogoPath = $"/images/partners/{fileName}";
        }

        if (model.Id == 0)
        {
            model.CreatedAt = DateTime.UtcNow;
            _db.Partners.Add(model);
        }
        else
        {
            var existing = await _db.Partners.FindAsync(model.Id);
            if (existing != null)
            {
                existing.Name = model.Name;
                existing.Tier = model.Tier;
                existing.Website = model.Website;
                existing.Description = model.Description;
                existing.IsActive = model.IsActive;
                if (!string.IsNullOrEmpty(model.LogoPath))
                    existing.LogoPath = model.LogoPath;
            }
        }
        await _db.SaveChangesAsync();
        return RedirectToAction("Partners");
    }

    // Gallery
    public async Task<IActionResult> Gallery()
    {
        var images = await _db.GalleryImages.OrderByDescending(g => g.UploadedAt).ToListAsync();
        return View(images);
    }

    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile image, string caption, string category)
    {
        if (image != null && image.Length > 0)
        {
            var uploads = Path.Combine(_env.WebRootPath, "images", "gallery");
            Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);
            using var stream = new FileStream(Path.Combine(uploads, fileName), FileMode.Create);
            await image.CopyToAsync(stream);

            _db.GalleryImages.Add(new GalleryImage
            {
                Caption = caption,
                Category = category,
                ImagePath = $"/images/gallery/{fileName}",
                IsActive = true
            });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Gallery");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteImage(int id)
    {
        var img = await _db.GalleryImages.FindAsync(id);
        if (img != null)
        {
            _db.GalleryImages.Remove(img);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Gallery");
    }

    // Queries
    public async Task<IActionResult> Queries()
    {
        var queries = await _db.Queries.OrderByDescending(q => q.CreatedAt).ToListAsync();
        return View(queries);
    }

    [HttpPost]
    public async Task<IActionResult> ReplyQuery(int id, string reply)
    {
        var query = await _db.Queries.FindAsync(id);
        if (query != null)
        {
            query.AdminReply = reply;
            query.Status = "replied";
            query.RepliedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await _email.SendAsync(query.Email, query.Name,
                $"Re: {query.Subject} — Give-AID Support",
                $"<p>Hi {query.Name},</p><p>{reply}</p><p>— Give-AID Admin Team</p>");
        }
        return RedirectToAction("Queries");
    }

    // Programmes
    public async Task<IActionResult> Programmes()
    {
        var programmes = await _db.Programmes.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return View(programmes);
    }

    [HttpPost]
    public async Task<IActionResult> SaveProgramme(Programme model)
    {
        if (model.Id == 0)
        {
            model.CreatedAt = DateTime.UtcNow;
            _db.Programmes.Add(model);
        }
        else
        {
            var existing = await _db.Programmes.FindAsync(model.Id);
            if (existing != null)
            {
                existing.Name = model.Name;
                existing.Category = model.Category;
                existing.Description = model.Description;
                existing.Location = model.Location;
                existing.DateInfo = model.DateInfo;
                existing.Status = model.Status;
            }
        }
        await _db.SaveChangesAsync();
        return RedirectToAction("Programmes");
    }
}
