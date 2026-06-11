using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents a holiday (Philippine, US, or custom company holiday)
    /// </summary>
    public class Holiday
    {
        /// <summary>
        /// Unique identifier for the holiday
 /// </summary>
  [Key]
        public int Id { get; set; }

        /// <summary>
        /// Holiday name
/// </summary>
        [Required]
   [StringLength(200)]
        public string Name { get; set; } = string.Empty;

  /// <summary>
      /// Holiday date
   /// </summary>
        [Required]
     public DateTime Date { get; set; }

        /// <summary>
        /// Country (Philippines, US, or Custom)
  /// </summary>
 [Required]
        [StringLength(50)]
        public string Country { get; set; } = string.Empty;

        /// <summary>
  /// Holiday type (National, Federal, Company, Special)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string HolidayType { get; set; } = "National";

 /// <summary>
        /// Whether this holiday recurs annually
        /// </summary>
        public bool IsRecurring { get; set; } = true;

        /// <summary>
     /// Holiday description
  /// </summary>
   [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
 /// Year this holiday instance is for
      /// </summary>
   public int Year { get; set; }

   /// <summary>
        /// Date when the holiday was created
  /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
        /// User ID of who created this holiday (for custom holidays)
    /// </summary>
public string? CreatedBy { get; set; }

  /// <summary>
        /// Date when the holiday was last modified
  /// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
 /// User ID of who modified this holiday
     /// </summary>
  public string? ModifiedBy { get; set; }
}
}
