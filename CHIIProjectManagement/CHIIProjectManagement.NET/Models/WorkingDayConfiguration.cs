using System.ComponentModel.DataAnnotations;

namespace CHIIProjectManagement.NET.Models
{
    /// <summary>
    /// Represents organization-level working day configuration
    /// </summary>
    public class WorkingDayConfiguration
 {
        /// <summary>
        /// Unique identifier
   /// </summary>
        [Key]
        public int Id { get; set; }

/// <summary>
     /// Whether Saturday is a working day
        /// </summary>
        public bool IsSaturdayWorkingDay { get; set; } = false;

   /// <summary>
        /// Whether Sunday is a working day
     /// </summary>
        public bool IsSundayWorkingDay { get; set; } = false;

    /// <summary>
        /// Default work hours per day
        /// </summary>
        public decimal DefaultWorkHoursPerDay { get; set; } = 8.0m;

        /// <summary>
        /// Whether to observe Philippine holidays
        /// </summary>
        public bool ObservePhilippineHolidays { get; set; } = true;

        /// <summary>
        /// Whether to observe US holidays
        /// </summary>
        public bool ObserveUSHolidays { get; set; } = false;

    /// <summary>
 /// Date when the configuration was last modified
     /// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// User ID of who modified this configuration
     /// </summary>
     public string? ModifiedBy { get; set; }
    }
}
