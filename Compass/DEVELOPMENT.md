# Compass Development Guide

## ??? Architecture Overview

This application follows the **Razor Pages** pattern with a clean separation of concerns:

### Project Structure
```
UI Layer (Razor Pages) ? ? API Layer (Controllers) ? ? Data Layer (EF Core) ? ? Database (SQL Server)
```

## ?? Key Design Patterns

### 1. Page Model Pattern
Each Razor Page has a corresponding `.cshtml.cs` file containing the page model:

```csharp
public class IndexModel : PageModel
{
    private readonly DbcompassContext _context;
    
    public IndexModel(DbcompassContext context)
    {
        _context = context;
    }
    
    public async Task OnGetAsync()
    {
        // Load data
    }
}
```

### 2. API Controllers for AJAX
API endpoints use `[ApiController]` for AJAX operations:

```csharp
[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    // API methods here
}
```

### 3. Repository Pattern (Future Enhancement)
Consider implementing for complex data operations:

```csharp
public interface ITaskRepository
{
    Task<List<LswChecklist>> GetDailyTasksAsync(int supervisorId, DateTime date);
    Task<bool> ToggleCompletionAsync(int taskId, bool isCompleted);
}
```

## ?? Coding Standards

### C# Conventions
- Use `async/await` for all database operations
- Prefer LINQ method syntax over query syntax
- Use `var` for local variables when type is obvious
- Add XML comments for public methods

### CSS Conventions
- Use CSS variables for colors (defined in `colors.css`)
- Follow BEM naming for complex components
- Keep selectors specific but not overly nested
- Use meaningful class names (`.task-card`, not `.tc`)

### JavaScript Conventions
- Use modern ES6+ features
- Prefer `const` and `let` over `var`
- Use async/await for promises
- Add JSDoc comments for complex functions

## ?? Adding New Features

### Adding a New Page

1. **Create Page Model** (`Pages/MyPage.cshtml.cs`):
```csharp
public class MyPageModel : PageModel
{
    public async Task OnGetAsync()
    {
        // Your logic
    }
}
```

2. **Create View** (`Pages/MyPage.cshtml`):
```html
@page
@model MyPageModel
@{
    ViewData["Title"] = "My Page";
}

<h1>My Page Content</h1>
```

3. **Add to Sidebar** (`Pages/Shared/_Layout.cshtml`):
```html
<li class="menu-item">
    <a href="/MyPage" class="menu-link">
        <span class="menu-icon">??</span>
        <span class="menu-text">My Page</span>
    </a>
</li>
```

### Adding a New API Endpoint

1. **Add method to controller**:
```csharp
[HttpPost("my-endpoint")]
public async Task<IActionResult> MyEndpoint([FromBody] MyRequest request)
{
    // Your logic
    return Ok(new { success = true });
}
```

2. **Call from JavaScript**:
```javascript
async function callMyEndpoint() {
    const response = await fetch('/api/tasks/my-endpoint', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ data: 'value' })
    });
    
    if (response.ok) {
        const result = await response.json();
        // Handle result
    }
}
```

### Adding a New Animation

1. **Define keyframes** (in relevant CSS file):
```css
@keyframes my-animation {
    0% {
        transform: scale(1);
        opacity: 1;
    }
    50% {
        transform: scale(1.1);
        opacity: 0.8;
    }
    100% {
        transform: scale(1);
        opacity: 1;
    }
}
```

2. **Apply to element**:
```css
.my-element:hover {
    animation: my-animation 300ms ease-in-out;
}
```

## ?? Common Tasks

### Querying Data with EF Core

**Basic Query:**
```csharp
var tasks = await _context.LswChecklists
    .Where(t => t.LswSupervisorId == supervisorId)
    .ToListAsync();
```

**With Includes (Eager Loading):**
```csharp
var tasks = await _context.LswChecklists
    .Include(t => t.LswTask)
    .Include(t => t.LswSupervisor)
    .Where(t => t.LswSupervisorId == supervisorId)
    .ToListAsync();
```

**Aggregations:**
```csharp
var stats = await _context.LswChecklists
    .GroupBy(t => t.LswCategory)
    .Select(g => new {
        Category = g.Key,
        Count = g.Count(),
        Completed = g.Count(t => t.LswIsCompleted == "Yes")
    })
    .ToListAsync();
```

### Updating Data

```csharp
var task = await _context.LswChecklists.FindAsync(taskId);
if (task != null)
{
    task.LswIsCompleted = "Yes";
    task.LswCompletedAt = DateTime.Now;
    await _context.SaveChangesAsync();
}
```

### Creating New Records

```csharp
var newTask = new LswChecklist
{
    LswTaskId = templateId,
    LswSupervisorId = supervisorId,
    TaskName = "My Task",
    LswDate = DateTime.Today,
    LswIsCompleted = "No"
};

_context.LswChecklists.Add(newTask);
await _context.SaveChangesAsync();
```

## ?? Debugging Tips

### Common Issues

**1. Task not updating:**
- Check browser console for JavaScript errors
- Verify API endpoint is being called
- Check network tab for response status
- Ensure `SaveChangesAsync()` is called

**2. Animation not working:**
- Check CSS syntax (missing semicolons, etc.)
- Verify element has required class
- Check browser compatibility (use vendor prefixes if needed)
- Inspect element to see computed styles

**3. Page not loading data:**
- Check `OnGetAsync()` is called
- Verify database connection
- Check for null reference exceptions
- Use debugger breakpoints

### Debugging Tools

**Visual Studio:**
- Set breakpoints in C# code (F9)
- Use Immediate Window to inspect variables
- Check Output window for build errors

**Browser DevTools:**
- Console: JavaScript errors and logs
- Network: API call inspection
- Elements: CSS debugging
- Performance: Animation performance

## ?? Performance Optimization

### Database Queries
- Use `.AsNoTracking()` for read-only queries
- Avoid N+1 queries with `.Include()`
- Use pagination for large datasets
- Add indexes on frequently queried columns

### Frontend
- Minimize DOM manipulations
- Use CSS transforms for animations (GPU-accelerated)
- Debounce expensive operations (search, scroll events)
- Lazy load images and non-critical assets

### Caching
Consider implementing caching for:
- Task templates (rarely change)
- Supervisor list (relatively static)
- Dashboard metrics (cache for 1-5 minutes)

```csharp
// Memory cache example
services.AddMemoryCache();

// In your page model
_cache.GetOrCreateAsync("key", async entry => {
    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
    return await LoadDataAsync();
});
```

## ?? Adding Dependencies

### NuGet Packages
```bash
dotnet add package PackageName
```

### JavaScript Libraries
Add to `_Layout.cshtml` before closing `</body>`:
```html
<script src="https://cdn.jsdelivr.net/npm/library@version"></script>
```

## ?? Security Considerations

### Future Authentication
When implementing auth:
- Use ASP.NET Core Identity
- Implement role-based authorization
- Secure API endpoints with `[Authorize]`
- Add anti-forgery tokens to forms

### Current Security
- SQL injection protected by EF Core parameterization
- XSS protected by Razor encoding
- HTTPS enforced in production
- Sensitive data in connection string (use User Secrets in dev)

## ?? Useful Resources

- [ASP.NET Core Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Chart.js Documentation](https://www.chartjs.org/docs/)
- [CSS Animations](https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_Animations)

## ?? Git Workflow

### Branch Naming
- `feature/task-name` for new features
- `bugfix/issue-description` for bug fixes
- `hotfix/critical-issue` for production fixes

### Commit Messages
```
feat: Add task completion animation
fix: Resolve dashboard loading issue
refactor: Simplify task filtering logic
docs: Update README with setup instructions
```

---

Happy coding! ??
