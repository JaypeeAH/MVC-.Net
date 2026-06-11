using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("AssignmentRules")]
public class AssignmentRule
{
    [Key]
    public int RuleID { get; set; }

    [Required]
    [MaxLength(255)]
    public string RuleName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public int Priority { get; set; } // Lower number = higher priority

    public bool IsActive { get; set; } = true;

    [Required]
    public int AssignToUserID { get; set; }

    [Required]
    public int CreatedByUserID { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime LastModifiedDate { get; set; } = DateTime.Now;

    // Navigation Properties
    [ForeignKey("AssignToUserID")]
    public virtual User? AssignToUser { get; set; }

    [ForeignKey("CreatedByUserID")]
    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<RuleCondition> Conditions { get; set; } = new List<RuleCondition>();
    public virtual ICollection<Case> AutoAssignedCases { get; set; } = new List<Case>();
}
