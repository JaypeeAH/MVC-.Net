using CHIIProjectManagement.NET.Models;
using CHIIProjectManagement.NET.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CHIIProjectManagement.NET.Controllers
{
    [Authorize]
  public class UserStoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
      private readonly ILogger<UserStoriesController> _logger;

        public UserStoriesController(
ApplicationDbContext context,
     UserManager<ApplicationUser> userManager,
 ILogger<UserStoriesController> logger)
        {
   _context = context;
        _userManager = userManager;
         _logger = logger;
        }

        // GET: UserStories
      public async Task<IActionResult> Index(int? projectId, string? status, string? priority)
  {
            // If no projectId is provided, redirect to Projects Index
     if (!projectId.HasValue)
   {
       TempData["InfoMessage"] = "Please select a project to view user stories.";
         return RedirectToAction("Index", "Projects");
   }

       var query = _context.UserStories
   .Include(u => u.Project)
  .Include(u => u.AssignedToUser)
    .Include(u => u.Sprint)
      .AsQueryable();

        if (projectId.HasValue)
    {
    query = query.Where(u => u.ProjectId == projectId.Value);
 }

            if (!string.IsNullOrEmpty(status))
       {
       query = query.Where(u => u.Status == status);
       }

        if (!string.IsNullOrEmpty(priority))
    {
       query = query.Where(u => u.MoscowPriority == priority);
            }

    var userStories = await query.OrderBy(u => u.PriorityLevel).ToListAsync();

          ViewBag.Projects = await _context.Projects.ToListAsync();
 ViewBag.SelectedProjectId = projectId;
   ViewBag.SelectedStatus = status;
     ViewBag.SelectedPriority = priority;

   return View(userStories);
        }

        // GET: UserStories/Create
        public async Task<IActionResult> Create(int? projectId)
        {
            ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", projectId);
 ViewBag.Users = new SelectList(await _userManager.Users.Where(u => u.IsActive).ToListAsync(), "Id", "FullName");
  ViewBag.Sprints = new SelectList(await _context.Sprints.Where(s => s.Status == "Active").ToListAsync(), "Id", "Name");

      var model = new UserStoryViewModel
       {
ProjectId = projectId ?? 0,
     Status = "To Do",
       PriorityLevel = 3,
        MoscowPriority = "Must Have"
   };

    return View(model);
        }

        // POST: UserStories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
   public async Task<IActionResult> Create(UserStoryViewModel model)
     {
       if (ModelState.IsValid)
  {
     var currentUser = await _userManager.GetUserAsync(User);
      
       var userStory = new UserStory
        {
    Title = model.Title,
    Description = model.Description,
        MoscowPriority = model.MoscowPriority,
      StoryPoints = model.StoryPoints,
            PriorityLevel = model.PriorityLevel,
       Status = model.Status,
          ProjectId = model.ProjectId,
     AssignedToUserId = model.AssignedToUserId,
SprintId = model.SprintId,
   StartDate = model.StartDate,
          EndDate = model.EndDate,
         CreatedDate = DateTime.UtcNow,
    CreatedBy = currentUser?.Id
    };

  _context.UserStories.Add(userStory);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "User story created successfully!";
      
    // Redirect back to project details instead of user stories index
      return RedirectToAction("Details", "Projects", new { id = model.ProjectId });
      }

      ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", model.ProjectId);
            ViewBag.Users = new SelectList(await _userManager.Users.Where(u => u.IsActive).ToListAsync(), "Id", "FullName", model.AssignedToUserId);
 ViewBag.Sprints = new SelectList(await _context.Sprints.ToListAsync(), "Id", "Name", model.SprintId);

  return View(model);
        }

        // GET: UserStories/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
       var userStory = await _context.UserStories.FindAsync(id);
        if (userStory == null)
 {
        return NotFound();
          }

     var model = new UserStoryViewModel
{
                Id = userStory.Id,
    Title = userStory.Title,
        Description = userStory.Description,
    MoscowPriority = userStory.MoscowPriority,
                StoryPoints = userStory.StoryPoints,
   PriorityLevel = userStory.PriorityLevel,
    Status = userStory.Status,
        ProjectId = userStory.ProjectId,
 AssignedToUserId = userStory.AssignedToUserId,
     SprintId = userStory.SprintId,
StartDate = userStory.StartDate,
         EndDate = userStory.EndDate
  };

   ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", model.ProjectId);
            ViewBag.Users = new SelectList(await _userManager.Users.Where(u => u.IsActive).ToListAsync(), "Id", "FullName", model.AssignedToUserId);
            ViewBag.Sprints = new SelectList(await _context.Sprints.ToListAsync(), "Id", "Name", model.SprintId);

            return View(model);
        }

   // POST: UserStories/Edit/5
     [HttpPost]
  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserStoryViewModel model)
        {
     if (id != model.Id)
{
        return NotFound();
      }

            if (ModelState.IsValid)
     {
       var currentUser = await _userManager.GetUserAsync(User);
  var userStory = await _context.UserStories.FindAsync(id);

          if (userStory == null)
              {
            return NotFound();
   }

 userStory.Title = model.Title;
         userStory.Description = model.Description;
       userStory.MoscowPriority = model.MoscowPriority;
        userStory.StoryPoints = model.StoryPoints;
   userStory.PriorityLevel = model.PriorityLevel;
      userStory.Status = model.Status;
  userStory.AssignedToUserId = model.AssignedToUserId;
      userStory.SprintId = model.SprintId;
     userStory.StartDate = model.StartDate;
        userStory.EndDate = model.EndDate;
   userStory.ModifiedDate = DateTime.UtcNow;
    userStory.ModifiedBy = currentUser?.Id;

          _context.Update(userStory);
 await _context.SaveChangesAsync();

         TempData["SuccessMessage"] = "User story updated successfully!";
     
       // Redirect back to project details
  return RedirectToAction("Details", "Projects", new { id = userStory.ProjectId });
            }

     ViewBag.Projects = new SelectList(await _context.Projects.ToListAsync(), "Id", "Name", model.ProjectId);
   ViewBag.Users = new SelectList(await _userManager.Users.Where(u => u.IsActive).ToListAsync(), "Id", "FullName", model.AssignedToUserId);
            ViewBag.Sprints = new SelectList(await _context.Sprints.ToListAsync(), "Id", "Name", model.SprintId);

 return View(model);
        }

        // POST: UserStories/Delete/5
 [HttpPost]
      [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
    {
   var userStory = await _context.UserStories.FindAsync(id);
      if (userStory == null)
            {
    return NotFound();
       }

      var projectId = userStory.ProjectId;

   _context.UserStories.Remove(userStory);
  await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "User story deleted successfully!";
      // Redirect to Project Details instead of UserStories Index
            return RedirectToAction("Details", "Projects", new { id = projectId });
 }
        // POST: UserStories/UpdateStatus
        [HttpPost]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusRequest request)
    {
        var userStory = await _context.UserStories.FindAsync(request.Id);
   if (userStory == null)
       {
      return Json(new { success = false, message = "User story not found" });
   }

   var currentUser = await _userManager.GetUserAsync(User);
  userStory.Status = request.Status;
  userStory.ModifiedDate = DateTime.UtcNow;
  userStory.ModifiedBy = currentUser?.Id;

            if (request.Status == "In Progress" && !userStory.ActualStartDate.HasValue)
   {
   userStory.ActualStartDate = DateTime.UtcNow;
        }
   else if (request.Status == "Done" && !userStory.ActualEndDate.HasValue)
 {
       userStory.ActualEndDate = DateTime.UtcNow;
      }

  await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Status updated successfully" });
        }
        
        // Request model for UpdateStatus
        public class UpdateStatusRequest
 {
          public int Id { get; set; }
            public string Status { get; set; } = string.Empty;
    }

        // GET: UserStories/Details/5
        public async Task<IActionResult> Details(int id)
        {
var userStory = await _context.UserStories
 .Include(u => u.Project)
     .Include(u => u.AssignedToUser)
     .Include(u => u.Sprint)
   .Include(u => u.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(u => u.Id == id);

   if (userStory == null)
  {
           return NotFound();
       }

      var viewModel = new UserStoryDetailsViewModel
            {
     UserStory = userStory,
  Comments = userStory.Comments.OrderByDescending(c => c.CreatedDate).ToList(),
     Project = userStory.Project,
     AssignedUser = userStory.AssignedToUser,
    Sprint = userStory.Sprint
 };

   return View(viewModel);
        }

     // POST: UserStories/AddComment
  [HttpPost]
  [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int userStoryId, string content)
   {
     if (string.IsNullOrWhiteSpace(content))
     {
    TempData["ErrorMessage"] = "Comment cannot be empty";
 return RedirectToAction(nameof(Details), new { id = userStoryId });
 }

 var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
 var comment = new Comment
   {
        Content = content,
   UserStoryId = userStoryId,
        EntityType = "UserStory",
UserId = userId!,
   CreatedDate = DateTime.UtcNow
  };

      _context.Comments.Add(comment);
       await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Comment added successfully!";
   return RedirectToAction(nameof(Details), new { id = userStoryId });
 }
    }
}
