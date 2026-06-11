using CHIIProjectManagement.NET.Models;
using CHIIProjectManagement.NET.Services;
using CHIIProjectManagement.NET.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CHIIProjectManagement.NET.Controllers
{
    [Authorize]
    public class SprintsController : Controller
    {
        private readonly ApplicationDbContext _context;
   private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHolidayService _holidayService;
   private readonly ILogger<SprintsController> _logger;

        public SprintsController(
      ApplicationDbContext context,
       UserManager<ApplicationUser> userManager,
      IHolidayService holidayService,
     ILogger<SprintsController> logger)
        {
   _context = context;
      _userManager = userManager;
   _holidayService = holidayService;
    _logger = logger;
        }

      // GET: Sprints
        public async Task<IActionResult> Index(int? projectId, string? status)
        {
var query = _context.Sprints
       .Include(s => s.Project)
      .Include(s => s.UserStories)
  .AsQueryable();

   if (projectId.HasValue)
   {
      query = query.Where(s => s.ProjectId == projectId.Value);
         }

       if (!string.IsNullOrEmpty(status))
      {
    query = query.Where(s => s.Status == status);
 }

var sprints = await query.OrderByDescending(s => s.StartDate).ToListAsync();

            ViewBag.Projects = await _context.Projects.ToListAsync();
      ViewBag.SelectedProjectId = projectId;
          ViewBag.SelectedStatus = status;

     return View(sprints);
 }

 // GET: Sprints/Create
        public async Task<IActionResult> Create(int? projectId)
        {
     ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", projectId);

      var model = new SprintViewModel
 {
       ProjectId = projectId ?? 0,
     Status = "Planning",
   StartDate = DateTime.Today.AddDays(1),
         EndDate = DateTime.Today.AddDays(14)
 };

        return View(model);
        }

   // POST: Sprints/Create
        [HttpPost]
     [ValidateAntiForgeryToken]
     public async Task<IActionResult> Create(SprintViewModel model)
   {
       if (ModelState.IsValid)
  {
   var currentUser = await _userManager.GetUserAsync(User);
  var country = currentUser?.LocationPreference ?? "Philippines";

      // Calculate working days
        var workingDays = await _holidayService.CalculateWorkingDays(
    model.StartDate,
      model.EndDate,
     country
);

    var sprint = new Sprint
    {
  Name = model.Name,
    Description = model.Description,
    ProjectId = model.ProjectId,
    StartDate = model.StartDate,
   EndDate = model.EndDate,
      Goal = model.Goal,
        Status = model.Status,
   WorkingDays = workingDays,
   CalendarDays = (model.EndDate - model.StartDate).Days + 1
    };

       _context.Sprints.Add(sprint);
  await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = $"Sprint created successfully! Working days: {workingDays}";
   
      // Redirect back to project details page
   return RedirectToAction("Details", "Projects", new { id = model.ProjectId });
      }

     ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", model.ProjectId);
      return View(model);
 }

   // GET: Sprints/Edit/5
      public async Task<IActionResult> Edit(int id)
  {
      var sprint = await _context.Sprints.FindAsync(id);
 if (sprint == null)
       {
     return NotFound();
     }

        var model = new SprintViewModel
    {
       Id = sprint.Id,
        Name = sprint.Name,
   Description = sprint.Description,
ProjectId = sprint.ProjectId,
StartDate = sprint.StartDate,
       EndDate = sprint.EndDate,
     Goal = sprint.Goal,
 Status = sprint.Status
       };

      ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", model.ProjectId);
     return View(model);
  }

      // POST: Sprints/Edit/5
  [HttpPost]
  [ValidateAntiForgeryToken]
      public async Task<IActionResult> Edit(int id, SprintViewModel model)
      {
if (id != model.Id)
          {
      return NotFound();
   }

       if (ModelState.IsValid)
    {
var currentUser = await _userManager.GetUserAsync(User);
   var country = currentUser?.LocationPreference ?? "Philippines";
      var sprint = await _context.Sprints.FindAsync(id);

       if (sprint == null)
    {
 return NotFound();
  }

     // Recalculate working days if dates changed
var workingDays = await _holidayService.CalculateWorkingDays(
    model.StartDate,
       model.EndDate,
  country
   );

sprint.Name = model.Name;
      sprint.Description = model.Description;
 sprint.StartDate = model.StartDate;
  sprint.EndDate = model.EndDate;
       sprint.Goal = model.Goal;
  sprint.Status = model.Status;
 sprint.WorkingDays = workingDays;
     sprint.CalendarDays = (model.EndDate - model.StartDate).Days + 1;

    _context.Update(sprint);
      await _context.SaveChangesAsync();

    TempData["SuccessMessage"] = "Sprint updated successfully!";
   
      // Redirect back to project details page
    return RedirectToAction("Details", "Projects", new { id = sprint.ProjectId });
  }

     ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", model.ProjectId);
         return View(model);
   }

    // POST: Sprints/Delete/5
     [HttpPost]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
     {
    var sprint = await _context.Sprints.Include(s => s.UserStories).FirstOrDefaultAsync(s => s.Id == id);
    if (sprint == null)
      {
return NotFound();
       }

    var projectId = sprint.ProjectId;

       // Remove sprint reference from user stories
   foreach (var userStory in sprint.UserStories)
 {
     userStory.SprintId = null;
       }

       _context.Sprints.Remove(sprint);
await _context.SaveChangesAsync();

   TempData["SuccessMessage"] = "Sprint deleted successfully!";
    
      // Redirect back to project details page
       return RedirectToAction("Details", "Projects", new { id = projectId });
  }

        // GET: Sprints/Details/5
    public async Task<IActionResult> Details(int id)
        {
 var sprint = await _context.Sprints
     .Include(s => s.Project)
 .Include(s => s.UserStories)
     .ThenInclude(u => u.AssignedToUser)
         .FirstOrDefaultAsync(s => s.Id == id);

    if (sprint == null)
       {
    return NotFound();
       }

// Calculate sprint metrics
          var totalStoryPoints = sprint.UserStories.Sum(u => u.StoryPoints ?? 0);
       var completedStoryPoints = sprint.UserStories
 .Where(u => u.Status == "Done")
     .Sum(u => u.StoryPoints ?? 0);

       sprint.TotalStoryPoints = totalStoryPoints;
       sprint.CompletedStoryPoints = completedStoryPoints;

      await _context.SaveChangesAsync();

     return View(sprint);
        }

 // POST: Sprints/StartSprint/5
 [HttpPost]
  [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartSprint(int id)
        {
 var sprint = await _context.Sprints.FindAsync(id);
 if (sprint == null)
       {
     return NotFound();
   }

    sprint.Status = "Active";
  await _context.SaveChangesAsync();

   TempData["SuccessMessage"] = "Sprint started successfully!";
return RedirectToAction(nameof(Details), new { id });
     }

        // POST: Sprints/CompleteSprint/5
     [HttpPost]
  [ValidateAntiForgeryToken]
   public async Task<IActionResult> CompleteSprint(int id)
   {
    var sprint = await _context.Sprints.FindAsync(id);
            if (sprint == null)
     {
     return NotFound();
      }

     sprint.Status = "Completed";
       await _context.SaveChangesAsync();

       TempData["SuccessMessage"] = "Sprint completed successfully!";
    return RedirectToAction(nameof(Details), new { id });
        }
    }
}
