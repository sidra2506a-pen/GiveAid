using GiveAID.Data;
using GiveAID.Models;
using GiveAID.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers;

public class UserController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _db;

    public UserController(UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
    }

    // GET: Register
    public IActionResult Register() => View();

    // POST: Register
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new ApplicationUser
        {
            FirstName = vm.FirstName,
            LastName = vm.LastName,
            Email = vm.Email,
            UserName = vm.Username,
            Phone = vm.Phone,
            DateOfBirth = vm.DateOfBirth,
            Address = vm.Address,
            City = vm.City,
            Occupation = vm.Occupation,
            Organization = vm.Organization
        };

        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError("", e.Description);
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, "User");
        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Dashboard");
    }

    // GET: Login
    public IActionResult Login() => View();

    // POST: Login
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByEmailAsync(vm.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(vm);
        }

        var result = await _signInManager.PasswordSignInAsync(user, vm.Password, vm.RememberMe, false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(vm);
        }

        // Redirect admin to admin panel
        if (await _userManager.IsInRoleAsync(user, "Admin"))
            return RedirectToAction("Index", "Admin");

        return RedirectToAction("Dashboard");
    }

    // Logout
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // GET: Dashboard
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        var donations = await _db.Donations
            .Include(d => d.Cause)
            .Where(d => d.UserId == user.Id)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        var interests = await _db.ProgrammeInterests
            .Include(pi => pi.Programme)
            .Where(pi => pi.UserId == user.Id)
            .ToListAsync();

        var queries = await _db.Queries
            .Where(q => q.UserId == user.Id)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        ViewBag.User = user;
        ViewBag.Donations = donations;
        ViewBag.TotalDonated = donations.Sum(d => d.Amount);
        ViewBag.Interests = interests;
        ViewBag.Queries = queries;
        ViewBag.Causes = await _db.Causes.Where(c => c.IsActive).ToListAsync();
        ViewBag.Programmes = await _db.Programmes.ToListAsync();

        return View();
    }

    // POST: Update Profile
    [Authorize(Roles = "User"), HttpPost]
    public async Task<IActionResult> UpdateProfile(string firstName, string lastName, string? phone, string? city, string? occupation, string? organization)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        user.FirstName = firstName;
        user.LastName = lastName;
        user.Phone = phone;
        user.City = city;
        user.Occupation = occupation;
        user.Organization = organization;

        await _userManager.UpdateAsync(user);
        TempData["ProfileSuccess"] = "Profile updated successfully!";
        return RedirectToAction("Dashboard");
    }

    // POST: Register Programme Interest
    [Authorize(Roles = "User"), HttpPost]
    public async Task<IActionResult> RegisterInterest(int programmeId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false });

        var already = await _db.ProgrammeInterests
            .AnyAsync(pi => pi.ProgrammeId == programmeId && pi.UserId == user.Id);

        if (!already)
        {
            _db.ProgrammeInterests.Add(new ProgrammeInterest
            {
                ProgrammeId = programmeId,
                UserId = user.Id
            });
            var prog = await _db.Programmes.FindAsync(programmeId);
            if (prog != null) prog.InterestedCount++;
            await _db.SaveChangesAsync();
        }

        return Json(new { success = true });
    }
}
