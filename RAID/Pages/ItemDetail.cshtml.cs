using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RAID.Models;

namespace RAID.Pages
{
    public class ItemDetailModel : PageModel
    {
        public RaidItem Item { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();

        [BindProperty]
        public string NewComment { get; set; } = string.Empty;

        public IActionResult OnGet(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Simulate getting item from database
            Item = GetSampleItem(id.Value);
            
            if (Item == null)
            {
                return NotFound();
            }

            Comments = GetSampleComments(id.Value);
            
            return Page();
        }

        public async Task<IActionResult> OnPostAddCommentAsync(int id)
        {
            if (string.IsNullOrWhiteSpace(NewComment))
            {
                ModelState.AddModelError(nameof(NewComment), "Comment cannot be empty");
                return Page();
            }

            // Here you would save the comment to the database
            // var comment = new Comment
            // {
            //     RaidItemId = id,
            //     Text = NewComment,
            //     Author = GetCurrentUser(),
            //     CreatedDate = DateTime.Now
            // };
            // await _context.Comments.AddAsync(comment);
            // await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Comment added successfully!";
            return RedirectToPage(new { id = id });
        }

        private RaidItem? GetSampleItem(int id)
        {
            var sampleItems = new List<RaidItem>
            {
                new RaidItem
                {
                    Id = 1,
                    Type = RaidType.Risk,
                    Title = "Database performance degradation",
                    Owner = "John Doe",
                    Status = "Open",
                    DateRaised = DateTime.Today.AddDays(-2),
                    Description = "There is a potential risk of database performance issues during peak load times. The current infrastructure may not be able to handle the expected increase in traffic during the holiday season. We need to monitor and potentially upgrade our database servers to ensure optimal performance.",
                    Probability = "Medium",
                    Impact = "High",
                    MitigationPlan = "1. Implement database performance monitoring\n2. Optimize existing queries\n3. Consider database scaling options\n4. Set up alerts for performance thresholds",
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
                    Description = "Users are experiencing timeout issues during the authentication process. This is affecting user experience and causing support tickets to increase. The issue seems to be related to the authentication service taking too long to respond.",
                    Priority = "High",
                    Resolution = "Working with the infrastructure team to identify bottlenecks in the authentication service. Initial investigation shows high CPU usage on auth servers.",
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
                    Description = "Our payment processing feature depends on the integration with the external payment API. The third-party vendor is currently working on their API upgrade, which may affect our integration timeline.",
                    DependentParty = "Payment Processor Inc.",
                    ExpectedDeliveryDate = DateTime.Today.AddDays(14),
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
                    Description = "We are assuming that 70% of current users will adopt the new feature within the first three months of release. This assumption is based on previous feature adoption patterns and user feedback from surveys.",
                    ValidationMethod = "User surveys, beta testing with focus groups, and monitoring adoption metrics during the initial rollout phase.",
                    CreatedDate = DateTime.Today.AddDays(-1),
                    CreatedBy = "Sarah Wilson"
                }
            };

            return sampleItems.FirstOrDefault(x => x.Id == id);
        }

        private List<Comment> GetSampleComments(int raidItemId)
        {
            return new List<Comment>
            {
                new Comment
                {
                    Id = 1,
                    RaidItemId = raidItemId,
                    Text = "I've reviewed this item and agree with the assessment. We should prioritize this for the next sprint.",
                    Author = "Project Manager",
                    CreatedDate = DateTime.Today.AddHours(-6)
                },
                new Comment
                {
                    Id = 2,
                    RaidItemId = raidItemId,
                    Text = "Just wanted to add that I've seen similar issues in other projects. Happy to share lessons learned if helpful.",
                    Author = "Senior Developer",
                    CreatedDate = DateTime.Today.AddHours(-3)
                },
                new Comment
                {
                    Id = 3,
                    RaidItemId = raidItemId,
                    Text = "Thanks for bringing this up. I'll coordinate with the infrastructure team to ensure we have proper monitoring in place.",
                    Author = "DevOps Engineer",
                    CreatedDate = DateTime.Today.AddHours(-1)
                }
            };
        }
    }
}