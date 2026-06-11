using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents a comment on a project or user story
    /// Polymorphic relationship - can belong to either Project or UserStory
    /// </summary>
    public class Comment
    {
        /// <summary>
        /// Unique identifier for the comment
  /// </summary>
  [Key]
        public int Id { get; set; }

        /// <summary>
        /// Comment text content
      /// </summary>
    [Required]
  [StringLength(4000)]
    public string Content { get; set; } = string.Empty;

  /// <summary>
        /// Type of entity this comment belongs to (Project or UserStory)
        /// </summary>
        [Required]
        [StringLength(50)]
     public string EntityType { get; set; } = string.Empty;

     /// <summary>
   /// Foreign key to the project (if comment is on a project)
        /// </summary>
public int? ProjectId { get; set; }

   /// <summary>
        /// Navigation property to the project
   /// </summary>
  [ForeignKey(nameof(ProjectId))]
  public virtual Project? Project { get; set; }

    /// <summary>
 /// Foreign key to the user story (if comment is on a user story)
        /// </summary>
     public int? UserStoryId { get; set; }

     /// <summary>
        /// Navigation property to the user story
   /// </summary>
     [ForeignKey(nameof(UserStoryId))]
        public virtual UserStory? UserStory { get; set; }

        /// <summary>
        /// Foreign key to the user who created the comment
        /// </summary>
    [Required]
        public string UserId { get; set; } = string.Empty;

    /// <summary>
        /// Navigation property to the user who created the comment
    /// </summary>
     [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;

        /// <summary>
        /// Date when the comment was created
  /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
        /// Date when the comment was last modified
    /// </summary>
        public DateTime? ModifiedDate { get; set; }

/// <summary>
        /// Whether the comment has been edited
        /// </summary>
        public bool IsEdited { get; set; } = false;
    }
}
