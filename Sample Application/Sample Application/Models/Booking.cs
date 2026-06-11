using System.ComponentModel.DataAnnotations;

namespace Sample_Application.Models
{
    public class Booking
    {
    public int Id { get; set; }

        [Required]
      public int MeetingRoomId { get; set; }

  [Required]
        [StringLength(100)]
    public string BookedBy { get; set; } = string.Empty;

 [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

    [Required]
        [StringLength(200)]
        public string MeetingTitle { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Range(1, 100)]
        public int AttendeeCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

     public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

        // Navigation property
        public MeetingRoom? MeetingRoom { get; set; }
    }

    public enum BookingStatus
    {
        Confirmed,
        Cancelled,
        Completed
    }
}
