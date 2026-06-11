using System.ComponentModel.DataAnnotations;

namespace RAID.Models
{
    public class RaidItem
    {
        public int Id { get; set; }

        [Required]
        public RaidType Type { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Owner { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateRaised { get; set; } = DateTime.Today;

        // Risk specific fields
        public string? Probability { get; set; }
        public string? Impact { get; set; }
        public string? MitigationPlan { get; set; }

        // Assumption specific fields
        public string? ValidationMethod { get; set; }

        // Issue specific fields
        public string? Priority { get; set; }
        public string? Resolution { get; set; }

        // Dependency specific fields
        public string? DependentParty { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
    }
}