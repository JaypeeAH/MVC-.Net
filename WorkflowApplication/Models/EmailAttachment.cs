using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("EmailAttachments")]
public class EmailAttachment
{
    [Key]
    public int AttachmentID { get; set; }

    [Required]
    public int CaseID { get; set; }

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    public long? FileSize { get; set; }

    [MaxLength(100)]
    public string? ContentType { get; set; }

    [MaxLength(500)]
    public string? StoragePath { get; set; }

    [MaxLength(500)]
    public string? GraphAttachmentID { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Navigation Properties
    [ForeignKey("CaseID")]
    public virtual Case? Case { get; set; }
}
