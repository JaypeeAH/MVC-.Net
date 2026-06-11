using CHIIProjectManagement.NET.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CHIIProjectManagement.NET.Services
{
    /// <summary>
    /// Service for managing users and roles
    /// </summary>
    public interface IUserService
    {
  /// <summary>
        /// Get all users
   /// </summary>
        Task<List<ApplicationUser>> GetAllUsers();

   /// <summary>
  /// Get user by ID
        /// </summary>
  Task<ApplicationUser?> GetUserById(string id);

   /// <summary>
 /// Create a new user
        /// </summary>
  Task<IdentityResult> CreateUser(ApplicationUser user, string password);

   /// <summary>
        /// Update user
        /// </summary>
    Task<IdentityResult> UpdateUser(ApplicationUser user);

   /// <summary>
        /// Delete user
   /// </summary>
        Task<bool> DeleteUser(string id);

   /// <summary>
        /// Change user role
   /// </summary>
        Task<bool> ChangeUserRole(string userId, string newRole, string changedByUserId, string? reason = null);

     /// <summary>
        /// Activate/Deactivate user
  /// </summary>
    Task<bool> ToggleUserStatus(string userId, bool isActive);

    /// <summary>
     /// Reset user password
  /// </summary>
 Task<IdentityResult> ResetPassword(string userId, string newPassword);

   /// <summary>
        /// Get role audit trail for a user
   /// </summary>
   Task<List<UserRoleAudit>> GetRoleAuditTrail(string userId);
    }

    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
 private readonly ApplicationDbContext _context;
 private readonly ILogger<UserService> _logger;

        public UserService(
    UserManager<ApplicationUser> userManager,
  ApplicationDbContext context,
  ILogger<UserService> logger)
    {
        _userManager = userManager;
   _context = context;
     _logger = logger;
    }

 public async Task<List<ApplicationUser>> GetAllUsers()
        {
     return await _userManager.Users
  .OrderBy(u => u.LastName)
       .ThenBy(u => u.FirstName)
    .ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserById(string id)
   {
       return await _userManager.FindByIdAsync(id);
   }

        public async Task<IdentityResult> CreateUser(ApplicationUser user, string password)
        {
        user.CreatedDate = DateTime.UtcNow;
      user.IsActive = true;

       var result = await _userManager.CreateAsync(user, password);
  
       if (result.Succeeded)
  {
      _logger.LogInformation($"User {user.Email} created successfully.");
         }
   else
     {
          _logger.LogError($"Failed to create user {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
   }

       return result;
        }

        public async Task<IdentityResult> UpdateUser(ApplicationUser user)
      {
     user.ModifiedDate = DateTime.UtcNow;
   var result = await _userManager.UpdateAsync(user);

      if (result.Succeeded)
            {
     _logger.LogInformation($"User {user.Email} updated successfully.");
      }
         else
   {
     _logger.LogError($"Failed to update user {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
      }

            return result;
        }

  public async Task<bool> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
   if (user == null) return false;

       // Check if this is the last admin
            if (user.Role == "Admin")
        {
            var adminCount = await _userManager.Users.CountAsync(u => u.Role == "Admin");
   if (adminCount <= 1)
       {
   _logger.LogWarning("Cannot delete the last admin user.");
        return false;
        }
       }

      // Soft delete by deactivating
    user.IsActive = false;
    user.ModifiedDate = DateTime.UtcNow;
  await _userManager.UpdateAsync(user);

  _logger.LogInformation($"User {user.Email} deleted (deactivated).");
return true;
        }

        public async Task<bool> ChangeUserRole(string userId, string newRole, string changedByUserId, string? reason = null)
   {
       var user = await _userManager.FindByIdAsync(userId);
    if (user == null) return false;

   // Check if demoting the last admin
    if (user.Role == "Admin" && newRole != "Admin")
    {
     var adminCount = await _userManager.Users.CountAsync(u => u.Role == "Admin");
            if (adminCount <= 1)
       {
          _logger.LogWarning("Cannot demote the last admin user.");
       return false;
   }
   }

            var previousRole = user.Role;
     user.Role = newRole;
            user.ModifiedDate = DateTime.UtcNow;
      user.ModifiedBy = changedByUserId;

       await _userManager.UpdateAsync(user);

         // Log the role change in audit trail
  var audit = new UserRoleAudit
     {
   UserId = userId,
   PreviousRole = previousRole,
      NewRole = newRole,
     ChangedByUserId = changedByUserId,
 ChangedDate = DateTime.UtcNow,
                Reason = reason
      };

     _context.UserRoleAudits.Add(audit);
  await _context.SaveChangesAsync();

         _logger.LogInformation($"User {user.Email} role changed from {previousRole} to {newRole} by {changedByUserId}.");
       return true;
        }

     public async Task<bool> ToggleUserStatus(string userId, bool isActive)
  {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

     // Cannot deactivate the last admin
       if (!isActive && user.Role == "Admin")
       {
      var adminCount = await _userManager.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
       if (adminCount <= 1)
                {
        _logger.LogWarning("Cannot deactivate the last active admin user.");
   return false;
       }
   }

   user.IsActive = isActive;
      user.ModifiedDate = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

     _logger.LogInformation($"User {user.Email} status changed to {(isActive ? "Active" : "Inactive")}.");
     return true;
      }

        public async Task<IdentityResult> ResetPassword(string userId, string newPassword)
        {
        var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
    {
      return IdentityResult.Failed(new IdentityError { Description = "User not found" });
   }

  var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

       if (result.Succeeded)
   {
       _logger.LogInformation($"Password reset for user {user.Email}.");
   }
       else
   {
      _logger.LogError($"Failed to reset password for user {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

        return result;
        }

        public async Task<List<UserRoleAudit>> GetRoleAuditTrail(string userId)
 {
   return await _context.UserRoleAudits
   .Where(a => a.UserId == userId)
    .OrderByDescending(a => a.ChangedDate)
       .ToListAsync();
 }
    }
}
