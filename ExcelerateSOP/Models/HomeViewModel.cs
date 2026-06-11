namespace ExcelerateSOP.Models;

/// <summary>View model that supplies all data required by the Home dashboard page.</summary>
public class HomeViewModel
{
    /// <summary>Gets or sets the display name of the current user.</summary>
    public string UserDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets recently modified SharePoint documents to surface in the
    /// "Recent Activity" widget.
    /// </summary>
    public List<DocumentItem> RecentActivity { get; set; } = [];

    /// <summary>
    /// Gets or sets items the user has bookmarked, shown in the workspace panel.
    /// </summary>
    public List<DocumentItem> BookmarkedItems { get; set; } = [];

    /// <summary>
    /// Gets or sets document recommendations shown in the "Recommended For You" panel.
    /// </summary>
    public List<DocumentItem> Recommended { get; set; } = [];

    /// <summary>Gets or sets the list of latest updates / announcements.</summary>
    public List<TaskItem> LatestUpdates { get; set; } = [];

    /// <summary>Gets or sets the knowledge topic category cards.</summary>
    public List<TopicCategory> TopicCategories { get; set; } = [];

    /// <summary>Gets or sets the current user's personal task checklist.</summary>
    public List<TaskItem> MyTasks { get; set; } = [];
}
