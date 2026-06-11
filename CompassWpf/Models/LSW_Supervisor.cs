using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompassWpf.Models
{
    [Table("LSW_Supervisor")]
    public class LSW_Supervisor
    {
        [Key]
        public int LSW_SupervisorID { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty; // Supervisor email

        [Required]
        [StringLength(100)]
        public string LSW_SupervisorName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? LSW_Role { get; set; }

        [StringLength(255)]
        public string? LSW_Department { get; set; }

        [StringLength(50)]
        public string? LSW_IsActive { get; set; }

        [StringLength(255)]
        public string? LSW_ManagerEmail { get; set; }

        [StringLength(50)]
        public string? LSW_Position { get; set; }

        [StringLength(100)]
        public string? LSW_DirectorEmail { get; set; }
    }
}
