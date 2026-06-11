using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("Cases")]
public class Case
{
    [Key]
    public int CaseID { get; set; }

    [Required]
    [MaxLength(500)]
    public string OriginEmailID { get; set; } = string.Empty; // Microsoft Graph email ID

    [Required]
    [MaxLength(50)]
    public string CaseNumber { get; set; } = string.Empty; // Auto-generated: CASE-YYYY-MM-00001

    [Required]
    [MaxLength(255)]
    public string SenderEmail { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? SenderName { get; set; }

    [Required]
    [MaxLength(500)]
    public string Subject { get; set; } = string.Empty;

    public string? BodyPlainText { get; set; }

    public string? BodyHTML { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "New"; // New, Assigned, InProgress, OnHold, Resolved, Closed

    public int Priority { get; set; } = 2; // 1=Critical, 2=High, 3=Normal, 4=Low

    [MaxLength(100)]
    public string? Category { get; set; }

    public int? AssignedToUserID { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime LastModifiedDate { get; set; } = DateTime.Now;

    public DateTime? ClosedDate { get; set; }

    [Required]
    public DateTime ReceivedDate { get; set; } = DateTime.Now;

    public bool IsAutoAssigned { get; set; } = false;

    public int? AutoAssignedByRuleID { get; set; }

    // Navigation Properties
    [ForeignKey("AssignedToUserID")]
    public virtual User? AssignedToUser { get; set; }

    [ForeignKey("AutoAssignedByRuleID")]
    public virtual AssignmentRule? AutoAssignedByRule { get; set; }

    public virtual ICollection<EmailAttachment> Attachments { get; set; } = new List<EmailAttachment>();
    public virtual ICollection<CaseCommunication> Communications { get; set; } = new List<CaseCommunication>();
    public virtual ICollection<CaseAssignmentHistory> AssignmentHistory { get; set; } = new List<CaseAssignmentHistory>();
    public virtual ICollection<CaseStatusHistory> StatusHistory { get; set; } = new List<CaseStatusHistory>();

    [NotMapped]
    public string PriorityText => Priority switch
    {
        1 => "Critical",
        2 => "High",
        3 => "Normal",
        4 => "Low",
        _ => "Unknown"
    };
}
