using System.Text.Json;
using ExcelerateSOP.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers;

public class TasksController : Controller
{
    private const string SessionKey = "CompletedTaskIds";

    // Master list — the source of truth for task definitions.
    private static readonly List<TaskItem> MasterTasks =
    [
        new TaskItem { Id = "task-001", Title = "Complete annual InfoSec awareness training",       DueDate = "Today",      IsCompleted = false },
        new TaskItem { Id = "task-002", Title = "Review updated Incident Response SOP v3.2",        DueDate = "Today",      IsCompleted = false },
        new TaskItem { Id = "task-003", Title = "Submit equipment refresh request form",            DueDate = "This week",  IsCompleted = false },
        new TaskItem { Id = "task-004", Title = "Renew VPN certificate before expiry",              DueDate = "This week",  IsCompleted = false },
        new TaskItem { Id = "task-005", Title = "Attend Cloud Engineering quarterly sync",          DueDate = "This week",  IsCompleted = false },
        new TaskItem { Id = "task-006", Title = "Update on-call rotation schedule",                 DueDate = "Next week",  IsCompleted = false },
        new TaskItem { Id = "task-007", Title = "Review and sign off updated Acceptable Use Policy",DueDate = "Next week",  IsCompleted = false },
        new TaskItem { Id = "task-008", Title = "Complete AZ-900 Azure Fundamentals module 4",      DueDate = "Next week",  IsCompleted = false },
        new TaskItem { Id = "task-009", Title = "Submit timesheet for current period",              DueDate = "Later",      IsCompleted = false },
        new TaskItem { Id = "task-010", Title = "Review new employee onboarding checklist",         DueDate = "Later",      IsCompleted = false }
    ];

    public IActionResult Index()
    {
        ViewData["Title"] = "My Tasks";
        var tasks = BuildTaskList();
        return View(tasks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleComplete(string id)
    {
        var completed = GetCompletedIds();

        if (completed.Contains(id))
            completed.Remove(id);
        else
            completed.Add(id);

        SaveCompletedIds(completed);
        return RedirectToAction(nameof(Index));
    }

    // ?? Helpers ????????????????????????????????????????????????????

    private List<TaskItem> BuildTaskList()
    {
        var completed = GetCompletedIds();
        return MasterTasks
            .Select(t => new TaskItem
            {
                Id          = t.Id,
                Title       = t.Title,
                DueDate     = t.DueDate,
                IsCompleted = completed.Contains(t.Id)
            })
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => DueDateOrder(t.DueDate))
            .ToList();
    }

    private HashSet<string> GetCompletedIds()
    {
        var raw = HttpContext.Session.GetString(SessionKey);
        return string.IsNullOrEmpty(raw)
            ? []
            : JsonSerializer.Deserialize<HashSet<string>>(raw) ?? [];
    }

    private void SaveCompletedIds(HashSet<string> ids) =>
        HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(ids));

    private static int DueDateOrder(string due) => due switch
    {
        "Today"     => 0,
        "This week" => 1,
        "Next week" => 2,
        _           => 3
    };
}
