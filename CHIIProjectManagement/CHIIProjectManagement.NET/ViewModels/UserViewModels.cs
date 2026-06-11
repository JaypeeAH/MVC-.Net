using CHIIProjectManagement.NET.Models;
using System.ComponentModel.DataAnnotations;

namespace CHIIProjectManagement.NET.ViewModels
{
    /// <summary>
    /// View model for creating/editing user (Admin only)
/// </summary>
    public class UserManagementViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
      [StringLength(100)]
   [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

     [Required(ErrorMessage = "Last name is required")]
   [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

   [Required(ErrorMessage = "Email is required")]
  [EmailAddress]
        public string Email { get; set; } = string.Empty;

   [StringLength(100)]
        [Display(Name = "Username")]
        public string? UserName { get; set; }

   // Only required for new users
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
     [DataType(DataType.Password)]
  [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number and one special character.")]
     public string? Password { get; set; }

      [DataType(DataType.Password)]
   [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "Role")]
  public string Role { get; set; } = "User";

  [Display(Name = "Status")]
        public bool IsActive { get; set; } = true;

      [Display(Name = "Location Preference")]
  public string? LocationPreference { get; set; }

        public DateTime? LastLoginDate { get; set; }
    }

    /// <summary>
    /// View model for user list
/// </summary>
    public class UserListViewModel
    {
        public List<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
public string? SearchTerm { get; set; }
  public string? RoleFilter { get; set; }
     public string? StatusFilter { get; set; }
    }

 /// <summary>
    /// View model for role change
    /// </summary>
    public class ChangeRoleViewModel
    {
  [Required]
        public string UserId { get; set; } = string.Empty;

 [Required]
  public string NewRole { get; set; } = string.Empty;

        [StringLength(500)]
   public string? Reason { get; set; }
    }

    /// <summary>
 /// View model for password reset (Admin)
    /// </summary>
    public class AdminResetPasswordViewModel
    {
     [Required]
        public string UserId { get; set; } = string.Empty;

     public string UserEmail { get; set; } = string.Empty;
     
     public string UserFullName { get; set; } = string.Empty;

   [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
 ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number and one special character.")]
        public string NewPassword { get; set; } = string.Empty;

   [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
  [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
      public string ConfirmPassword { get; set; } = string.Empty;
}
}
