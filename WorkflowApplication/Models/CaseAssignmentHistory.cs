using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("CaseAssignmentHistory")]
public class CaseAssignmentHistory
{
    [Key]
    public int AssignmentHistoryID { get; set; }

    [Required]
    public int CaseID { get; set; }

    public int? PreviousAssignedUserID { get; set; }

    [Required]
    public int NewAssignedUserID { get; set; }

    [Required]
    public int AssignedByUserID { get; set; }

    public DateTime AssignmentDate { get; set; } = DateTime.Now;

    [MaxLength(500)]
    public string? Reason { get; set; }

    public bool IsAutoAssignment { get; set; } = false;

    public int? RuleID { get; set; }

    // Navigation Properties
    [ForeignKey("CaseID")]
    public virtual Case? Case { get; set; }

    [ForeignKey("PreviousAssignedUserID")]
    public virtual User? PreviousAssignedUser { get; set; }

    [ForeignKey("NewAssignedUserID")]
    public virtual User? NewAssignedUser { get; set; }

    [ForeignKey("AssignedByUserID")]
    public virtual User? AssignedByUser { get; set; }

    [ForeignKey("RuleID")]
    public virtual AssignmentRule? Rule { get; set; }
}
