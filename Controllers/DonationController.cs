using GiveAID.Data;
using GiveAID.Models;
using GiveAID.Services;
using GiveAID.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Controllers;

[Authorize(Roles = "User")]
public class DonationController : Controller
{
    private readonly AppDbContext _db;
    private readonly IEmailService _email;
    private readonly UserManager<ApplicationUser> _userManager;

    public DonationController(AppDbContext db, IEmailService email, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _email = email;
        _userManager = userManager;
    }

    public async Task<IActionResult> Donate(string? cause)
    {
        ViewBag.Causes = await _db.Causes.Where(c => c.IsActive).ToListAsync();
        ViewBag.SelectedCause = cause;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Donate(DonateVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Causes = await _db.Causes.Where(c => c.IsActive).ToListAsync();
            return View(vm);
        }

        var cause = await _db.Causes.FindAsync(vm.CauseId);
        if (cause == null)
        {
            ModelState.AddModelError("", "Invalid cause selected.");
            ViewBag.Causes = await _db.Causes.Where(c => c.IsActive).ToListAsync();
            return View(vm);
        }

        string? userId = null;
        if (User.Identity!.IsAuthenticated)
        {
            var user = await _userManager.GetUserAsync(User);
            userId = user?.Id;
        }

        var receipt = $"DON-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000, 9999)}";

        var donation = new Donation
        {
            UserId = userId,
            CauseId = vm.CauseId,
            Amount = vm.Amount,
            DonationType = vm.DonationType,
            Message = vm.Message,
            IsAnonymous = vm.IsAnonymous,
            ReceiptNumber = receipt,
            DonorFirstName = vm.FirstName,
            DonorLastName = vm.LastName,
            DonorEmail = vm.Email,
            DonorPhone = vm.Phone,
            DonorCity = vm.City
        };

        _db.Donations.Add(donation);

        // Update raised amount on cause
        cause.RaisedAmount += vm.Amount;

        await _db.SaveChangesAsync();

        // Send receipt email
        await _email.SendAsync(vm.Email, $"{vm.FirstName} {vm.LastName}",
            $"Donation Receipt — {receipt}",
            $@"<div style='font-family:sans-serif;max-width:560px;margin:auto;'>
                <h2 style='color:#09152A;'>Thank you for your donation! 🎉</h2>
                <p>Dear {vm.FirstName},</p>
                <p>Your donation has been received successfully.</p>
                <table style='width:100%;border-collapse:collapse;margin:20px 0;'>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><strong>Receipt #</strong></td><td style='padding:8px;border:1px solid #ddd;'>{receipt}</td></tr>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><strong>Cause</strong></td><td style='padding:8px;border:1px solid #ddd;'>{cause.Name}</td></tr>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><strong>Amount</strong></td><td style='padding:8px;border:1px solid #ddd;'>PKR {vm.Amount:N0}</td></tr>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><strong>Type</strong></td><td style='padding:8px;border:1px solid #ddd;'>{vm.DonationType}</td></tr>
                  <tr><td style='padding:8px;border:1px solid #ddd;'><strong>Date</strong></td><td style='padding:8px;border:1px solid #ddd;'>{DateTime.Now:dd MMM yyyy}</td></tr>
                </table>
                <p>May Allah bless you for your generosity. — Give-AID Team</p>
               </div>");

        TempData["DonationReceipt"] = receipt;
        TempData["DonationCause"] = cause.Name;
        TempData["DonationAmount"] = vm.Amount.ToString("N0");
        TempData["DonorName"] = $"{vm.FirstName} {vm.LastName}";
        return RedirectToAction("ThankYou");
    }

    public IActionResult ThankYou()
    {
        if (TempData["DonationReceipt"] == null)
            return RedirectToAction("Donate");
        return View();
    }
}
