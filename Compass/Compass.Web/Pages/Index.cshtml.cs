using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Compass.Web.Data;
using Compass.Web.Models;

namespace Compass.Web.Pages;

public class IndexModel : PageModel
{
    private readonly DbcompassContext _context;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(DbcompassContext context, ILogger<IndexModel> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Today's tasks grouped by category
    public Dictionary<string, List<LswChecklist>> TasksByCategory { get; set; } = new();
    public List<LswTaskTemplatesDim> TaskTemplates { get; set; } = new();

    // Statistics
    public int TotalCount { get; set; }
    public int CompletedCount { get; set; }
    public double CompletionPercentage { get; set; }

    // Category statistics
    public Dictionary<string, TaskCategoryStats> CategoryStats { get; set; } = new();

    public async Task OnGetAsync()
    {
        // TODO: Replace with actual logged-in supervisor ID
        int currentSupervisorId = 1;
        var today = DateTime.Today;

        _logger.LogInformation($"Loading tasks for supervisor {currentSupervisorId} on {today:yyyy-MM-dd}");

        // Get today's tasks for the supervisor
        var existingTasks = await _context.LswChecklists
            .Include(c => c.LswSupervisor)
            .Include(c => c.LswTask)
            .Where(c => c.LswSupervisorId == currentSupervisorId 
                && c.LswDate.HasValue 
                && c.LswDate.Value.Date == today)
            .ToListAsync();

        _logger.LogInformation($"Found {existingTasks.Count} existing tasks for today");

        // If no tasks exist for today, automatically load from templates
        if (!existingTasks.Any())
        {
            _logger.LogInformation("No tasks found for today. Auto-loading from templates...");
            await LoadDailyTasksFromTemplates(currentSupervisorId);
            
            // Reload tasks after creating them
            existingTasks = await _context.LswChecklists
                .Include(c => c.LswSupervisor)
                .Include(c => c.LswTask)
                .Where(c => c.LswSupervisorId == currentSupervisorId 
                    && c.LswDate.HasValue 
                    && c.LswDate.Value.Date == today)
                .ToListAsync();
            
            _logger.LogInformation($"After auto-loading, found {existingTasks.Count} tasks");
        }

        // Group tasks by category
        TasksByCategory = existingTasks
            .Where(t => !string.IsNullOrEmpty(t.LswCategory))
            .GroupBy(t => t.LswCategory!)
            .OrderBy(g => GetCategoryOrder(g.Key))
            .ToDictionary(g => g.Key, g => g.OrderBy(t => t.TaskName).ToList());

        _logger.LogInformation($"Grouped into {TasksByCategory.Count} categories");

        // Calculate overall statistics
        TotalCount = existingTasks.Count;
        CompletedCount = existingTasks.Count(t => t.LswIsCompleted == "Yes" || t.LswIsCompleted == "True");
        CompletionPercentage = TotalCount > 0 ? (double)CompletedCount / TotalCount * 100 : 0;

        // Calculate category statistics
        foreach (var category in TasksByCategory.Keys)
        {
            var categoryTasks = TasksByCategory[category];
            CategoryStats[category] = new TaskCategoryStats
            {
                Total = categoryTasks.Count,
                Completed = categoryTasks.Count(t => t.LswIsCompleted == "Yes" || t.LswIsCompleted == "True"),
                Percentage = categoryTasks.Count > 0 
                    ? (double)categoryTasks.Count(t => t.LswIsCompleted == "Yes" || t.LswIsCompleted == "True") / categoryTasks.Count * 100 
                    : 0
            };
        }

        // Get all templates for the load task modal (including Loadable tasks)
        TaskTemplates = await _context.LswTaskTemplatesDims
            .Where(t => t.LswTaskType == "Loadable" || t.LswTaskType == "Daily")
            .OrderBy(t => t.LswTaskType) // Daily first, then Loadable
            .ThenBy(t => t.LswCategory)
            .ThenBy(t => t.TaskName)
            .ToListAsync();
    }

    private async Task LoadDailyTasksFromTemplates(int supervisorId)
    {
        var today = DateTime.Today;
        
        // Get only task templates marked as "Daily"
        var templates = await _context.LswTaskTemplatesDims
            .Where(t => t.LswTaskType == "Daily")
            .ToListAsync();
        
        // Get supervisor info
        var supervisor = await _context.LswSupervisorDims
            .FirstOrDefaultAsync(s => s.LswSupervisorId == supervisorId);

        if (supervisor == null)
        {
            _logger.LogWarning($"Supervisor with ID {supervisorId} not found. Cannot auto-load tasks.");
            return;
        }

        // Create checklist items from templates
        foreach (var template in templates)
        {
            var checklist = new LswChecklist
            {
                LswTaskId = template.LswTaskId,
                TaskName = template.TaskName,
                TaskDescription = template.LswDescription,
                LswCategory = template.LswCategory,
                LswTaskType = template.LswTaskType,
                LswDate = today,
                LswIsCompleted = "No",
                LswSupervisorId = supervisorId,
                LswPriority = "Normal",
                AssignedTo = supervisor.LswSupervisorEmail ?? supervisor.LswSupervisorName
            };

            _context.LswChecklists.Add(checklist);
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Auto-loaded {templates.Count} tasks from templates for {today:yyyy-MM-dd}");
    }

    private int GetCategoryOrder(string category)
    {
        return category switch
        {
            "Attendance" => 1,
            "Business Performance" => 2,
            "People Performance" => 3,
            "Operations" => 4,
            "Administrative" => 5,
            _ => 99
        };
    }
}

public class TaskCategoryStats
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public double Percentage { get; set; }
}


