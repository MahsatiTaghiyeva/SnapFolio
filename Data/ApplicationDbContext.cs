using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SnapFolio.Models;

namespace SnapFolio.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>().HasData(
            new Project
            {
                Id = 1,
                Title = "Capturing Moments",
                Category = "Photography",
                ImageUrl = "assets/img/portfolio/portfolio-portrait-1.webp",
                Description = "Photography portfolio project.",
                IsPublished = true,
                DisplayOrder = 1
            },
            new Project
            {
                Id = 2,
                Title = "Woodcraft Design",
                Category = "Design",
                ImageUrl = "assets/img/portfolio/portfolio-2.webp",
                Description = "Creative woodcraft design project.",
                IsPublished = true,
                DisplayOrder = 2
            },
            new Project
            {
                Id = 3,
                Title = "Classic Beauty",
                Category = "Automotive",
                ImageUrl = "assets/img/portfolio/portfolio-portrait-2.webp",
                Description = "Automotive photography project.",
                IsPublished = true,
                DisplayOrder = 3
            },
            new Project
            {
                Id = 4,
                Title = "Natural Growth",
                Category = "Nature",
                ImageUrl = "assets/img/portfolio/portfolio-portrait-4.webp",
                Description = "Nature photography project.",
                IsPublished = true,
                DisplayOrder = 4
            },
            new Project
            {
                Id = 5,
                Title = "Urban Stories",
                Category = "Photography",
                ImageUrl = "assets/img/portfolio/portfolio-5.webp",
                Description = "Urban photography project.",
                IsPublished = true,
                DisplayOrder = 5
            },
            new Project
            {
                Id = 6,
                Title = "Digital Experience",
                Category = "Design",
                ImageUrl = "assets/img/portfolio/portfolio-6.webp",
                Description = "Digital design project.",
                IsPublished = true,
                DisplayOrder = 6
            }
        );
    }
}
