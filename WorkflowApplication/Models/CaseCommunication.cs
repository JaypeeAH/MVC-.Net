using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("CaseCommunications")]
public class CaseCommunication
{
    [Key]
    public int CommunicationID { get; set; }

    [Required]
    public int CaseID { get; set; }

    [Required]
    [MaxLength(50)]
    public string MessageType { get; set; } = string.Empty; // IncomingEmail, UserResponse, InternalNote, SystemNote

    public int? FromUserID { get; set; } // NULL for incoming external emails

    [MaxLength(255)]
    public string? FromEmail { get; set; }

    [MaxLength(255)]
    public string? FromName { get; set; }

    [MaxLength(255)]
    public string? ToEmail { get; set; }

    public string? ToCC { get; set; } // Semicolon separated list

    public string? ToBCC { get; set; } // Semicolon separated list

    [MaxLength(500)]
    public string? Subject { get; set; }

    public string? BodyPlainText { get; set; }

    public string? BodyHTML { get; set; }

    [MaxLength(500)]
    public string? OriginalGraphEmailID { get; set; }

    public DateTime? SentDate { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public bool IsRead { get; set; } = false;

    public DateTime? ReadDate { get; set; }

    // Navigation Properties
    [ForeignKey("CaseID")]
    public virtual Case? Case { get; set; }

    [ForeignKey("FromUserID")]
    public virtual User? FromUser { get; set; }

    public virtual ICollection<CommunicationAttachment> Attachments { get; set; } = new List<CommunicationAttachment>();
}
