namespace ExcelerateSOP.Models;

/// <summary>Represents a personal task shown on the Home dashboard.</summary>
public class TaskItem
{
    /// <summary>Gets or sets a stable identifier for the task used by the toggle endpoint.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Gets or sets the task description.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the due date label (e.g. "Today", "This week").</summary>
    public string DueDate { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the task has been completed.</summary>
    public bool IsCompleted { get; set; }
}
