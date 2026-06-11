using System.ComponentModel.DataAnnotations;

namespace Sample_Application.Models
{
    public class MeetingRoom
    {
        public int Id { get; set; }

      [Required]
   [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
   public string? Description { get; set; }

        [Required]
     [Range(1, 100)]
  public int Capacity { get; set; }

        [StringLength(50)]
        public string? Location { get; set; }

        public bool HasProjector { get; set; }
  public bool HasWhiteboard { get; set; }
        public bool HasVideoConference { get; set; }

      public bool IsActive { get; set; } = true;

        // Navigation property
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
