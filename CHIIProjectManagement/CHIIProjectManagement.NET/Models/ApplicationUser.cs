using Microsoft.AspNetCore.Identity;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Extended user model with custom properties for the application
    /// Inherits from IdentityUser to leverage ASP.NET Core Identity features
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
    /// <summary>
        /// User's first name
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name
     /// </summary>
      public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// User's full name (computed property)
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// User's status in the system (Active/Inactive)
        /// </summary>
    public bool IsActive { get; set; } = true;

        /// <summary>
        /// User's role in the system (Admin/User)
        /// </summary>
        public string Role { get; set; } = "User";

        /// <summary>
        /// User's location preference for relevant holiday display
  /// </summary>
        public string? LocationPreference { get; set; }

        /// <summary>
        /// Date when the user was created
/// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
        /// Date when the user last logged in
        /// </summary>
   public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Date when the user was last modified
/// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// User ID of who modified this user (for audit purposes)
        /// </summary>
 public string? ModifiedBy { get; set; }

        /// <summary>
        /// Navigation property for user stories assigned to this user
   /// </summary>
        public virtual ICollection<UserStory> AssignedUserStories { get; set; } = new List<UserStory>();

        /// <summary>
        /// Navigation property for comments created by this user
        /// </summary>
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        /// <summary>
  /// Navigation property for role audit trail
        /// </summary>
 public virtual ICollection<UserRoleAudit> RoleAudits { get; set; } = new List<UserRoleAudit>();
    }
}
