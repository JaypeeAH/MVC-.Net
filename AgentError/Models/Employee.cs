namespace AgentError.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public int? SupervisorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
}
