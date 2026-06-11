using CHIIProjectManagement.NET.Models;
using System.ComponentModel.DataAnnotations;

namespace CHIIProjectManagement.NET.ViewModels
{
    /// <summary>
    /// View model for creating/editing user story
    /// </summary>
  public class UserStoryViewModel
  {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(300)]
        public string Title { get; set; } = string.Empty;

     [StringLength(4000)]
        public string? Description { get; set; }

   [Required]
     [Display(Name = "MoSCoW Priority")]
        public string MoscowPriority { get; set; } = "Should Have";

   [Display(Name = "Story Points")]
        [Range(0, 100)]
 public int? StoryPoints { get; set; }

     [Display(Name = "Priority Level")]
   [Range(1, 5)]
  public int PriorityLevel { get; set; } = 3;

[Required]
        public string Status { get; set; } = "To Do";

     [Required]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

     [Display(Name = "Assigned To")]
   public string? AssignedToUserId { get; set; }

     [Display(Name = "Sprint")]
      public int? SprintId { get; set; }

   [Display(Name = "Start Date")]
[DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

   [Display(Name = "End Date")]
  [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

public Dictionary<string, object>? CustomColumns { get; set; }
    }

 /// <summary>
    /// View model for user story board (Kanban)
 /// </summary>
    public class UserStoryBoardViewModel
    {
        public int ProjectId { get; set; }
 public string ProjectName { get; set; } = string.Empty;
        public List<UserStory> ToDoStories { get; set; } = new List<UserStory>();
        public List<UserStory> InProgressStories { get; set; } = new List<UserStory>();
        public List<UserStory> DoneStories { get; set; } = new List<UserStory>();
        public List<ApplicationUser> TeamMembers { get; set; } = new List<ApplicationUser>();
    }

    /// <summary>
    /// View model for user story details
    /// </summary>
 public class UserStoryDetailsViewModel
    {
   public UserStory UserStory { get; set; } = null!;
public List<Comment> Comments { get; set; } = new List<Comment>();
        public Project Project { get; set; } = null!;
  public ApplicationUser? AssignedUser { get; set; }
        public Sprint? Sprint { get; set; }
    }

    /// <summary>
 /// View model for Sprint
 /// </summary>
    public class SprintViewModel
    {
        public int Id { get; set; }

   [Required(ErrorMessage = "Sprint name is required")]
        [StringLength(200)]
[Display(Name = "Sprint Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

 [Required]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

  [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(14);

        [StringLength(500)]
     [Display(Name = "Sprint Goal")]
        public string? Goal { get; set; }

      [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Planning";

        public int? WorkingDays { get; set; }
        public int? CalendarDays { get; set; }
   public int? TotalStoryPoints { get; set; }
        public int? CompletedStoryPoints { get; set; }
    }
}
