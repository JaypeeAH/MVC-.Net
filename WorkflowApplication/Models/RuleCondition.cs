using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("RuleConditions")]
public class RuleCondition
{
    [Key]
    public int ConditionID { get; set; }

    [Required]
    public int RuleID { get; set; }

    [Required]
    [MaxLength(50)]
    public string FieldType { get; set; } = string.Empty; // Subject, Body, Sender, RecipientCC, RecipientTO

    [Required]
    [MaxLength(50)]
    public string OperatorType { get; set; } = string.Empty; // Contains, StartsWith, EndsWith, Equals, NotContains

    [Required]
    [MaxLength(500)]
    public string ConditionValue { get; set; } = string.Empty;

    public bool MatchCase { get; set; } = false;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Navigation Properties
    [ForeignKey("RuleID")]
    public virtual AssignmentRule? Rule { get; set; }
}
