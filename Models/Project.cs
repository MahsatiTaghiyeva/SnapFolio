using System.ComponentModel.DataAnnotations;

namespace SnapFolio.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ProjectUrl { get; set; }

    public bool IsPublished { get; set; } = true;

    public int DisplayOrder { get; set; }
}