using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("Users")]
public class User
{
    [Key]
    public int UserID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Department { get; set; }

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "Agent"; // Admin, Manager, Agent, Viewer

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime LastModifiedDate { get; set; } = DateTime.Now;

    [MaxLength(255)]
    public string? AzureADID { get; set; }

    [MaxLength(500)]
    public string? Signature { get; set; }

    // Navigation Properties
    public virtual ICollection<Case> AssignedCases { get; set; } = new List<Case>();
    public virtual ICollection<AssignmentRule> CreatedRules { get; set; } = new List<AssignmentRule>();
    public virtual ICollection<CaseCommunication> Communications { get; set; } = new List<CaseCommunication>();

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";
}
