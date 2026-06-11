using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("MailboxSyncLog")]
public class MailboxSyncLog
{
    [Key]
    public int SyncLogID { get; set; }

    [Required]
    public DateTime SyncStartTime { get; set; } = DateTime.Now;

    public DateTime? SyncEndTime { get; set; }

    public int EmailsFetched { get; set; } = 0;

    public int EmailsProcessed { get; set; } = 0;

    public string? ErrorMessage { get; set; }

    [MaxLength(50)]
    public string? Status { get; set; } // InProgress, Completed, Failed

    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
