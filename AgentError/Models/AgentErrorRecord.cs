namespace AgentError.Models
{
    public class AgentErrorRecord
    {
        public int Id { get; set; }
        public int FkAgent { get; set; }
        public int FkSupervisor { get; set; }
        public int FkCreatedBy { get; set; }
        public int? FkModifiedBy { get; set; }
        public int FkDimErrorCategory { get; set; }
        public DateTime? DateReviewed { get; set; }
        public DateTime? DateTouchedByRep { get; set; }
        public string? AccountNumber { get; set; }
        public string? OrderNumber { get; set; }
        public string? OrderType { get; set; }
        public string? Supply { get; set; }
        public bool? IsContinueCare { get; set; }
        public bool? IsPossibleLoopback { get; set; }
        public bool? IsRepCoached { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? CorrectionAction { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }

        // Navigation display properties
        public string AgentName { get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;
        public string ErrorCategoryName { get; set; } = string.Empty;
        public string ErrorSeverity { get; set; } = string.Empty;
    }
}
