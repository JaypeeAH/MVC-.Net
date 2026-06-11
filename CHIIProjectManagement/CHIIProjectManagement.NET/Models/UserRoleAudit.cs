using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Audit trail for user role changes
    /// </summary>
    public class UserRoleAudit
    {
  /// <summary>
   /// Unique identifier for the audit record
        /// </summary>
  [Key]
        public int Id { get; set; }

        /// <summary>
        /// Foreign key to the user whose role was changed
   /// </summary>
      [Required]
   public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property to the user
   /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;

     /// <summary>
        /// Previous role
        /// </summary>
  [Required]
 [StringLength(50)]
        public string PreviousRole { get; set; } = string.Empty;

        /// <summary>
     /// New role
   /// </summary>
  [Required]
        [StringLength(50)]
     public string NewRole { get; set; } = string.Empty;

   /// <summary>
        /// Foreign key to the admin user who made the change
   /// </summary>
        [Required]
        public string ChangedByUserId { get; set; } = string.Empty;
 
        /// <summary>
   /// Navigation property to the admin user who made the change
   /// </summary>
        [ForeignKey(nameof(ChangedByUserId))]
 public virtual ApplicationUser ChangedByUser { get; set; } = null!;

        /// <summary>
        /// Date when the role was changed
   /// </summary>
 public DateTime ChangedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Optional reason/notes for the change
    /// </summary>
   [StringLength(500)]
   public string? Reason { get; set; }
    }
}
