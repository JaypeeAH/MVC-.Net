using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASPTrainingAttendance.Models
{
    [Table("UserAccounts")]
    public class UserAccount
    {
 [Key]
   public int AccountId { get; set; }

        [Required]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

  [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

 [StringLength(255)]
        public string? Salt { get; set; }

        [StringLength(100)]
public string? FirstName { get; set; }

     [StringLength(100)]
        public string? LastName { get; set; }

        [StringLength(50)]
        public string Role { get; set; } = "User"; // Admin, Manager, User

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? LastLoginDate { get; set; }

 public int? FailedLoginAttempts { get; set; } = 0;

        public DateTime? LockoutEndDate { get; set; }

        [StringLength(255)]
        public string? PasswordResetToken { get; set; }

     public DateTime? PasswordResetTokenExpiry { get; set; }

        // Navigation property to link with RefUser if needed
        public int? UserId { get; set; }

   [ForeignKey("UserId")]
        public virtual RefUser? User { get; set; }
    }
}
