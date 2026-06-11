using CHIIProjectManagement.NET.Models;
using CHIIProjectManagement.NET.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CHIIProjectManagement.NET.Controllers
{
 /// <summary>
    /// Controller for dashboard and main overview
    /// </summary>
    [Authorize]
    public class DashboardController : Controller
    {
   private readonly ApplicationDbContext _context;
  private readonly IHolidayService _holidayService;
  private readonly ILogger<DashboardController> _logger;

     public DashboardController(
    ApplicationDbContext context,
  IHolidayService holidayService,
            ILogger<DashboardController> logger)
        {
 _context = context;
   _holidayService = holidayService;
            _logger = logger;
        }

     /// <summary>
  /// Display main dashboard
        /// </summary>
  public async Task<IActionResult> Index()
{
         // Get project statistics
   var totalProjects = await _context.Projects.CountAsync();
     var onTrackProjects = await _context.Projects.CountAsync(p => p.Status == "On Track");
            var atRiskProjects = await _context.Projects.CountAsync(p => p.Status == "At Risk");
  var delayedProjects = await _context.Projects.CountAsync(p => p.Status == "Delayed");

  // Get recent projects
      var recentProjects = await _context.Projects
    .OrderByDescending(p => p.CreatedDate)
   .Take(5)
     .ToListAsync();

    // Get active sprints
        var activeSprints = await _context.Sprints
    .Include(s => s.Project)
  .Where(s => s.Status == "Active")
         .OrderBy(s => s.EndDate)
   .ToListAsync();

       // Get upcoming holidays
     var upcomingHolidays = await _holidayService.GetUpcomingHolidays(5);

    // Get user story statistics
      var totalUserStories = await _context.UserStories.CountAsync();
var todoStories = await _context.UserStories.CountAsync(us => us.Status == "To Do");
   var inProgressStories = await _context.UserStories.CountAsync(us => us.Status == "In Progress");
   var doneStories = await _context.UserStories.CountAsync(us => us.Status == "Done");

       ViewBag.TotalProjects = totalProjects;
    ViewBag.OnTrackProjects = onTrackProjects;
     ViewBag.AtRiskProjects = atRiskProjects;
   ViewBag.DelayedProjects = delayedProjects;
   ViewBag.RecentProjects = recentProjects;
   ViewBag.ActiveSprints = activeSprints;
       ViewBag.UpcomingHolidays = upcomingHolidays;
ViewBag.TotalUserStories = totalUserStories;
     ViewBag.TodoStories = todoStories;
       ViewBag.InProgressStories = inProgressStories;
 ViewBag.DoneStories = doneStories;

            return View();
        }
    }
}
