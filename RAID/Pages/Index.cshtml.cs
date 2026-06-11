using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RAID.Models;

namespace RAID.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public RaidItem NewItem { get; set; } = new();

        public List<RaidItem> RecentSubmissions { get; set; } = new();

        public void OnGet()
        {
            // Initialize with some sample data
            RecentSubmissions = GetSampleData();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                RecentSubmissions = GetSampleData();
                return Page();
            }

            // Set audit fields
            NewItem.CreatedDate = DateTime.Now;
            NewItem.CreatedBy = "Current User"; // Replace with actual user context

            // Here you would save to database
            // await _context.RaidItems.AddAsync(NewItem);
            // await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "RAID item submitted successfully!";
            return RedirectToPage();
        }

        public JsonResult OnPostSubmitRaidItem([FromBody] RaidItem raidItem)
        {
            try
            {
                // Validate the model
                if (string.IsNullOrEmpty(raidItem.Title) || string.IsNullOrEmpty(raidItem.Description) || 
                    string.IsNullOrEmpty(raidItem.Owner) || string.IsNullOrEmpty(raidItem.Status))
                {
                    return new JsonResult(new { success = false, message = "Please fill in all required fields." });
                }

                // Set audit fields
                raidItem.CreatedDate = DateTime.Now;
                raidItem.CreatedBy = "Current User"; // Replace with actual user context

                // Here you would save to database
                // await _context.RaidItems.AddAsync(raidItem);
                // await _context.SaveChangesAsync();

                return new JsonResult(new { success = true, message = "RAID item submitted successfully!" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "An error occurred while submitting the RAID item." });
            }
        }

        private List<RaidItem> GetSampleData()
        {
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
                    Description = "Potential risk of database performance issues during peak load",
                    Probability = "Medium",
                    Impact = "High"
                },
                new RaidItem
                {
                    Id = 2,
                    Type = RaidType.Issue,
                    Title = "Login authentication timeout",
                    Owner = "Jane Smith",
                    Status = "In Progress",
                    DateRaised = DateTime.Today.AddDays(-1),
                    Description = "Users experiencing timeout issues during authentication",
                    Priority = "High"
                },
                new RaidItem
                {
                    Id = 3,
                    Type = RaidType.Dependency,
                    Title = "Third-party API integration",
                    Owner = "Mike Johnson",
                    Status = "Open",
                    DateRaised = DateTime.Today,
                    Description = "Dependency on external API for payment processing",
                    DependentParty = "Payment Processor Inc.",
                    ExpectedDeliveryDate = DateTime.Today.AddDays(14)
                },
                new RaidItem
                {
                    Id = 4,
                    Type = RaidType.Assumption,
                    Title = "User adoption rate assumption",
                    Owner = "Sarah Wilson",
                    Status = "Open",
                    DateRaised = DateTime.Today.AddDays(-1),
                    Description = "Assuming 70% of current users will adopt the new feature",
                    ValidationMethod = "User surveys and beta testing"
                }
            };
        }
    }
}