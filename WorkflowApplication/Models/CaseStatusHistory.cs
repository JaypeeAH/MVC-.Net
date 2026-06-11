using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("CaseStatusHistory")]
public class CaseStatusHistory
{
    [Key]
    public int StatusHistoryID { get; set; }

    [Required]
    public int CaseID { get; set; }

    [MaxLength(50)]
    public string? PreviousStatus { get; set; }

    [Required]
    [MaxLength(50)]
    public string NewStatus { get; set; } = string.Empty;

    [Required]
    public int ChangedByUserID { get; set; }

    public DateTime ChangedDate { get; set; } = DateTime.Now;

    [MaxLength(500)]
    public string? Reason { get; set; }

    // Navigation Properties
    [ForeignKey("CaseID")]
    public virtual Case? Case { get; set; }

    [ForeignKey("ChangedByUserID")]
    public virtual User? ChangedByUser { get; set; }
}
