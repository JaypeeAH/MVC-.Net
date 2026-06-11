using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RAID.Pages.Settings
{
    public class DataManagementModel : PageModel
    {
        public RiskDimensions RiskDimensions { get; set; } = new();
        public IssueDimensions IssueDimensions { get; set; } = new();
        public Dictionary<string, string> StatusMappings { get; set; } = new();

        public void OnGet()
        {
            InitializeDimensions();
        }

        private void InitializeDimensions()
        {
            // Risk dimensions
            RiskDimensions.ProbabilityLevels = new Dictionary<string, string>
            {
                { "Very Low", "1-10% chance of occurrence" },
                { "Low", "11-30% chance of occurrence" },
                { "Medium", "31-60% chance of occurrence" },
                { "High", "61-85% chance of occurrence" },
                { "Very High", "86-99% chance of occurrence" }
            };

            RiskDimensions.ImpactLevels = new Dictionary<string, string>
            {
                { "Very Low", "Minimal impact on project objectives" },
                { "Low", "Minor impact with easy workarounds" },
                { "Medium", "Moderate impact requiring mitigation" },
                { "High", "Significant impact on timeline/budget" },
                { "Very High", "Critical impact threatening project success" }
            };

            // Issue dimensions
            IssueDimensions.PriorityLevels = new Dictionary<string, string>
            {
                { "Critical", "System down, blocking all work" },
                { "High", "Major functionality impacted" },
                { "Medium", "Some functionality impacted" },
                { "Low", "Minor issue with workaround available" }
            };

            // Status mappings
            StatusMappings = new Dictionary<string, string>
            {
                { "Open", "Newly identified, not yet addressed" },
                { "In Progress", "Currently being worked on" },
                { "On Hold", "Work paused, waiting for external input" },
                { "Closed", "Resolved or no longer applicable" }
            };
        }
    }

    public class RiskDimensions
    {
        public Dictionary<string, string> ProbabilityLevels { get; set; } = new();
        public Dictionary<string, string> ImpactLevels { get; set; } = new();
    }

    public class IssueDimensions
    {
        public Dictionary<string, string> PriorityLevels { get; set; } = new();
    }
}