using AgentError.Models;

namespace AgentError.Services
{
    public static class SessionService
    {
        public static Employee? CurrentUser { get; set; }
        public static bool IsSupervisor => CurrentUser?.Position?.Equals("Supervisor", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsAdmin => CurrentUser?.Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
    }
}
