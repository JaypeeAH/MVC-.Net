using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents a dynamic custom column definition for projects or user stories
    /// </summary>
    public class CustomColumn
    {
        /// <summary>
/// Unique identifier for the custom column
   /// </summary>
        [Key]
     public int Id { get; set; }

        /// <summary>
        /// Column name/label
  /// </summary>
        [Required]
   [StringLength(100)]
        public string Name { get; set; } = string.Empty;

    /// <summary>
        /// Entity type this column applies to (Project or UserStory)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
  /// Data type of the column (Text, Number, Date, Dropdown, Boolean)
   /// </summary>
        [Required]
        [StringLength(50)]
        public string DataType { get; set; } = "Text";

    /// <summary>
        /// Whether this column is required
 /// </summary>
        public bool IsRequired { get; set; } = false;

  /// <summary>
        /// Display order of the column
     /// </summary>
   public int DisplayOrder { get; set; }

      /// <summary>
    /// Dropdown options (if DataType is Dropdown), stored as JSON array
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
   public string? DropdownOptions { get; set; }

      /// <summary>
   /// Default value for the column
  /// </summary>
  [StringLength(500)]
   public string? DefaultValue { get; set; }

        /// <summary>
        /// Whether the column is active
     /// </summary>
        public bool IsActive { get; set; } = true;

   /// <summary>
        /// Date when the column was created
  /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

   /// <summary>
    /// User ID of who created this column
     /// </summary>
     public string? CreatedBy { get; set; }

 /// <summary>
        /// Date when the column was last modified
    /// </summary>
      public DateTime? ModifiedDate { get; set; }

        /// <summary>
   /// User ID of who modified this column
   /// </summary>
   public string? ModifiedBy { get; set; }
 }
}
