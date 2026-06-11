using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Compass.Web.Data;
using Compass.Web.Models;

namespace Compass.Web.Pages;

public class DashboardModel : PageModel
{
    private readonly DbcompassContext _context;

    public DashboardModel(DbcompassContext context)
    {
        _context = context;
    }

    // Filter Parameters
    [BindProperty(SupportsGet = true)]
    public int? SelectedSupervisorId { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public DateTime? StartDate { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public DateTime? EndDate { get; set; }
    
    public List<LswSupervisorDim> AllSupervisors { get; set; } = new();

    // Overall Statistics (All Time)
    public int TotalTasksAllTime { get; set; }
    public int CompletedTasksAllTime { get; set; }
    public double OverallCompletionRate { get; set; }
    public int ActiveSupervisors { get; set; }
    public int IncompleteTasksCount { get; set; }
    
    
    // Today's Statistics
    public int TotalTasksToday { get; set; }
    public int CompletedTasksToday { get; set; }
    public double TodayCompletionRate { get; set; }
    
    // This Week Statistics
    public int TotalTasksThisWeek { get; set; }
    public int CompletedTasksThisWeek { get; set; }
    public double WeekCompletionRate { get; set; }
    
    // This Month Statistics
    public int TotalTasksThisMonth { get; set; }
    public int CompletedTasksThisMonth { get; set; }
    public double MonthCompletionRate { get; set; }
    
    public Dictionary<string, CategoryStats> CategoryBreakdown { get; set; } = new();
    public List<SupervisorPerformance> SupervisorStats { get; set; } = new();
    public List<DailyTrend> Last30DaysTrends { get; set; } = new();
    
    // Non-Completion Analysis
    public List<IncompleteTaskDetail> IncompleteTasksList { get; set; } = new();
    public Dictionary<string, int> NonCompletionReasons { get; set; } = new();
    public List<SupervisorIncompleteStats> SupervisorIncompleteBreakdown { get; set; } = new();

    public async Task OnGetAsync()
    {
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        // Set default date range if not provided
        if (!StartDate.HasValue)
            StartDate = today.AddDays(-30);
        if (!EndDate.HasValue)
            EndDate = today;

        // Get all supervisors for filter dropdown
        AllSupervisors = await _context.LswSupervisorDims
            .Where(s => s.LswIsActive == "Yes")
            .OrderBy(s => s.LswSupervisorName)
            .ToListAsync();

        // Build query with filters
        var query = _context.LswChecklists
            .Include(c => c.LswSupervisor)
            .Include(c => c.LswTask)
            .Where(c => c.LswDate.HasValue);

        // Apply supervisor filter
        if (SelectedSupervisorId.HasValue)
        {
            query = query.Where(c => c.LswSupervisorId == SelectedSupervisorId.Value);
        }

        // Apply date range filter
        query = query.Where(c => c.LswDate!.Value.Date >= StartDate!.Value.Date 
            && c.LswDate!.Value.Date <= EndDate!.Value.Date);

        var filteredTasks = await query.ToListAsync();
        
        // Also get all-time data (unfiltered) for overall stats
        var allTasks = await _context.LswChecklists
            .Include(c => c.LswSupervisor)
            .Where(c => c.LswDate.HasValue)
            .ToListAsync();

        // Overall stats (All Time - Unfiltered)
        TotalTasksAllTime = allTasks.Count;
        CompletedTasksAllTime = allTasks.Count(t => t.LswIsCompleted == "Yes");
        OverallCompletionRate = TotalTasksAllTime > 0 ? (double)CompletedTasksAllTime / TotalTasksAllTime * 100 : 0;
        IncompleteTasksCount = allTasks.Count(t => t.LswIsCompleted != "Yes");

        // Today's stats (filtered)
        var todaysTasks = filteredTasks.Where(t => t.LswDate!.Value.Date == today).ToList();
        TotalTasksToday = todaysTasks.Count;
        CompletedTasksToday = todaysTasks.Count(t => t.LswIsCompleted == "Yes");
        TodayCompletionRate = TotalTasksToday > 0 ? (double)CompletedTasksToday / TotalTasksToday * 100 : 0;

        // This week stats (filtered)
        var weekTasks = filteredTasks.Where(t => t.LswDate!.Value.Date >= startOfWeek).ToList();
        TotalTasksThisWeek = weekTasks.Count;
        CompletedTasksThisWeek = weekTasks.Count(t => t.LswIsCompleted == "Yes");
        WeekCompletionRate = TotalTasksThisWeek > 0 ? (double)CompletedTasksThisWeek / TotalTasksThisWeek * 100 : 0;

        // This month stats (filtered)
        var monthTasks = filteredTasks.Where(t => t.LswDate!.Value.Date >= startOfMonth).ToList();
        TotalTasksThisMonth = monthTasks.Count;
        CompletedTasksThisMonth = monthTasks.Count(t => t.LswIsCompleted == "Yes");
        MonthCompletionRate = TotalTasksThisMonth > 0 ? (double)CompletedTasksThisMonth / TotalTasksThisMonth * 100 : 0;

        // Active supervisors
        ActiveSupervisors = AllSupervisors.Count;

        // Category breakdown (Filtered)
        CategoryBreakdown = filteredTasks
            .Where(t => !string.IsNullOrEmpty(t.LswCategory))
            .GroupBy(t => t.LswCategory!)
            .ToDictionary(
                g => g.Key,
                g => new CategoryStats
                {
                    Total = g.Count(),
                    Completed = g.Count(t => t.LswIsCompleted == "Yes"),
                    Incomplete = g.Count(t => t.LswIsCompleted != "Yes"),
                    Percentage = g.Count() > 0 ? (double)g.Count(t => t.LswIsCompleted == "Yes") / g.Count() * 100 : 0
                }
            );

        // Supervisor performance (Filtered)
        SupervisorStats = filteredTasks
            .GroupBy(c => new { c.LswSupervisorId, c.LswSupervisor!.LswSupervisorName })
            .Select(g => new SupervisorPerformance
            {
                SupervisorId = g.Key.LswSupervisorId,
                SupervisorName = g.Key.LswSupervisorName ?? "Unknown",
                TotalTasks = g.Count(),
                CompletedTasks = g.Count(t => t.LswIsCompleted == "Yes"),
                IncompleteTasks = g.Count(t => t.LswIsCompleted != "Yes"),
                CompletionPercentage = g.Count() > 0 ? (double)g.Count(t => t.LswIsCompleted == "Yes") / g.Count() * 100 : 0
            })
            .OrderByDescending(s => s.IncompleteTasks)
            .ThenByDescending(s => s.CompletionPercentage)
            .ToList();

        // Trends (Filtered date range)
        var dateRange = (EndDate.Value - StartDate.Value).Days + 1;
        Last30DaysTrends = Enumerable.Range(0, Math.Min(dateRange, 30))
            .Select(i => {
                var date = EndDate.Value.AddDays(-29 + i);
                var dayTasks = filteredTasks.Where(t => t.LswDate!.Value.Date == date).ToList();
                return new DailyTrend
                {
                    Date = date,
                    Total = dayTasks.Count,
                    Completed = dayTasks.Count(t => t.LswIsCompleted == "Yes"),
                    CompletionRate = dayTasks.Count > 0 ? (double)dayTasks.Count(t => t.LswIsCompleted == "Yes") / dayTasks.Count * 100 : 0
                };
            })
            .ToList();

        // Non-Completion Reasons Analysis (Filtered)
        var incompleteTasks = filteredTasks.Where(t => t.LswIsCompleted != "Yes").ToList();
        
        NonCompletionReasons = incompleteTasks
            .Where(t => !string.IsNullOrEmpty(t.LswIncReason))
            .GroupBy(t => t.LswIncReason!)
            .ToDictionary(g => g.Key, g => g.Count())
            .OrderByDescending(kvp => kvp.Value)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        // Incomplete Task Details (Filtered)
        IncompleteTasksList = incompleteTasks
            .OrderByDescending(t => t.LswDate)
            .Take(50)
            .Select(t => new IncompleteTaskDetail
            {
                TaskId = t.LswChecklistId,
                TaskName = t.TaskName ?? "Unnamed Task",
                TaskDescription = t.TaskDescription,
                Category = t.LswCategory ?? "Uncategorized",
                SupervisorName = t.LswSupervisor?.LswSupervisorName ?? "Unknown",
                SupervisorId = t.LswSupervisorId,
                Date = t.LswDate ?? DateTime.MinValue,
                Reason = t.LswIncReason ?? "No reason provided",
                Priority = t.LswPriority ?? "Normal",
                Comments = t.LswComments
            })
            .ToList();

        // Supervisor Incomplete Breakdown (Filtered)
        SupervisorIncompleteBreakdown = incompleteTasks
            .GroupBy(t => new { t.LswSupervisorId, t.LswSupervisor!.LswSupervisorName })
            .Select(g => new SupervisorIncompleteStats
            {
                SupervisorId = g.Key.LswSupervisorId,
                SupervisorName = g.Key.LswSupervisorName ?? "Unknown",
                IncompleteCount = g.Count(),
                ReasonBreakdown = g
                    .Where(t => !string.IsNullOrEmpty(t.LswIncReason))
                    .GroupBy(t => t.LswIncReason!)
                    .ToDictionary(r => r.Key, r => r.Count()),
                CategoryBreakdown = g
                    .Where(t => !string.IsNullOrEmpty(t.LswCategory))
                    .GroupBy(t => t.LswCategory!)
                    .ToDictionary(c => c.Key, c => c.Count())
            })
            .OrderByDescending(s => s.IncompleteCount)
            .ToList();
    }
}


public class CategoryStats
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Incomplete { get; set; }
    public double Percentage { get; set; }
}

public class SupervisorPerformance
{
    public int SupervisorId { get; set; }
    public string SupervisorName { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int IncompleteTasks { get; set; }
    public double CompletionPercentage { get; set; }
}

public class DailyTrend
{
    public DateTime Date { get; set; }
    public int Total { get; set; }
    public int Completed { get; set; }
    public double CompletionRate { get; set; }
}

public class IncompleteTaskDetail
{
    public int TaskId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public string? TaskDescription { get; set; }
    public string Category { get; set; } = string.Empty;
    public string SupervisorName { get; set; } = string.Empty;
    public int SupervisorId { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? Comments { get; set; }
}

public class SupervisorIncompleteStats
{
    public int SupervisorId { get; set; }
    public string SupervisorName { get; set; } = string.Empty;
    public int IncompleteCount { get; set; }
    public Dictionary<string, int> ReasonBreakdown { get; set; } = new();
    public Dictionary<string, int> CategoryBreakdown { get; set; } = new();
}


