using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Compass.Web.Data;
using Compass.Web.Models;

namespace Compass.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly DbcompassContext _context;

    public TasksController(DbcompassContext context)
    {
        _context = context;
    }

    [HttpPost("toggle-completion")]
    public async Task<IActionResult> ToggleCompletion([FromBody] ToggleCompletionRequest request)
    {
        var task = await _context.LswChecklists.FindAsync(request.TaskId);
        
        if (task == null)
        {
            return NotFound();
        }

        task.LswIsCompleted = request.IsCompleted ? "Yes" : "No";
        
        if (request.IsCompleted)
        {
            task.LswCompletedAt = DateTime.Now;
        }
        else
        {
            task.LswCompletedAt = null;
        }

        await _context.SaveChangesAsync();

        return Ok(new { success = true });
    }

    [HttpPost("mark-incomplete")]
    public async Task<IActionResult> MarkIncomplete([FromBody] MarkIncompleteRequest request)
    {
        var task = await _context.LswChecklists.FindAsync(request.TaskId);
        
        if (task == null)
        {
            return NotFound();
        }

        task.LswIsCompleted = "No";
        task.LswIncReason = request.Reason;
        task.LswComments = request.Comments;
        task.LswCompletedAt = null;

        await _context.SaveChangesAsync();

        return Ok(new { success = true });
    }

    [HttpGet("template/{id}")]
    public async Task<IActionResult> GetTemplate(int id)
    {
        var template = await _context.LswTaskTemplatesDims.FindAsync(id);
        
        if (template == null)
        {
            return NotFound();
        }

        return Ok(template);
    }

    [HttpPost("load-task")]
    public async Task<IActionResult> LoadTask([FromBody] LoadTaskRequest request)
    {
        var template = await _context.LswTaskTemplatesDims.FindAsync(request.TemplateId);
        
        if (template == null)
        {
            return NotFound("Template not found");
        }

        var supervisor = await _context.LswSupervisorDims
            .FirstOrDefaultAsync(s => s.LswSupervisorId == request.SupervisorId);

        var newTask = new LswChecklist
        {
            LswTaskId = template.LswTaskId,
            LswSupervisorId = request.SupervisorId,
            TaskName = template.TaskName,
            TaskDescription = template.LswDescription,
            LswCategory = template.LswCategory,
            LswTaskType = template.LswTaskType,
            LswDate = DateTime.Today,
            LswIsCompleted = "No",
            AssignedTo = supervisor?.LswSupervisorEmail ?? supervisor?.LswSupervisorName ?? "",
            LswPriority = "Normal"
        };

        _context.LswChecklists.Add(newTask);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, taskId = newTask.LswChecklistId });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _context.LswChecklists
            .Include(t => t.LswTask)
            .Include(t => t.LswSupervisor)
            .FirstOrDefaultAsync(t => t.LswChecklistId == id);
        
        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpGet("daily/{supervisorId}")]
    public async Task<IActionResult> GetDailyTasks(int supervisorId, [FromQuery] DateTime? date)
    {
        var targetDate = date ?? DateTime.Today;
        
        var tasks = await _context.LswChecklists
            .Include(t => t.LswTask)
            .Where(t => t.LswSupervisorId == supervisorId 
                && t.LswDate.HasValue 
                && t.LswDate.Value.Date == targetDate.Date)
            .OrderBy(t => t.LswCategory)
            .ThenBy(t => t.TaskName)
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpPost("create-custom")]
    public async Task<IActionResult> CreateCustomTask([FromBody] CreateCustomTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TaskName))
        {
            return BadRequest("Task name is required");
        }

        var supervisor = await _context.LswSupervisorDims
            .FirstOrDefaultAsync(s => s.LswSupervisorId == request.SupervisorId);

        var newTask = new LswChecklist
        {
            LswTaskId = 0, // Custom tasks don't have a template
            LswSupervisorId = request.SupervisorId,
            TaskName = request.TaskName,
            TaskDescription = request.Description,
            LswCategory = request.Category ?? "Custom",
            LswTaskType = "Custom",
            LswDate = DateTime.Today,
            LswIsCompleted = "No",
            AssignedTo = supervisor?.LswSupervisorEmail ?? supervisor?.LswSupervisorName ?? "",
            LswPriority = request.Priority ?? "Normal"
        };

        _context.LswChecklists.Add(newTask);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, taskId = newTask.LswChecklistId });
    }
}

public class ToggleCompletionRequest
{
    public int TaskId { get; set; }
    public bool IsCompleted { get; set; }
}

public class MarkIncompleteRequest
{
    public int TaskId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}

public class LoadTaskRequest
{
    public int TemplateId { get; set; }
    public int SupervisorId { get; set; }
}

public class CreateCustomTaskRequest
{
    public int SupervisorId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Priority { get; set; }
}

