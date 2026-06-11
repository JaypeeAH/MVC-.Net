namespace ExcelerateSOP.Models;

/// <summary>Represents a community group shown on the Communities page.</summary>
public class CommunityGroup
{
    /// <summary>Gets or sets the community display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a short description of the community's focus area.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the approximate number of members.</summary>
    public int MemberCount { get; set; }

    /// <summary>Gets or sets the Bootstrap Icons CSS class for the community icon.</summary>
    public string IconClass { get; set; } = "bi-people";

    /// <summary>Gets or sets an accent badge label (e.g. team name or category).</summary>
    public string Category { get; set; } = string.Empty;
}
