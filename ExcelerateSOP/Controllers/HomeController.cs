using System.Diagnostics;
using ExcelerateSOP.Models;
using ExcelerateSOP.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExcelerateSOP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SharePointService _sharePoint;

        public HomeController(ILogger<HomeController> logger, SharePointService sharePoint)
        {
            _logger     = logger;
            _sharePoint = sharePoint;
        }

        public async Task<IActionResult> Index()
        {
            var recentActivity = await _sharePoint.GetRecentDocumentsAsync(3);

            var vm = new HomeViewModel
            {
                UserDisplayName = User.Identity?.Name ?? "JP",

                RecentActivity = recentActivity,

                BookmarkedItems =
                [
                    new DocumentItem { Name = "Incident Response SOP v3.2",  Category = "PDF",  ModifiedDate = DateTime.UtcNow.AddDays(-2),  WebUrl = "#" },
                    new DocumentItem { Name = "Cloud Engineering Runbook",    Category = "DOCX", ModifiedDate = DateTime.UtcNow.AddDays(-5),  WebUrl = "#" },
                    new DocumentItem { Name = "InfoSec Policy 4.2",           Category = "PDF",  ModifiedDate = DateTime.UtcNow.AddDays(-10), WebUrl = "#" }
                ],

                Recommended =
                [
                    new DocumentItem { Name = "Updated: Acceptable Use Policy 2025",   Category = "Policy",   ModifiedDate = DateTime.UtcNow.AddHours(-3),  WebUrl = "#", CreatedBy = "InfoSec Team" },
                    new DocumentItem { Name = "Benefits Renewal", Category = "Learning", ModifiedDate = DateTime.UtcNow.AddDays(-1),   WebUrl = "#", CreatedBy = "Cloud Engineering" },
                    new DocumentItem { Name = "How to Submit a P1 Incident Ticket",    Category = "How-To",   ModifiedDate = DateTime.UtcNow.AddDays(-3),   WebUrl = "#", CreatedBy = "Service Desk" }
                ],

                MyTasks =
                [
                    new TaskItem { Title = "Complete annual InfoSec awareness training",    DueDate = "Today",      IsCompleted = false },
                    new TaskItem { Title = "Review updated Incident Response SOP",          DueDate = "This week",  IsCompleted = false },
                    new TaskItem { Title = "Submit equipment refresh request form",         DueDate = "Next week",  IsCompleted = false }
                ],

                LatestUpdates =
                [
                    new TaskItem { Title = "New VPN client v3.1 rollout begins July 15",    DueDate = "2 hours ago",  IsCompleted = false },
                    new TaskItem { Title = "HMO renewal",  DueDate = "Yesterday",    IsCompleted = false },
                    new TaskItem { Title = "Quarterly IT Town Hall recording now available", DueDate = "3 days ago",   IsCompleted = true  }
                ],

                TopicCategories =
                [
                    new TopicCategory { Name = "SOPs",             Description = "Standard Operating Procedures for all IT operations and processes.",   Icon = "bi-file-earmark-text", ControllerName = "Knowledge",   ActionName = "Index" },
                    new TopicCategory { Name = "Policies",         Description = "Security, compliance, governance, and HR policies.",                   Icon = "bi-shield-check",       ControllerName = "Policies",    ActionName = "Index" },
                    new TopicCategory { Name = "How-To Guides",    Description = "Step-by-step guides for tools, systems, and common requests.",         Icon = "bi-journal-code",       ControllerName = "Learning",    ActionName = "Index" },
                    new TopicCategory { Name = "Escalation Paths", Description = "Know who to contact and how to escalate issues effectively.",          Icon = "bi-diagram-3",          ControllerName = "Communities", ActionName = "Index" }
                ]
            };

            return View(vm);
        }

        public IActionResult Knowledge()    => View();
        public IActionResult Learning()     => View();
        public IActionResult Policies()     => View();
        public IActionResult Tools()        => View();
        public IActionResult Communities()  => View();

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            if (statusCode.HasValue)
                ViewData["StatusCode"] = statusCode.Value;

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

