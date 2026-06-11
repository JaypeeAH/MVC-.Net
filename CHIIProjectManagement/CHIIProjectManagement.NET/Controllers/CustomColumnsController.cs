using CHIIProjectManagement.NET.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace CHIIProjectManagement.NET.Controllers
{
    /// <summary>
    /// Controller for managing custom columns (Admin only)
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class CustomColumnsController : Controller
    {
        private readonly ApplicationDbContext _context;
 private readonly ILogger<CustomColumnsController> _logger;

  public CustomColumnsController(
     ApplicationDbContext context,
         ILogger<CustomColumnsController> logger)
 {
        _context = context;
      _logger = logger;
        }

        // GET: CustomColumns
        public async Task<IActionResult> Index(string? entityType)
        {
         var query = _context.CustomColumns.AsQueryable();

          if (!string.IsNullOrEmpty(entityType))
          {
      query = query.Where(c => c.EntityType == entityType);
          }

var columns = await query.OrderBy(c => c.EntityType).ThenBy(c => c.DisplayOrder).ToListAsync();

            ViewBag.EntityTypes = new List<string> { "Project", "UserStory" };
            ViewBag.SelectedEntityType = entityType;

            return View(columns);
        }

    // GET: CustomColumns/Create
   public IActionResult Create(string? entityType)
        {
      var model = new CustomColumn
        {
              EntityType = entityType ?? "Project",
        IsActive = true,
         DisplayOrder = _context.CustomColumns
              .Where(c => c.EntityType == (entityType ?? "Project"))
            .Count() + 1
            };

            ViewBag.EntityTypes = new List<string> { "Project", "UserStory" };
        ViewBag.DataTypes = new List<string> { "Text", "Number", "Date", "Dropdown", "Boolean" };

            return View(model);
      }

        // POST: CustomColumns/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomColumn model, string? dropdownOptionsText)
    {
          if (ModelState.IsValid)
            {
         // Handle dropdown options
             if (model.DataType == "Dropdown" && !string.IsNullOrEmpty(dropdownOptionsText))
                {
 var options = dropdownOptionsText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
     .Select(o => o.Trim())
       .Where(o => !string.IsNullOrEmpty(o))
 .ToList();
           model.DropdownOptions = JsonSerializer.Serialize(options);
  }

    model.CreatedDate = DateTime.UtcNow;
                model.CreatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.CustomColumns.Add(model);
      await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Custom column '{model.Name}' created successfully!";
     return RedirectToAction(nameof(Index), new { entityType = model.EntityType });
            }

     ViewBag.EntityTypes = new List<string> { "Project", "UserStory" };
            ViewBag.DataTypes = new List<string> { "Text", "Number", "Date", "Dropdown", "Boolean" };
     return View(model);
        }

        // GET: CustomColumns/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
     var column = await _context.CustomColumns.FindAsync(id);
        if (column == null)
      {
    return NotFound();
        }

      ViewBag.EntityTypes = new List<string> { "Project", "UserStory" };
            ViewBag.DataTypes = new List<string> { "Text", "Number", "Date", "Dropdown", "Boolean" };

          // Convert dropdown options back to text
        if (column.DataType == "Dropdown" && !string.IsNullOrEmpty(column.DropdownOptions))
  {
      try
        {
     var options = JsonSerializer.Deserialize<List<string>>(column.DropdownOptions);
        ViewBag.DropdownOptionsText = string.Join("\n", options ?? new List<string>());
      }
         catch
     {
         ViewBag.DropdownOptionsText = string.Empty;
         }
 }

  return View(column);
        }

        // POST: CustomColumns/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomColumn model, string? dropdownOptionsText)
        {
      if (id != model.Id)
   {
    return NotFound();
      }

   if (ModelState.IsValid)
   {
       var column = await _context.CustomColumns.FindAsync(id);
    if (column == null)
    {
         return NotFound();
             }

      // Handle dropdown options
      if (model.DataType == "Dropdown" && !string.IsNullOrEmpty(dropdownOptionsText))
       {
        var options = dropdownOptionsText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
     .Select(o => o.Trim())
             .Where(o => !string.IsNullOrEmpty(o))
      .ToList();
      model.DropdownOptions = JsonSerializer.Serialize(options);
        }
   else if (model.DataType != "Dropdown")
      {
       model.DropdownOptions = null;
   }

          column.Name = model.Name;
       column.EntityType = model.EntityType;
         column.DataType = model.DataType;
                column.IsRequired = model.IsRequired;
      column.DisplayOrder = model.DisplayOrder;
           column.DropdownOptions = model.DropdownOptions;
     column.DefaultValue = model.DefaultValue;
       column.IsActive = model.IsActive;
      column.ModifiedDate = DateTime.UtcNow;
    column.ModifiedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

 _context.Update(column);
     await _context.SaveChangesAsync();

     TempData["SuccessMessage"] = $"Custom column '{model.Name}' updated successfully!";
     return RedirectToAction(nameof(Index), new { entityType = column.EntityType });
            }

            ViewBag.EntityTypes = new List<string> { "Project", "UserStory" };
       ViewBag.DataTypes = new List<string> { "Text", "Number", "Date", "Dropdown", "Boolean" };
      return View(model);
        }

        // POST: CustomColumns/Delete/5
        [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Delete(int id)
 {
            var column = await _context.CustomColumns.FindAsync(id);
      if (column == null)
      {
       return NotFound();
}

        var entityType = column.EntityType;
   _context.CustomColumns.Remove(column);
     await _context.SaveChangesAsync();

 TempData["SuccessMessage"] = $"Custom column '{column.Name}' deleted successfully!";
            return RedirectToAction(nameof(Index), new { entityType });
        }

      // POST: CustomColumns/ToggleActive/5
        [HttpPost]
 [ValidateAntiForgeryToken]
  public async Task<IActionResult> ToggleActive(int id)
 {
            var column = await _context.CustomColumns.FindAsync(id);
            if (column == null)
  {
     return NotFound();
            }

            column.IsActive = !column.IsActive;
       column.ModifiedDate = DateTime.UtcNow;
         column.ModifiedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

       _context.Update(column);
  await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Custom column '{column.Name}' {(column.IsActive ? "activated" : "deactivated")} successfully!";
return RedirectToAction(nameof(Index), new { entityType = column.EntityType });
        }

        // POST: CustomColumns/ReorderUp/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReorderUp(int id)
        {
      var column = await _context.CustomColumns.FindAsync(id);
            if (column == null || column.DisplayOrder <= 1)
    {
    return RedirectToAction(nameof(Index));
            }

            var swapColumn = await _context.CustomColumns
    .Where(c => c.EntityType == column.EntityType && c.DisplayOrder == column.DisplayOrder - 1)
       .FirstOrDefaultAsync();

            if (swapColumn != null)
     {
             column.DisplayOrder--;
           swapColumn.DisplayOrder++;
  await _context.SaveChangesAsync();
      }

   return RedirectToAction(nameof(Index), new { entityType = column.EntityType });
        }

        // POST: CustomColumns/ReorderDown/5
        [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReorderDown(int id)
        {
   var column = await _context.CustomColumns.FindAsync(id);
            if (column == null)
            {
                return RedirectToAction(nameof(Index));
      }

   var maxOrder = await _context.CustomColumns
                .Where(c => c.EntityType == column.EntityType)
       .MaxAsync(c => c.DisplayOrder);

          if (column.DisplayOrder >= maxOrder)
            {
              return RedirectToAction(nameof(Index));
 }

            var swapColumn = await _context.CustomColumns
  .Where(c => c.EntityType == column.EntityType && c.DisplayOrder == column.DisplayOrder + 1)
   .FirstOrDefaultAsync();

 if (swapColumn != null)
            {
column.DisplayOrder++;
        swapColumn.DisplayOrder--;
     await _context.SaveChangesAsync();
  }

            return RedirectToAction(nameof(Index), new { entityType = column.EntityType });
        }
    }
}
