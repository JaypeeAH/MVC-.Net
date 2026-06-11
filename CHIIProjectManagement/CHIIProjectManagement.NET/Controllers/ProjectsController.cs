using CHIIProjectManagement.NET.Models;
using CHIIProjectManagement.NET.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CHIIProjectManagement.NET.Controllers
{
    /// <summary>
    /// Controller for managing projects
    /// </summary>
    [Authorize]
    public class ProjectsController : Controller
    {
  private readonly ApplicationDbContext _context;
 private readonly UserManager<ApplicationUser> _userManager;
   private readonly ILogger<ProjectsController> _logger;

public ProjectsController(
   ApplicationDbContext context,
     UserManager<ApplicationUser> userManager,
            ILogger<ProjectsController> logger)
     {
  _context = context;
   _userManager = userManager;
     _logger = logger;
   }

  /// <summary>
        /// List all projects
   /// </summary>
public async Task<IActionResult> Index(string? searchTerm, string? statusFilter)
     {
   var query = _context.Projects.AsQueryable();

   if (!string.IsNullOrWhiteSpace(searchTerm))
            {
     query = query.Where(p => p.Name.Contains(searchTerm) || (p.Description != null && p.Description.Contains(searchTerm)));
            }

     if (!string.IsNullOrWhiteSpace(statusFilter))
  {
     query = query.Where(p => p.Status == statusFilter);
       }

    var projects = await query.OrderByDescending(p => p.CreatedDate).ToListAsync();

    var viewModel = new ProjectListViewModel
   {
     Projects = projects,
         SearchTerm = searchTerm,
    StatusFilter = statusFilter,
  TotalProjects = projects.Count,
     OnTrackProjects = projects.Count(p => p.Status == "On Track"),
  AtRiskProjects = projects.Count(p => p.Status == "At Risk"),
       DelayedProjects = projects.Count(p => p.Status == "Delayed")
      };

    return View(viewModel);
        }

        /// <summary>
     /// Display project details
   /// </summary>
   public async Task<IActionResult> Details(int id)
        {
       var project = await _context.Projects
   .Include(p => p.UserStories)
      .ThenInclude(us => us.AssignedToUser)
    .Include(p => p.Sprints)
  .Include(p => p.Comments)
    .ThenInclude(c => c.User)
      .FirstOrDefaultAsync(p => p.Id == id);

  if (project == null)
  {
     return NotFound();
   }

     // Group user stories by MoSCoW priority
   var userStoriesByPriority = project.UserStories
    .GroupBy(us => us.MoscowPriority)
   .ToDictionary(g => g.Key, g => g.ToList());

var viewModel = new ProjectDetailsViewModel
       {
     Project = project,
      UserStories = project.UserStories.ToList(),
     Sprints = project.Sprints.ToList(),
       Comments = project.Comments.OrderByDescending(c => c.CreatedDate).ToList(),
    UserStoriesByPriority = userStoriesByPriority
   };

     return View(viewModel);
        }

        /// <summary>
  /// Display create project form
        /// </summary>
public IActionResult Create()
        {
  return View();
        }

  /// <summary>
        /// Process create project request
   /// </summary>
        [HttpPost]
[ValidateAntiForgeryToken]
      public async Task<IActionResult> Create(ProjectViewModel model)
    {
       if (!ModelState.IsValid)
     {
     return View(model);
  }

  var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

   var project = new Project
{
        Name = model.Name,
     Description = model.Description,
   StartDate = model.StartDate,
       EndDate = model.EndDate,
    Status = model.Status,
   CreatedDate = DateTime.UtcNow,
        CreatedBy = userId
   };

 _context.Projects.Add(project);
  await _context.SaveChangesAsync();

      _logger.LogInformation($"Project '{project.Name}' created by user {userId}");

          TempData["SuccessMessage"] = "Project created successfully.";
  return RedirectToAction(nameof(Details), new { id = project.Id });
        }

        /// <summary>
        /// Display edit project form
  /// </summary>
   public async Task<IActionResult> Edit(int id)
        {
   var project = await _context.Projects.FindAsync(id);
    if (project == null)
  {
     return NotFound();
       }

         var viewModel = new ProjectViewModel
  {
       Id = project.Id,
    Name = project.Name,
Description = project.Description,
  StartDate = project.StartDate,
       EndDate = project.EndDate,
       Status = project.Status
   };

      return View(viewModel);
 }

    /// <summary>
     /// Process edit project request
  /// </summary>
[HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit(int id, ProjectViewModel model)
   {
     if (id != model.Id)
       {
  return NotFound();
   }

      if (!ModelState.IsValid)
   {
        return View(model);
       }

       var project = await _context.Projects.FindAsync(id);
     if (project == null)
            {
 return NotFound();
            }

    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

     project.Name = model.Name;
       project.Description = model.Description;
   project.StartDate = model.StartDate;
     project.EndDate = model.EndDate;
   project.Status = model.Status;
            project.ModifiedDate = DateTime.UtcNow;
    project.ModifiedBy = userId;

     _context.Update(project);
       await _context.SaveChangesAsync();

       _logger.LogInformation($"Project '{project.Name}' updated by user {userId}");

            TempData["SuccessMessage"] = "Project updated successfully.";
     return RedirectToAction(nameof(Details), new { id = project.Id });
  }

     /// <summary>
  /// Delete project
        /// </summary>
     [HttpPost]
  [ValidateAntiForgeryToken]
   public async Task<IActionResult> Delete(int id)
{
       var project = await _context.Projects.FindAsync(id);
     if (project == null)
 {
      return NotFound();
      }

     var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

  _context.Projects.Remove(project);
 await _context.SaveChangesAsync();

         _logger.LogInformation($"Project '{project.Name}' deleted by user {userId}");

            TempData["SuccessMessage"] = "Project deleted successfully.";
  return RedirectToAction(nameof(Index));
        }

  /// <summary>
        /// Add comment to project
        /// </summary>
[HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> AddComment(int projectId, string content)
        {
   if (string.IsNullOrWhiteSpace(content))
      {
  TempData["ErrorMessage"] = "Comment cannot be empty.";
  return RedirectToAction(nameof(Details), new { id = projectId });
       }

  var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var comment = new Comment
     {
    EntityType = "Project",
   ProjectId = projectId,
     Content = content,
      UserId = userId!,
  CreatedDate = DateTime.UtcNow
            };

     _context.Comments.Add(comment);
await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Comment added successfully.";
return RedirectToAction(nameof(Details), new { id = projectId });
    }
    }
}
