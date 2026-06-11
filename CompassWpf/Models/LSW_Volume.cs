using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompassWpf.Models
{
    [Table("LSW_Volume")]
    public class LSW_Volume
    {
        [Key]
        public int LSW_VolumeID { get; set; }

        public int? LSW_SupervisorID { get; set; }

        public int? LSW_TaskID { get; set; }

        public int? LSW_Backlog { get; set; }

        public int? LSW_Completed { get; set; }

        public int? LSW_New { get; set; }

        public int? LSW_OnDeck { get; set; }

        public int? LSW_OnLeave { get; set; }

        public DateTime? LSW_Date { get; set; }

        [ForeignKey("LSW_SupervisorID")]
        public virtual LSW_Supervisor? Supervisor { get; set; }

        [ForeignKey("LSW_TaskID")]
        public virtual LSW_TaskTemplates? TaskTemplate { get; set; }
    }
}
