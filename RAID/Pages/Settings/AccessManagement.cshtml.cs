using Microsoft.AspNetCore.Mvc.RazorPages;
using RAID.Models;

namespace RAID.Pages.Settings
{
    public class AccessManagementModel : PageModel
    {
        public List<User> Users { get; set; } = new();
        public List<Role> Roles { get; set; } = new();

        public void OnGet()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            // Initialize roles
            Roles = new List<Role>
            {
                new Role
                {
                    Id = 1,
                    Name = "Administrator",
                    Description = "Full system access with all permissions",
                    Permissions = new List<string>
                    {
                        "Create RAID Items", "View RAID Items", "Edit RAID Items", "Delete RAID Items",
                        "Assign RAID Items", "View Dashboard", "Export Data", "Generate Reports",
                        "Manage Users", "Manage Roles", "System Configuration", "Data Management"
                    }
                },
                new Role
                {
                    Id = 2,
                    Name = "Project Manager",
                    Description = "Can manage RAID items and view reports",
                    Permissions = new List<string>
                    {
                        "Create RAID Items", "View RAID Items", "Edit RAID Items",
                        "Assign RAID Items", "View Dashboard", "Export Data", "Generate Reports"
                    }
                },
                new Role
                {
                    Id = 3,
                    Name = "Team Member",
                    Description = "Can create and view RAID items",
                    Permissions = new List<string>
                    {
                        "Create RAID Items", "View RAID Items", "View Dashboard"
                    }
                },
                new Role
                {
                    Id = 4,
                    Name = "Viewer",
                    Description = "Read-only access to RAID items and dashboard",
                    Permissions = new List<string>
                    {
                        "View RAID Items", "View Dashboard"
                    }
                }
            };

            // Initialize users
            Users = new List<User>
            {
                new User
                {
                    Id = 1,
                    Name = "John Doe",
                    Email = "john.doe@company.com",
                    Role = "Administrator",
                    IsActive = true,
                    CreatedDate = DateTime.Today.AddDays(-30)
                },
                new User
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Email = "jane.smith@company.com",
                    Role = "Project Manager",
                    IsActive = true,
                    CreatedDate = DateTime.Today.AddDays(-25)
                },
                new User
                {
                    Id = 3,
                    Name = "Mike Johnson",
                    Email = "mike.johnson@company.com",
                    Role = "Team Member",
                    IsActive = true,
                    CreatedDate = DateTime.Today.AddDays(-20)
                },
                new User
                {
                    Id = 4,
                    Name = "Sarah Wilson",
                    Email = "sarah.wilson@company.com",
                    Role = "Project Manager",
                    IsActive = true,
                    CreatedDate = DateTime.Today.AddDays(-15)
                },
                new User
                {
                    Id = 5,
                    Name = "Tom Brown",
                    Email = "tom.brown@company.com",
                    Role = "Team Member",
                    IsActive = false,
                    CreatedDate = DateTime.Today.AddDays(-10)
                },
                new User
                {
                    Id = 6,
                    Name = "Lisa Davis",
                    Email = "lisa.davis@company.com",
                    Role = "Viewer",
                    IsActive = true,
                    CreatedDate = DateTime.Today.AddDays(-5)
                },
                new User
                {
                    Id = 7,
                    Name = "David Lee",
                    Email = "david.lee@company.com",
                    Role = "Team Member",
                    IsActive = true,
                    CreatedDate = DateTime.Today.AddDays(-3)
                }
            };
        }
    }
}