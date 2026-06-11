using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowApplication.Models;

[Table("ApplicationSettings")]
public class ApplicationSetting
{
    [Key]
    public int SettingID { get; set; }

    [Required]
    [MaxLength(255)]
    public string SettingKey { get; set; } = string.Empty;

    public string? SettingValue { get; set; }

    [MaxLength(50)]
    public string? SettingType { get; set; } // String, Int, Boolean, DateTime

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime LastModifiedDate { get; set; } = DateTime.Now;
}
