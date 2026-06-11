using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents a user story (subtask) in a project
    /// </summary>
    public class UserStory
    {
        /// <summary>
        /// Unique identifier for the user story
    /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
  /// User story title
        /// </summary>
        [Required]
        [StringLength(300)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// User story description
        /// </summary>
        [StringLength(4000)]
        public string? Description { get; set; }

 /// <summary>
        /// MoSCoW priority (Must Have, Should Have, Could Have, Won't Have)
     /// </summary>
      [Required]
        [StringLength(50)]
      public string MoscowPriority { get; set; } = "Should Have";

        /// <summary>
  /// Story points for estimation
        /// </summary>
        public int? StoryPoints { get; set; }

        /// <summary>
   /// Priority level (1-5, where 1 is highest)
        /// </summary>
        public int PriorityLevel { get; set; } = 3;

        /// <summary>
      /// Status of the user story (To Do, In Progress, Done, etc.)
/// </summary>
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "To Do";

      /// <summary>
        /// Foreign key to the project
   /// </summary>
        [Required]
    public int ProjectId { get; set; }

      /// <summary>
    /// Navigation property to the project
      /// </summary>
        [ForeignKey(nameof(ProjectId))]
        public virtual Project Project { get; set; } = null!;

        /// <summary>
        /// Foreign key to the assigned user
        /// </summary>
 public string? AssignedToUserId { get; set; }

      /// <summary>
    /// Navigation property to the assigned user
     /// </summary>
        [ForeignKey(nameof(AssignedToUserId))]
        public virtual ApplicationUser? AssignedToUser { get; set; }

        /// <summary>
     /// Foreign key to the sprint
  /// </summary>
        public int? SprintId { get; set; }

        /// <summary>
        /// Navigation property to the sprint
   /// </summary>
     [ForeignKey(nameof(SprintId))]
        public virtual Sprint? Sprint { get; set; }

     /// <summary>
        /// Custom columns data stored as JSON
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? CustomColumnsData { get; set; }

      /// <summary>
        /// Estimated start date
        /// </summary>
        public DateTime? StartDate { get; set; }

  /// <summary>
   /// Estimated end date
        /// </summary>
        public DateTime? EndDate { get; set; }

    /// <summary>
     /// Actual start date
        /// </summary>
        public DateTime? ActualStartDate { get; set; }

        /// <summary>
        /// Actual end date
 /// </summary>
        public DateTime? ActualEndDate { get; set; }

 /// <summary>
        /// Date when the user story was created
        /// </summary>
  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// User ID of who created this user story
        /// </summary>
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Date when the user story was last modified
        /// </summary>
     public DateTime? ModifiedDate { get; set; }

/// <summary>
        /// User ID of who modified this user story
        /// </summary>
        public string? ModifiedBy { get; set; }

      /// <summary>
        /// Navigation property for comments on this user story
    /// </summary>
      public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
