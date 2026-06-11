using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompassWpf.Models
{
    [Table("LSW_Checklist")]
    public class LSW_Checklist
    {
        [Key]
        public int LSW_ChecklistID { get; set; }

        public int? LSW_TaskID { get; set; }

        public int? LSW_SupervisorID { get; set; }

        [StringLength(255)]
        public string? TaskName { get; set; }

        [StringLength(2000)]
        public string? TaskDescription { get; set; }

        [StringLength(255)]
        public string? AssignedTo { get; set; }

        public DateTime? LSW_Date { get; set; }

        [StringLength(50)]
        public string? LSW_IsCompleted { get; set; }

        public DateTime? LSW_CompletedAt { get; set; }

        [StringLength(100)]
        public string? LSW_Priority { get; set; }

        [StringLength(255)]
        public string? LSW_IncReason { get; set; }

        [StringLength(2000)]
        public string? LSW_Comments { get; set; }

        [StringLength(100)]
        public string? LSW_TaskType { get; set; }

        [StringLength(255)]
        public string? LSW_Category { get; set; }

        [ForeignKey("LSW_TaskID")]
        public virtual LSW_TaskTemplates? TaskTemplate { get; set; }

        [ForeignKey("LSW_SupervisorID")]
        public virtual LSW_Supervisor? Supervisor { get; set; }
    }
}
