using System.ComponentModel.DataAnnotations;

namespace SnapFolio.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(5000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; }
}
