using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("CommunicationAttachments")]
public class CommunicationAttachment
{
    [Key]
    public int AttachmentID { get; set; }

    [Required]
    public int CommunicationID { get; set; }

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
    [ForeignKey("CommunicationID")]
    public virtual CaseCommunication? Communication { get; set; }
}
