using System.ComponentModel.DataAnnotations;

namespace SnapFolio.Models;

public class ContactFormModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(5000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;

    // Simple honeypot for bots; keep this field hidden from people.
    public string? Website { get; set; }
}
