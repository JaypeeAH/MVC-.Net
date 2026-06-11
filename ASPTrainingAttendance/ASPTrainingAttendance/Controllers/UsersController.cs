using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASPTrainingAttendance.Data;
using ASPTrainingAttendance.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ASPTrainingAttendance.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly AttendanceDbContext _db;

        public UsersController(AttendanceDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var users = _db.RefUsers
                .OrderBy(u => u.UserId)
                .ToList();

            // Calculate stats
            ViewBag.TotalUsers = users.Count;
            ViewBag.TotalDepartments = _db.RefDepartments.Count();
            ViewBag.ActiveUsers = users.Count; // You can add logic for active users

            return View("IndexModern", users);
        }

        // GET: Add User
        public IActionResult AddUser()
        {
            ViewBag.Departments = new SelectList(_db.RefDepartments.OrderBy(d => d.DepartmentName), "DepartmentId", "DepartmentName");
            return View("AddUserModern");
        }

        // POST: Add User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddUser(RefUser model)
        {
            // Check if employee ID already exists
            if (!string.IsNullOrEmpty(model.EmployeeId) && _db.RefUsers.Any(u => u.EmployeeId == model.EmployeeId))
            {
                ModelState.AddModelError("EmployeeId", "Employee ID already exists.");
            }

            // Check if email already exists
            if (!string.IsNullOrEmpty(model.Email) && _db.RefUsers.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email address already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.RefUsers.Add(model);
                    _db.SaveChanges();
                    TempData["SuccessMessage"] = "User added successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error saving user: {ex.Message}");
                }
            }

            ViewBag.Departments = new SelectList(_db.RefDepartments.OrderBy(d => d.DepartmentName), "DepartmentId", "DepartmentName", model.DepartmentId);
            return View("AddUserModern", model);
        }

        // GET: Edit User
        public IActionResult EditUser(int id)
        {
            var user = _db.RefUsers.Find(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(_db.RefDepartments.OrderBy(d => d.DepartmentName), "DepartmentId", "DepartmentName", user.DepartmentId);
            return View("EditUserModern", user);
        }

        // POST: Edit User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(RefUser model)
        {
            // Check if employee ID already exists (excluding current user)
            if (!string.IsNullOrEmpty(model.EmployeeId) &&
                _db.RefUsers.Any(u => u.EmployeeId == model.EmployeeId && u.UserId != model.UserId))
            {
                ModelState.AddModelError("EmployeeId", "Employee ID already exists.");
            }

            // Check if email already exists (excluding current user)
            if (!string.IsNullOrEmpty(model.Email) &&
                _db.RefUsers.Any(u => u.Email == model.Email && u.UserId != model.UserId))
            {
                ModelState.AddModelError("Email", "Email address already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var user = _db.RefUsers.Find(model.UserId);
                    if (user == null)
                    {
                        TempData["ErrorMessage"] = "User not found.";
                        return RedirectToAction("Index");
                    }

                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.Email = model.Email;
                    user.EmployeeId = model.EmployeeId;
                    user.DepartmentId = model.DepartmentId;
                    user.HiredDate = model.HiredDate;

                    _db.SaveChanges();
                    TempData["SuccessMessage"] = "User updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating user: {ex.Message}");
                }
            }

            ViewBag.Departments = new SelectList(_db.RefDepartments.OrderBy(d => d.DepartmentName), "DepartmentId", "DepartmentName", model.DepartmentId);
            return View("EditUserModern", model);
        }

        // POST: Delete User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = _db.RefUsers.Find(id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction("Index");
                }

                // Check if user has attendance records
                if (_db.TblAttendances.Any(a => a.UserId == id))
                {
                    TempData["ErrorMessage"] = "Cannot delete user with existing attendance records.";
                    return RedirectToAction("Index");
                }

                _db.RefUsers.Remove(user);
                _db.SaveChanges();
                TempData["SuccessMessage"] = "User deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting user: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
