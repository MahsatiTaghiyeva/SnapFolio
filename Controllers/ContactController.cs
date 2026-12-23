using Microsoft.AspNetCore.Mvc;
using SnapFolio.Data;
using SnapFolio.Models;

namespace SnapFolio.Controllers;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContactController(ApplicationDbContext context) => _context = context;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(ContactFormModel form)
    {
        if (!string.IsNullOrWhiteSpace(form.Website))
        {
            // Silently accept honeypot submissions without storing them.
            TempData["ContactStatus"] = "Thank you. Your message has been sent.";
            return Redirect(Url.Action("Index", "Home") + "#contact");
        }

        if (!ModelState.IsValid)
        {
            TempData["ContactStatus"] = "Please provide a valid name, email, subject, and message (at least 10 characters).";
            TempData["ContactStatusType"] = "error";
            return Redirect(Url.Action("Index", "Home") + "#contact");
        }

        _context.ContactMessages.Add(new ContactMessage
        {
            Name = form.Name.Trim(),
            Email = form.Email.Trim(),
            Subject = form.Subject.Trim(),
            Message = form.Message.Trim(),
            SubmittedAtUtc = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        TempData["ContactStatus"] = "Thank you. Your message has been sent.";
        TempData["ContactStatusType"] = "success";
        return Redirect(Url.Action("Index", "Home") + "#contact");
    }
}
