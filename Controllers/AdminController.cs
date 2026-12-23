using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnapFolio.Data;
using SnapFolio.Models;

namespace SnapFolio.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var projects = await _context.Projects
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Id)
            .ToListAsync();
        return View(projects);
    }

    public async Task<IActionResult> Messages()
    {
        var messages = await _context.ContactMessages
            .OrderByDescending(message => message.SubmittedAtUtc)
            .ToListAsync();
        return View(messages);
    }

    [HttpGet]
    public IActionResult Create() => View(new Project());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        if (!ModelState.IsValid) return View(project);

        project.DisplayOrder = (await _context.Projects
            .Select(p => (int?)p.DisplayOrder).MaxAsync() ?? 0) + 1;
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Project created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        return project == null ? NotFound() : View(project);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project input)
    {
        if (id != input.Id) return BadRequest();
        if (!ModelState.IsValid) return View(input);

        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();

        project.Title = input.Title;
        project.Category = input.Category;
        project.ImageUrl = input.ImageUrl;
        project.Description = input.Description;
        project.ProjectUrl = input.ProjectUrl;
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Project updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublished(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();
        project.IsPublished = !project.IsPublished;
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = project.IsPublished ? "Project published." : "Project unpublished.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Move(int id, string direction)
    {
        if (direction is not ("up" or "down")) return BadRequest();

        var ordered = await _context.Projects
            .OrderBy(p => p.DisplayOrder).ThenBy(p => p.Id).ToListAsync();
        var index = ordered.FindIndex(p => p.Id == id);
        if (index < 0) return NotFound();
        var otherIndex = direction == "up" ? index - 1 : index + 1;
        if (otherIndex >= 0 && otherIndex < ordered.Count)
        {
            (ordered[index].DisplayOrder, ordered[otherIndex].DisplayOrder) =
                (ordered[otherIndex].DisplayOrder, ordered[index].DisplayOrder);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return NotFound();
        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        TempData["StatusMessage"] = "Project deleted.";
        return RedirectToAction(nameof(Index));
    }
}
