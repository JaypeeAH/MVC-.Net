namespace ExcelerateSOP.Models;

/// <summary>Represents a knowledge topic category card shown on the Home dashboard.</summary>
public class TopicCategory
{
    /// <summary>Gets or sets the display name of the category.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a short description shown beneath the category name.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Bootstrap Icons CSS class for the category icon
    /// (e.g. <c>"bi-file-earmark-text"</c>).
    /// </summary>
    public string Icon { get; set; } = string.Empty;

    /// <summary>Gets or sets the MVC controller name used to build the category link.</summary>
    public string ControllerName { get; set; } = "Home";

    /// <summary>Gets or sets the MVC action name used to build the category link.</summary>
    public string ActionName { get; set; } = string.Empty;
}
