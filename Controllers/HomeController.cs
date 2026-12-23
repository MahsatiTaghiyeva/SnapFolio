using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnapFolio.Data;

namespace SnapFolio.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var projects = await _context.Projects
            .Where(p => p.IsPublished)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync();

        return View(projects);
    }
}