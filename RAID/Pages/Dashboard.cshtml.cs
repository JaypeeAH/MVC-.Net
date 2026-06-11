using Microsoft.AspNetCore.Mvc.RazorPages;
using RAID.Models;

namespace RAID.Pages
{
    public class DashboardModel : PageModel
    {
        public List<RaidItem> AllItems { get; set; } = new();
        public List<RaidItem> RecentItems { get; set; } = new();
        public List<RaidItem> HighPriorityItems { get; set; } = new();
        public DashboardStatistics Statistics { get; set; } = new();

        // Count properties for the statistics cards
        public int RiskCount => AllItems.Count(x => x.Type == RaidType.Risk && x.Status != "Closed");
        public int AssumptionCount => AllItems.Count(x => x.Type == RaidType.Assumption && x.Status != "Closed");
        public int IssueCount => AllItems.Count(x => x.Type == RaidType.Issue && x.Status != "Closed");
        public int DependencyCount => AllItems.Count(x => x.Type == RaidType.Dependency && x.Status != "Closed");

        // Status count properties
        public int OpenCount => AllItems.Count(x => x.Status == "Open");
        public int InProgressCount => AllItems.Count(x => x.Status == "In Progress");
        public int ClosedCount => AllItems.Count(x => x.Status == "Closed");
        public int OnHoldCount => AllItems.Count(x => x.Status == "On Hold");

        public void OnGet()
        {
            AllItems = GetAllItems();
            RecentItems = AllItems.OrderByDescending(x => x.DateRaised).ToList();
            HighPriorityItems = AllItems.Where(x => 
                (x.Type == RaidType.Risk && (x.Impact == "High" || x.Impact == "Very High")) ||
                (x.Type == RaidType.Issue && (x.Priority == "High" || x.Priority == "Critical")) ||
                (x.Type == RaidType.Dependency && x.ExpectedDeliveryDate.HasValue && x.ExpectedDeliveryDate.Value <= DateTime.Today.AddDays(7))
            ).ToList();
            CalculateStatistics();
        }

        private void CalculateStatistics()
        {
            Statistics.TotalRisks = RiskCount;
            Statistics.TotalAssumptions = AssumptionCount;
            Statistics.TotalIssues = IssueCount;
            Statistics.TotalDependencies = DependencyCount;
        }

        private List<RaidItem> GetAllItems()
        {
            // Sample data - replace with actual database call
            return new List<RaidItem>
            {
                new RaidItem
                {
                    Id = 1,
                    Type = RaidType.Risk,
                    Title = "Database performance degradation",
                    Owner = "John Doe",
                    Status = "Open",
                    DateRaised = DateTime.Today.AddDays(-2),
                    Description = "There is a potential risk of database performance issues during peak load times. The current infrastructure may not be able to handle the expected increase in traffic during the holiday season.",
                    Probability = "Medium",
                    Impact = "High",
                    MitigationPlan = "Implement database performance monitoring and optimize existing queries",
                    CreatedDate = DateTime.Today.AddDays(-2),
                    CreatedBy = "John Doe"
                },
                new RaidItem
                {
                    Id = 2,
                    Type = RaidType.Issue,
                    Title = "Login authentication timeout",
                    Owner = "Jane Smith",
                    Status = "In Progress",
                    DateRaised = DateTime.Today.AddDays(-1),
                    Description = "Users are experiencing timeout issues during the authentication process. This is affecting user experience and causing support tickets to increase.",
                    Priority = "High",
                    Resolution = "Working with the infrastructure team to identify bottlenecks in the authentication service",
                    CreatedDate = DateTime.Today.AddDays(-1),
                    CreatedBy = "Jane Smith"
                },
                new RaidItem
                {
                    Id = 3,
                    Type = RaidType.Dependency,
                    Title = "Third-party API integration",
                    Owner = "Mike Johnson",
                    Status = "Open",
                    DateRaised = DateTime.Today,
                    Description = "Our payment processing feature depends on the integration with the external payment API. The third-party vendor is currently working on their API upgrade.",
                    DependentParty = "Payment Processor Inc.",
                    ExpectedDeliveryDate = DateTime.Today.AddDays(5),
                    CreatedDate = DateTime.Today,
                    CreatedBy = "Mike Johnson"
                },
                new RaidItem
                {
                    Id = 4,
                    Type = RaidType.Assumption,
                    Title = "User adoption rate assumption",
                    Owner = "Sarah Wilson",
                    Status = "Open",
                    DateRaised = DateTime.Today.AddDays(-1),
                    Description = "We are assuming that 70% of current users will adopt the new feature within the first three months of release.",
                    ValidationMethod = "User surveys, beta testing with focus groups, and monitoring adoption metrics",
                    CreatedDate = DateTime.Today.AddDays(-1),
                    CreatedBy = "Sarah Wilson"
                },
                new RaidItem
                {
                    Id = 5,
                    Type = RaidType.Risk,
                    Title = "Security vulnerability in file upload",
                    Owner = "Tom Brown",
                    Status = "Closed",
                    DateRaised = DateTime.Today.AddDays(-10),
                    Description = "Potential security risk identified in the file upload functionality that could allow malicious files to be uploaded.",
                    Probability = "Low",
                    Impact = "Very High",
                    MitigationPlan = "Implemented file type validation and virus scanning",
                    CreatedDate = DateTime.Today.AddDays(-10),
                    CreatedBy = "Tom Brown"
                },
                new RaidItem
                {
                    Id = 6,
                    Type = RaidType.Issue,
                    Title = "Mobile app crashes on iOS 16",
                    Owner = "Lisa Davis",
                    Status = "In Progress",
                    DateRaised = DateTime.Today.AddDays(-4),
                    Description = "The mobile application crashes consistently on iOS 16 devices, affecting approximately 30% of our mobile user base.",
                    Priority = "Critical",
                    Resolution = "Debugging iOS 16 compatibility issues and preparing hotfix release",
                    CreatedDate = DateTime.Today.AddDays(-4),
                    CreatedBy = "Lisa Davis"
                },
                new RaidItem
                {
                    Id = 7,
                    Type = RaidType.Dependency,
                    Title = "Cloud infrastructure migration",
                    Owner = "David Lee",
                    Status = "On Hold",
                    DateRaised = DateTime.Today.AddDays(-6),
                    Description = "The migration to new cloud infrastructure is dependent on vendor approval and security clearance processes.",
                    DependentParty = "Cloud Provider",
                    ExpectedDeliveryDate = DateTime.Today.AddDays(30),
                    CreatedDate = DateTime.Today.AddDays(-6),
                    CreatedBy = "David Lee"
                },
                new RaidItem
                {
                    Id = 8,
                    Type = RaidType.Issue,
                    Title = "Email notification system failing",
                    Owner = "Alex Johnson",
                    Status = "Open",
                    DateRaised = DateTime.Today.AddDays(-1),
                    Description = "Email notifications are not being sent to users for important system updates and alerts.",
                    Priority = "Medium",
                    Resolution = "",
                    CreatedDate = DateTime.Today.AddDays(-1),
                    CreatedBy = "Alex Johnson"
                }
            };
        }
    }

    public class DashboardStatistics
    {
        public int TotalRisks { get; set; }
        public int TotalAssumptions { get; set; }
        public int TotalIssues { get; set; }
        public int TotalDependencies { get; set; }
    }
}