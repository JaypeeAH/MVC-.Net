using CHIIProjectManagement.NET.Models;
using System.ComponentModel.DataAnnotations;

namespace CHIIProjectManagement.NET.ViewModels
{
    /// <summary>
    /// View model for creating/editing project
    /// </summary>
    public class ProjectViewModel
{
        public int Id { get; set; }

     [Required(ErrorMessage = "Project name is required")]
        [StringLength(200)]
   [Display(Name = "Project Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
     [Display(Name = "Description")]
        public string? Description { get; set; }

     [Required]
     [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
     public DateTime StartDate { get; set; } = DateTime.Today;

[Display(Name = "End Date")]
  [DataType(DataType.Date)]
   public DateTime? EndDate { get; set; }

        [Required]
  [StringLength(50)]
     [Display(Name = "Status")]
        public string Status { get; set; } = "On Track";

   public Dictionary<string, object>? CustomColumns { get; set; }

        public List<UserStory>? UserStories { get; set; }
    public List<Sprint>? Sprints { get; set; }
    }

    /// <summary>
/// View model for project list/dashboard
    /// </summary>
    public class ProjectListViewModel
    {
 public List<Project> Projects { get; set; } = new List<Project>();
        public string? SearchTerm { get; set; }
   public string? StatusFilter { get; set; }
public int TotalProjects { get; set; }
  public int OnTrackProjects { get; set; }
 public int AtRiskProjects { get; set; }
        public int DelayedProjects { get; set; }
    }

    /// <summary>
    /// View model for project details
    /// </summary>
  public class ProjectDetailsViewModel
    {
  public Project Project { get; set; } = null!;
        public List<UserStory> UserStories { get; set; } = new List<UserStory>();
      public List<Sprint> Sprints { get; set; } = new List<Sprint>();
public List<Comment> Comments { get; set; } = new List<Comment>();
        public Dictionary<string, List<UserStory>> UserStoriesByPriority { get; set; } = new Dictionary<string, List<UserStory>>();
    }
}
