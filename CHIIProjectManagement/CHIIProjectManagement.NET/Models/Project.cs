using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents a project in the system
    /// </summary>
    public class Project
    {
   /// <summary>
        /// Unique identifier for the project
   /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Project name
   /// </summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

     /// <summary>
    /// Project description
        /// </summary>
        [StringLength(2000)]
        public string? Description { get; set; }

        /// <summary>
        /// Project start date
        /// </summary>
      public DateTime StartDate { get; set; }

        /// <summary>
      /// Project end date
        /// </summary>
   public DateTime? EndDate { get; set; }

        /// <summary>
        /// Project status (On Track, At Risk, Delayed, Completed)
        /// </summary>
  [StringLength(50)]
        public string Status { get; set; } = "On Track";

        /// <summary>
        /// Custom columns data stored as JSON
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? CustomColumnsData { get; set; }

    /// <summary>
     /// Date when the project was created
        /// </summary>
  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// User ID of who created this project
        /// </summary>
public string? CreatedBy { get; set; }

        /// <summary>
        /// Date when the project was last modified
      /// </summary>
 public DateTime? ModifiedDate { get; set; }

    /// <summary>
      /// User ID of who modified this project
        /// </summary>
  public string? ModifiedBy { get; set; }

        /// <summary>
        /// Navigation property for user stories in this project
 /// </summary>
        public virtual ICollection<UserStory> UserStories { get; set; } = new List<UserStory>();

        /// <summary>
        /// Navigation property for comments on this project
     /// </summary>
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        /// <summary>
        /// Navigation property for sprints in this project
        /// </summary>
        public virtual ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();
    }
}
