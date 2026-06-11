using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompassWpf.Models
{
    [Table("LSW_TaskTemplates")]
    public class LSW_TaskTemplates
    {
        [Key]
        public int LSW_TaskID { get; set; }

        [Required]
        [StringLength(255)]
        public string TaskName { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? LSW_Description { get; set; }

        [Required]
        [StringLength(50)]
        public string LSW_TaskType { get; set; } = string.Empty; // Daily or Loadable

        [StringLength(255)]
        public string? LSW_Category { get; set; }
    }
}
