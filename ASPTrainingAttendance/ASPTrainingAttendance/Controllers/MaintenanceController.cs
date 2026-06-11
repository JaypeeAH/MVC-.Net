using ASPTrainingAttendance.Data;
using ASPTrainingAttendance.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ASPTrainingAttendance.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MaintenanceController : Controller
    {
        private readonly AttendanceDbContext _db;

        public MaintenanceController(AttendanceDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Departments()
        {
            List<RefDepartment> model = _db.RefDepartments
                .OrderBy(department => department.DepartmentId)
                .ToList();

            // Calculate total employees and per-department counts
            var totalEmployees = _db.RefUsers.Count();
            var employeeCounts = _db.RefUsers
                .Where(u => u.DepartmentId.HasValue)
                .GroupBy(u => u.DepartmentId)
                .ToDictionary(g => g.Key.Value, g => g.Count());

            ViewBag.TotalEmployees = totalEmployees;
            ViewBag.EmployeeCounts = employeeCounts;

            return View("DepartmentsModern", model);
        }

        public IActionResult AddDepartment()
        {
            return View("AddDepartmentModern");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddDepartment(RefDepartment model)
        {
            // Check if department name already exists
            if (_db.RefDepartments.Any(x => x.DepartmentName == model.DepartmentName))
            {
                ModelState.AddModelError("DepartmentName", "Department already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.RefDepartments.Add(model);
                    _db.SaveChanges();
                    TempData["SuccessMessage"] = "Department added successfully!";
                    return RedirectToAction("Departments");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error saving department: {ex.Message}");
                }
            }

            return View("AddDepartmentModern", model);
        }

        // GET: Edit Department
        public IActionResult EditDepartment(int id)
        {
            var department = _db.RefDepartments.Find(id);
            if (department == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Departments");
            }

            return View("EditDepartmentModern", department);
        }

        // POST: Edit Department
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditDepartment(RefDepartment model)
        {
            // Check if department name already exists (excluding current department)
            if (_db.RefDepartments.Any(x => x.DepartmentName == model.DepartmentName && x.DepartmentId != model.DepartmentId))
            {
                ModelState.AddModelError("DepartmentName", "Department name already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var department = _db.RefDepartments.Find(model.DepartmentId);
                    if (department == null)
                    {
                        TempData["ErrorMessage"] = "Department not found.";
                        return RedirectToAction("Departments");
                    }

                    department.DepartmentName = model.DepartmentName;
                    _db.SaveChanges();
                    TempData["SuccessMessage"] = "Department updated successfully!";
                    return RedirectToAction("Departments");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating department: {ex.Message}");
                }
            }

            return View("EditDepartmentModern", model);
        }

        // POST: Delete Department
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteDepartment(int id)
        {
            try
            {
                var department = _db.RefDepartments.Find(id);
                if (department == null)
                {
                    TempData["ErrorMessage"] = "Department not found.";
                    return RedirectToAction("Departments");
                }

                _db.RefDepartments.Remove(department);
                _db.SaveChanges();
                TempData["SuccessMessage"] = "Department deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting department: {ex.Message}";
            }

            return RedirectToAction("Departments");
        }
    }
}
