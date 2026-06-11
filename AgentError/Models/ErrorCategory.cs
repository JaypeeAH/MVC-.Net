namespace AgentError.Models
{
    public class ErrorCategory
    {
        public int Id { get; set; }
        public string ErrorCategoryName { get; set; } = string.Empty;
        public string ErrorSeverity { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
