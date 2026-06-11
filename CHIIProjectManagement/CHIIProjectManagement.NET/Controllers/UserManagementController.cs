using CHIIProjectManagement.NET.Models;
using CHIIProjectManagement.NET.Services;
using CHIIProjectManagement.NET.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CHIIProjectManagement.NET.Controllers
{
    /// <summary>
    /// Controller for user management (Admin only)
    /// </summary>
    [Authorize]
    public class UserManagementController : Controller
    {
    private readonly IUserService _userService;
  private readonly UserManager<ApplicationUser> _userManager;
 private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(
  IUserService userService,
UserManager<ApplicationUser> userManager,
  ILogger<UserManagementController> logger)
  {
    _userService = userService;
_userManager = userManager;
      _logger = logger;
        }

/// <summary>
        /// Check if current user is admin
     /// </summary>
  private async Task<bool> IsAdmin()
        {
   var user = await _userManager.GetUserAsync(User);
   return user?.Role == "Admin";
   }

     /// <summary>
  /// List all users (Admin only)
        /// </summary>
        public async Task<IActionResult> Index(string? searchTerm, string? roleFilter, string? statusFilter)
        {
       if (!await IsAdmin())
       {
return RedirectToAction("AccessDenied", "Account");
            }

 var users = await _userService.GetAllUsers();

   // Apply filters
    if (!string.IsNullOrWhiteSpace(searchTerm))
  {
    users = users.Where(u =>
    u.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
   u.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
    (u.Email != null && u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            ).ToList();
  }

      if (!string.IsNullOrWhiteSpace(roleFilter))
       {
      users = users.Where(u => u.Role == roleFilter).ToList();
  }

     if (!string.IsNullOrWhiteSpace(statusFilter))
     {
bool isActive = statusFilter == "Active";
       users = users.Where(u => u.IsActive == isActive).ToList();
   }

    var viewModel = new UserListViewModel
 {
   Users = users,
       SearchTerm = searchTerm,
   RoleFilter = roleFilter,
   StatusFilter = statusFilter
      };

      return View(viewModel);
      }

        /// <summary>
   /// Display create user form (Admin only)
/// </summary>
   public async Task<IActionResult> Create()
  {
       if (!await IsAdmin())
       {
 return RedirectToAction("AccessDenied", "Account");
      }

   return View();
 }

     /// <summary>
        /// Process create user request (Admin only)
        /// </summary>
  [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserManagementViewModel model)
 {
   if (!await IsAdmin())
      {
   return RedirectToAction("AccessDenied", "Account");
   }

     if (!ModelState.IsValid)
   {
     return View(model);
 }

       if (string.IsNullOrEmpty(model.Password))
      {
    ModelState.AddModelError("Password", "Password is required for new users.");
     return View(model);
   }

  var user = new ApplicationUser
     {
      UserName = model.Email,
       Email = model.Email,
    FirstName = model.FirstName,
   LastName = model.LastName,
   Role = model.Role,
            IsActive = model.IsActive,
   LocationPreference = model.LocationPreference,
   CreatedDate = DateTime.UtcNow
};

      var result = await _userService.CreateUser(user, model.Password);

       if (result.Succeeded)
       {
 _logger.LogInformation($"User {model.Email} created by admin.");
  TempData["SuccessMessage"] = "User created successfully.";
    return RedirectToAction(nameof(Index));
  }

      foreach (var error in result.Errors)
       {
 ModelState.AddModelError(string.Empty, error.Description);
   }

   return View(model);
   }

  /// <summary>
   /// Display edit user form (Admin only)
/// </summary>
  public async Task<IActionResult> Edit(string id)
     {
   if (!await IsAdmin())
      {
return RedirectToAction("AccessDenied", "Account");
     }

  var user = await _userService.GetUserById(id);
  if (user == null)
   {
    return NotFound();
}

   var viewModel = new UserManagementViewModel
       {
Id = user.Id,
   FirstName = user.FirstName,
  LastName = user.LastName,
    Email = user.Email!,
     UserName = user.UserName,
  Role = user.Role,
     IsActive = user.IsActive,
LocationPreference = user.LocationPreference,
     LastLoginDate = user.LastLoginDate
    };

            return View(viewModel);
 }

     /// <summary>
        /// Process edit user request (Admin only)
   /// </summary>
[HttpPost]
   [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(string id, UserManagementViewModel model)
        {
if (!await IsAdmin())
  {
   return RedirectToAction("AccessDenied", "Account");
        }

        if (id != model.Id)
    {
        return NotFound();
      }

 if (!ModelState.IsValid)
       {
       return View(model);
   }

   var user = await _userService.GetUserById(id);
     if (user == null)
     {
     return NotFound();
}

    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
       var previousRole = user.Role;

     user.FirstName = model.FirstName;
   user.LastName = model.LastName;
       user.Email = model.Email;
user.UserName = model.UserName ?? model.Email;
       user.LocationPreference = model.LocationPreference;
   user.ModifiedDate = DateTime.UtcNow;
  user.ModifiedBy = currentUserId;

 // Handle role change
if (user.Role != model.Role)
    {
 var roleChangeSuccess = await _userService.ChangeUserRole(id, model.Role, currentUserId!, $"Role changed from {previousRole} to {model.Role}");
       if (!roleChangeSuccess)
       {
    ModelState.AddModelError(string.Empty, "Failed to change user role. Cannot demote the last admin.");
            return View(model);
       }
     }
else
     {
   var result = await _userService.UpdateUser(user);
   if (!result.Succeeded)
{
        foreach (var error in result.Errors)
    {
      ModelState.AddModelError(string.Empty, error.Description);
   }
   return View(model);
   }
            }

// Handle status change
  if (user.IsActive != model.IsActive)
   {
       var statusChangeSuccess = await _userService.ToggleUserStatus(id, model.IsActive);
    if (!statusChangeSuccess)
       {
     ModelState.AddModelError(string.Empty, "Failed to change user status. Cannot deactivate the last admin.");
   return View(model);
            }
      }

            _logger.LogInformation($"User {model.Email} updated by admin.");
  TempData["SuccessMessage"] = "User updated successfully.";
  return RedirectToAction(nameof(Index));
  }

   /// <summary>
  /// Delete user (Admin only)
   /// </summary>
 [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
   if (!await IsAdmin())
  {
   return RedirectToAction("AccessDenied", "Account");
   }

       var success = await _userService.DeleteUser(id);
            if (!success)
   {
     TempData["ErrorMessage"] = "Failed to delete user. Cannot delete the last admin.";
  }
       else
{
        TempData["SuccessMessage"] = "User deleted successfully.";
       }

            return RedirectToAction(nameof(Index));
 }

     /// <summary>
    /// Display password reset form (Admin only)
      /// </summary>
        public async Task<IActionResult> ResetPassword(string id)
   {
        if (!await IsAdmin())
    {
   return RedirectToAction("AccessDenied", "Account");
}

     var user = await _userService.GetUserById(id);
     if (user == null)
       {
    return NotFound();
   }

       var viewModel = new AdminResetPasswordViewModel
       {
       UserId = user.Id,
  UserEmail = user.Email!
          };

  return View(viewModel);
  }

        /// <summary>
     /// Process password reset (Admin only)
/// </summary>
[HttpPost]
 [ValidateAntiForgeryToken]
  public async Task<IActionResult> ResetPassword(AdminResetPasswordViewModel model)
        {
       if (!await IsAdmin())
   {
   return RedirectToAction("AccessDenied", "Account");
     }

if (!ModelState.IsValid)
       {
       return View(model);
       }

      var result = await _userService.ResetPassword(model.UserId, model.NewPassword);
     if (result.Succeeded)
  {
       _logger.LogInformation($"Password reset for user {model.UserEmail} by admin.");
TempData["SuccessMessage"] = "Password reset successfully.";
return RedirectToAction(nameof(Index));
}

    foreach (var error in result.Errors)
     {
    ModelState.AddModelError(string.Empty, error.Description);
     }

     return View(model);
 }

   /// <summary>
        /// View role audit trail for a user (Admin only)
  /// </summary>
     public async Task<IActionResult> RoleAuditTrail(string id)
{
  if (!await IsAdmin())
  {
return RedirectToAction("AccessDenied", "Account");
   }

       var user = await _userService.GetUserById(id);
  if (user == null)
       {
   return NotFound();
            }

var auditTrail = await _userService.GetRoleAuditTrail(id);

       ViewBag.User = user;
     return View(auditTrail);
        }
    }
}
