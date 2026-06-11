using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents a sprint in a project
/// </summary>
    public class Sprint
    {
        /// <summary>
        /// Unique identifier for the sprint
   /// </summary>
        [Key]
  public int Id { get; set; }

/// <summary>
   /// Sprint name
 /// </summary>
      [Required]
        [StringLength(200)]
 public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Sprint description
  /// </summary>
  [StringLength(1000)]
   public string? Description { get; set; }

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
        /// Sprint start date
        /// </summary>
   [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Sprint end date
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }

/// <summary>
        /// Calculated working days (excluding weekends and holidays)
      /// </summary>
        public int WorkingDays { get; set; }

    /// <summary>
        /// Actual calendar days
        /// </summary>
        public int CalendarDays { get; set; }

        /// <summary>
        /// Sprint goal
/// </summary>
        [StringLength(1000)]
        public string? Goal { get; set; }

        /// <summary>
      /// Sprint status (Planning, Active, Completed, Cancelled)
        /// </summary>
   [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Planning";

        /// <summary>
        /// Total story points committed to this sprint
        /// </summary>
  public int? TotalStoryPoints { get; set; }

        /// <summary>
/// Completed story points in this sprint
        /// </summary>
  public int? CompletedStoryPoints { get; set; }

   /// <summary>
        /// Date when the sprint was created
     /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

  /// <summary>
        /// User ID of who created this sprint
        /// </summary>
        public string? CreatedBy { get; set; }

        /// <summary>
        /// Date when the sprint was last modified
  /// </summary>
  public DateTime? ModifiedDate { get; set; }

        /// <summary>
      /// User ID of who modified this sprint
   /// </summary>
        public string? ModifiedBy { get; set; }

  /// <summary>
        /// Navigation property for user stories in this sprint
        /// </summary>
        public virtual ICollection<UserStory> UserStories { get; set; } = new List<UserStory>();
    }
}
